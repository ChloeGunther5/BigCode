namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    public class VisualButtonBase : VisualItem
    {
        private bool _ClickAutoRepeat;
        private Timer _ClickTimer;
        private int _ClickRepeatInterval = 300;
        private bool _RenderDefaultBackground = true;
        private eShortcut _Shortcut;
        private string _Tooltip = "";
        private FastReport.DevComponents.DotNetBar.ToolTip _TooltipWnd;

        private void ClickTimerTick(object sender, EventArgs e)
        {
            this.ProcessClick();
            this.OnClickAutoRepeat();
        }

        private void DisposeAutoClickTimer()
        {
            if (this._ClickTimer != null)
            {
                Timer timer = this._ClickTimer;
                this._ClickTimer = null;
                timer.Stop();
                timer.Tick -= new EventHandler(this.ClickTimerTick);
                timer.Dispose();
            }
        }

        private void HideTooltip()
        {
            if (this._TooltipWnd != null)
            {
                try
                {
                    if (this._TooltipWnd != null)
                    {
                        this._TooltipWnd.Hide();
                        this._TooltipWnd.Dispose();
                        this._TooltipWnd = null;
                        this.ResetHover();
                    }
                }
                catch
                {
                }
            }
        }

        protected virtual void OnClickAutoRepeat()
        {
        }

        protected override bool OnCmdKey(ref Message msg, Keys keyData)
        {
            if ((this._Shortcut == eShortcut.None) || (keyData != ((Keys) ((int) this._Shortcut))))
            {
                return base.OnCmdKey(ref msg, keyData);
            }
            this.OnClick(new KeyEventArgs(keyData));
            return true;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if ((e.Button == MouseButtons.Left) && (this.GetIsEnabled() && this._ClickAutoRepeat))
            {
                this._ClickTimer ??= new Timer();
                this._ClickTimer.Interval = this.ClickRepeatInterval;
                this._ClickTimer.Tick += new EventHandler(this.ClickTimerTick);
                this._ClickTimer.Start();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseHover(EventArgs e)
        {
            this.ShowTooltip();
            base.OnMouseHover(e);
        }

        protected override void OnMouseLeave()
        {
            this.HideTooltip();
            this.DisposeAutoClickTimer();
            base.OnMouseLeave();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            this.DisposeAutoClickTimer();
            base.OnMouseUp(e);
        }

        private void ShowTooltip()
        {
            if (!string.IsNullOrEmpty(this._Tooltip))
            {
                this._TooltipWnd ??= new FastReport.DevComponents.DotNetBar.ToolTip();
                this._TooltipWnd.Style = StyleManager.GetEffectiveStyle();
                this._TooltipWnd.Text = this._Tooltip;
                this._TooltipWnd.ShowToolTip();
            }
        }

        [DefaultValue(false)]
        public bool ClickAutoRepeat
        {
            get => 
                this._ClickAutoRepeat;
            set => 
                this._ClickAutoRepeat = value;
        }

        [DefaultValue(300), Description("Gets or sets the auto-repeat interval for the click event when mouse button is kept pressed over the item."), Category("Behavior"), Browsable(true)]
        public virtual int ClickRepeatInterval
        {
            get => 
                this._ClickRepeatInterval;
            set => 
                this._ClickRepeatInterval = value;
        }

        public bool RenderDefaultBackground
        {
            get => 
                this._RenderDefaultBackground;
            set
            {
                if (this._RenderDefaultBackground != value)
                {
                    this._RenderDefaultBackground = value;
                    this.InvalidateRender();
                }
            }
        }

        [Description("Indicates shortcut key which when pressed triggers button click event or its default function."), DefaultValue(0)]
        public eShortcut Shortcut
        {
            get => 
                this._Shortcut;
            set => 
                this._Shortcut = value;
        }

        public string Tooltip
        {
            get => 
                this._Tooltip;
            set => 
                this._Tooltip = value;
        }
    }
}

