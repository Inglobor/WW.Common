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
    public class RepeatingJobWrapperDaemon : Disposable2Base
    {
        private readonly string m_Name;

        public string Name
        {
            get
            {
                return m_Name;
            }
        }

        private readonly Thread m_Thread;
        private readonly CancellationTokenSource m_CancellationTokenSource = new();

        private readonly ManualResetEventSlim m_TerminationEvent = new(false);
        private readonly ManualResetEvent m_TerminationRequestedEvent = new(false);

        private readonly Action<CancellationToken> m_InnerThreadProc;

        public TimeSpan Offset { get; set; }

        private readonly EventWaitHandle[] m_Handles;

        public RepeatingJobWrapperDaemon(string name, Action<CancellationToken> threadProc, TimeSpan offset)
        {
            m_Name = name;
            m_InnerThreadProc = threadProc;

            Offset = offset;

            m_Handles = new EventWaitHandle[] { m_TerminationRequestedEvent };
            m_Thread = new Thread(new ThreadStart(OuterThreadProc)) { Name = name };
        }

        private void OuterThreadProc()
        {
            while (m_CancellationTokenSource.IsCancellationRequested == false)
            {
                DateTime start = DateTime.UtcNow;

                m_InnerThreadProc.Invoke(m_CancellationTokenSource.Token);

                DateTime iterationEnd = DateTime.UtcNow;
                DateTime nextIterationStart = start.Add(Offset);

                if (iterationEnd < nextIterationStart)
                {
                    // Note: there maybe is internal allocation happening in this call?
                    EventWaitHandle.WaitAny(m_Handles, (nextIterationStart - iterationEnd));
                }
            }

            m_TerminationEvent.Set();
        }

        public void Start()
        {
            m_Thread.Start();
        }

        public void Stop()
        {
            m_CancellationTokenSource.Cancel();
            m_TerminationRequestedEvent.Set();

            m_TerminationEvent.Wait();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Stop();

                m_TerminationEvent.Dispose();
                m_TerminationRequestedEvent.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
