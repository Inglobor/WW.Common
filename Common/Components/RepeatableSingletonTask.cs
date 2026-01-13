/*
 * Copyright 2025 Inglobor
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WW.Radium.Common.Components
{
    /// <summary>
    /// Represents a work which can be repeated but which can only run one at the time.
    /// </summary>
    public class RepeatableSingletonTask : Disposable2Base
    {
        private readonly CancellationTokenSource m_CancellationTokenSource = new();

        private Task? m_CurrentTask;
        private readonly object m_TaskStatusLock = new();

        private readonly Action<CancellationToken> m_Work;

        public string Name { get; private set; }

        public RepeatableSingletonTask(string name, Action<CancellationToken> work)
        {
            Name = name;
            m_Work = work;
        }

        public void Cancel()
        {
            m_CancellationTokenSource.Cancel();
        }

        public void WaitForPendingOperation()
        {
            Task? taskToWaitFor;

            lock (m_TaskStatusLock)
            {
                taskToWaitFor = m_CurrentTask;
            }

            taskToWaitFor?.Wait();
        }

        public bool RequestWork()
        {
            if (m_CancellationTokenSource.IsCancellationRequested)
            {
                return false;
            }

            Task? taskToStart = null;

            lock (m_TaskStatusLock)
            {
                if (m_CurrentTask == null)
                {
                    taskToStart = m_CurrentTask = new Task(WrapperAction);
                }
                else
                {
                    m_CurrentTask = m_CurrentTask.ContinueWith(WrapperAction);
                }
            }

            taskToStart?.Start();

            return true;
        }

        private void WrapperAction()
        {
            try
            {
                m_Work(m_CancellationTokenSource.Token);
            }
            finally
            {
                lock (m_TaskStatusLock)
                {
                    if (m_CurrentTask == null)
                    {
                        throw new InvalidOperationException("Current task is not expected to be null while its wrapper is running.");
                    }

                    if (m_CurrentTask.Status == TaskStatus.Running)
                    {
                        // It's "me"
                        m_CurrentTask = null;
                    }
                }
            }
        }

        private void WrapperAction(Task predecessor)
        {
            WrapperAction();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Cancel();
                WaitForPendingOperation();
            }

            base.Dispose(disposing);
        }
    }
}
