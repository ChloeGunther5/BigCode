namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;

    [DesignTimeVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.CrumbBarItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class CrumbBarItem : ButtonItem
    {
        private bool _IsSelected;

        protected internal override void OnAfterItemRemoved(BaseItem objItem)
        {
            if ((objItem is CrumbBarItem) && ((CrumbBarItem) objItem).IsSelected)
            {
                CrumbBar owner = base.GetOwner() as CrumbBar;
                if (owner != null)
                {
                    owner.SetSelectedItem(this, eEventSource.Code);
                }
            }
            base.OnAfterItemRemoved(objItem);
        }

        protected override void OnClick()
        {
            this.Select(eEventSource.Mouse);
            base.OnClick();
        }

        public override void OnImageChanged()
        {
            base.OnImageChanged();
            CrumbBar owner = base.GetOwner() as CrumbBar;
            if ((owner != null) && ReferenceEquals(owner.SelectedItem, this))
            {
                owner.RefreshView();
            }
        }

        protected override void OnParentChanged()
        {
            CrumbBar owner = base.GetOwner() as CrumbBar;
            if ((owner != null) && (ReferenceEquals(owner.SelectedItem, this) || owner.GetIsInSelectedPath(this)))
            {
                owner.SetSelectedItem(owner.SelectedItem, eEventSource.Code);
            }
            base.OnParentChanged();
        }

        private void Select(eEventSource source)
        {
            CrumbBar owner = base.GetOwner() as CrumbBar;
            if (owner != null)
            {
                owner.SetSelectedItem(this, source);
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool ShowSubItems
        {
            get => 
                false;
            set => 
                base.ShowSubItems = value;
        }

        [Browsable(false)]
        public bool IsSelected
        {
            get => 
                this._IsSelected;
            internal set
            {
                this._IsSelected = value;
                if (this._IsSelected)
                {
                    this.FontBold = true;
                }
                else
                {
                    this.FontBold = false;
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Editor("FastReport.DevComponents.DotNetBar.Design.CrumbBarItemCollectionEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(false)]
        public override SubItemsCollection SubItems =>
            base.SubItems;

        [Browsable(false)]
        public string FullPath
        {
            get
            {
                CrumbBar owner = base.GetOwner() as CrumbBar;
                return ((owner != null) ? CrumbBar.GetFullPath(this, owner.PathSeparator) : "");
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override string AlternateShortCutText
        {
            get => 
                base.AlternateShortCutText;
            set => 
                base.AlternateShortCutText = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool AutoCheckOnClick
        {
            get => 
                base.AutoCheckOnClick;
            set => 
                base.AutoCheckOnClick = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override bool AutoCollapseOnClick
        {
            get => 
                base.AutoCollapseOnClick;
            set => 
                base.AutoCollapseOnClick = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool AutoExpandOnClick
        {
            get => 
                base.AutoExpandOnClick;
            set => 
                base.AutoExpandOnClick = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override bool BeginGroup
        {
            get => 
                base.BeginGroup;
            set => 
                base.BeginGroup = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override eButtonStyle ButtonStyle
        {
            get => 
                base.ButtonStyle;
            set => 
                base.ButtonStyle = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool CanCustomize
        {
            get => 
                base.CanCustomize;
            set => 
                base.CanCustomize = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override string Category
        {
            get => 
                base.Category;
            set => 
                base.Category = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool Checked
        {
            get => 
                base.Checked;
            set => 
                base.Checked = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool ClickAutoRepeat
        {
            get => 
                base.ClickAutoRepeat;
            set => 
                base.ClickAutoRepeat = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override int ClickRepeatInterval
        {
            get => 
                base.ClickRepeatInterval;
            set => 
                base.ClickRepeatInterval = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override eButtonColor ColorTable
        {
            get => 
                base.ColorTable;
            set => 
                base.ColorTable = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override string CustomColorName
        {
            get => 
                base.CustomColorName;
            set => 
                base.CustomColorName = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Description
        {
            get => 
                base.Description;
            set => 
                base.Description = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool FontBold
        {
            get => 
                base.FontBold;
            set => 
                base.FontBold = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool FontItalic
        {
            get => 
                base.FontItalic;
            set => 
                base.FontItalic = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool FontUnderline
        {
            get => 
                base.FontUnderline;
            set => 
                base.FontUnderline = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool GlobalItem
        {
            get => 
                base.GlobalItem;
            set => 
                base.GlobalItem = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override string GlobalName
        {
            get => 
                base.GlobalName;
            set => 
                base.GlobalName = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool HotFontBold
        {
            get => 
                base.HotFontBold;
            set => 
                base.HotFontBold = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool HotFontUnderline
        {
            get => 
                base.HotFontUnderline;
            set => 
                base.HotFontUnderline = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override eHotTrackingStyle HotTrackingStyle
        {
            get => 
                base.HotTrackingStyle;
            set => 
                base.HotTrackingStyle = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Image HoverImage
        {
            get => 
                base.HoverImage;
            set => 
                base.HoverImage = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override int HoverImageIndex
        {
            get => 
                base.HoverImageIndex;
            set => 
                base.HoverImageIndex = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override System.Drawing.Icon Icon
        {
            get => 
                base.Icon;
            set => 
                base.Icon = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override eButtonImageListSelection ImageListSizeSelection
        {
            get => 
                base.ImageListSizeSelection;
            set => 
                base.ImageListSizeSelection = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override int ImagePaddingHorizontal
        {
            get => 
                base.ImagePaddingHorizontal;
            set => 
                base.ImagePaddingHorizontal = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override int ImagePaddingVertical
        {
            get => 
                base.ImagePaddingVertical;
            set => 
                base.ImagePaddingVertical = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override eImagePosition ImagePosition
        {
            get => 
                base.ImagePosition;
            set => 
                base.ImagePosition = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Image ImageSmall
        {
            get => 
                base.ImageSmall;
            set => 
                base.ImageSmall = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override eItemAlignment ItemAlignment
        {
            get => 
                base.ItemAlignment;
            set => 
                base.ItemAlignment = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string KeyTips
        {
            get => 
                base.KeyTips;
            set => 
                base.KeyTips = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override eMenuVisibility MenuVisibility
        {
            get => 
                base.MenuVisibility;
            set => 
                base.MenuVisibility = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override string OptionGroup
        {
            get => 
                base.OptionGroup;
            set => 
                base.OptionGroup = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override ePersonalizedMenus PersonalizedMenus
        {
            get => 
                base.PersonalizedMenus;
            set => 
                base.PersonalizedMenus = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override ePopupSide PopupSide
        {
            get => 
                base.PopupSide;
            set => 
                base.PopupSide = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override ePopupType PopupType
        {
            get => 
                base.PopupType;
            set => 
                base.PopupType = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override int PopupWidth
        {
            get => 
                base.PopupWidth;
            set => 
                base.PopupWidth = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Image PressedImage
        {
            get => 
                base.PressedImage;
            set => 
                base.PressedImage = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override int PressedImageIndex
        {
            get => 
                base.PressedImageIndex;
            set => 
                base.PressedImageIndex = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool RibbonWordWrap
        {
            get => 
                base.RibbonWordWrap;
            set => 
                base.RibbonWordWrap = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override ShapeDescriptor Shape
        {
            get => 
                base.Shape;
            set => 
                base.Shape = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool SplitButton
        {
            get => 
                base.SplitButton;
            set => 
                base.SplitButton = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override bool Stretch
        {
            get => 
                base.Stretch;
            set => 
                base.Stretch = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override int SubItemsExpandWidth
        {
            get => 
                base.SubItemsExpandWidth;
            set => 
                base.SubItemsExpandWidth = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override bool ThemeAware
        {
            get => 
                base.ThemeAware;
            set => 
                base.ThemeAware = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override Size FixedSize
        {
            get => 
                base.FixedSize;
            set => 
                base.FixedSize = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override int PulseSpeed
        {
            get => 
                base.PulseSpeed;
            set => 
                base.PulseSpeed = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override bool StopPulseOnMouseOver
        {
            get => 
                base.StopPulseOnMouseOver;
            set => 
                base.StopPulseOnMouseOver = value;
        }
    }
}

