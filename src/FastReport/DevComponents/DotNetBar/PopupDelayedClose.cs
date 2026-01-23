namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Threading;
    using System.Windows.Forms;

    internal class PopupDelayedClose
    {
        private System.Windows.Forms.Timer m_Timer = new System.Windows.Forms.Timer();
        private ArrayList m_Popups = new ArrayList();
        private ReaderWriterLock m_PopupsLock = new ReaderWriterLock();

        public PopupDelayedClose()
        {
            this.m_Timer.Enabled = false;
            this.m_Timer.Interval = 800;
            this.m_Timer.Tick += new EventHandler(this.TimerDelayedClose);
        }

        private void CloseAllPopups()
        {
            if (this.m_Popups.Count > 0)
            {
                bool isReaderLockHeld = this.m_PopupsLock.IsReaderLockHeld;
                LockCookie lockCookie = new LockCookie();
                if (isReaderLockHeld)
                {
                    lockCookie = this.m_PopupsLock.UpgradeToWriterLock(-1);
                }
                else
                {
                    this.m_PopupsLock.AcquireWriterLock(-1);
                }
                try
                {
                    foreach (PopupItem item in this.m_Popups)
                    {
                        item.ClosePopup();
                    }
                    this.m_Popups.Clear();
                }
                finally
                {
                    if (isReaderLockHeld)
                    {
                        this.m_PopupsLock.DowngradeFromWriterLock(ref lockCookie);
                    }
                    else
                    {
                        this.m_PopupsLock.ReleaseWriterLock();
                    }
                }
            }
        }

        public void DelayClose(PopupItem item)
        {
            if (this.m_Timer != null)
            {
                bool isReaderLockHeld = this.m_PopupsLock.IsReaderLockHeld;
                LockCookie lockCookie = new LockCookie();
                if (isReaderLockHeld)
                {
                    lockCookie = this.m_PopupsLock.UpgradeToWriterLock(-1);
                }
                else
                {
                    this.m_PopupsLock.AcquireWriterLock(-1);
                }
                try
                {
                    this.m_Popups.Add(item);
                    this.m_Timer.Start();
                }
                finally
                {
                    if (isReaderLockHeld)
                    {
                        this.m_PopupsLock.DowngradeFromWriterLock(ref lockCookie);
                    }
                    else
                    {
                        this.m_PopupsLock.ReleaseWriterLock();
                    }
                }
            }
        }

        public void Dispose()
        {
            if (this.m_Timer != null)
            {
                this.m_Timer.Stop();
                this.CloseAllPopups();
                this.m_Timer.Dispose();
                this.m_Timer = null;
            }
        }

        public void EraseDelayClose()
        {
            bool isReaderLockHeld = this.m_PopupsLock.IsReaderLockHeld;
            LockCookie lockCookie = new LockCookie();
            if (isReaderLockHeld)
            {
                lockCookie = this.m_PopupsLock.UpgradeToWriterLock(-1);
            }
            else
            {
                this.m_PopupsLock.AcquireWriterLock(-1);
            }
            try
            {
                this.m_Popups.Clear();
            }
            finally
            {
                if (isReaderLockHeld)
                {
                    this.m_PopupsLock.DowngradeFromWriterLock(ref lockCookie);
                }
                else
                {
                    this.m_PopupsLock.ReleaseWriterLock();
                }
            }
        }

        private void TimerDelayedClose(object sender, EventArgs e)
        {
            this.m_Timer.Stop();
            this.CloseAllPopups();
        }
    }
}

