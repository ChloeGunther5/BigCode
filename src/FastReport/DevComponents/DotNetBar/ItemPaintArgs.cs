namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Windows.Forms;

    public class ItemPaintArgs
    {
        public System.Drawing.Graphics Graphics;
        public ColorScheme Colors;
        public Control ContainerControl;
        public eTextFormat ButtonStringFormat;
        public bool IsOnMenu;
        public bool IsOnPopupBar;
        public bool IsOnMenuBar;
        public bool IsOnRibbonBar;
        public bool IsOnNavigationBar;
        public System.Drawing.Font Font;
        public IOwner Owner;
        public bool RightToLeft;
        private FastReport.DevComponents.DotNetBar.ThemeWindow m_ThemeWindow;
        private FastReport.DevComponents.DotNetBar.ThemeRebar m_ThemeRebar;
        private FastReport.DevComponents.DotNetBar.ThemeToolbar m_ThemeToolbar;
        private FastReport.DevComponents.DotNetBar.ThemeHeader m_ThemeHeader;
        private FastReport.DevComponents.DotNetBar.ThemeScrollBar m_ThemeScrollBar;
        private FastReport.DevComponents.DotNetBar.ThemeExplorerBar m_ThemeExplorerBar;
        private FastReport.DevComponents.DotNetBar.ThemeProgress m_ThemeProgress;
        private FastReport.DevComponents.DotNetBar.ThemeButton m_ThemeButton;
        public bool DesignerSelection;
        public bool GlassEnabled;
        private BaseRenderer m_Renderer;
        public FastReport.DevComponents.DotNetBar.ButtonItemRendererEventArgs ButtonItemRendererEventArgs = new FastReport.DevComponents.DotNetBar.ButtonItemRendererEventArgs();
        public Rectangle ClipRectangle = Rectangle.Empty;
        public bool ControlExpanded = true;
        internal bool CachedPaint;
        internal bool IsDefaultButton;
        public bool IsFlatOffice2007Representation;
        public System.Windows.Forms.PaintEventArgs PaintEventArgs;
        internal bool AnimationEnabled;
        internal List<AnimationRequest> AnimationRequests;
        public bool DragInProgress;
        public object ContextData;
        public object ContextData2;

        public ItemPaintArgs(IOwner owner, Control control, System.Drawing.Graphics g, ColorScheme scheme)
        {
            this.Graphics = g;
            this.Colors = scheme;
            this.ContainerControl = control;
            this.Owner = owner;
            switch (control)
            {
                case (null):
                    break;

                default:
                    this.RightToLeft = control.RightToLeft == System.Windows.Forms.RightToLeft.Yes;
                    break;
            }
            if ((control is MenuPanel) || (this.ContainerControl is ItemsListBox))
            {
                this.IsOnMenu = true;
            }
            else if ((control is Bar) && ((Bar) control).MenuBar)
            {
                this.IsOnMenuBar = true;
            }
            else if ((control is Bar) && (((Bar) control).BarState == eBarState.Popup))
            {
                this.IsOnPopupBar = true;
            }
            else if (control is RibbonBar)
            {
                this.IsOnRibbonBar = true;
            }
            else if (control is NavigationBar)
            {
                this.IsOnNavigationBar = true;
            }
            if (control != null)
            {
                this.Font = control.Font;
            }
            this.CreateStringFormat();
        }

        private void CreateStringFormat()
        {
            eTextFormat format = eTextFormat.Default;
            if ((this.ContainerControl is ItemControl) && ((this.Owner == null) || !this.Owner.AlwaysDisplayKeyAccelerators))
            {
                format |= eTextFormat.HidePrefix;
            }
            else if ((((this.Owner == null) || !this.Owner.AlwaysDisplayKeyAccelerators) && !NativeFunctions.ShowKeyboardCues) && !this.IsOnMenu)
            {
                Bar containerControl = this.ContainerControl as Bar;
                if ((((this.ContainerControl == null) || !this.ContainerControl.Focused) && (((containerControl == null) || !containerControl.MenuFocus) && ((containerControl == null) || !containerControl.AlwaysDisplayKeyAccelerators))) && !(this.ContainerControl is NavigationBar))
                {
                    format |= eTextFormat.HidePrefix;
                }
            }
            format = !(this.ContainerControl is RibbonBar) ? (format | (eTextFormat.SingleLine | eTextFormat.VerticalCenter)) : (format | eTextFormat.VerticalCenter);
            if (!TextDrawing.UseTextRenderer)
            {
                format |= eTextFormat.EndEllipsis;
            }
            this.ButtonStringFormat = format;
        }

        internal BaseRenderer Renderer
        {
            get => 
                this.m_Renderer;
            set => 
                this.m_Renderer = value;
        }

        internal FastReport.DevComponents.DotNetBar.ThemeWindow ThemeWindow
        {
            get
            {
                if (this.m_ThemeWindow == null)
                {
                    if (this.ContainerControl is Bar)
                    {
                        this.m_ThemeWindow = ((Bar) this.ContainerControl).ThemeWindow;
                    }
                    else if (this.ContainerControl is IThemeCache)
                    {
                        this.m_ThemeWindow = ((IThemeCache) this.ContainerControl).ThemeWindow;
                    }
                }
                return this.m_ThemeWindow;
            }
        }

        internal FastReport.DevComponents.DotNetBar.ThemeRebar ThemeRebar
        {
            get
            {
                if (this.m_ThemeRebar == null)
                {
                    if (this.ContainerControl is Bar)
                    {
                        this.m_ThemeRebar = ((Bar) this.ContainerControl).ThemeRebar;
                    }
                    else if (this.ContainerControl is IThemeCache)
                    {
                        this.m_ThemeRebar = ((IThemeCache) this.ContainerControl).ThemeRebar;
                    }
                }
                return this.m_ThemeRebar;
            }
        }

        internal FastReport.DevComponents.DotNetBar.ThemeToolbar ThemeToolbar
        {
            get
            {
                if (this.m_ThemeToolbar == null)
                {
                    if (this.ContainerControl is Bar)
                    {
                        this.m_ThemeToolbar = ((Bar) this.ContainerControl).ThemeToolbar;
                    }
                    else if (this.ContainerControl is IThemeCache)
                    {
                        this.m_ThemeToolbar = ((IThemeCache) this.ContainerControl).ThemeToolbar;
                    }
                }
                return this.m_ThemeToolbar;
            }
        }

        internal FastReport.DevComponents.DotNetBar.ThemeHeader ThemeHeader
        {
            get
            {
                if (this.m_ThemeHeader == null)
                {
                    if (this.ContainerControl is Bar)
                    {
                        this.m_ThemeHeader = ((Bar) this.ContainerControl).ThemeHeader;
                    }
                    else if (this.ContainerControl is IThemeCache)
                    {
                        this.m_ThemeHeader = ((IThemeCache) this.ContainerControl).ThemeHeader;
                    }
                }
                return this.m_ThemeHeader;
            }
        }

        internal FastReport.DevComponents.DotNetBar.ThemeScrollBar ThemeScrollBar
        {
            get
            {
                if (this.m_ThemeScrollBar == null)
                {
                    if (this.ContainerControl is Bar)
                    {
                        this.m_ThemeScrollBar = ((Bar) this.ContainerControl).ThemeScrollBar;
                    }
                    else if (this.ContainerControl is IThemeCache)
                    {
                        this.m_ThemeScrollBar = ((IThemeCache) this.ContainerControl).ThemeScrollBar;
                    }
                }
                return this.m_ThemeScrollBar;
            }
        }

        internal FastReport.DevComponents.DotNetBar.ThemeExplorerBar ThemeExplorerBar
        {
            get
            {
                if ((this.m_ThemeExplorerBar == null) && (this.ContainerControl is IThemeCache))
                {
                    this.m_ThemeExplorerBar = ((IThemeCache) this.ContainerControl).ThemeExplorerBar;
                }
                return this.m_ThemeExplorerBar;
            }
        }

        internal FastReport.DevComponents.DotNetBar.ThemeProgress ThemeProgress
        {
            get
            {
                if (this.m_ThemeProgress == null)
                {
                    if (this.ContainerControl is Bar)
                    {
                        this.m_ThemeProgress = ((Bar) this.ContainerControl).ThemeProgress;
                    }
                    else if (this.ContainerControl is IThemeCache)
                    {
                        this.m_ThemeProgress = ((IThemeCache) this.ContainerControl).ThemeProgress;
                    }
                }
                return this.m_ThemeProgress;
            }
        }

        internal FastReport.DevComponents.DotNetBar.ThemeButton ThemeButton
        {
            get
            {
                if ((this.m_ThemeButton == null) && (this.ContainerControl is IThemeCache))
                {
                    this.m_ThemeButton = ((IThemeCache) this.ContainerControl).ThemeButton;
                }
                return this.m_ThemeButton;
            }
        }
    }
}

