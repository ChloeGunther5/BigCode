namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    public class SuperTabCloseBox : BaseItem
    {
        private SuperTabControlBox _ControlBox;
        private Size _ItemSize = new Size(0x10, 0x10);
        private bool _IsMouseOver;
        private bool _IsMouseDown;

        public SuperTabCloseBox(SuperTabControlBox controlBox)
        {
            this._ControlBox = controlBox;
            this.Visible = false;
        }

        public override BaseItem Copy()
        {
            SuperTabCloseBox objCopy = new SuperTabCloseBox(this._ControlBox);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            SuperTabCloseBox objCopy = copy as SuperTabCloseBox;
            base.CopyToItem(objCopy);
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            base.InternalMouseDown(objArg);
            if (!this.DesignMode && (objArg.Button == MouseButtons.Left))
            {
                this._IsMouseDown = true;
            }
            this.Refresh();
        }

        public override void InternalMouseEnter()
        {
            base.InternalMouseEnter();
            this._IsMouseOver = true;
            this.Refresh();
        }

        public override void InternalMouseLeave()
        {
            base.InternalMouseLeave();
            this._IsMouseOver = false;
            this.Refresh();
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            base.InternalMouseUp(objArg);
            this._IsMouseDown = false;
            if (this._IsMouseOver)
            {
                SuperTabItem selectedTab = this._ControlBox.TabDisplay.SelectedTab;
                if (selectedTab != null)
                {
                    selectedTab.Close();
                }
            }
            this.Refresh();
        }

        private void MyRefresh()
        {
            if (this._ControlBox.TabDisplay != null)
            {
                SuperTabStripItem tabStripItem = this._ControlBox.TabDisplay.TabStripItem;
                if (tabStripItem != null)
                {
                    this._ControlBox.NeedRecalcSize = true;
                    this._ControlBox.RecalcSize();
                    tabStripItem.NeedRecalcSize = true;
                    tabStripItem.Refresh();
                }
            }
        }

        public override unsafe void Paint(ItemPaintArgs p)
        {
            Graphics g = p.Graphics;
            using (SuperTabColorTable table = this._ControlBox.TabDisplay.GetColorTable())
            {
                Color image = table.ControlBoxDefault.Image;
                if (this._IsMouseOver)
                {
                    Rectangle bounds = this.Bounds;
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.Width--;
                    Rectangle* rectanglePtr2 = &bounds;
                    rectanglePtr2.Height--;
                    if (this._IsMouseDown && this._IsMouseOver)
                    {
                        image = table.ControlBoxPressed.Image;
                        using (Brush brush = new SolidBrush(table.ControlBoxPressed.Background))
                        {
                            g.FillRectangle(brush, bounds);
                        }
                        using (Pen pen = new Pen(table.ControlBoxPressed.Border))
                        {
                            g.DrawRectangle(pen, bounds);
                        }
                    }
                    else
                    {
                        image = table.ControlBoxMouseOver.Image;
                        using (Brush brush2 = new SolidBrush(table.ControlBoxMouseOver.Background))
                        {
                            g.FillRectangle(brush2, bounds);
                        }
                        using (Pen pen2 = new Pen(table.ControlBoxMouseOver.Border))
                        {
                            g.DrawRectangle(pen2, bounds);
                        }
                    }
                }
                g.DrawImageUnscaled(this._ControlBox.TabDisplay.GetCloseButton(g, image), this.Bounds);
            }
        }

        public override void RecalcSize()
        {
            base.RecalcSize();
            this.WidthInternal = this._ItemSize.Width;
            this.HeightInternal = this._ItemSize.Height;
        }

        [Browsable(false)]
        public override bool BeginGroup
        {
            get => 
                base.BeginGroup;
            set => 
                base.BeginGroup = value;
        }

        [Browsable(false)]
        public override bool AutoCollapseOnClick
        {
            get => 
                base.AutoCollapseOnClick;
            set => 
                base.AutoCollapseOnClick = value;
        }

        [Browsable(false)]
        public override bool CanCustomize
        {
            get => 
                base.CanCustomize;
            set => 
                base.CanCustomize = value;
        }

        [Browsable(false)]
        public override string Category
        {
            get => 
                base.Category;
            set => 
                base.Category = value;
        }

        [Browsable(false)]
        public override bool ClickAutoRepeat
        {
            get => 
                base.ClickAutoRepeat;
            set => 
                base.ClickAutoRepeat = value;
        }

        [Browsable(false)]
        public override int ClickRepeatInterval
        {
            get => 
                base.ClickRepeatInterval;
            set => 
                base.ClickRepeatInterval = value;
        }

        [Browsable(false)]
        public override System.Windows.Forms.Cursor Cursor
        {
            get => 
                base.Cursor;
            set => 
                base.Cursor = value;
        }

        [Browsable(false)]
        public override bool Enabled
        {
            get => 
                base.Enabled;
            set => 
                base.Enabled = value;
        }

        [Browsable(false)]
        public override bool Stretch
        {
            get => 
                base.Stretch;
            set => 
                base.Stretch = value;
        }

        [Browsable(false)]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [Browsable(false)]
        public override bool ThemeAware
        {
            get => 
                base.ThemeAware;
            set => 
                base.ThemeAware = value;
        }

        [Browsable(false)]
        public override string Tooltip
        {
            get => 
                base.Tooltip;
            set => 
                base.Tooltip = value;
        }

        [Browsable(false)]
        public override eItemAlignment ItemAlignment
        {
            get => 
                base.ItemAlignment;
            set => 
                base.ItemAlignment = value;
        }

        [Browsable(false)]
        public override string KeyTips
        {
            get => 
                base.KeyTips;
            set => 
                base.KeyTips = value;
        }

        [Browsable(false)]
        public override ShortcutsCollection Shortcuts
        {
            get => 
                base.Shortcuts;
            set => 
                base.Shortcuts = value;
        }

        [Browsable(false)]
        public override string Description
        {
            get => 
                base.Description;
            set => 
                base.Description = value;
        }

        [Browsable(false)]
        public override bool GlobalItem
        {
            get => 
                base.GlobalItem;
            set => 
                base.GlobalItem = value;
        }

        [Browsable(false)]
        public override bool ShowSubItems
        {
            get => 
                base.ShowSubItems;
            set => 
                base.ShowSubItems = value;
        }

        [Browsable(false)]
        public override string GlobalName
        {
            get => 
                base.GlobalName;
            set => 
                base.GlobalName = value;
        }

        [Browsable(false)]
        public override FastReport.DevComponents.DotNetBar.Command Command
        {
            get => 
                base.Command;
            set => 
                base.Command = value;
        }

        [Browsable(false)]
        public override object CommandParameter
        {
            get => 
                base.CommandParameter;
            set => 
                base.CommandParameter = value;
        }

        [Category("Behavior"), Browsable(true), DefaultValue(false), Description("Indicates CloseBox Visible state.")]
        public override bool Visible
        {
            get => 
                base.Visible;
            set
            {
                if (base.Visible != value)
                {
                    base.Visible = value;
                    this.MyRefresh();
                }
            }
        }

        internal bool IsMouseDown =>
            this._IsMouseDown;

        internal bool IsMouseOver =>
            this._IsMouseOver;
    }
}

