namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Threading;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxItem(false)]
    public class RibbonStrip : ItemControl
    {
        private const int Office2010GlassExcludeTopPart = 0x1d;
        private RibbonStripContainerItem m_StripContainer;
        private RibbonTabItemGroupCollection m_Groups;
        private int m_TabGroupHeight = 14;
        private bool m_TabGroupsVisible;
        private Font m_DefaultGroupFont;
        private Font m_DefaultGroupFontAuto;
        private int m_CaptionHeight;
        private bool m_CaptionVisible;
        private bool m_AutoExpand = true;
        private int m_RibbonStripIndent = 0x2e;
        private Rectangle m_CaptionBounds = Rectangle.Empty;
        private Rectangle m_QuickToolbarBounds = Rectangle.Empty;
        private Rectangle m_SystemCaptionItemBounds = Rectangle.Empty;
        private Rectangle[] m_CaptionTextBounds;
        private Font m_CaptionFont;
        private bool m_CanCustomize = true;
        private ElementStyle m_DefaultBackgroundStyle = new ElementStyle();
        private bool m_KeyTipsEnabled = true;
        private string m_TitleText = "";
        private bool m_CanSupportGlass;
        private MarkupLinkClickEventHandler TitleTextMarkupLinkClick;
        private BodyElement m_TitleTextMarkup;
        internal Rectangle TitleTextMarkupLastArrangeBounds = Rectangle.Empty;
        private bool _TabGroupPaintSuspended;
        private bool m_AutoKeyboardExpand = true;
        private bool m_AltFocus;
        private IKeyTipsControl m_AltFocusedControl;
        private bool _IgnoreF10Key;
        private bool m_MouseDownOnCaption;

        [Description("Occurs when text markup link from TitleText markup is clicked.")]
        public event MarkupLinkClickEventHandler TitleTextMarkupLinkClick
        {
            add
            {
                MarkupLinkClickEventHandler titleTextMarkupLinkClick = this.TitleTextMarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = titleTextMarkupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand + value;
                    titleTextMarkupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.TitleTextMarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(titleTextMarkupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MarkupLinkClickEventHandler titleTextMarkupLinkClick = this.TitleTextMarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = titleTextMarkupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand - value;
                    titleTextMarkupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.TitleTextMarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(titleTextMarkupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public RibbonStrip()
        {
            base.SetStyle(ControlStyles.StandardDoubleClick, true);
            this.m_StripContainer = new RibbonStripContainerItem(this);
            this.m_StripContainer.GlobalItem = false;
            this.m_StripContainer.ContainerControl = this;
            this.m_StripContainer.Displayed = true;
            this.m_StripContainer.SetOwner(this);
            this.m_StripContainer.Style = eDotNetBarStyle.Office2003;
            base.SetBaseItemContainer(this.m_StripContainer);
            base.ColorScheme.Style = eDotNetBarStyle.Office2003;
            this.AutoSize = true;
            this.m_Groups = new RibbonTabItemGroupCollection();
            this.m_Groups.Owner = this;
            this.m_StripContainer.SystemCaptionItem.Click += new EventHandler(this.SystemCaptionClick);
        }

        private void ActivateKeyTips()
        {
            ApplicationButton applicationButton = this.GetApplicationButton() as ApplicationButton;
            if ((applicationButton == null) || ((applicationButton.BackstageTab == null) || !applicationButton.Expanded))
            {
                this.GiveKeyTipsAltFocus();
            }
            else
            {
                if (this.m_AltFocusedControl != null)
                {
                    this.m_AltFocusedControl.ShowKeyTips = false;
                }
                this.m_AltFocusedControl = applicationButton.BackstageTab.TabStrip;
                if (!this.m_AltFocusedControl.ShowKeyTips)
                {
                    this.m_AltFocusedControl.ShowKeyTips = true;
                }
            }
        }

        internal void BackstageTabClosed(SuperTabControl tabControl)
        {
            if (ReferenceEquals(this.m_AltFocusedControl, tabControl) || ReferenceEquals(this.m_AltFocusedControl, tabControl.TabStrip))
            {
                this.m_AltFocusedControl = null;
            }
        }

        private char CharFromInt(int key)
        {
            char[] chars = new char[1];
            byte[] bytes = new byte[1];
            try
            {
                bytes[0] = Convert.ToByte(key);
                Encoding.Default.GetDecoder().GetChars(bytes, 0, 1, chars, 0);
            }
            catch (Exception)
            {
                return '\0';
            }
            return chars[0];
        }

        protected override void ClearBackground(ItemPaintArgs pa)
        {
            if (!this.IsGlassEnabled)
            {
                base.ClearBackground(pa);
            }
            else
            {
                RibbonForm form = base.FindForm() as RibbonForm;
                if (form != null)
                {
                    pa.Graphics.Clear(Color.Transparent);
                    pa.Graphics.SetClip(new Rectangle(0, 0, base.Width, form.GlassHeight - 1), CombineMode.Exclude);
                }
                base.ClearBackground(pa);
                pa.Graphics.ResetClip();
            }
        }

        internal void ClearMDIChildSystemItems(bool bRecalcLayout)
        {
            if (this.m_StripContainer.RibbonStripContainer != null)
            {
                bool flag = false;
                try
                {
                    if (this.Items.Contains("dotnetbarsysiconitem"))
                    {
                        this.Items.Remove("dotnetbarsysiconitem");
                        flag = true;
                    }
                    if (this.Items.Contains("dotnetbarsysmenuitem"))
                    {
                        this.Items.Remove("dotnetbarsysmenuitem");
                        flag = true;
                    }
                    if (bRecalcLayout && flag)
                    {
                        this.RecalcLayout();
                    }
                }
                catch (Exception)
                {
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            this.m_StripContainer.SystemCaptionItem.Click -= new EventHandler(this.SystemCaptionClick);
            base.Dispose(disposing);
        }

        public void ExitKeyTipsMode()
        {
            this.ReleaseAltFocus();
        }

        internal int GetAbsoluteCaptionHeight() => 
            this.GetCaptionHeight() + (!this.m_TabGroupsVisible ? this.m_TabGroupHeight : 0);

        private ArrayList GetAllRibbonBars()
        {
            ArrayList list = new ArrayList();
            if (base.Parent is RibbonControl)
            {
                foreach (Control control in base.Parent.Controls)
                {
                    this.GetAllRibbonBars(control, list);
                }
                RibbonControl parent = base.Parent as RibbonControl;
                if (!parent.Expanded && ((this.SelectedRibbonTabItem != null) && ((this.SelectedRibbonTabItem.Panel != null) && !ReferenceEquals(this.SelectedRibbonTabItem.Panel.Parent, parent))))
                {
                    this.GetAllRibbonBars(this.SelectedRibbonTabItem.Panel, list);
                }
            }
            return list;
        }

        private void GetAllRibbonBars(Control c, ArrayList list)
        {
            if (c is RibbonBar)
            {
                list.Add(c);
            }
            foreach (Control control in c.Controls)
            {
                this.GetAllRibbonBars(control, list);
            }
        }

        internal BaseItem GetApplicationButton()
        {
            if (!this.CaptionVisible)
            {
                return null;
            }
            BaseItem captionContainerItem = this.CaptionContainerItem;
            if (((this.EffectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this.EffectiveStyle)) && (this.Items.Count > 0))
            {
                using (IEnumerator enumerator = this.Items.GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (current is ApplicationButton)
                        {
                            return current;
                        }
                    }
                }
            }
            return (((captionContainerItem.SubItems.Count <= 0) || !(captionContainerItem.SubItems[0] is ApplicationButton)) ? (((captionContainerItem.SubItems.Count <= 0) || (!(captionContainerItem.SubItems[0] is ButtonItem) || (((ButtonItem) captionContainerItem.SubItems[0]).HotTrackingStyle != eHotTrackingStyle.Image))) ? null : captionContainerItem.SubItems[0]) : captionContainerItem.SubItems[0]);
        }

        public override int GetAutoSizeHeight()
        {
            int autoSizeHeight = base.GetAutoSizeHeight();
            if (BarFunctions.IsOffice2007Style(this.EffectiveStyle))
            {
                BaseRenderer renderer = this.GetRenderer();
                if (renderer is Office2007Renderer)
                {
                    autoSizeHeight += ((Office2007Renderer) renderer).ColorTable.RibbonControl.CornerSize;
                }
            }
            return autoSizeHeight;
        }

        private Rectangle GetBackgroundImageRect(RibbonForm ribbonForm)
        {
            Rectangle clientRectangle = base.ClientRectangle;
            if (ribbonForm != null)
            {
                clientRectangle.Inflate(ribbonForm.BorderSize - 1, 0);
            }
            return clientRectangle;
        }

        protected override ElementStyle GetBackgroundStyle() => 
            !base.BackgroundStyle.Custom ? this.m_DefaultBackgroundStyle : base.GetBackgroundStyle();

        internal unsafe Rectangle GetCaptionContainerBounds()
        {
            Rectangle itemContainerRectangle = base.GetItemContainerRectangle();
            if (this.IsGlassEnabled)
            {
                Rectangle* rectanglePtr1 = &itemContainerRectangle;
                rectanglePtr1.Y += 3;
            }
            return new Rectangle(itemContainerRectangle.X, itemContainerRectangle.Y, itemContainerRectangle.Width, this.GetAbsoluteCaptionHeight());
        }

        private int GetCaptionHeight()
        {
            if (this.m_CaptionHeight != 0)
            {
                return this.m_CaptionHeight;
            }
            int num = 0x10;
            if (StyleManager.Style == eStyle.OfficeMobile2014)
            {
                num = 20;
            }
            if (this.IsGlassEnabled && ((this.EffectiveStyle != eDotNetBarStyle.Office2010) && ((this.EffectiveStyle != eDotNetBarStyle.Windows7) && !StyleManager.IsMetro(this.EffectiveStyle))))
            {
                num = num;
            }
            else if (!this.IsGlassEnabled && (this.EffectiveStyle == eDotNetBarStyle.Office2010))
            {
                num -= 2;
            }
            else if (!this.IsGlassEnabled && (this.EffectiveStyle == eDotNetBarStyle.Windows7))
            {
                num -= 2;
            }
            else if (!this.IsGlassEnabled && StyleManager.IsMetro(this.EffectiveStyle))
            {
                num -= 2;
            }
            return num;
        }

        private Font GetDefaultGroupFont()
        {
            if (this.m_DefaultGroupFont != null)
            {
                return this.m_DefaultGroupFont;
            }
            try
            {
                this.m_DefaultGroupFontAuto ??= new Font(this.Font.Name, this.Font.SizeInPoints - 1f);
            }
            catch
            {
                return this.Font;
            }
            return this.m_DefaultGroupFontAuto;
        }

        internal int GetGlassCaptionHeight() => 
            ((this.EffectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(this.EffectiveStyle)) ? base.Height : this.GetTotalCaptionHeight();

        public override BaseItem GetItem(string ItemName)
        {
            BaseItem item2;
            BaseItem subItemByName = BarFunctions.GetSubItemByName(base.GetBaseItemContainer(), ItemName);
            if (subItemByName != null)
            {
                return subItemByName;
            }
            RibbonControl ribbonControl = this.GetRibbonControl();
            if ((ribbonControl != null) && ribbonControl.QatPositionedBelowRibbon)
            {
                subItemByName = BarFunctions.GetSubItemByName(ribbonControl.QatToolbar.GetBaseItemContainer(), ItemName);
                if (subItemByName != null)
                {
                    return subItemByName;
                }
            }
            using (IEnumerator enumerator = this.GetAllRibbonBars().GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        RibbonBar current = (RibbonBar) enumerator.Current;
                        subItemByName = (!current.OverflowState || (current.OverflowRibbonBar == null)) ? BarFunctions.GetSubItemByName(current.GetBaseItemContainer(), ItemName) : BarFunctions.GetSubItemByName(current.OverflowRibbonBar.GetBaseItemContainer(), ItemName);
                        if (subItemByName == null)
                        {
                            continue;
                        }
                        item2 = subItemByName;
                    }
                    else
                    {
                        return (((ribbonControl == null) || (ribbonControl.GlobalContextMenuBar == null)) ? null : BarFunctions.GetSubItemByName(ribbonControl.GlobalContextMenuBar.ItemsContainer, ItemName));
                    }
                    break;
                }
            }
            return item2;
        }

        internal unsafe Rectangle GetItemContainerBounds()
        {
            Rectangle itemContainerRectangle = base.GetItemContainerRectangle();
            if (this.m_TabGroupsVisible)
            {
                Rectangle* rectanglePtr1 = &itemContainerRectangle;
                rectanglePtr1.Y += this.m_TabGroupHeight + 1;
            }
            if (this.m_CaptionVisible)
            {
                Rectangle* rectanglePtr2 = &itemContainerRectangle;
                rectanglePtr2.Y += this.GetAbsoluteCaptionHeight();
            }
            if (this.m_CaptionVisible && (this.m_RibbonStripIndent > 0))
            {
                eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
                if ((effectiveStyle != eDotNetBarStyle.Office2010) && ((effectiveStyle != eDotNetBarStyle.Windows7) && !StyleManager.IsMetro(effectiveStyle)))
                {
                    if (this.RightToLeft == RightToLeft.No)
                    {
                        Rectangle* rectanglePtr3 = &itemContainerRectangle;
                        rectanglePtr3.X += this.m_RibbonStripIndent;
                    }
                    Rectangle* rectanglePtr4 = &itemContainerRectangle;
                    rectanglePtr4.Width -= this.m_RibbonStripIndent;
                }
            }
            return itemContainerRectangle;
        }

        internal override ItemPaintArgs GetItemPaintArgs(Graphics g)
        {
            ItemPaintArgs itemPaintArgs = base.GetItemPaintArgs(g);
            RibbonControl parent = base.Parent as RibbonControl;
            if (parent != null)
            {
                itemPaintArgs.ControlExpanded = parent.Expanded || parent.IsPopupMode;
            }
            return itemPaintArgs;
        }

        public override ArrayList GetItems(string ItemName)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByName(base.GetBaseItemContainer(), ItemName, list);
            RibbonControl ribbonControl = this.GetRibbonControl();
            if ((ribbonControl != null) && ribbonControl.QatPositionedBelowRibbon)
            {
                BarFunctions.GetSubItemsByName(ribbonControl.QatToolbar.GetBaseItemContainer(), ItemName, list);
            }
            foreach (RibbonBar bar in this.GetAllRibbonBars())
            {
                BarFunctions.GetSubItemsByName(bar.GetBaseItemContainer(), ItemName, list);
            }
            if ((ribbonControl != null) && (ribbonControl.GlobalContextMenuBar != null))
            {
                BarFunctions.GetSubItemsByName(ribbonControl.GlobalContextMenuBar.ItemsContainer, ItemName, list);
            }
            return list;
        }

        public override ArrayList GetItems(string ItemName, System.Type itemType)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByNameAndType(base.GetBaseItemContainer(), ItemName, list, itemType);
            RibbonControl ribbonControl = this.GetRibbonControl();
            if ((ribbonControl != null) && ribbonControl.QatPositionedBelowRibbon)
            {
                BarFunctions.GetSubItemsByNameAndType(ribbonControl.QatToolbar.GetBaseItemContainer(), ItemName, list, itemType);
            }
            foreach (RibbonBar bar in this.GetAllRibbonBars())
            {
                BarFunctions.GetSubItemsByNameAndType(bar.GetBaseItemContainer(), ItemName, list, itemType);
            }
            if ((ribbonControl != null) && (ribbonControl.GlobalContextMenuBar != null))
            {
                BarFunctions.GetSubItemsByNameAndType(ribbonControl.GlobalContextMenuBar.ItemsContainer, ItemName, list, itemType);
            }
            return list;
        }

        public override ArrayList GetItems(string ItemName, System.Type itemType, bool useGlobalName)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByNameAndType(base.GetBaseItemContainer(), ItemName, list, itemType, useGlobalName);
            RibbonControl ribbonControl = this.GetRibbonControl();
            if ((ribbonControl != null) && ribbonControl.QatPositionedBelowRibbon)
            {
                BarFunctions.GetSubItemsByNameAndType(ribbonControl.QatToolbar.GetBaseItemContainer(), ItemName, list, itemType, useGlobalName);
            }
            foreach (RibbonBar bar in this.GetAllRibbonBars())
            {
                BarFunctions.GetSubItemsByNameAndType(bar.GetBaseItemContainer(), ItemName, list, itemType, useGlobalName);
            }
            if ((ribbonControl != null) && (ribbonControl.GlobalContextMenuBar != null))
            {
                BarFunctions.GetSubItemsByNameAndType(ribbonControl.GlobalContextMenuBar.ItemsContainer, ItemName, list, itemType, useGlobalName);
            }
            return list;
        }

        protected override unsafe Rectangle GetKeyTipRectangle(Graphics g, BaseItem item, Font font, string keyTip)
        {
            Rectangle rectangle = base.GetKeyTipRectangle(g, item, font, keyTip);
            if (this.QuickToolbarItems.Contains(item))
            {
                Rectangle* rectanglePtr1 = &rectangle;
                rectanglePtr1.Y += 4;
            }
            return rectangle;
        }

        protected override unsafe Rectangle GetPaintControlBackgroundRectangle()
        {
            if (!this.IsGlassEnabled || ((this.EffectiveStyle != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(this.EffectiveStyle)))
            {
                return base.GetPaintControlBackgroundRectangle();
            }
            Rectangle paintControlBackgroundRectangle = base.GetPaintControlBackgroundRectangle();
            Rectangle* rectanglePtr1 = &paintControlBackgroundRectangle;
            rectanglePtr1.Y += 0x1d;
            Rectangle* rectanglePtr2 = &paintControlBackgroundRectangle;
            rectanglePtr2.Height -= 0x1d;
            return paintControlBackgroundRectangle;
        }

        internal int GetTotalCaptionHeight() => 
            (this.GetCaptionHeight() + this.m_TabGroupHeight) + (((this.EffectiveStyle == eDotNetBarStyle.Office2010) || ((this.EffectiveStyle == eDotNetBarStyle.Windows7) || StyleManager.IsMetro(this.EffectiveStyle))) ? 0 : 0);

        private void GiveKeyTipsAltFocus()
        {
            if (this.m_KeyTipsEnabled)
            {
                this.m_AltFocus = true;
                this.ShowKeyTips = true;
                this.SetupActiveWindowTimer();
            }
        }

        protected bool HitTestCaption(Point p)
        {
            if (this.m_CaptionBounds.Contains(p) && (this.m_CaptionTextBounds != null))
            {
                foreach (Rectangle rectangle in this.m_CaptionTextBounds)
                {
                    if (rectangle.Contains(p))
                    {
                        return true;
                    }
                }
            }
            return (BarFunctions.IsOffice2010Style(this.EffectiveStyle) && (base.ClientRectangle.Contains(p) && ((this.HitTest(p.X, p.Y) == null) && (this.HitTestTabItemGroup(p) == null))));
        }

        private RibbonTabItemGroup HitTestTabItemGroup(Point p)
        {
            if ((this.m_CaptionVisible && this.m_TabGroupsVisible) && !this.m_StripContainer.RibbonStripContainer.DisplayRectangle.Contains(p.X, p.Y))
            {
                using (IEnumerator enumerator = this.TabGroups.GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        RibbonTabItemGroup current = (RibbonTabItemGroup) enumerator.Current;
                        if (current.Visible)
                        {
                            using (IEnumerator enumerator2 = current.DisplayPositions.GetEnumerator())
                            {
                                while (true)
                                {
                                    if (!enumerator2.MoveNext())
                                    {
                                        break;
                                    }
                                    Rectangle rectangle = (Rectangle) enumerator2.Current;
                                    if (rectangle.Contains(p.X, p.Y))
                                    {
                                        return current;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return null;
        }

        internal void InitDefaultStyles()
        {
            this.m_DefaultBackgroundStyle.SetColorScheme(this.GetColorScheme());
            if (base.Parent is RibbonControl)
            {
                RibbonPredefinedColorSchemes.ApplyRibbonElementStyle(this.m_DefaultBackgroundStyle, (RibbonControl) base.Parent);
            }
        }

        internal ElementStyle InternalGetBackgroundStyle() => 
            this.GetBackgroundStyle();

        protected override void InternalOnClick(MouseButtons mb, Point mousePos)
        {
            if (this.m_CaptionVisible)
            {
                MouseEventArgs e = new MouseEventArgs(mb, 0, mousePos.X, mousePos.Y, 0);
                e = this.TranslateMouseEventArgs(e);
                mousePos = new Point(e.X, e.Y);
            }
            base.InternalOnClick(mb, mousePos);
        }

        private void InternalTitleTextMarkupLinkClick(object sender, EventArgs e)
        {
            HyperLink link = sender as HyperLink;
            if ((link != null) && (this.TitleTextMarkupLinkClick != null))
            {
                this.TitleTextMarkupLinkClick(this, new MarkupLinkClickEventArgs(link.Name, link.HRef));
            }
        }

        internal void InvokeClick(EventArgs e)
        {
            this.OnClick(e);
        }

        internal void InvokeMouseDown(MouseEventArgs e)
        {
            this.OnMouseDown(e);
        }

        internal void InvokeMouseMove(MouseEventArgs e)
        {
            this.OnMouseMove(e);
        }

        internal void InvokeMouseUp(MouseEventArgs e)
        {
            this.OnMouseUp(e);
        }

        private void MDISysItemClick(object sender, EventArgs e)
        {
            MDISystemItem item = sender as MDISystemItem;
            Form activeMdiChild = base.FindForm();
            if (activeMdiChild != null)
            {
                activeMdiChild = activeMdiChild.ActiveMdiChild;
            }
            if (activeMdiChild == null)
            {
                this.ClearMDIChildSystemItems(true);
            }
            else if (item.LastButtonClick == SystemButton.Minimize)
            {
                NativeFunctions.PostMessage(activeMdiChild.Handle, 0x112, 0xf020, 0);
            }
            else if (item.LastButtonClick == SystemButton.Restore)
            {
                NativeFunctions.PostMessage(activeMdiChild.Handle, 0x112, 0xf120, 0);
            }
            else if (item.LastButtonClick == SystemButton.Close)
            {
                NativeFunctions.PostMessage(activeMdiChild.Handle, 0x112, 0xf060, 0);
            }
            else if (item.LastButtonClick == SystemButton.NextWindow)
            {
                NativeFunctions.PostMessage(activeMdiChild.Handle, 0x112, 0xf040, 0);
            }
        }

        protected override void OnActiveWindowChanged()
        {
            this.ReleaseAltFocus();
            base.OnActiveWindowChanged();
        }

        private void OnCaptionVisibleChanged()
        {
            this.m_StripContainer.NeedRecalcSize = true;
            this.RecalcLayout();
        }

        internal void OnChildItemClick(BaseItem item)
        {
            if (this.ShowKeyTips || ((this.m_AltFocusedControl != null) && this.m_AltFocusedControl.ShowKeyTips))
            {
                this.ShowKeyTips = false;
                this.ReleaseAltFocus();
            }
        }

        protected override void OnClick(EventArgs e)
        {
            if (this.m_CaptionVisible && (this.m_TitleTextMarkup != null))
            {
                this.m_TitleTextMarkup.Click(this);
            }
            base.OnClick(e);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            if (this.m_CaptionVisible)
            {
                Point p = base.PointToClient(Control.MousePosition);
                if (this.HitTestCaption(p))
                {
                    Form form = base.FindForm();
                    if ((form != null) && (form.MaximizeBox && ((form.FormBorderStyle == FormBorderStyle.Sizable) || (form.FormBorderStyle == FormBorderStyle.SizableToolWindow))))
                    {
                        if (form.WindowState == FormWindowState.Normal)
                        {
                            NativeFunctions.PostMessage(form.Handle, 0x112, 0xf030, 0);
                        }
                        else if (form.WindowState == FormWindowState.Maximized)
                        {
                            NativeFunctions.PostMessage(form.Handle, 0x112, 0xf120, 0);
                        }
                    }
                }
            }
            base.OnDoubleClick(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            this.m_DefaultGroupFont = null;
        }

        protected override bool OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            int num = WinApi.ToInt(wParam);
            if (num == 0x1b)
            {
                RibbonControl ribbonControl = this.GetRibbonControl();
                if (ribbonControl != null)
                {
                    ribbonControl.OnEscapeKeyDown();
                }
            }
            if (!this.m_AltFocus)
            {
                if (((num == 0x70) && (Control.ModifierKeys == Keys.Control)) && BarFunctions.IsFormActive(base.FindForm()))
                {
                    RibbonControl ribbonControl = this.GetRibbonControl();
                    if (ribbonControl.AutoKeyboardExpand)
                    {
                        ribbonControl.Expanded = !ribbonControl.Expanded;
                    }
                }
                return base.OnKeyDown(hWnd, wParam, lParam);
            }
            if (base.HasRegisteredPopups)
            {
                base.OnKeyDown(hWnd, wParam, lParam);
                if (!base.HasRegisteredPopups)
                {
                    this.ReleaseAltFocus();
                }
            }
            Keys keys = (Keys) NativeFunctions.MapVirtualKey((uint) ((int) wParam), 2);
            keys ??= ((Keys) num);
            if (keys == Keys.Escape)
            {
                bool flag = false;
                if (!this.ShowKeyTips && ((this.m_AltFocusedControl != null) && (this.m_AltFocusedControl is RibbonPanel)))
                {
                    flag = true;
                }
                this.ReleaseAltFocus();
                if (flag)
                {
                    this.GiveKeyTipsAltFocus();
                }
                return base.OnKeyDown(hWnd, wParam, lParam);
            }
            char charCode = this.CharFromInt((int) keys);
            if (charCode == '\0')
            {
                this.ReleaseAltFocus();
                return true;
            }
            if ((keys != Keys.Space) && ((keys != Keys.Down) && ((keys != Keys.Right) && (keys != Keys.Tab))))
            {
                return (!this.ProcessMnemonic(charCode) || true);
            }
            this.ReleaseAltFocus();
            return false;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            MethodInvoker method = null;
            this.m_MouseDownOnCaption = false;
            if (this.m_CaptionVisible)
            {
                this.m_MouseDownOnCaption = this.HitTestCaption(new Point(e.X, e.Y));
                if ((e.Button == MouseButtons.Right) && this.m_MouseDownOnCaption)
                {
                    Form form = base.FindForm();
                    if (form != null)
                    {
                        Point mousePosition = Control.MousePosition;
                        byte[] bytes = BitConverter.GetBytes(mousePosition.X);
                        byte[] buffer2 = BitConverter.GetBytes(mousePosition.Y);
                        int lParam = BitConverter.ToInt32(new byte[] { bytes[0], bytes[1], buffer2[0], buffer2[1] }, 0);
                        base.Capture = false;
                        NativeFunctions.SendMessage(form.Handle, 0x112, NativeFunctions.TrackPopupMenu(NativeFunctions.GetSystemMenu(form.Handle, false), 0x100, Control.MousePosition.X, Control.MousePosition.Y, 0, form.Handle, IntPtr.Zero), lParam);
                        method ??= () => (this.m_MouseDownOnCaption = false);
                        BarUtilities.InvokeDelayed(method, 500);
                        return;
                    }
                }
                if (this.m_TitleTextMarkup != null)
                {
                    this.m_TitleTextMarkup.MouseDown(this, e);
                }
                e = this.TranslateMouseEventArgs(e);
            }
            if ((e.Button != MouseButtons.Right) || !this.QuickToolbarBounds.Contains(e.X, e.Y))
            {
                if (((e.Button == MouseButtons.Left) && (this.m_CaptionVisible && this.m_TabGroupsVisible)) && !this.m_StripContainer.RibbonStripContainer.DisplayRectangle.Contains(e.X, e.Y))
                {
                    using (IEnumerator enumerator = this.TabGroups.GetEnumerator())
                    {
                        while (true)
                        {
                            if (!enumerator.MoveNext())
                            {
                                break;
                            }
                            RibbonTabItemGroup current = (RibbonTabItemGroup) enumerator.Current;
                            if (current.Visible)
                            {
                                using (IEnumerator enumerator2 = current.DisplayPositions.GetEnumerator())
                                {
                                    while (true)
                                    {
                                        if (enumerator2.MoveNext())
                                        {
                                            Rectangle rectangle = (Rectangle) enumerator2.Current;
                                            if (!rectangle.Contains(e.X, e.Y))
                                            {
                                                continue;
                                            }
                                            if (!current.IsTabFromGroupSelected)
                                            {
                                                current.SelectFirstTab();
                                                return;
                                            }
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                RibbonControl ribbonControl = this.GetRibbonControl();
                if (ribbonControl != null)
                {
                    ribbonControl.OnRibbonStripRightClick(this, e.X, e.Y);
                }
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (this.m_TitleTextMarkup != null)
            {
                this.m_TitleTextMarkup.MouseLeave(this);
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (this.m_CaptionVisible)
            {
                if ((e.Button == MouseButtons.Left) && (this.m_MouseDownOnCaption && this.HitTestCaption(new Point(e.X, e.Y))))
                {
                    Form form = base.FindForm();
                    if ((form != null) && ((form.WindowState == FormWindowState.Normal) || BarFunctions.IsWindows7))
                    {
                        PopupItem applicationButton = this.GetApplicationButton() as PopupItem;
                        if ((applicationButton != null) && applicationButton.Expanded)
                        {
                            applicationButton.Expanded = false;
                        }
                        Point mousePosition = Control.MousePosition;
                        byte[] bytes = BitConverter.GetBytes(mousePosition.X);
                        byte[] buffer2 = BitConverter.GetBytes(mousePosition.Y);
                        int lParam = BitConverter.ToInt32(new byte[] { bytes[0], bytes[1], buffer2[0], buffer2[1] }, 0);
                        base.Capture = false;
                        NativeFunctions.SendMessage(form.Handle, 0x112, 0xf012, lParam);
                        this.m_MouseDownOnCaption = false;
                        return;
                    }
                }
                if (this.m_TitleTextMarkup != null)
                {
                    this.m_TitleTextMarkup.MouseMove(this, e);
                }
                e = this.TranslateMouseEventArgs(e);
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (this.m_CaptionVisible)
            {
                if (this.m_TitleTextMarkup != null)
                {
                    this.m_TitleTextMarkup.MouseUp(this, e);
                }
                e = this.TranslateMouseEventArgs(e);
            }
            this.m_MouseDownOnCaption = false;
            base.OnMouseUp(e);
        }

        protected override bool OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            Rectangle displayRectangle = this.DisplayRectangle;
            displayRectangle.Location = base.PointToScreen(displayRectangle.Location);
            RibbonControl parent = base.Parent as RibbonControl;
            if (base.Parent is RibbonControl)
            {
                displayRectangle = base.Parent.DisplayRectangle;
                displayRectangle.Location = base.Parent.PointToScreen(displayRectangle.Location);
                if ((parent.SelectedRibbonTabItem != null) && ((parent.SelectedRibbonTabItem.Panel != null) && ((IKeyTipsControl) parent.SelectedRibbonTabItem.Panel).ShowKeyTips))
                {
                    return false;
                }
            }
            if ((parent == null) || parent.MouseWheelTabScrollEnabled)
            {
                Point mousePosition = Control.MousePosition;
                bool expanded = true;
                if (parent != null)
                {
                    expanded = parent.Expanded;
                }
                bool flag2 = true;
                Form f = base.FindForm();
                if ((f != null) && !BarFunctions.IsFormActive(f))
                {
                    flag2 = false;
                }
                if (flag2 && (displayRectangle.Contains(mousePosition) && (!this.ShowKeyTips && (expanded && (this.Items.Count > 0)))))
                {
                    IntPtr handle = NativeFunctions.WindowFromPoint(new NativeFunctions.POINT(mousePosition));
                    Control control2 = FromChildHandle(handle);
                    control2 ??= FromHandle(handle);
                    if ((control2 is RibbonBar) || ((control2 is RibbonStrip) || ((control2 is RibbonControl) || (control2 is RibbonPanel))))
                    {
                        RibbonTabItem selectedRibbonTabItem = this.SelectedRibbonTabItem;
                        int num = 0;
                        int num2 = this.Items.Count - 1;
                        int num3 = 1;
                        if (wParam.ToInt64() > 0L)
                        {
                            num3 = -1;
                            num2 = 0;
                        }
                        if (selectedRibbonTabItem != null)
                        {
                            num = this.Items.IndexOf(selectedRibbonTabItem) + num3;
                            if ((num3 < 0) && (num < 0))
                            {
                                return false;
                            }
                            if (num == this.Items.Count)
                            {
                                num = 0;
                            }
                            else if (num < 0)
                            {
                                num = this.Items.Count - 1;
                            }
                        }
                        int num4 = num - num3;
                        while (true)
                        {
                            num4 += num3;
                            if ((num4 >= 0) && (num4 <= (this.Items.Count - 1)))
                            {
                                if ((this.Items[num4] is RibbonTabItem) && this.Items[num4].Visible)
                                {
                                    ((RibbonTabItem) this.Items[num4]).Checked = true;
                                    return true;
                                }
                                if (num4 != num2)
                                {
                                    continue;
                                }
                            }
                            break;
                        }
                    }
                }
            }
            return false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            this.InitDefaultStyles();
            base.OnPaint(e);
        }

        protected override void OnPopupItemRightClick(BaseItem item)
        {
            RibbonControl ribbonControl = this.GetRibbonControl();
            if (ribbonControl != null)
            {
                ribbonControl.ShowCustomizeContextMenu(item, false);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.m_CaptionVisible)
            {
                Form form = base.FindForm();
                if (form != null)
                {
                    if ((form.WindowState != FormWindowState.Maximized) && (form.WindowState != FormWindowState.Minimized))
                    {
                        this.m_StripContainer.SystemCaptionItem.RestoreEnabled = false;
                    }
                    else
                    {
                        this.m_StripContainer.SystemCaptionItem.RestoreEnabled = true;
                    }
                }
            }
        }

        internal void OnRibbonBarShowKeyTips(RibbonBar bar)
        {
            this.m_AltFocus ??= true;
            if (!ReferenceEquals(this.m_AltFocusedControl, bar.Parent) && (bar.Parent is RibbonPanel))
            {
                if (this.m_AltFocusedControl != null)
                {
                    this.m_AltFocusedControl.ShowKeyTips = false;
                }
                this.m_AltFocusedControl = bar.Parent as IKeyTipsControl;
                if (this.m_AltFocusedControl != null)
                {
                    this.m_AltFocusedControl.ShowKeyTips = true;
                }
            }
        }

        protected override void OnShowKeyTipsChanged()
        {
            RibbonControl ribbonControl = this.GetRibbonControl();
            if ((ribbonControl != null) && ribbonControl.QatPositionedBelowRibbon)
            {
                ribbonControl.QatToolbar.ShowKeyTips = this.ShowKeyTips;
            }
            base.OnShowKeyTipsChanged();
            if (this.ShowKeyTips && !this.m_AltFocus)
            {
                this.GiveKeyTipsAltFocus();
            }
        }

        protected override bool OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            int num = WinApi.ToInt(wParam);
            if ((num == 0x12) || ((num == 0x79) && !this._IgnoreF10Key))
            {
                bool flag = true;
                if (this.m_AltFocus)
                {
                    if ((num == 0x12) || ((num == 0x79) && !this._IgnoreF10Key))
                    {
                        flag = false;
                    }
                    this.ReleaseAltFocus();
                }
                else if (ReferenceEquals(base.FindForm(), Form.ActiveForm))
                {
                    flag = false;
                    this.ActivateKeyTips();
                }
                if (!flag)
                {
                    return true;
                }
            }
            return base.OnSysKeyUp(hWnd, wParam, lParam);
        }

        protected override bool OnSysMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            if (this.ShowKeyTips || ((this.m_AltFocusedControl != null) && this.m_AltFocusedControl.ShowKeyTips))
            {
                this.ShowKeyTips = false;
                this.ReleaseAltFocus();
            }
            RibbonControl ribbonControl = this.GetRibbonControl();
            if (ribbonControl != null)
            {
                ribbonControl.OnSysMouseDown(hWnd, wParam, lParam);
            }
            return base.OnSysMouseDown(hWnd, wParam, lParam);
        }

        protected override void PaintControlBackground(ItemPaintArgs pa)
        {
            bool flag = false;
            eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
            bool isGlassEnabled = this.IsGlassEnabled;
            RibbonForm ribbonForm = base.FindForm() as RibbonForm;
            if (isGlassEnabled && (ribbonForm != null))
            {
                int num1;
                if (((effectiveStyle != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(effectiveStyle)) || !pa.GlassEnabled)
                {
                    num1 = 1;
                }
                else
                {
                    num1 = 0x1d;
                }
                pa.Graphics.SetClip(new Rectangle(0, 0, base.Width, ribbonForm.GlassHeight - num1), CombineMode.Exclude);
                flag = true;
            }
            if (!isGlassEnabled || ((effectiveStyle != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(effectiveStyle)))
            {
                base.PaintControlBackground(pa);
            }
            else
            {
                ElementStyle backgroundStyle = this.GetBackgroundStyle();
                if (backgroundStyle != null)
                {
                    Rectangle rect = new Rectangle(0, 0x1b, base.Width, base.Height + 8);
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddEllipse(rect);
                        using (PathGradientBrush brush = new PathGradientBrush(path))
                        {
                            brush.CenterColor = backgroundStyle.BackColor;
                            brush.SurroundColors = new Color[] { backgroundStyle.BackColor2 };
                            brush.CenterPoint = new PointF((float) (rect.Width / 2), (float) (rect.Bottom - 14));
                            Blend blend = new Blend();
                            float[] numArray = new float[3];
                            numArray[1] = 0.85f;
                            numArray[2] = 1f;
                            blend.Factors = numArray;
                            float[] numArray2 = new float[3];
                            numArray2[1] = 0.65f;
                            numArray2[2] = 1f;
                            blend.Positions = numArray2;
                            brush.Blend = blend;
                            pa.Graphics.FillPath(brush, path);
                        }
                    }
                }
            }
            if (flag)
            {
                pa.Graphics.ResetClip();
            }
            this.m_QuickToolbarBounds = Rectangle.Empty;
            this.m_CaptionBounds = Rectangle.Empty;
            this.m_SystemCaptionItemBounds = Rectangle.Empty;
            BaseRenderer renderer = this.GetRenderer();
            RibbonControl parent = base.Parent as RibbonControl;
            if ((renderer != null) && (parent != null))
            {
                RibbonControlRendererEventArgs e = new RibbonControlRendererEventArgs(pa.Graphics, base.Parent as RibbonControl, pa.GlassEnabled) {
                    ItemPaintArgs = pa
                };
                renderer.DrawRibbonControlBackground(e);
                if ((parent.BackgroundImage != null) && !this.IsBackstageOpen)
                {
                    Rectangle backgroundImageRect = this.GetBackgroundImageRect(ribbonForm);
                    BarFunctions.PaintBackgroundImage(pa.Graphics, backgroundImageRect, parent.BackgroundImage, parent.BackgroundImagePosition, 0xff);
                }
                if (this.m_CaptionVisible)
                {
                    renderer.DrawQuickAccessToolbarBackground(new RibbonControlRendererEventArgs(pa.Graphics, base.Parent as RibbonControl, pa.GlassEnabled));
                }
            }
            if (this.m_TabGroupsVisible)
            {
                this.PaintTabGroups(pa);
            }
            if ((renderer != null) && this.m_CaptionVisible)
            {
                RibbonControlRendererEventArgs e = new RibbonControlRendererEventArgs(pa.Graphics, base.Parent as RibbonControl, pa.GlassEnabled) {
                    ItemPaintArgs = pa
                };
                renderer.DrawRibbonFormCaptionText(e);
            }
        }

        private void PaintGroup(ItemPaintArgs pa, RibbonTabItemGroup group, Rectangle rect, Rectangle groupBounds)
        {
            if ((!this.m_CaptionVisible || (this.m_QuickToolbarBounds.IsEmpty || !rect.IntersectsWith(this.m_QuickToolbarBounds))) && !this.m_SystemCaptionItemBounds.IntersectsWith(groupBounds))
            {
                eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
                if ((effectiveStyle != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(effectiveStyle))
                {
                    group.DisplayPositions.Add(rect);
                }
                else
                {
                    group.DisplayPositions.Add(new Rectangle(rect.X, rect.Y, rect.Width + 1, rect.Height));
                }
                if (BarFunctions.IsOffice2007Style(effectiveStyle))
                {
                    this.GetRenderer().DrawRibbonTabGroup(new RibbonTabGroupRendererEventArgs(pa.Graphics, group, rect, groupBounds, this.GetDefaultGroupFont(), pa, effectiveStyle));
                }
                else
                {
                    ElementStyleDisplayInfo e = new ElementStyleDisplayInfo(group.Style, pa.Graphics, rect);
                    ElementStyleDisplay.Paint(e);
                    ElementStyleDisplay.PaintText(e, group.GroupTitle, this.GetDefaultGroupFont());
                }
            }
        }

        protected override void PaintKeyTips(Graphics g)
        {
            if (this.ShowKeyTips)
            {
                KeyTipsRendererEventArgs e = new KeyTipsRendererEventArgs(g, Rectangle.Empty, "", this.GetKeyTipFont(), null);
                BaseRenderer renderer = this.GetRenderer();
                this.PaintContainerKeyTips(this.m_StripContainer.RibbonStripContainer, renderer, e);
                if (this.m_CaptionVisible)
                {
                    this.PaintContainerKeyTips(this.m_StripContainer.CaptionContainer, renderer, e);
                }
            }
        }

        internal unsafe void PaintTabGroups(ItemPaintArgs pa)
        {
            if ((this.m_Groups.Count != 0) && !this._TabGroupPaintSuspended)
            {
                RibbonTabItemGroup group = null;
                Rectangle empty = Rectangle.Empty;
                Rectangle groupBounds = Rectangle.Empty;
                int y = 0;
                eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
                if (this.m_CaptionVisible)
                {
                    y = ((effectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(effectiveStyle)) ? (y + 1) : (y + ((!pa.GlassEnabled || (effectiveStyle != eDotNetBarStyle.Windows7)) ? 3 : 4));
                }
                foreach (RibbonTabItemGroup group2 in this.TabGroups)
                {
                    group2.DisplayPositions.Clear();
                }
                foreach (BaseItem item in this.Items)
                {
                    if (!(item is RibbonTabItem))
                    {
                        if (group == null)
                        {
                            continue;
                        }
                        this.PaintGroup(pa, group, empty, groupBounds);
                        continue;
                    }
                    RibbonTabItem item2 = item as RibbonTabItem;
                    if (ReferenceEquals(item2.Group, group))
                    {
                        if (group == null)
                        {
                            empty = Rectangle.Empty;
                            groupBounds = Rectangle.Empty;
                            continue;
                        }
                        if (!item2.Visible)
                        {
                            continue;
                        }
                        Rectangle* rectanglePtr1 = &empty;
                        rectanglePtr1.Width += item2.DisplayRectangle.Right - empty.Right;
                        Rectangle* rectanglePtr2 = &groupBounds;
                        rectanglePtr2.Width += item2.DisplayRectangle.Right - groupBounds.Right;
                        continue;
                    }
                    if (item2.Visible)
                    {
                        if (group != null)
                        {
                            this.PaintGroup(pa, group, empty, groupBounds);
                        }
                        group = item2.Group;
                        if (group != null)
                        {
                            group.DisplayPositions.Clear();
                            empty = new Rectangle(item2.DisplayRectangle.X, y, item2.DisplayRectangle.Width, ((effectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(effectiveStyle)) ? item2.DisplayRectangle.Y : (item2.DisplayRectangle.Y - 4));
                            groupBounds = new Rectangle(item2.DisplayRectangle.X, y, item2.DisplayRectangle.Width, item2.DisplayRectangle.Bottom - (StyleManager.IsMetro(effectiveStyle) ? 1 : this.m_TabGroupHeight));
                        }
                    }
                }
                if (group != null)
                {
                    this.PaintGroup(pa, group, empty, groupBounds);
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) => 
            base.ProcessCmdKey(ref msg, keyData);

        protected override bool ProcessDialogKey(Keys keyData) => 
            base.ProcessDialogKey(keyData);

        protected override bool ProcessMnemonic(char charCode)
        {
            if (this.m_AltFocusedControl == null)
            {
                return ((this.m_AltFocus || ((Control.ModifierKeys & Keys.Alt) == Keys.Alt)) ? base.ProcessMnemonic(charCode) : false);
            }
            if (!this.m_AltFocusedControl.ProcessMnemonicEx(charCode))
            {
                return false;
            }
            this.ReleaseAltFocus();
            return true;
        }

        public override bool ProcessMnemonicEx(char charCode)
        {
            BaseItem item = null;
            if (this.m_CaptionVisible)
            {
                item = this.GetItemForMnemonic(this.m_StripContainer.CaptionContainer, charCode, false, true);
                if ((item != null) && this.ProcessItemMnemonicKey(item))
                {
                    this.ReleaseAltFocus();
                    return true;
                }
            }
            RibbonControl ribbonControl = this.GetRibbonControl();
            if ((ribbonControl != null) && (ribbonControl.QatPositionedBelowRibbon && ribbonControl.QatToolbar.ProcessMnemonicEx(charCode)))
            {
                this.ReleaseAltFocus();
                return true;
            }
            item ??= this.GetItemForMnemonic(base.GetBaseItemContainer(), charCode, true, true);
            if ((item is RibbonTabItem) && item.Visible)
            {
                if (!this.m_AltFocus)
                {
                    this.GiveKeyTipsAltFocus();
                }
                this.ShowKeyTips = false;
                if (!ReferenceEquals(item, this.SelectedRibbonTabItem))
                {
                    item.RaiseClick();
                }
                else if ((this.SelectedRibbonTabItem != null) && ((ribbonControl != null) && (!ribbonControl.Expanded && !ribbonControl.IsPopupMode)))
                {
                    ribbonControl.RibbonTabItemClick(this.SelectedRibbonTabItem);
                }
                if ((this.SelectedRibbonTabItem != null) && this.m_KeyTipsEnabled)
                {
                    if (this.m_AltFocusedControl != null)
                    {
                        this.m_AltFocusedControl.ShowKeyTips = false;
                    }
                    this.m_AltFocusedControl = this.SelectedRibbonTabItem.Panel;
                    if (this.m_AltFocusedControl != null)
                    {
                        this.m_AltFocusedControl.ShowKeyTips = true;
                    }
                }
                return true;
            }
            if ((item != null) && this.ProcessItemMnemonicKey(item))
            {
                this.ShowKeyTips = false;
                if (item is ApplicationButton)
                {
                    ApplicationButton button = (ApplicationButton) item;
                    if (button.BackstageTab != null)
                    {
                        if (this.m_AltFocusedControl != null)
                        {
                            this.m_AltFocusedControl.ShowKeyTips = false;
                        }
                        this.m_AltFocusedControl = button.BackstageTab.TabStrip;
                        this.m_AltFocusedControl.ShowKeyTips ??= true;
                    }
                }
                return true;
            }
            if (this.m_AltFocus && ((this.SelectedRibbonTabItem != null) && (this.SelectedRibbonTabItem.Panel != null)))
            {
                using (IEnumerator enumerator = this.SelectedRibbonTabItem.Panel.Controls.GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        Control current = (Control) enumerator.Current;
                        if ((current is RibbonBar) && (current.Visible && IsMnemonic(charCode, current.Text)))
                        {
                            this.ShowKeyTips = false;
                            ((RibbonBar) current).ShowKeyTips = true;
                            if (this.m_AltFocusedControl != null)
                            {
                                this.m_AltFocusedControl.ShowKeyTips = false;
                            }
                            this.m_AltFocusedControl = (IKeyTipsControl) current;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        protected override void RecalcSize()
        {
            this.InitDefaultStyles();
            base.RecalcSize();
        }

        private void ReleaseAltFocus()
        {
            if (this.m_AltFocus)
            {
                this.ReleaseActiveWindowTimer();
                if (!this.ShowKeyTips && (this.m_AltFocusedControl != null))
                {
                    this.m_AltFocusedControl.ShowKeyTips = false;
                    this.m_AltFocusedControl = null;
                }
                this.ShowKeyTips = false;
            }
            this.m_AltFocus = false;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDefaultGroupFont()
        {
            TypeDescriptor.GetProperties(this)["DefaultGroupFont"].SetValue(this, null);
        }

        internal void ShowMDIChildSystemItems(Form objMdiChild, bool bRecalcLayout)
        {
            this.ClearMDIChildSystemItems(bRecalcLayout);
            if (objMdiChild != null)
            {
                MDISystemItem item = new MDISystemItem("dotnetbarsysmenuitem");
                if (!objMdiChild.ControlBox)
                {
                    item.CloseEnabled = false;
                }
                if (!objMdiChild.MinimizeBox)
                {
                    item.MinimizeEnabled = false;
                }
                if (!objMdiChild.MaximizeBox)
                {
                    item.RestoreEnabled = false;
                }
                item.ItemAlignment = eItemAlignment.Far;
                item.Click += new EventHandler(this.MDISysItemClick);
                this.Items.Add(item);
                if (bRecalcLayout)
                {
                    this.RecalcLayout();
                }
            }
        }

        private void SystemCaptionClick(object sender, EventArgs e)
        {
            FastReport.DevComponents.DotNetBar.SystemCaptionItem item = sender as FastReport.DevComponents.DotNetBar.SystemCaptionItem;
            Form form = base.FindForm();
            if ((form != null) && (item.LastButtonClick == item.MouseDownButton))
            {
                if (item.LastButtonClick == SystemButton.Minimize)
                {
                    NativeFunctions.PostMessage(form.Handle, 0x112, 0xf020, 0);
                }
                else if (item.LastButtonClick == SystemButton.Maximize)
                {
                    NativeFunctions.PostMessage(form.Handle, 0x112, 0xf030, 0);
                }
                else if (item.LastButtonClick == SystemButton.Restore)
                {
                    NativeFunctions.PostMessage(form.Handle, 0x112, 0xf120, 0);
                }
                else if (item.LastButtonClick == SystemButton.Close)
                {
                    NativeFunctions.PostMessage(form.Handle, 0x112, 0xf060, 0);
                }
                else if (item.LastButtonClick == SystemButton.Help)
                {
                    NativeFunctions.PostMessage(form.Handle, 0x112, 0xf180, 0);
                }
            }
        }

        private MouseEventArgs TranslateMouseEventArgs(MouseEventArgs e)
        {
            if (e.Y <= 6)
            {
                Form form = base.FindForm();
                if ((form != null) && ((form.WindowState == FormWindowState.Maximized) && (form is RibbonForm)))
                {
                    if (e.X > 4)
                    {
                        e = (e.X < (base.Width - 6)) ? new MouseEventArgs(e.Button, e.Clicks, e.X, this.CaptionContainerItem.TopInternal + 5, e.Delta) : new MouseEventArgs(e.Button, e.Clicks, this.SystemCaptionItem.DisplayRectangle.Right - 4, this.SystemCaptionItem.DisplayRectangle.Top + 4, e.Delta);
                    }
                    else
                    {
                        BaseItem applicationButton = this.GetApplicationButton();
                        if (applicationButton != null)
                        {
                            e = new MouseEventArgs(e.Button, e.Clicks, applicationButton.LeftInternal + 1, applicationButton.TopInternal + 1, e.Delta);
                        }
                    }
                }
            }
            return e;
        }

        protected override void WndProc(ref Message m)
        {
            Point point;
            eDotNetBarStyle style;
            if (m.Msg != 0x84)
            {
                goto TR_0004;
            }
            else
            {
                int x = WinApi.LOWORD(m.LParam);
                point = base.PointToClient(new Point(x, WinApi.HIWORD(m.LParam)));
                if (!this.IsGlassEnabled || !this.CaptionVisible)
                {
                    if (this.CaptionVisible && !this.IsMaximized)
                    {
                        Rectangle rectangle3 = new Rectangle(0, 0, base.Width, 4);
                        if (rectangle3.Contains(point))
                        {
                            m.Result = new IntPtr(-1);
                            return;
                        }
                    }
                    goto TR_000C;
                }
                else
                {
                    Rectangle rectangle = new Rectangle(base.Width - (SystemInformation.CaptionButtonSize.Width * 3), 0, SystemInformation.CaptionButtonSize.Width * 3, SystemInformation.CaptionButtonSize.Height + 6);
                    if (rectangle.Contains(point))
                    {
                        m.Result = new IntPtr(-1);
                        return;
                    }
                    rectangle = new Rectangle(0, 0, base.Width, 4);
                    if (rectangle.Contains(point))
                    {
                        m.Result = new IntPtr(-1);
                        return;
                    }
                    if (BarFunctions.IsWindows7 && this.IsMaximized)
                    {
                        Rectangle[] captionTextBounds = this.m_CaptionTextBounds;
                        if (captionTextBounds != null)
                        {
                            Rectangle[] rectangleArray2 = captionTextBounds;
                            int index = 0;
                            while (true)
                            {
                                if (index >= rectangleArray2.Length)
                                {
                                    break;
                                }
                                Rectangle rectangle2 = rectangleArray2[index];
                                if (!rectangle2.Contains(point))
                                {
                                    index++;
                                    continue;
                                }
                                m.Result = new IntPtr(-1);
                                return;
                            }
                        }
                    }
                    goto TR_000C;
                }
            }
            return;
        TR_0004:
            base.WndProc(ref m);
            return;
        TR_000C:
            style = this.EffectiveStyle;
            if (((this.m_CaptionVisible && ((style == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(style))) && (((point.X < 0x1c) && (this.RightToLeft == RightToLeft.No)) || ((point.X > (base.Width - 0x1c)) && (this.RightToLeft == RightToLeft.Yes)))) && (point.Y < 0x1c))
            {
                m.Result = new IntPtr(-1);
            }
            else if (((this.m_CaptionVisible && (style == eDotNetBarStyle.Windows7)) && (((point.X < 0x1c) && (this.RightToLeft == RightToLeft.No)) || ((point.X > (base.Width - 0x1c)) && (this.RightToLeft == RightToLeft.Yes)))) && (point.Y < 0x1c))
            {
                m.Result = new IntPtr(-1);
            }
            else
            {
                goto TR_0004;
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CanSupportGlass
        {
            get => 
                this.m_CanSupportGlass;
            set => 
                this.m_CanSupportGlass = value;
        }

        internal override bool IsGlassEnabled
        {
            get
            {
                bool isGlassEnabled = base.IsGlassEnabled;
                if (!this.m_CanSupportGlass || !isGlassEnabled)
                {
                    return false;
                }
                Form form = base.FindForm();
                return (!(form is OfficeForm) ? (!(form is RibbonForm) ? isGlassEnabled : ((RibbonForm) form).IsGlassEnabled) : false);
            }
        }

        [Browsable(true), Description("Indicates text displayed on Ribbon Title instead of the Form.Text property."), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), EditorBrowsable(EditorBrowsableState.Always), Category("Appearance")]
        public string TitleText
        {
            get => 
                this.m_TitleText;
            set
            {
                value ??= "";
                this.m_TitleText = value;
                this.m_TitleTextMarkup = null;
                if (MarkupParser.IsMarkup(ref this.m_TitleText))
                {
                    this.m_TitleTextMarkup = MarkupParser.Parse(this.m_TitleText);
                    if (this.m_TitleTextMarkup != null)
                    {
                        this.m_TitleTextMarkup.HyperLinkClick += new EventHandler(this.InternalTitleTextMarkupLinkClick);
                    }
                    this.TitleTextMarkupLastArrangeBounds = Rectangle.Empty;
                    base.Invalidate();
                }
            }
        }

        internal BodyElement TitleTextMarkupBody =>
            this.m_TitleTextMarkup;

        [DefaultValue(true), Description("Indicates whether KeyTips functionality is enabled."), Browsable(true), Category("Behavior")]
        public bool KeyTipsEnabled
        {
            get => 
                this.m_KeyTipsEnabled;
            set => 
                this.m_KeyTipsEnabled = value;
        }

        [Browsable(true), DefaultValue(true), Description("Indicates whether control can be customized. Caption must be visible for customization to be fully enabled."), Category("Customization")]
        public bool CanCustomize
        {
            get => 
                this.m_CanCustomize;
            set => 
                this.m_CanCustomize = value;
        }

        [Browsable(true), Description("Indicates explicit height of the caption provided by control"), DefaultValue(0), Category("Appearance")]
        public int CaptionHeight
        {
            get => 
                this.m_CaptionHeight;
            set
            {
                this.m_CaptionHeight = value;
                this.m_StripContainer.NeedRecalcSize = true;
            }
        }

        internal bool HasVisibleTabs
        {
            get
            {
                bool flag;
                using (IEnumerator enumerator = this.Items.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            BaseItem current = (BaseItem) enumerator.Current;
                            if (!current.Visible)
                            {
                                continue;
                            }
                            flag = true;
                        }
                        else
                        {
                            return false;
                        }
                        break;
                    }
                }
                return flag;
            }
        }

        internal Rectangle[] CaptionTextBounds
        {
            get => 
                this.m_CaptionTextBounds;
            set => 
                this.m_CaptionTextBounds = value;
        }

        internal Rectangle CaptionBounds
        {
            get => 
                this.m_CaptionBounds;
            set => 
                this.m_CaptionBounds = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Rectangle QuickToolbarBounds
        {
            get => 
                this.m_QuickToolbarBounds;
            set => 
                this.m_QuickToolbarBounds = value;
        }

        internal Rectangle SystemCaptionItemBounds
        {
            get => 
                this.m_SystemCaptionItemBounds;
            set => 
                this.m_SystemCaptionItemBounds = value;
        }

        internal FastReport.DevComponents.DotNetBar.SystemCaptionItem SystemCaptionItem =>
            this.m_StripContainer.SystemCaptionItem;

        [Description("Indicates whether custom caption line provided by the control is visible."), Browsable(true), DefaultValue(false), Category("Appearance")]
        public bool CaptionVisible
        {
            get => 
                this.m_CaptionVisible;
            set
            {
                this.m_CaptionVisible = value;
                this.OnCaptionVisibleChanged();
            }
        }

        [Browsable(true), Description(""), DefaultValue((string) null), Category("Appearance")]
        public Font CaptionFont
        {
            get => 
                this.m_CaptionFont;
            set
            {
                this.m_CaptionFont = value;
                this.m_StripContainer.NeedRecalcSize = true;
                base.Invalidate();
            }
        }

        [Browsable(true), Category("Layout"), Description("Indicates indent of the ribbon strip."), DefaultValue(0x2e)]
        public int RibbonStripIndent
        {
            get => 
                this.m_RibbonStripIndent;
            set
            {
                this.m_RibbonStripIndent = value;
                this.RecalcLayout();
            }
        }

        [Description("Indicates height in pixels of tab group line that is displayed above the RibbonTabItem objects that have group assigned."), Browsable(true), DevCoBrowsable(true), DefaultValue(14), Category("Tab Groups")]
        public int TabGroupHeight
        {
            get => 
                this.m_TabGroupHeight;
            set
            {
                this.m_TabGroupHeight = value;
                this.m_StripContainer.NeedRecalcSize = true;
                if (base.DesignMode)
                {
                    this.RecalcLayout();
                }
            }
        }

        [Browsable(true), Description("Indicates height in pixels of tab group line that is displayed above the RibbonTabItem objects that have group assigned."), DevCoBrowsable(true), DefaultValue(false), Category("Tab Groups")]
        public bool TabGroupsVisible
        {
            get => 
                this.m_TabGroupsVisible;
            set
            {
                this.m_TabGroupsVisible = value;
                this.m_StripContainer.NeedRecalcSize = true;
                if (base.DesignMode)
                {
                    this.RecalcLayout();
                }
            }
        }

        [DevCoBrowsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.RibbonTabItemGroupCollectionEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Tab Groups"), Browsable(true)]
        public RibbonTabItemGroupCollection TabGroups =>
            this.m_Groups;

        internal eDotNetBarStyle EffectiveStyle =>
            this.m_StripContainer.EffectiveStyle;

        [Description("Specifies the visual style of the control."), Browsable(true), DevCoBrowsable(true), Category("Appearance"), DefaultValue(2)]
        public eDotNetBarStyle Style
        {
            get => 
                this.m_StripContainer.Style;
            set
            {
                base.ColorScheme.Style = value;
                this.m_StripContainer.Style = value;
                base.Invalidate();
                this.RecalcLayout();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection Items =>
            this.m_StripContainer.RibbonStripContainer.SubItems;

        [Browsable(false)]
        public RibbonTabItem SelectedRibbonTabItem
        {
            get
            {
                RibbonTabItem item2;
                using (IEnumerator enumerator = this.Items.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            BaseItem current = (BaseItem) enumerator.Current;
                            if (!(current is RibbonTabItem) || !((RibbonTabItem) current).Checked)
                            {
                                continue;
                            }
                            item2 = (RibbonTabItem) current;
                        }
                        else
                        {
                            return null;
                        }
                        break;
                    }
                }
                return item2;
            }
        }

        internal bool IsMaximized
        {
            get
            {
                Form form = base.FindForm();
                return ((form != null) && (form.WindowState == FormWindowState.Maximized));
            }
        }

        internal bool TabGroupPaintSuspended
        {
            get => 
                this._TabGroupPaintSuspended;
            set
            {
                if (this._TabGroupPaintSuspended != value)
                {
                    this._TabGroupPaintSuspended = value;
                    base.Invalidate();
                    Form form = base.FindForm();
                    if (form != null)
                    {
                        form.Invalidate();
                    }
                }
            }
        }

        [Browsable(true), DevCoBrowsable(true), Category("Tab Groups"), DefaultValue((string) null)]
        public Font DefaultGroupFont
        {
            get => 
                this.m_DefaultGroupFont;
            set
            {
                this.m_DefaultGroupFont = value;
                if (base.DesignMode)
                {
                    this.Refresh();
                }
            }
        }

        internal bool AutoExpand
        {
            get => 
                this.m_AutoExpand;
            set => 
                this.m_AutoExpand = value;
        }

        internal bool AutoKeyboardExpand
        {
            get => 
                this.m_AutoKeyboardExpand;
            set => 
                this.m_AutoKeyboardExpand = value;
        }

        [DefaultValue(false), Browsable(false)]
        public bool IgnoreF10Key
        {
            get => 
                this._IgnoreF10Key;
            set => 
                this._IgnoreF10Key = value;
        }

        internal bool IsBackstageOpen
        {
            get
            {
                ApplicationButton applicationButton = this.GetApplicationButton() as ApplicationButton;
                return ((applicationButton != null) && ((applicationButton.BackstageTab != null) && (applicationButton.Expanded && applicationButton.BackstageTabEnabled)));
            }
        }

        [Browsable(false)]
        public bool IsInKeyTipsMode =>
            this.m_AltFocus | this.ShowKeyTips;

        internal bool MouseDownOnCaption =>
            this.m_MouseDownOnCaption;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection QuickToolbarItems =>
            this.m_StripContainer.CaptionContainer.SubItems;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public GenericItemContainer CaptionContainerItem =>
            this.m_StripContainer.CaptionContainer;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public GenericItemContainer StripContainerItem =>
            this.m_StripContainer.RibbonStripContainer;
    }
}

