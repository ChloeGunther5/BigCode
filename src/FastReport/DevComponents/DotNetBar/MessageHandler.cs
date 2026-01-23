namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Threading;
    using System.Windows.Forms;

    internal class MessageHandler
    {
        private static ArrayList m_Clients = new ArrayList();
        private static Hashtable m_FilterOnThread = new Hashtable();
        private static ReaderWriterLock rwClientsListLock = new ReaderWriterLock();

        private static IMessageHandlerClient[] GetMessageClients()
        {
            IMessageHandlerClient[] clientArray;
            rwClientsListLock.AcquireReaderLock(-1);
            try
            {
                clientArray = (IMessageHandlerClient[]) m_Clients.ToArray(typeof(IMessageHandlerClient));
            }
            finally
            {
                rwClientsListLock.ReleaseReaderLock();
            }
            return clientArray;
        }

        private static IMessageHandlerClient GetModalClient()
        {
            rwClientsListLock.AcquireReaderLock(-1);
            try
            {
                using (IEnumerator enumerator = m_Clients.GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        IMessageHandlerClient current = (IMessageHandlerClient) enumerator.Current;
                        if (current.IsModal)
                        {
                            return current;
                        }
                    }
                }
            }
            finally
            {
                rwClientsListLock.ReleaseReaderLock();
            }
            return null;
        }

        private static void InstallMessageFilter()
        {
            if (!m_FilterOnThread.ContainsKey(Thread.CurrentThread.GetHashCode()))
            {
                MessageFilterWrapper wrapper = new MessageFilterWrapper();
                Application.AddMessageFilter(wrapper);
                m_FilterOnThread.Add(Thread.CurrentThread.GetHashCode(), wrapper);
            }
        }

        private static bool IsInvokeRequired(IMessageHandlerClient client)
        {
            DotNetBarManager manager = client as DotNetBarManager;
            return (((manager == null) || ((manager.ParentForm == null) || !manager.ParentForm.InvokeRequired)) ? ((client is Control) && ((Control) client).InvokeRequired) : true);
        }

        public static bool OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            foreach (IMessageHandlerClient client in GetMessageClients())
            {
                if (!IsInvokeRequired(client) && client.OnKeyDown(hWnd, wParam, lParam))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool OnMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            foreach (IMessageHandlerClient client in GetMessageClients())
            {
                if (!IsInvokeRequired(client) && client.OnMouseDown(hWnd, wParam, lParam))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool OnMouseMove(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            foreach (IMessageHandlerClient client in GetMessageClients())
            {
                if (!IsInvokeRequired(client) && client.OnMouseMove(hWnd, wParam, lParam))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            IMessageHandlerClient modalClient = GetModalClient();
            if (modalClient != null)
            {
                return (!IsInvokeRequired(modalClient) && modalClient.OnMouseWheel(hWnd, wParam, lParam));
            }
            foreach (IMessageHandlerClient client2 in GetMessageClients())
            {
                if (!IsInvokeRequired(client2) && client2.OnMouseWheel(hWnd, wParam, lParam))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            IMessageHandlerClient modalClient = GetModalClient();
            if (modalClient != null)
            {
                return (!IsInvokeRequired(modalClient) && modalClient.OnSysKeyDown(hWnd, wParam, lParam));
            }
            foreach (IMessageHandlerClient client2 in GetMessageClients())
            {
                if (!IsInvokeRequired(client2) && client2.OnSysKeyDown(hWnd, wParam, lParam))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            IMessageHandlerClient modalClient = GetModalClient();
            if (modalClient != null)
            {
                return (!IsInvokeRequired(modalClient) && modalClient.OnSysKeyUp(hWnd, wParam, lParam));
            }
            foreach (IMessageHandlerClient client2 in GetMessageClients())
            {
                if (!IsInvokeRequired(client2) && client2.OnSysKeyUp(hWnd, wParam, lParam))
                {
                    return true;
                }
            }
            return false;
        }

        public static void RegisterMessageClient(IMessageHandlerClient client)
        {
            if (!m_Clients.Contains(client))
            {
                if (!m_FilterOnThread.ContainsKey(Thread.CurrentThread.GetHashCode()))
                {
                    InstallMessageFilter();
                }
                LockCookie lockCookie = new LockCookie();
                if (rwClientsListLock.IsReaderLockHeld)
                {
                    lockCookie = rwClientsListLock.UpgradeToWriterLock(-1);
                }
                else
                {
                    rwClientsListLock.AcquireWriterLock(-1);
                }
                try
                {
                    m_Clients.Add(client);
                }
                finally
                {
                    bool flag;
                    if (flag)
                    {
                        rwClientsListLock.DowngradeFromWriterLock(ref lockCookie);
                    }
                    else
                    {
                        rwClientsListLock.ReleaseWriterLock();
                    }
                }
            }
        }

        private static void UninstallMessageFilter()
        {
            if (m_FilterOnThread.ContainsKey(Thread.CurrentThread.GetHashCode()))
            {
                Application.RemoveMessageFilter(m_FilterOnThread[Thread.CurrentThread.GetHashCode()] as MessageFilterWrapper);
                m_FilterOnThread.Remove(Thread.CurrentThread.GetHashCode());
            }
        }

        public static void UnregisterMessageClient(IMessageHandlerClient client)
        {
            if (m_Clients.Contains(client))
            {
                LockCookie lockCookie = new LockCookie();
                if (rwClientsListLock.IsReaderLockHeld)
                {
                    lockCookie = rwClientsListLock.UpgradeToWriterLock(-1);
                }
                else
                {
                    rwClientsListLock.AcquireWriterLock(-1);
                }
                bool flag2 = false;
                try
                {
                    m_Clients.Remove(client);
                    flag2 = m_Clients.Count == 0;
                }
                finally
                {
                    bool flag;
                    if (flag)
                    {
                        rwClientsListLock.DowngradeFromWriterLock(ref lockCookie);
                    }
                    else
                    {
                        rwClientsListLock.ReleaseWriterLock();
                    }
                }
                if (BarUtilities.AutoRemoveMessageFilter && (flag2 && m_FilterOnThread.ContainsKey(Thread.CurrentThread.GetHashCode())))
                {
                    UninstallMessageFilter();
                }
            }
        }
    }
}

