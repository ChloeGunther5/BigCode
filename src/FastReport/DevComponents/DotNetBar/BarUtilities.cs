namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Text;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class BarUtilities
    {
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_CLIENTEDGE = 0x200;
        private const int SWP_FRAMECHANGED = 0x20;
        private const int SWP_NOSIZE = 1;
        private const int SWP_NOMOVE = 2;
        private const int SWP_NOZORDER = 4;
        private static volatile bool _FadeAnimatorEnabled = true;
        private static bool _AlwaysGenerateAccessibilityFocusEvent = false;
        private static bool _AutoRemoveMessageFilter = false;
        private static int _TextMarkupCultureSpecific = 3;
        private static bool _DisposeItemImages = false;

        public static void ChangeMDIClientBorder(Form c, bool removeBorder)
        {
            if (c.IsMdiContainer && c.IsHandleCreated)
            {
                foreach (Control control in c.Controls)
                {
                    if (control is MdiClient)
                    {
                        ChangeMDIClientBorder(control as MdiClient, removeBorder);
                        break;
                    }
                }
            }
        }

        public static void ChangeMDIClientBorder(MdiClient c, bool removeBorder)
        {
            if (c != null)
            {
                int windowLong = GetWindowLong(c.Handle, -20);
                windowLong = !removeBorder ? (windowLong | 0x200) : (windowLong ^ 0x200);
                SetWindowLong(c.Handle, -20, windowLong);
                SetWindowPos(c.Handle, IntPtr.Zero, 0, 0, 0, 0, 0x27);
            }
        }

        public static Bar CreateDocumentBar()
        {
            Bar bar = new Bar();
            InitializeDocumentBar(bar);
            return bar;
        }

        private static void DelayedInvokeTimerTick(object sender, EventArgs e)
        {
            Timer timer = (Timer) sender;
            MethodInvoker tag = (MethodInvoker) timer.Tag;
            timer.Stop();
            timer.Dispose();
            tag();
        }

        internal static void DisposeImage(ref Icon icon)
        {
            if (icon != null)
            {
                icon.Dispose();
                icon = null;
            }
        }

        internal static void DisposeImage(ref Image image)
        {
            if (image != null)
            {
                image.Dispose();
                image = null;
            }
        }

        [DllImport("user32")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        public static void InitializeDocumentBar(Bar bar)
        {
            TypeDescriptor.GetProperties(bar)["LayoutType"].SetValue(bar, eLayoutType.DockContainer);
            TypeDescriptor.GetProperties(bar)["DockTabAlignment"].SetValue(bar, eTabStripAlignment.Top);
            TypeDescriptor.GetProperties(bar)["AlwaysDisplayDockTab"].SetValue(bar, true);
            TypeDescriptor.GetProperties(bar)["Stretch"].SetValue(bar, true);
            TypeDescriptor.GetProperties(bar)["GrabHandleStyle"].SetValue(bar, eGrabHandleStyle.None);
            TypeDescriptor.GetProperties(bar)["CanDockBottom"].SetValue(bar, false);
            TypeDescriptor.GetProperties(bar)["CanDockTop"].SetValue(bar, false);
            TypeDescriptor.GetProperties(bar)["CanDockLeft"].SetValue(bar, false);
            TypeDescriptor.GetProperties(bar)["CanDockRight"].SetValue(bar, false);
            TypeDescriptor.GetProperties(bar)["CanDockDocument"].SetValue(bar, true);
            TypeDescriptor.GetProperties(bar)["CanUndock"].SetValue(bar, false);
            TypeDescriptor.GetProperties(bar)["CanHide"].SetValue(bar, true);
            TypeDescriptor.GetProperties(bar)["CanCustomize"].SetValue(bar, false);
            TypeDescriptor.GetProperties(bar)["TabNavigation"].SetValue(bar, true);
        }

        internal static void InvalidateFontChange(BaseItem item)
        {
            if (item.TextMarkupBody != null)
            {
                item.TextMarkupBody.InvalidateElementsSize();
            }
            if (item.SubItems.Count > 0)
            {
                InvalidateFontChange(item.SubItems);
            }
        }

        internal static void InvalidateFontChange(SubItemsCollection col)
        {
            foreach (BaseItem item in col)
            {
                InvalidateFontChange(item);
            }
        }

        public static void InvokeDelayed(MethodInvoker method)
        {
            InvokeDelayed(method, 10);
        }

        public static void InvokeDelayed(MethodInvoker method, int delayInterval)
        {
            Timer timer = new Timer();
            timer = new Timer {
                Tag = method,
                Interval = delayInterval
            };
            timer.Tick += new EventHandler(BarUtilities.DelayedInvokeTimerTick);
            timer.Start();
        }

        internal static void InvokeRecalcLayout(Control control)
        {
            switch (control)
            {
                case (Bar _):
                    ((Bar) control).RecalcLayout();
                    break;

                case (ItemControl _):
                    ((ItemControl) control).RecalcLayout();
                    break;

                case (BaseItemControl _):
                    ((BaseItemControl) control).RecalcLayout();
                    break;

                case (ExplorerBar _):
                    ((ExplorerBar) control).RecalcLayout();
                    break;

                case (SideBar _):
                    ((SideBar) control).RecalcLayout();
                    break;
            }
        }

        public static void SetBarVisible(Bar bar, bool visible)
        {
            if ((bar != null) && (bar.Visible != visible))
            {
                DotNetBarManager owner = bar.Owner as DotNetBarManager;
                if (owner != null)
                {
                    owner.SuspendLayout = true;
                }
                try
                {
                    if (visible)
                    {
                        bar.Visible = true;
                        if (bar.PropertyBag.ContainsKey(BarPropertyBagKeys.AutoHideSetting))
                        {
                            bar.PropertyBag.Remove(BarPropertyBagKeys.AutoHideSetting);
                            bar.AutoHide = true;
                        }
                    }
                    else
                    {
                        if (bar.PropertyBag.ContainsKey(BarPropertyBagKeys.AutoHideSetting))
                        {
                            bar.PropertyBag.Remove(BarPropertyBagKeys.AutoHideSetting);
                        }
                        if (bar.AutoHide)
                        {
                            bar.PropertyBag.Add(BarPropertyBagKeys.AutoHideSetting, true);
                        }
                        bar.CloseBar();
                    }
                }
                finally
                {
                    if (owner != null)
                    {
                        owner.SuspendLayout = false;
                    }
                    bar.RecalcLayout();
                }
            }
        }

        public static void SetDockContainerVisible(DockContainerItem item, bool visible)
        {
            if ((item != null) && (item.Visible != visible))
            {
                Bar containerControl = item.ContainerControl as Bar;
                if (containerControl == null)
                {
                    item.Visible = visible;
                }
                else
                {
                    DotNetBarManager owner = containerControl.Owner as DotNetBarManager;
                    if (owner != null)
                    {
                        owner.SuspendLayout = true;
                    }
                    try
                    {
                        int visibleItemCount = containerControl.VisibleItemCount;
                        if (visible)
                        {
                            item.Visible = true;
                            if ((!containerControl.AutoHide && !containerControl.Visible) && (visibleItemCount <= 1))
                            {
                                containerControl.Visible = true;
                                if (containerControl.PropertyBag.ContainsKey(BarPropertyBagKeys.AutoHideSetting))
                                {
                                    containerControl.PropertyBag.Remove(BarPropertyBagKeys.AutoHideSetting);
                                    containerControl.AutoHide = true;
                                }
                            }
                        }
                        else
                        {
                            if (visibleItemCount <= 1)
                            {
                                if (containerControl.PropertyBag.ContainsKey(BarPropertyBagKeys.AutoHideSetting))
                                {
                                    containerControl.PropertyBag.Remove(BarPropertyBagKeys.AutoHideSetting);
                                }
                                if (containerControl.AutoHide)
                                {
                                    containerControl.PropertyBag.Add(BarPropertyBagKeys.AutoHideSetting, true);
                                }
                                containerControl.CloseBar();
                            }
                            item.Visible = false;
                        }
                    }
                    finally
                    {
                        if (owner != null)
                        {
                            owner.SuspendLayout = false;
                        }
                        containerControl.RecalcLayout();
                    }
                }
            }
        }

        [DllImport("user32")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, int uFlags);

        public static bool FadeAnimatorEnabled
        {
            get => 
                _FadeAnimatorEnabled;
            set => 
                _FadeAnimatorEnabled = value;
        }

        public static bool UseGenericDefaultStringFormat
        {
            get => 
                TextDrawing.UseGenericDefault;
            set => 
                TextDrawing.UseGenericDefault = value;
        }

        public static TextRenderingHint AntiAliasTextRenderingHint
        {
            get => 
                DisplayHelp.AntiAliasTextRenderingHint;
            set => 
                DisplayHelp.AntiAliasTextRenderingHint = value;
        }

        public static bool UseTextRenderer
        {
            get => 
                TextDrawing.UseTextRenderer;
            set => 
                TextDrawing.UseTextRenderer = value;
        }

        public static bool AlwaysGenerateAccessibilityFocusEvent
        {
            get => 
                _AlwaysGenerateAccessibilityFocusEvent;
            set => 
                _AlwaysGenerateAccessibilityFocusEvent = value;
        }

        internal static bool IsModalFormOpen
        {
            get
            {
                for (int i = 0; i < Application.OpenForms.Count; i++)
                {
                    Form form = Application.OpenForms[i];
                    if (form.Modal)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        public static bool AutoRemoveMessageFilter
        {
            get => 
                _AutoRemoveMessageFilter;
            set => 
                _AutoRemoveMessageFilter = value;
        }

        public static int TextMarkupCultureSpecificPadding
        {
            get => 
                _TextMarkupCultureSpecific;
            set => 
                _TextMarkupCultureSpecific = value;
        }

        public static bool DisposeItemImages
        {
            get => 
                _DisposeItemImages;
            set => 
                _DisposeItemImages = value;
        }
    }
}

