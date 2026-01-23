namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Threading;

    internal class NonClientHook
    {
        private const int WH_MOUSE = 7;
        private const int HC_ACTION = 0;
        private const int WH_CALLWNDPROCRET = 12;
        private const int WH_CALLWNDPROC = 4;
        private static ArrayList m_Clients = new ArrayList();
        private static Hashtable m_FilterOnThread = new Hashtable();
        private static ReaderWriterLock rwClientsListLock = new ReaderWriterLock();
        private static MouseProc m_MouseHook = null;

        static NonClientHook()
        {
            m_MouseHook = new MouseProc(NonClientHook.OnMouseHook);
        }

        [DllImport("user32.dll", CharSet=CharSet.Auto, ExactSpelling=true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhook, int code, IntPtr wparam, IntPtr lparam);
        [DllImport("kernel32.dll", CharSet=CharSet.Auto, ExactSpelling=true)]
        private static extern int GetCurrentThreadId();
        private static ISkinHook[] GetMessageClients()
        {
            ISkinHook[] hookArray;
            rwClientsListLock.AcquireReaderLock(-1);
            try
            {
                hookArray = (ISkinHook[]) m_Clients.ToArray(typeof(ISkinHook));
            }
            finally
            {
                rwClientsListLock.ReleaseReaderLock();
            }
            return hookArray;
        }

        private static void HookThread()
        {
            if (!m_FilterOnThread.ContainsKey(Thread.CurrentThread.GetHashCode()))
            {
                int currentThreadId = GetCurrentThreadId();
                IntPtr ptr = SetWindowsHookEx(7, m_MouseHook, IntPtr.Zero, currentThreadId);
                m_FilterOnThread.Add(Thread.CurrentThread.GetHashCode(), ptr);
            }
        }

        private static unsafe IntPtr OnMouseHook(int nCode, IntPtr wParam, IntPtr lParam)
        {
            IntPtr ptr3;
            try
            {
                if (nCode == 0)
                {
                    int num = WinApi.ToInt(wParam);
                    if (num == 0x200)
                    {
                        MOUSEHOOKSTRUCT* mousehookstructPtr = (MOUSEHOOKSTRUCT*) lParam;
                        PostMouseMove(mousehookstructPtr->hwnd, mousehookstructPtr->pt.ToPoint());
                    }
                    if (num == 0x202)
                    {
                        MOUSEHOOKSTRUCT* mousehookstructPtr2 = (MOUSEHOOKSTRUCT*) lParam;
                        PostMouseUp(mousehookstructPtr2->hwnd, mousehookstructPtr2->pt.ToPoint());
                    }
                }
                ptr3 = CallNextHookEx((IntPtr) m_FilterOnThread[Thread.CurrentThread.GetHashCode()], nCode, wParam, lParam);
            }
            catch
            {
                return IntPtr.Zero;
            }
            return ptr3;
        }

        public static bool PostMouseMove(IntPtr hWnd, Point mousePos)
        {
            foreach (ISkinHook hook in GetMessageClients())
            {
                hook.PostMouseMove(hWnd, mousePos);
            }
            return false;
        }

        public static bool PostMouseUp(IntPtr hWnd, Point mousePos)
        {
            foreach (ISkinHook hook in GetMessageClients())
            {
                hook.PostMouseUp(hWnd, mousePos);
            }
            return false;
        }

        public static void RegisterHook(ISkinHook client)
        {
            if (!m_Clients.Contains(client))
            {
                if (!m_FilterOnThread.ContainsKey(Thread.CurrentThread.GetHashCode()))
                {
                    HookThread();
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

        [DllImport("user32.dll", CharSet=CharSet.Auto, SetLastError=true)]
        private static extern IntPtr SetWindowsHookEx(int hookid, MouseProc pfnhook, IntPtr hinst, int threadid);
        private static void UnHookThread()
        {
            if (m_FilterOnThread.ContainsKey(Thread.CurrentThread.GetHashCode()))
            {
                UnhookWindowsHookEx((IntPtr) m_FilterOnThread[Thread.CurrentThread.GetHashCode()]);
                m_FilterOnThread.Remove(Thread.CurrentThread.GetHashCode());
            }
        }

        [DllImport("user32.dll", CharSet=CharSet.Auto, ExactSpelling=true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhook);
        public static void UnregisterHook(ISkinHook client)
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
                try
                {
                    m_Clients.Remove(client);
                    if (m_Clients.Count == 0)
                    {
                        UnHookThread();
                    }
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

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEHOOKSTRUCT
        {
            public NonClientHook.POINT pt;
            public IntPtr hwnd;
            public ushort wHitTestCode;
            public IntPtr dwExtraInfo;
            public MOUSEHOOKSTRUCT(NonClientHook.POINT pt, IntPtr hwnd, ushort wHitTestCode, IntPtr dwExtraInfo)
            {
                this.pt = pt;
                this.hwnd = hwnd;
                this.wHitTestCode = wHitTestCode;
                this.dwExtraInfo = dwExtraInfo;
            }
        }

        private delegate IntPtr MouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
            public POINT(int x, int y)
            {
                this.x = x;
                this.y = y;
            }

            public Point ToPoint() => 
                new Point(this.x, this.y);
        }
    }
}

