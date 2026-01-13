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
    public class ProcedureWrapperDaemon: Disposable2Base
    {
        private string m_Name;

        public string Name
        {
            get
            {
                return m_Name;
            }
        }

        private Thread m_Thread;
        private CancellationTokenSource m_CancellationTokenSource = new CancellationTokenSource();

        internal ManualResetEventSlim m_TerminationEvent = new ManualResetEventSlim(false);

        private Action<CancellationToken> m_InnerThreadProc;

        public ProcedureWrapperDaemon(string name, Action<CancellationToken> threadProc)
        {
            m_Name = name;
            m_InnerThreadProc = threadProc;

            m_Thread = new Thread(new ThreadStart(OuterThreadProc)) { Name = name };
        }

        private void OuterThreadProc()
        {
            m_InnerThreadProc.Invoke(m_CancellationTokenSource.Token);
            m_TerminationEvent.Set();
        }

        private object LockObject => m_Thread;

        public void Start()
        {
            m_Thread.Start();
        }

        public void Stop()
        {
            m_CancellationTokenSource.Cancel();
            m_TerminationEvent.Wait();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Stop();
            }

            base.Dispose(disposing);
        }
    }
}
