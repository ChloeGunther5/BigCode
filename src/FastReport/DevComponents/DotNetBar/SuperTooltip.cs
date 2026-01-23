namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar.Controls;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(SuperTooltip), "Ribbon.SuperTooltip.ico"), ToolboxItem(true), ProvideProperty("SuperTooltip", typeof(IComponent)), Designer("FastReport.DevComponents.DotNetBar.Design.SuperTooltipDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ComVisible(false)]
    public class SuperTooltip : Component, IExtenderProvider
    {
        private const string TREEGX_NODE_CLASS_NAME = "FastReport.DevComponents.Tree.Node";
        private SuperTooltipEventHandler BeforeTooltipDisplay;
        private EventHandler TooltipClosed;
        private FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler MarkupLinkClick;
        private bool m_PositionBelowControl = true;
        private Hashtable m_SuperTooltipInfo = new Hashtable();
        private FastReport.DevComponents.DotNetBar.SuperTooltipControl m_Tooltip;
        private System.Windows.Forms.Timer m_ActiveWindowTimer;
        private System.Windows.Forms.Timer m_HideDelayedTimer;
        private bool m_CheckOnScreenPosition = true;
        private IntPtr m_ActiveWindowPtr = IntPtr.Zero;
        private int m_TooltipDuration = 20;
        private long m_DurationDisplayed;
        private SuperTooltipInfo m_DefaultTooltipSettings = new SuperTooltipInfo();
        private static SuperTooltipInfo s_DefaultSuperTooltipInfo;
        private Font m_DefaultFont;
        private int m_HoverCount;
        private int m_HoverTrigger = 2;
        private Size m_MinimumTooltipSize = new Size(150, 0x18);
        private bool m_Enabled = true;
        private bool m_AntiAlias = true;
        private int m_DelayTooltipHideDuration;
        private bool m_ShowTooltipImmediately;
        private bool m_IgnoreFormActiveState;
        private int m_MaximumWidth;
        private bool m_CheckTooltipPosition = true;
        private bool m_ShowTooltipDescription = true;
        private bool m_ShowTooltipForFocusedControl = true;
        private bool m_MouseOverSuperTooltip;
        private bool m_TimerOperation;
        private string m_LicenseKey = "";

        public event SuperTooltipEventHandler BeforeTooltipDisplay
        {
            add
            {
                SuperTooltipEventHandler beforeTooltipDisplay = this.BeforeTooltipDisplay;
                while (true)
                {
                    SuperTooltipEventHandler comparand = beforeTooltipDisplay;
                    SuperTooltipEventHandler handler3 = comparand + value;
                    beforeTooltipDisplay = Interlocked.CompareExchange<SuperTooltipEventHandler>(ref this.BeforeTooltipDisplay, handler3, comparand);
                    if (ReferenceEquals(beforeTooltipDisplay, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SuperTooltipEventHandler beforeTooltipDisplay = this.BeforeTooltipDisplay;
                while (true)
                {
                    SuperTooltipEventHandler comparand = beforeTooltipDisplay;
                    SuperTooltipEventHandler handler3 = comparand - value;
                    beforeTooltipDisplay = Interlocked.CompareExchange<SuperTooltipEventHandler>(ref this.BeforeTooltipDisplay, handler3, comparand);
                    if (ReferenceEquals(beforeTooltipDisplay, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler MarkupLinkClick
        {
            add
            {
                FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler comparand = markupLinkClick;
                    FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler handler3 = comparand + value;
                    markupLinkClick = Interlocked.CompareExchange<FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler comparand = markupLinkClick;
                    FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler handler3 = comparand - value;
                    markupLinkClick = Interlocked.CompareExchange<FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler TooltipClosed
        {
            add
            {
                EventHandler tooltipClosed = this.TooltipClosed;
                while (true)
                {
                    EventHandler comparand = tooltipClosed;
                    EventHandler handler3 = comparand + value;
                    tooltipClosed = Interlocked.CompareExchange<EventHandler>(ref this.TooltipClosed, handler3, comparand);
                    if (ReferenceEquals(tooltipClosed, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler tooltipClosed = this.TooltipClosed;
                while (true)
                {
                    EventHandler comparand = tooltipClosed;
                    EventHandler handler3 = comparand - value;
                    tooltipClosed = Interlocked.CompareExchange<EventHandler>(ref this.TooltipClosed, handler3, comparand);
                    if (ReferenceEquals(tooltipClosed, comparand))
                    {
                        return;
                    }
                }
            }
        }

        private void ActiveWindowTimerTick(object sender, EventArgs e)
        {
            this.m_DurationDisplayed += this.m_ActiveWindowTimer.Interval;
            if ((this.m_ActiveWindowPtr != IntPtr.Zero) && (NativeFunctions.GetActiveWindow() != this.m_ActiveWindowPtr))
            {
                this.m_ActiveWindowTimer.Stop();
                this.HideTooltip();
            }
            else if ((this.m_TooltipDuration > 0) && ((this.m_DurationDisplayed > (this.m_TooltipDuration * 0x3e8)) && !this.m_MouseOverSuperTooltip))
            {
                this.m_ActiveWindowTimer.Stop();
                this.HideTooltip();
            }
        }

        private void AddSuperTooltipInfo(IComponent c, SuperTooltipInfo info)
        {
            this.m_SuperTooltipInfo[c] = info;
            switch (c)
            {
                case (ISuperTooltipInfoProvider _):
                {
                    ISuperTooltipInfoProvider provider = c as ISuperTooltipInfoProvider;
                    provider.DisplayTooltip += new EventHandler(this.ComponentMouseHover);
                    provider.HideTooltip += new EventHandler(this.ComponentHideTooltip);
                    break;
                }
                case (ComboBoxItem _):
                {
                    ComboBoxItem item = c as ComboBoxItem;
                    item.MouseHover += new EventHandler(this.ComponentMouseHover);
                    item.MouseLeave += new EventHandler(this.ComponentMouseLeave);
                    item.MouseEnter += new EventHandler(this.ComponentMouseEnter);
                    item.MouseDown += new MouseEventHandler(this.ComponentMouseDown);
                    item.ComboBoxEx.MouseHover += new EventHandler(this.ComponentMouseHover);
                    item.ComboBoxEx.MouseLeave += new EventHandler(this.ComponentMouseLeave);
                    item.ComboBoxEx.MouseEnter += new EventHandler(this.ComponentMouseEnter);
                    item.ComboBoxEx.MouseDown += new MouseEventHandler(this.ComponentMouseDown);
                    break;
                }
                case (TextBoxItem _):
                {
                    TextBoxItem item2 = c as TextBoxItem;
                    item2.MouseHover += new EventHandler(this.ComponentMouseHover);
                    item2.MouseLeave += new EventHandler(this.ComponentMouseLeave);
                    item2.MouseEnter += new EventHandler(this.ComponentMouseEnter);
                    item2.MouseDown += new MouseEventHandler(this.ComponentMouseDown);
                    item2.TextBox.MouseHover += new EventHandler(this.ComponentMouseHover);
                    item2.TextBox.MouseLeave += new EventHandler(this.ComponentMouseLeave);
                    item2.TextBox.MouseEnter += new EventHandler(this.ComponentMouseEnter);
                    item2.TextBox.MouseDown += new MouseEventHandler(this.ComponentMouseDown);
                    break;
                }
                case (BaseItem _):
                {
                    BaseItem item3 = c as BaseItem;
                    item3.MouseHover += new EventHandler(this.ComponentMouseHover);
                    item3.MouseLeave += new EventHandler(this.ComponentMouseLeave);
                    item3.MouseEnter += new EventHandler(this.ComponentMouseEnter);
                    item3.MouseDown += new MouseEventHandler(this.ComponentMouseDown);
                    break;
                }
                case (RibbonBar _):
                {
                    RibbonBar bar = c as RibbonBar;
                    bar.DialogLauncherMouseHover += new EventHandler(this.ComponentMouseHover);
                    bar.DialogLauncherMouseEnter += new EventHandler(this.ComponentMouseEnter);
                    bar.DialogLauncherMouseLeave += new EventHandler(this.ComponentMouseLeave);
                    bar.DialogLauncherMouseDown += new MouseEventHandler(this.ComponentMouseDown);
                    break;
                }
                case (Control _):
                {
                    Control control = c as Control;
                    control.MouseHover += new EventHandler(this.ComponentMouseHover);
                    control.MouseLeave += new EventHandler(this.ComponentMouseLeave);
                    control.MouseDown += new MouseEventHandler(this.ComponentMouseDown);
                    control.MouseEnter += new EventHandler(this.ComponentMouseEnter);
                    break;
                }
                case (ToolStripButton _):
                {
                    ToolStripButton button = c as ToolStripButton;
                    button.MouseHover += new EventHandler(this.ComponentMouseHover);
                    button.MouseLeave += new EventHandler(this.ComponentMouseLeave);
                    button.MouseEnter += new EventHandler(this.ComponentMouseEnter);
                    button.MouseDown += new MouseEventHandler(this.ComponentMouseDown);
                    button.AutoToolTip = false;
                    button.ToolTipText = "";
                    break;
                }
                case ((Node _) || this.IsTreeGXType(c.GetType())):
                {
                    System.Type type = c.GetType();
                    EventInfo info2 = type.GetEvent("NodeMouseHover");
                    if (info2 != null)
                    {
                        Delegate handler = Delegate.CreateDelegate(typeof(EventHandler), this, "ComponentMouseHover");
                        info2.AddEventHandler(c, handler);
                    }
                    info2 = type.GetEvent("NodeMouseLeave");
                    if (info2 != null)
                    {
                        Delegate handler = Delegate.CreateDelegate(typeof(EventHandler), this, "ComponentMouseLeave");
                        info2.AddEventHandler(c, handler);
                    }
                    info2 = type.GetEvent("NodeMouseEnter");
                    if (info2 != null)
                    {
                        Delegate handler = Delegate.CreateDelegate(typeof(EventHandler), this, "ComponentMouseEnter");
                        info2.AddEventHandler(c, handler);
                    }
                    info2 = type.GetEvent("NodeMouseDown");
                    if (info2 != null)
                    {
                        Delegate handler = Delegate.CreateDelegate(typeof(MouseEventHandler), this, "ComponentMouseDown");
                        info2.AddEventHandler(c, handler);
                    }
                    break;
                }
                case (TabItem _):
                {
                    TabItem item4 = c as TabItem;
                    item4.MouseHover += new EventHandler(this.ComponentMouseHover);
                    item4.MouseLeave += new EventHandler(this.ComponentMouseLeave);
                    item4.MouseEnter += new EventHandler(this.ComponentMouseEnter);
                    item4.MouseDown += new MouseEventHandler(this.ComponentMouseDown);
                    break;
                }
            }
        }

        public bool CanExtend(object extendee) => 
            (extendee is Control) || ((extendee is BaseItem) || ((extendee is ISuperTooltipInfoProvider) || (this.IsTreeGXType(extendee.GetType()) || ((extendee is TabItem) || (!(extendee is ToolStripButton) ? (extendee is Node) : true)))));

        private void ComponentHideTooltip(object sender, EventArgs e)
        {
            this.HideTooltip();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ComponentMouseDown(object sender, MouseEventArgs e)
        {
            this.HideTooltip();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ComponentMouseEnter(object sender, EventArgs e)
        {
            if (sender is Control)
            {
                this.ResetHover(sender as Control);
            }
            if (this.m_ShowTooltipImmediately && this.m_Enabled)
            {
                this.ShowTooltip(sender);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ComponentMouseHover(object sender, EventArgs e)
        {
            if (!this.m_ShowTooltipImmediately)
            {
                this.m_HoverCount++;
                if ((sender is Control) && (this.m_HoverCount < this.m_HoverTrigger))
                {
                    this.ResetHover(sender as Control);
                }
                else if ((sender is BaseItem) && (this.m_HoverCount < this.m_HoverTrigger))
                {
                    Control containerControl = this.GetContainerControl((BaseItem) sender);
                    if (containerControl != null)
                    {
                        this.ResetHover(containerControl);
                    }
                }
                else if ((sender is TabItem) && (this.m_HoverCount < this.m_HoverTrigger))
                {
                    this.ResetHover(((TabItem) sender).Parent);
                }
                else if ((sender is Node) && (this.m_HoverCount < this.m_HoverTrigger))
                {
                    this.ResetHover(((Node) sender).TreeControl);
                }
                else if (this.m_Enabled)
                {
                    this.ShowTooltip(sender);
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ComponentMouseLeave(object sender, EventArgs e)
        {
            if (!this.IsMouseOverSuperTooltip)
            {
                this.HideDelayed();
            }
        }

        private void CreateActiveWindowTimer()
        {
            if ((this.m_ActiveWindowTimer == null) && !this.m_TimerOperation)
            {
                this.m_TimerOperation = true;
                try
                {
                    this.m_ActiveWindowPtr = NativeFunctions.GetActiveWindow();
                    this.m_ActiveWindowTimer = new System.Windows.Forms.Timer();
                    this.m_ActiveWindowTimer.Interval = 300;
                    this.m_ActiveWindowTimer.Tick += new EventHandler(this.ActiveWindowTimerTick);
                    this.m_ActiveWindowTimer.Start();
                }
                finally
                {
                    this.m_TimerOperation = false;
                }
            }
        }

        private void DestroyActiveWindowTimer()
        {
            if (!this.m_TimerOperation)
            {
                this.m_TimerOperation = true;
                try
                {
                    if (this.m_ActiveWindowTimer != null)
                    {
                        this.m_ActiveWindowTimer.Enabled = false;
                        this.m_ActiveWindowTimer.Stop();
                        this.m_ActiveWindowTimer.Tick -= new EventHandler(this.ActiveWindowTimerTick);
                        this.m_ActiveWindowTimer.Dispose();
                        this.m_ActiveWindowTimer = null;
                    }
                }
                finally
                {
                    this.m_TimerOperation = false;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            this.HideTooltip();
            this.DestroyActiveWindowTimer();
            this.DisposeHideDelayedTimer();
            base.Dispose(disposing);
        }

        private void DisposeHideDelayedTimer()
        {
            if (this.m_HideDelayedTimer != null)
            {
                this.m_HideDelayedTimer.Stop();
                this.m_HideDelayedTimer.Enabled = false;
                this.m_HideDelayedTimer.Dispose();
                this.m_HideDelayedTimer = null;
            }
        }

        private ComboBoxItem GetComboBoxItemFromComboBoxEx(ComboBoxEx c)
        {
            ComboBoxItem item;
            using (IEnumerator enumerator = this.m_SuperTooltipInfo.Keys.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        object current = enumerator.Current;
                        if (!(current is ComboBoxItem) || !ReferenceEquals(((ComboBoxItem) current).ComboBoxEx, c))
                        {
                            continue;
                        }
                        item = current as ComboBoxItem;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return item;
        }

        private Control GetContainerControl(BaseItem item)
        {
            object containerControl = item.ContainerControl;
            if (containerControl is BaseItem)
            {
                containerControl = ((BaseItem) containerControl).ContainerControl;
            }
            return (containerControl as Control);
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.SuperTooltipInfoEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Localizable(true), DefaultValue((string) null)]
        public SuperTooltipInfo GetSuperTooltip(IComponent c)
        {
            if (this.m_SuperTooltipInfo.Contains(c))
            {
                SuperTooltipInfo info = this.m_SuperTooltipInfo[c] as SuperTooltipInfo;
                if (info != null)
                {
                    return info;
                }
            }
            return null;
        }

        private SuperTooltipInfo GetSuperTooltipInfo(object sender)
        {
            SuperTooltipInfo info;
            if (!(sender is TextBoxX) || this.m_SuperTooltipInfo.Contains(sender))
            {
                if ((sender is ComboBoxEx) && !this.m_SuperTooltipInfo.Contains(sender))
                {
                    using (IEnumerator enumerator2 = this.m_SuperTooltipInfo.Keys.GetEnumerator())
                    {
                        while (true)
                        {
                            if (!enumerator2.MoveNext())
                            {
                                break;
                            }
                            object current = enumerator2.Current;
                            if ((current is ComboBoxItem) && ReferenceEquals(((ComboBoxItem) current).ComboBoxEx, sender))
                            {
                                return (this.m_SuperTooltipInfo[current] as SuperTooltipInfo);
                            }
                        }
                    }
                }
                goto TR_0004;
            }
            else
            {
                using (IEnumerator enumerator = this.m_SuperTooltipInfo.Keys.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            object current = enumerator.Current;
                            if (!(current is TextBoxItem) || !ReferenceEquals(((TextBoxItem) current).TextBox, sender))
                            {
                                continue;
                            }
                            info = this.m_SuperTooltipInfo[current] as SuperTooltipInfo;
                        }
                        else
                        {
                            goto TR_0004;
                        }
                        break;
                    }
                }
            }
            return info;
        TR_0004:
            return (this.m_SuperTooltipInfo[sender] as SuperTooltipInfo);
        }

        private void HideDelayed()
        {
            if (this.m_DelayTooltipHideDuration <= 100)
            {
                this.HideTooltip();
            }
            else if (this.m_HideDelayedTimer == null)
            {
                this.m_HideDelayedTimer = new System.Windows.Forms.Timer();
                this.m_HideDelayedTimer.Tick += new EventHandler(this.HideDelayedTimer_Tick);
                this.m_HideDelayedTimer.Interval = this.m_DelayTooltipHideDuration;
                this.m_HideDelayedTimer.Enabled = true;
            }
        }

        private void HideDelayedTimer_Tick(object sender, EventArgs e)
        {
            if (!this.IsMouseOverSuperTooltip)
            {
                this.HideTooltip();
            }
        }

        public void HideTooltip()
        {
            this.m_HoverCount = 0;
            this.DestroyActiveWindowTimer();
            this.DisposeHideDelayedTimer();
            if (this.m_Tooltip != null)
            {
                this.m_Tooltip.Hide();
                this.m_Tooltip.Dispose();
                this.m_Tooltip = null;
                this.OnTooltipClosed(new EventArgs());
            }
            this.m_MouseOverSuperTooltip = false;
        }

        private bool IsFormActive(object sender)
        {
            if (this.m_IgnoreFormActiveState)
            {
                return true;
            }
            Control containerControl = null;
            if (sender is Control)
            {
                containerControl = sender as Control;
            }
            else if (sender is BaseItem)
            {
                containerControl = this.GetContainerControl((BaseItem) sender);
            }
            if (containerControl == null)
            {
                return true;
            }
            Form objB = containerControl.FindForm();
            return (((objB == null) || (!objB.IsMdiChild || !ReferenceEquals(objB.MdiParent.ActiveMdiChild, objB))) ? ((objB == null) || ReferenceEquals(Form.ActiveForm, objB)) : true);
        }

        private bool IsTreeGXType(System.Type type) => 
            (type.BaseType.FullName == "FastReport.DevComponents.Tree.Node") || (type.FullName == "FastReport.DevComponents.Tree.Node");

        protected virtual void OnMarkupLinkClick(FastReport.DevComponents.DotNetBar.MarkupLinkClickEventArgs e)
        {
            if (this.MarkupLinkClick != null)
            {
                this.MarkupLinkClick(this, e);
            }
        }

        protected virtual void OnTooltipClosed(EventArgs e)
        {
            if (this.TooltipClosed != null)
            {
                this.TooltipClosed(this, e);
            }
        }

        private void RemoveSuperTooltipInfo(IComponent c)
        {
            this.m_SuperTooltipInfo.Remove(c);
            if (!base.DesignMode)
            {
                if (c is MaskedTextBoxAdv)
                {
                    this.RemoveSuperTooltipInfo(((MaskedTextBoxAdv) c).MaskedTextBox);
                }
                else if (c is TextBoxDropDown)
                {
                    this.RemoveSuperTooltipInfo(((TextBoxDropDown) c).TextBox);
                }
                else if (c is ExpandablePanel)
                {
                    this.RemoveSuperTooltipInfo(((ExpandablePanel) c).TitlePanel);
                }
                if (c is ComboBoxItem)
                {
                    ComboBoxItem item = c as ComboBoxItem;
                    item.MouseHover -= new EventHandler(this.ComponentMouseHover);
                    item.MouseLeave -= new EventHandler(this.ComponentMouseLeave);
                    item.MouseEnter -= new EventHandler(this.ComponentMouseEnter);
                    item.MouseDown -= new MouseEventHandler(this.ComponentMouseDown);
                    item.ComboBoxEx.MouseHover -= new EventHandler(this.ComponentMouseHover);
                    item.ComboBoxEx.MouseLeave -= new EventHandler(this.ComponentMouseLeave);
                    item.ComboBoxEx.MouseEnter -= new EventHandler(this.ComponentMouseEnter);
                    item.ComboBoxEx.MouseDown -= new MouseEventHandler(this.ComponentMouseDown);
                }
                else if (c is TextBoxItem)
                {
                    TextBoxItem item2 = c as TextBoxItem;
                    item2.MouseHover -= new EventHandler(this.ComponentMouseHover);
                    item2.MouseLeave -= new EventHandler(this.ComponentMouseLeave);
                    item2.MouseEnter -= new EventHandler(this.ComponentMouseEnter);
                    item2.MouseDown -= new MouseEventHandler(this.ComponentMouseDown);
                    item2.TextBox.MouseHover -= new EventHandler(this.ComponentMouseHover);
                    item2.TextBox.MouseLeave -= new EventHandler(this.ComponentMouseLeave);
                    item2.TextBox.MouseEnter -= new EventHandler(this.ComponentMouseEnter);
                    item2.TextBox.MouseDown -= new MouseEventHandler(this.ComponentMouseDown);
                }
                else if (c is BaseItem)
                {
                    BaseItem item3 = c as BaseItem;
                    item3.MouseHover -= new EventHandler(this.ComponentMouseHover);
                    item3.MouseLeave -= new EventHandler(this.ComponentMouseLeave);
                    item3.MouseEnter -= new EventHandler(this.ComponentMouseEnter);
                    item3.MouseDown -= new MouseEventHandler(this.ComponentMouseDown);
                }
                else if (c is RibbonBar)
                {
                    RibbonBar bar = c as RibbonBar;
                    bar.DialogLauncherMouseHover -= new EventHandler(this.ComponentMouseHover);
                    bar.DialogLauncherMouseLeave -= new EventHandler(this.ComponentMouseLeave);
                    bar.DialogLauncherMouseDown -= new MouseEventHandler(this.ComponentMouseDown);
                    bar.DialogLauncherMouseEnter -= new EventHandler(this.ComponentMouseEnter);
                }
                else if (c is Control)
                {
                    Control control = c as Control;
                    control.MouseHover -= new EventHandler(this.ComponentMouseHover);
                    control.MouseLeave -= new EventHandler(this.ComponentMouseLeave);
                    control.MouseDown -= new MouseEventHandler(this.ComponentMouseDown);
                    control.MouseEnter -= new EventHandler(this.ComponentMouseEnter);
                }
                else if (c is ISuperTooltipInfoProvider)
                {
                    ISuperTooltipInfoProvider provider = c as ISuperTooltipInfoProvider;
                    provider.DisplayTooltip -= new EventHandler(this.ComponentMouseHover);
                    provider.HideTooltip -= new EventHandler(this.ComponentHideTooltip);
                }
                else if (c is ToolStripButton)
                {
                    ToolStripButton button = c as ToolStripButton;
                    button.MouseHover -= new EventHandler(this.ComponentMouseHover);
                    button.MouseLeave -= new EventHandler(this.ComponentMouseLeave);
                    button.MouseEnter -= new EventHandler(this.ComponentMouseEnter);
                    button.MouseDown -= new MouseEventHandler(this.ComponentMouseDown);
                }
                else if (!(c is Node) && !this.IsTreeGXType(c.GetType()))
                {
                    if (c is TabItem)
                    {
                        TabItem item4 = c as TabItem;
                        item4.MouseHover -= new EventHandler(this.ComponentMouseHover);
                        item4.MouseLeave -= new EventHandler(this.ComponentMouseLeave);
                        item4.MouseEnter -= new EventHandler(this.ComponentMouseEnter);
                        item4.MouseDown -= new MouseEventHandler(this.ComponentMouseDown);
                    }
                }
                else
                {
                    System.Type type = c.GetType();
                    EventInfo info = type.GetEvent("NodeMouseHover");
                    if (info != null)
                    {
                        Delegate handler = Delegate.CreateDelegate(typeof(EventHandler), this, "ComponentMouseHover");
                        info.RemoveEventHandler(c, handler);
                    }
                    info = type.GetEvent("NodeMouseLeave");
                    if (info != null)
                    {
                        Delegate handler = Delegate.CreateDelegate(typeof(EventHandler), this, "ComponentMouseLeave");
                        info.RemoveEventHandler(c, handler);
                    }
                    info = type.GetEvent("NodeMouseEnter");
                    if (info != null)
                    {
                        Delegate handler = Delegate.CreateDelegate(typeof(EventHandler), this, "ComponentMouseEnter");
                        info.RemoveEventHandler(c, handler);
                    }
                    info = type.GetEvent("NodeMouseDown");
                    if (info != null)
                    {
                        Delegate handler = Delegate.CreateDelegate(typeof(MouseEventHandler), this, "ComponentMouseDown");
                        info.RemoveEventHandler(c, handler);
                    }
                }
            }
        }

        private void ResetHover(Control c)
        {
            if ((c != null) && BarFunctions.IsHandleValid(c))
            {
                NativeFunctions.TRACKMOUSEEVENT structure = new NativeFunctions.TRACKMOUSEEVENT {
                    dwFlags = 0x40000000,
                    hwndTrack = c.Handle
                };
                structure.cbSize = Marshal.SizeOf(structure);
                NativeFunctions.TrackMouseEvent(ref structure);
                structure.dwFlags |= 1;
                NativeFunctions.TrackMouseEvent(ref structure);
            }
        }

        public void SetSuperTooltip(IComponent c, SuperTooltipInfo info)
        {
            if (info != null)
            {
                info.BodyText ??= "";
                info.FooterText ??= "";
            }
            if (!this.m_SuperTooltipInfo.Contains(c))
            {
                if (info != null)
                {
                    this.AddSuperTooltipInfo(c, info);
                }
            }
            else if (info == null)
            {
                this.RemoveSuperTooltipInfo(c);
            }
            else
            {
                this.m_SuperTooltipInfo[c] = info;
            }
            if ((c is MaskedTextBoxAdv) && !base.DesignMode)
            {
                this.SetSuperTooltip(((MaskedTextBoxAdv) c).MaskedTextBox, info);
            }
            else if (c is TextBoxDropDown)
            {
                this.SetSuperTooltip(((TextBoxDropDown) c).TextBox, info);
            }
            else if (c is ExpandablePanel)
            {
                this.SetSuperTooltip(((ExpandablePanel) c).TitlePanel, info);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMinimumTooltipSize() => 
            (this.m_MinimumTooltipSize.Width != 150) || (this.m_MinimumTooltipSize.Height != 0x18);

        public void ShowTooltip(object sender)
        {
            this.ShowTooltip(sender, Point.Empty, false);
        }

        public void ShowTooltip(object sender, Point screenPosition)
        {
            this.ShowTooltip(sender, screenPosition, true);
        }

        private void ShowTooltip(object sender, Point screenPosition, bool useScreenPosition)
        {
            if (!(sender is Control) || (!((Control) sender).Focused || this.m_ShowTooltipForFocusedControl))
            {
                Rectangle empty = Rectangle.Empty;
                Rectangle rect = Rectangle.Empty;
                bool flag = false;
                if (this.IsFormActive(sender))
                {
                    switch (sender)
                    {
                        case (ComboBoxEx _):
                        {
                            BaseItem comboBoxItemFromComboBoxEx = this.GetComboBoxItemFromComboBoxEx(sender as ComboBoxEx);
                            if (comboBoxItemFromComboBoxEx != null)
                            {
                                sender = comboBoxItemFromComboBoxEx;
                            }
                            break;
                        }
                    }
                    if (sender is BaseItem)
                    {
                        BaseItem item2 = sender as BaseItem;
                        Control containerControl = this.GetContainerControl(item2);
                        if ((item2 is PopupItem) && (((PopupItem) item2).Expanded && ((containerControl is RibbonBar) || (containerControl is RibbonStrip))))
                        {
                            return;
                        }
                        Control control2 = containerControl;
                        if (control2 != null)
                        {
                            if ((this.m_PositionBelowControl && (!(control2 is RibbonStrip) || !((RibbonStrip) control2).QuickToolbarItems.Contains(item2))) && (control2 is RibbonBar))
                            {
                                empty = new Rectangle(control2.PointToScreen(Point.Empty), control2.Size);
                            }
                            else
                            {
                                empty = new Rectangle(control2.PointToScreen(item2.DisplayRectangle.Location), item2.DisplayRectangle.Size);
                            }
                            rect = new Rectangle(control2.PointToScreen(item2.DisplayRectangle.Location), item2.DisplayRectangle.Size);
                            flag = containerControl.RightToLeft == RightToLeft.Yes;
                        }
                    }
                    else if (sender is Control)
                    {
                        Control control3 = sender as Control;
                        empty = new Rectangle(control3.PointToScreen(Point.Empty), control3.Size);
                        rect = empty;
                        flag = control3.RightToLeft == RightToLeft.Yes;
                    }
                    else if (sender is TabItem)
                    {
                        TabStrip parent = (sender as TabItem).Parent;
                        empty = new Rectangle(parent.PointToScreen(Point.Empty), parent.Size);
                        rect = empty;
                        flag = parent.RightToLeft == RightToLeft.Yes;
                    }
                    else if (sender is ISuperTooltipInfoProvider)
                    {
                        empty = (sender as ISuperTooltipInfoProvider).ComponentRectangle;
                        rect = empty;
                    }
                    else if (!(sender is Node) && !this.IsTreeGXType(sender.GetType()))
                    {
                        if (sender is ToolStripButton)
                        {
                            ToolStripButton button = sender as ToolStripButton;
                            empty = button.Bounds;
                            rect = button.Bounds;
                        }
                    }
                    else
                    {
                        empty = (Rectangle) TypeDescriptor.GetProperties(sender)["CellsBounds"].GetValue(sender);
                        Control control4 = TypeDescriptor.GetProperties(sender)["TreeControl"].GetValue(sender) as Control;
                        if (control4 != null)
                        {
                            if (this.m_PositionBelowControl)
                            {
                                empty = new Rectangle(control4.PointToScreen(Point.Empty), control4.Size);
                            }
                            else
                            {
                                empty = new Rectangle(control4.PointToScreen(empty.Location), empty.Size);
                            }
                            flag = control4.RightToLeft == RightToLeft.Yes;
                        }
                        rect = empty;
                    }
                    if (!empty.IsEmpty)
                    {
                        SuperTooltipInfo superTooltipInfo = this.GetSuperTooltipInfo(sender);
                        if ((superTooltipInfo == null) && (sender is BaseItem))
                        {
                            foreach (object obj2 in this.m_SuperTooltipInfo.Keys)
                            {
                                if ((obj2 is BaseItem) && (((BaseItem) obj2).Name == ((BaseItem) sender).Name))
                                {
                                    superTooltipInfo = this.m_SuperTooltipInfo[obj2] as SuperTooltipInfo;
                                    break;
                                }
                            }
                        }
                        if (superTooltipInfo != null)
                        {
                            this.HideTooltip();
                            Point pScreen = new Point(Control.MousePosition.X, Control.MousePosition.Y + ((int) (SystemInformation.CursorSize.Height * 0.6f)));
                            if (this.m_PositionBelowControl)
                            {
                                pScreen.Y = Math.Max(empty.Bottom + 1, pScreen.Y);
                            }
                            if (useScreenPosition)
                            {
                                pScreen = screenPosition;
                            }
                            this.m_Tooltip = new FastReport.DevComponents.DotNetBar.SuperTooltipControl();
                            this.m_Tooltip.ShowTooltipDescription = this.m_ShowTooltipDescription;
                            this.m_Tooltip.MaximumWidth = this.m_MaximumWidth;
                            this.m_Tooltip.MouseActivateEnabled = false;
                            this.m_Tooltip.MouseEnter += new EventHandler(this.SuperTooltip_MouseEnter);
                            this.m_Tooltip.MouseLeave += new EventHandler(this.SuperTooltip_MouseLeave);
                            this.m_Tooltip.MarkupLinkClick += new FastReport.DevComponents.DotNetBar.MarkupLinkClickEventHandler(this.Tooltip_MarkupLinkClick);
                            if (this.m_DefaultFont != null)
                            {
                                this.m_Tooltip.Font = this.m_DefaultFont;
                            }
                            if (flag)
                            {
                                this.m_Tooltip.RightToLeft = RightToLeft.Yes;
                            }
                            this.m_Tooltip.MinimumTooltipSize = this.m_MinimumTooltipSize;
                            this.m_Tooltip.AntiAlias = this.m_AntiAlias;
                            Size customSize = Size.Empty;
                            if (this.m_CheckTooltipPosition || this.m_CheckOnScreenPosition)
                            {
                                if (!superTooltipInfo.CustomSize.IsEmpty && ((superTooltipInfo.CustomSize.Width > 0) && (superTooltipInfo.CustomSize.Height > 0)))
                                {
                                    customSize = superTooltipInfo.CustomSize;
                                }
                                else
                                {
                                    this.m_Tooltip.UpdateWithSuperTooltipInfo(superTooltipInfo);
                                    this.m_Tooltip.UpdateSuperTooltipSize(superTooltipInfo);
                                    customSize = this.m_Tooltip.Size;
                                }
                            }
                            if (this.m_CheckOnScreenPosition)
                            {
                                ScreenInformation information = BarFunctions.ScreenFromPoint(pScreen);
                                if (information != null)
                                {
                                    Rectangle rectangle3 = new Rectangle(pScreen, customSize);
                                    Size size1 = information.WorkingArea.Size;
                                    if (rectangle3.Right > information.WorkingArea.Right)
                                    {
                                        rectangle3.X -= rectangle3.Right - information.WorkingArea.Right;
                                    }
                                    if (rectangle3.Bottom > information.Bounds.Bottom)
                                    {
                                        rectangle3.Y = information.Bounds.Bottom - rectangle3.Height;
                                    }
                                    pScreen = rectangle3.Location;
                                }
                            }
                            if (this.m_CheckTooltipPosition && !rect.IsEmpty)
                            {
                                Rectangle rectangle4 = new Rectangle(pScreen, customSize);
                                if (rectangle4.IntersectsWith(rect))
                                {
                                    if ((rect.Y - rectangle4.Height) >= 0)
                                    {
                                        rectangle4.Y = rect.Y - rectangle4.Height;
                                    }
                                    else if ((rect.X - rectangle4.Width) >= 0)
                                    {
                                        rectangle4.Width = rect.X - rectangle4.Width;
                                    }
                                    pScreen = rectangle4.Location;
                                }
                            }
                            if (this.BeforeTooltipDisplay != null)
                            {
                                SuperTooltipEventArgs e = new SuperTooltipEventArgs(sender, superTooltipInfo, pScreen) {
                                    TooltipSize = customSize
                                };
                                this.BeforeTooltipDisplay(this, e);
                                if (e.Cancel)
                                {
                                    this.m_Tooltip.Dispose();
                                    this.m_Tooltip = null;
                                    return;
                                }
                                pScreen = e.Location;
                            }
                            this.m_Tooltip.ShowTooltip(superTooltipInfo, pScreen.X, pScreen.Y, false);
                            this.m_DurationDisplayed = 0L;
                            this.CreateActiveWindowTimer();
                        }
                    }
                }
            }
        }

        private void SuperTooltip_MouseEnter(object sender, EventArgs e)
        {
            this.m_MouseOverSuperTooltip = true;
        }

        private void SuperTooltip_MouseLeave(object sender, EventArgs e)
        {
            this.m_MouseOverSuperTooltip = false;
            this.HideTooltip();
        }

        private void Tooltip_MarkupLinkClick(object sender, FastReport.DevComponents.DotNetBar.MarkupLinkClickEventArgs e)
        {
            this.OnMarkupLinkClick(e);
        }

        [Browsable(true), Category("Appearance"), Description("Indicates maximum width of the super tooltip."), DefaultValue(0)]
        public int MaximumWidth
        {
            get => 
                this.m_MaximumWidth;
            set => 
                this.m_MaximumWidth = value;
        }

        [Category("Behavior"), Description("Indicates whether form active state is ignored when control is deciding whether to show tooltip."), Browsable(true), DefaultValue(false)]
        public bool IgnoreFormActiveState
        {
            get => 
                this.m_IgnoreFormActiveState;
            set => 
                this.m_IgnoreFormActiveState = value;
        }

        [Description("Gets or sets whether anti-aliasing is used while painting."), Browsable(true), Category("Appearance"), DefaultValue(true)]
        public bool AntiAlias
        {
            get => 
                this.m_AntiAlias;
            set => 
                this.m_AntiAlias = value;
        }

        [Browsable(true), DefaultValue(true), Category("Behavior"), Description("Indicates whether SuperTooltip will be shown for the controls assigned to it.")]
        public bool Enabled
        {
            get => 
                this.m_Enabled;
            set => 
                this.m_Enabled = value;
        }

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether tooltip is shown immediately after the mouse enters the control."), Browsable(true)]
        public bool ShowTooltipImmediately
        {
            get => 
                this.m_ShowTooltipImmediately;
            set => 
                this.m_ShowTooltipImmediately = value;
        }

        [Description("Indicates minimum tooltip size."), Browsable(true), Category("Appearance")]
        public Size MinimumTooltipSize
        {
            get => 
                this.m_MinimumTooltipSize;
            set => 
                this.m_MinimumTooltipSize = value;
        }

        [Browsable(true), DefaultValue(20), Category("Behavior"), Description("Indicates duration in seconds that tooltip is kept on screen after it is displayed.")]
        public int TooltipDuration
        {
            get => 
                this.m_TooltipDuration;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                this.m_TooltipDuration = value;
            }
        }

        [Description("Indicates delay time for hiding the tooltip in milliseconds after mouse has left the control."), DefaultValue(0), Browsable(true), Category("Behavior")]
        public int DelayTooltipHideDuration
        {
            get => 
                this.m_DelayTooltipHideDuration;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                this.m_DelayTooltipHideDuration = value;
            }
        }

        [DefaultValue(true), Category("Behavior"), Browsable(true), Description("Indicates whether tooltip position is checked before tooltip is displayed and adjusted to tooltip always falls into screen bounds.")]
        public bool CheckOnScreenPosition
        {
            get => 
                this.m_CheckOnScreenPosition;
            set => 
                this.m_CheckOnScreenPosition = value;
        }

        [Category("Behavior"), Description("Indicates whether tooltip position is checked before tooltip is displayed and adjusted so tooltip does not overlap control its displayed for"), Browsable(true), DefaultValue(true)]
        public bool CheckTooltipPosition
        {
            get => 
                this.m_CheckTooltipPosition;
            set => 
                this.m_CheckTooltipPosition = value;
        }

        [DefaultValue(true), Browsable(true), Description(""), Category("Behavior")]
        public bool PositionBelowControl
        {
            get => 
                this.m_PositionBelowControl;
            set => 
                this.m_PositionBelowControl = value;
        }

        [Description("Indicates default setting for new Tooltips you create in design time."), DefaultValue((string) null), Localizable(true), Editor("FastReport.DevComponents.DotNetBar.Design.SuperTooltipInfoEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public SuperTooltipInfo DefaultTooltipSettings
        {
            get => 
                this.m_DefaultTooltipSettings;
            set
            {
                this.m_DefaultTooltipSettings = value;
                s_DefaultSuperTooltipInfo = value;
            }
        }

        [Browsable(false)]
        public static SuperTooltipInfo DefaultSuperTooltipInfo =>
            s_DefaultSuperTooltipInfo;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Hashtable SuperTooltipInfoTable =>
            this.m_SuperTooltipInfo;

        [Description("Indicates hover delay multiplier which controls how fast tooltip appears. The value set here indicates how many hover events are needed to occur before the tooltip is displayed."), DefaultValue(2), Category("Behavior")]
        public int HoverDelayMultiplier
        {
            get => 
                this.m_HoverTrigger;
            set => 
                this.m_HoverTrigger = value;
        }

        private bool IsMouseOverSuperTooltip =>
            !this.m_MouseOverSuperTooltip ? (((this.m_Tooltip != null) && this.m_Tooltip.Visible) && this.m_Tooltip.Bounds.Contains(Control.MousePosition)) : true;

        [Browsable(false)]
        public bool IsTooltipVisible =>
            (this.m_Tooltip != null) && this.m_Tooltip.Visible;

        [Browsable(false)]
        public FastReport.DevComponents.DotNetBar.SuperTooltipControl SuperTooltipControl =>
            this.m_Tooltip;

        [Category("Appearance"), Description("Indicates default tooltip font."), DefaultValue((string) null), Browsable(true)]
        public Font DefaultFont
        {
            get => 
                this.m_DefaultFont;
            set => 
                this.m_DefaultFont = value;
        }

        [Description("Indicates whether complete tooltip is shown including header, body and footer. When set to false only tooltip header is shown."), DefaultValue(true), Browsable(true), Category("Behavior")]
        public bool ShowTooltipDescription
        {
            get => 
                this.m_ShowTooltipDescription;
            set => 
                this.m_ShowTooltipDescription = value;
        }

        [Category("Behavior"), Browsable(true), Description("Indicates whether tooltip is shown when control that tooltip is assigned to is focused."), DefaultValue(true)]
        public bool ShowTooltipForFocusedControl
        {
            get => 
                this.m_ShowTooltipForFocusedControl;
            set => 
                this.m_ShowTooltipForFocusedControl = value;
        }

        [Browsable(false), DefaultValue("")]
        public string LicenseKey
        {
            get => 
                this.m_LicenseKey;
            set
            {
                if (!NativeFunctions.ValidateLicenseKey(value))
                {
                    this.m_LicenseKey = !NativeFunctions.CheckLicenseKey(value) ? "9dsjkhds7" : value;
                }
            }
        }
    }
}

