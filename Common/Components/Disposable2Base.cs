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
    /// Advanced implementation of dispose with thread safety features and disposal status tracking.
    /// </summary>
    public class Disposable2Base : IDisposable
    {
        enum Status
        {
            Live,
            Disposing,
            Disposed
        }

        private object m_Lock = new object();
        private Status m_Status = Status.Live;

        private object GetLock()
        {
            return m_Lock;
        }

        public bool Disposed
        {
            get
            {
                lock (GetLock())
                {
                    return (m_Status == Status.Disposed);
                }
            }
        }

        public bool Disposing
        {
            get
            {
                lock (GetLock())
                {
                    return (m_Status == Status.Disposing);
                }
            }
        }

        public bool DisposeInitiated
        {
            get
            {
                lock (GetLock())
                {
                    return (m_Status >= Status.Disposing);
                }
            }
        }

        #region IDisposable Support
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
            }

            // TODO: free unmanaged resources (unmanaged objects) and override a finalizer below.
            // TODO: set large fields to null.
        }

        // TODO: override a finalizer only if Dispose(bool disposing) above has code to free unmanaged resources.
        // ~DisposableBase() {
        //   // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
        //   Dispose(false);
        // }

        //protected virtual bool HasFinalizer => false;

        // This code added to correctly implement the disposable pattern.
        public void Dispose()
        {
            lock (GetLock())
            {
                if (m_Status != Status.Live)
                {
                    return;
                }

                m_Status = Status.Disposing;
            }

            Dispose(true);

            lock (GetLock())
            {
                m_Status = Status.Disposed;
            }

            // TODO: uncomment the following line if the finalizer is overridden above.
            // GC.SuppressFinalize(this);
        }
        #endregion
    }
}
