/*
 * Copyright 2025 Inglobor
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WW.Radium.Common.Components
{
    /// <summary>
    /// Base class for object depending on other objects (typically a manager within an application).
    /// </summary>
    public abstract class ManagerBase: Disposable2Base
    {
        private readonly object m_SetupLock = new();

        private object GetSetupLock()
        {
            return m_SetupLock;
        }

        private Task? m_SetupTask;

        public Task InitializeAsync()
        {
            Task task;

            lock (GetSetupLock())
            {
                if (m_SetupTask != null)
                {
                    throw new InvalidOperationException("Unexpected invocation sequence");
                }

                task = m_SetupTask = new Task(() => DoInitialize());
            }

            task.Start();

            return task;
        }

        public void SynchronousInitialize()
        {
            InitializeAsync();
            WaitForInitialize();
        }
        
        private void DoInitialize()
        {
            InitializeIntern();

            lock (GetSetupLock())
            {
                m_SetupTask = null;
            }
        }

        protected abstract void InitializeIntern();

        private void WaitForSetupOperation()
        {
            Task? taskToWaitFor;

            lock (GetSetupLock())
            {
                taskToWaitFor = m_SetupTask;
            }

            taskToWaitFor?.Wait();
        }

        public void WaitForInitialize()
        {
            WaitForSetupOperation();
        }

        public Task DisposeAsync()
        {
            WaitForInitialize();

            Task? task;

            lock (GetSetupLock())
            {
                if (m_SetupTask != null)
                {
                    throw new InvalidOperationException("Unexpected invocation sequence");
                }

                task = m_SetupTask = new Task(() => DoDispose());
            }

            task.Start();

            return task;
        }

        public void WaitForDispose()
        {
            WaitForSetupOperation();
        }

        private void DoDispose()
        {
            Dispose();

            lock (GetSetupLock())
            {
                m_SetupTask = null;
            }
        }  
    }
}
