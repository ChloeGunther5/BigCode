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
    using System.Drawing.Imaging;
    using System.Threading;
    using System.Windows.Forms;
    using System.Xml;

    [Designer("FastReport.DevComponents.DotNetBar.Design.BaseItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultEvent("Click"), ToolboxItem(false), DesignTimeVisible(false)]
    public class ButtonItem : PopupItem, IPersonalizedMenuItem
    {
        private const int STATEBUTTON_SPACING = 3;
        private EventHandler CheckedChanged;
        private OptionGroupChangingEventHandler OptionGroupChanging;
        private System.Drawing.Image m_Image;
        private System.Drawing.Image m_ImageSmall;
        private int m_ImageIndex;
        private System.Drawing.Image m_HoverImage;
        private int m_HoverImageIndex;
        private System.Drawing.Image m_DisabledImage;
        private bool m_DisabledImageCustom;
        private int m_DisabledImageIndex;
        private System.Drawing.Icon m_DisabledIcon;
        private System.Drawing.Image m_PressedImage;
        private int m_PressedImageIndex;
        private eButtonStyle m_ButtonStyle;
        private eImagePosition m_ImagePosition;
        private Font m_Font;
        private string m_AlternateShortcutText;
        private bool m_MouseOver;
        private bool m_MouseOverExpand;
        private bool m_MouseDown;
        private bool m_Checked;
        private Rectangle m_ImageDrawRect;
        private Rectangle m_TextDrawRect;
        private Rectangle m_SubItemsRect;
        private int m_VerticalPadding;
        private int m_HorizontalPadding;
        private Color m_ForeColor;
        private Color m_HotForeColor;
        private bool m_HotFontUnderline;
        private bool m_HotFontBold;
        private bool m_FontBold;
        private bool m_FontItalic;
        private bool m_FontUnderline;
        private eMenuVisibility m_MenuVisibility;
        private bool m_RecentlyUsed;
        private eHotTrackingStyle m_HotTrackingStyle;
        private System.Drawing.Image m_ImageCachedIdx;
        private ItemPaintArgs _ItemPaintArgs;
        private int m_SubItemsExpandWidth;
        private string m_OptionGroup;
        private Size m_ImageSizeOverride;
        internal bool _FitContainer;
        private System.Drawing.Icon m_Icon;
        private bool m_AutoExpandOnClick;
        private eButtonColor m_ColorTable;
        private string m_CashedColorName;
        private int m_ImagePaddingHorizontal;
        private int m_ImagePaddingVertical;
        private string m_CustomColorName;
        private Size m_FixedSize;
        private bool m_SplitButton;
        private bool m_IgnoreAlpha;
        private int m_MouseOverFadeAlphaIncrement;
        private int m_PulseFadeAlphaIncrement;
        private bool m_Pulse;
        private int m_PulseBeats;
        private int m_PulseCount;
        private bool m_StopPulseOnMouseOver;
        private bool m_RibbonWordWrap;
        private bool m_AutoCheckOnClick;
        private bool m_UseSmallImage;
        internal bool _FixedSizeCenterText;
        private ButtonItemAccessibleObject _ButtonItemAccessibleObject;
        private bool _AutoDisposeImages;
        private string _NotificationMarkText;
        private eNotificationMarkPosition _NotificationMarkPosition;
        private int _NotificationMarkSize;
        private Color _NotificationMarkColor;
        private bool _NotificationMarkWasDisplayed;
        private static readonly Point DefaultNotificationMarkOffset = new Point(3, 3);
        private Point _NotificationMarkOffset;
        private Color _SymbolColor;
        private string _Symbol;
        private float _SymbolSize;
        private System.Drawing.Image _ImageAlt;
        private eButtonImageListSelection _ImageListSizeSelection;
        private bool _CanAnimateImage;
        private bool _CurrentlyAnimatingImage;
        private System.Drawing.Image _AnimateImage;
        private Bitmap m_ImageState2;
        private int m_Direction;
        private int m_Alpha;
        private bool m_FadeAnimation;
        private ReaderWriterLock m_FadeImageLock;
        internal bool _FadeEnabled;
        private bool _AutoExpandMenuItem;
        private Font _MouseOverFont;
        private eColorSchemePart _ForeColorColorSchemePart;
        private ShapeDescriptor _Shape;
        private bool _EnableImageAnimation;
        private bool _EnableMarkup;
        private MarkupLinkClickEventHandler MarkupLinkClick;

        public event EventHandler CheckedChanged
        {
            add
            {
                EventHandler checkedChanged = this.CheckedChanged;
                while (true)
                {
                    EventHandler comparand = checkedChanged;
                    EventHandler handler3 = comparand + value;
                    checkedChanged = Interlocked.CompareExchange<EventHandler>(ref this.CheckedChanged, handler3, comparand);
                    if (ReferenceEquals(checkedChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler checkedChanged = this.CheckedChanged;
                while (true)
                {
                    EventHandler comparand = checkedChanged;
                    EventHandler handler3 = comparand - value;
                    checkedChanged = Interlocked.CompareExchange<EventHandler>(ref this.CheckedChanged, handler3, comparand);
                    if (ReferenceEquals(checkedChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when text markup link is clicked. Markup links can be created using a tag.")]
        public event MarkupLinkClickEventHandler MarkupLinkClick
        {
            add
            {
                MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = markupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand + value;
                    markupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = markupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand - value;
                    markupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs before an item in option group is checked and provides opportunity to cancel that.")]
        public event OptionGroupChangingEventHandler OptionGroupChanging
        {
            add
            {
                OptionGroupChangingEventHandler optionGroupChanging = this.OptionGroupChanging;
                while (true)
                {
                    OptionGroupChangingEventHandler comparand = optionGroupChanging;
                    OptionGroupChangingEventHandler handler3 = comparand + value;
                    optionGroupChanging = Interlocked.CompareExchange<OptionGroupChangingEventHandler>(ref this.OptionGroupChanging, handler3, comparand);
                    if (ReferenceEquals(optionGroupChanging, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                OptionGroupChangingEventHandler optionGroupChanging = this.OptionGroupChanging;
                while (true)
                {
                    OptionGroupChangingEventHandler comparand = optionGroupChanging;
                    OptionGroupChangingEventHandler handler3 = comparand - value;
                    optionGroupChanging = Interlocked.CompareExchange<OptionGroupChangingEventHandler>(ref this.OptionGroupChanging, handler3, comparand);
                    if (ReferenceEquals(optionGroupChanging, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ButtonItem() : this("", "")
        {
        }

        public ButtonItem(string sItemName) : this(sItemName, "")
        {
        }

        public ButtonItem(string sItemName, string ItemText) : base(sItemName, ItemText)
        {
            this.m_ForeColor = Color.Empty;
            this.m_HotForeColor = Color.Empty;
            this.m_SubItemsExpandWidth = 12;
            this.m_OptionGroup = "";
            this.m_ImageSizeOverride = Size.Empty;
            this.m_ColorTable = eButtonColor.Orange;
            this.m_CashedColorName = "Orange";
            this.m_ImagePaddingHorizontal = 8;
            this.m_ImagePaddingVertical = 6;
            this.m_CustomColorName = "";
            this.m_FixedSize = Size.Empty;
            this.m_MouseOverFadeAlphaIncrement = 0x41;
            this.m_PulseFadeAlphaIncrement = 12;
            this.m_StopPulseOnMouseOver = true;
            this.m_RibbonWordWrap = true;
            this._NotificationMarkText = "";
            this._NotificationMarkPosition = eNotificationMarkPosition.TopRight;
            this._NotificationMarkColor = Color.Empty;
            this._NotificationMarkOffset = DefaultNotificationMarkOffset;
            this._SymbolColor = Color.Empty;
            this._Symbol = "";
            this._ImageListSizeSelection = eButtonImageListSelection.NotSet;
            this.m_Direction = 1;
            this.m_FadeImageLock = new ReaderWriterLock();
            this._FadeEnabled = true;
            this._AutoExpandMenuItem = true;
            this._ForeColorColorSchemePart = eColorSchemePart.None;
            this._EnableMarkup = true;
            base.m_IsContainer = false;
            this.m_Image = null;
            this.m_ImageIndex = -1;
            this.m_HoverImage = null;
            this.m_HoverImageIndex = -1;
            this.m_DisabledImage = null;
            this.m_DisabledImageIndex = -1;
            this.m_PressedImage = null;
            this.m_PressedImageIndex = -1;
            this.m_MouseOver = false;
            this.m_MouseDown = false;
            this.m_ButtonStyle = eButtonStyle.Default;
            this.m_ImagePosition = eImagePosition.Left;
            this.m_Font = null;
            this.m_ImageDrawRect = Rectangle.Empty;
            this.m_TextDrawRect = Rectangle.Empty;
            this.m_SubItemsRect = Rectangle.Empty;
            this.m_VerticalPadding = 0;
            this.m_HorizontalPadding = 0;
            this.m_AlternateShortcutText = "";
        }

        protected virtual unsafe void ButtonMouseDown(MouseEventArgs objArg)
        {
            if ((objArg.Button == MouseButtons.Left) && base.GetEnabled())
            {
                this.m_MouseDown = true;
                if ((this.IsOnMenuBar || this.ShouldAutoExpandOnClick) && !this.DesignMode)
                {
                    if (objArg.Clicks != 2)
                    {
                        if (!this.CanShowPopup)
                        {
                            this.Refresh();
                        }
                        else if (!this.Expanded)
                        {
                            if (this.IsOnMenuBar && (base.m_Parent != null))
                            {
                                base.m_Parent.AutoExpand = true;
                            }
                            this.Expanded = true;
                        }
                        else
                        {
                            this.Expanded = false;
                            if (base.m_Parent != null)
                            {
                                base.m_Parent.AutoExpand = false;
                            }
                        }
                    }
                }
                else if ((this.IsOnMenuBar || this.ShouldAutoExpandOnClick) && this.DesignMode)
                {
                    this.Expanded = !this.Expanded;
                }
                else if (!base.IsOnMenu)
                {
                    if (((this.SubItems.Count > 0) || ((this.PopupType == ePopupType.Container) && !base.IsOnCustomizeMenu)) && this.ShowSubItems)
                    {
                        if (base.m_Expanded)
                        {
                            this.Expanded = false;
                        }
                        else
                        {
                            Rectangle totalSubItemsRect = this.GetTotalSubItemsRect();
                            Rectangle* rectanglePtr1 = &totalSubItemsRect;
                            rectanglePtr1.Width += 2;
                            Rectangle* rectanglePtr2 = &totalSubItemsRect;
                            rectanglePtr2.Height += 2;
                            totalSubItemsRect.Offset(base.m_Rect.X, base.m_Rect.Y);
                            if (totalSubItemsRect.Contains(objArg.X, objArg.Y))
                            {
                                if (this.EffectiveStyle == eDotNetBarStyle.Office2000)
                                {
                                    this.m_MouseDown = false;
                                }
                                this.Expanded = true;
                            }
                        }
                    }
                    this.Refresh();
                }
                else if (((this.SubItems.Count <= 0) && ((this.PopupType != ePopupType.Container) || base.IsOnCustomizeMenu)) || !this.ShowSubItems)
                {
                    this.Refresh();
                }
                else if (!base.IsOnMenu || !this.Expanded)
                {
                    this.Expanded = !base.m_Expanded;
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void ContainerLostFocus(bool appLostFocus)
        {
            base.ContainerLostFocus(appLostFocus);
            if (base.m_Expanded)
            {
                this.Expanded = false;
                if (base.m_Parent != null)
                {
                    base.m_Parent.AutoExpand = false;
                }
            }
        }

        public override BaseItem Copy()
        {
            ButtonItem objCopy = new ButtonItem(base.m_Name);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            ButtonItem item = copy as ButtonItem;
            base.CopyToItem(item);
            if (this.m_Image != null)
            {
                item.Image = (System.Drawing.Image) this.m_Image.Clone();
            }
            if (this.m_ImageSmall != null)
            {
                item.ImageSmall = (System.Drawing.Image) this.m_ImageSmall.Clone();
            }
            if (this.m_HoverImage != null)
            {
                item.HoverImage = (System.Drawing.Image) this.m_HoverImage.Clone();
            }
            if (this.m_PressedImage != null)
            {
                item.PressedImage = (System.Drawing.Image) this.m_PressedImage.Clone();
            }
            if ((this.m_DisabledImage != null) && this.m_DisabledImageCustom)
            {
                item.DisabledImage = (System.Drawing.Image) this.m_DisabledImage.Clone();
            }
            if (this.m_Icon != null)
            {
                item.Icon = this.m_Icon.Clone() as System.Drawing.Icon;
            }
            item.ButtonStyle = this.m_ButtonStyle;
            item.ImagePosition = this.m_ImagePosition;
            item.OptionGroup = this.m_OptionGroup;
            item.Checked = this.m_Checked;
            item.PopupType = this.PopupType;
            item.AlternateShortCutText = this.AlternateShortCutText;
            if (this.m_ImageIndex >= 0)
            {
                item.SetImageIndex(this.m_ImageIndex);
            }
            if (this.m_PressedImageIndex >= 0)
            {
                item.PressedImageIndex = this.m_PressedImageIndex;
            }
            if (this.m_HoverImageIndex >= 0)
            {
                item.HoverImageIndex = this.m_HoverImageIndex;
            }
            if (this.m_DisabledImageIndex >= 0)
            {
                item.DisabledImageIndex = this.m_DisabledImageIndex;
            }
            if (!this.m_ForeColor.IsEmpty)
            {
                item.ForeColor = this.m_ForeColor;
            }
            item.HotFontBold = this.m_HotFontBold;
            item.HotFontUnderline = this.m_HotFontUnderline;
            if (!this.m_HotForeColor.IsEmpty)
            {
                item.HotForeColor = this.m_HotForeColor;
            }
            item.HotTrackingStyle = this.m_HotTrackingStyle;
            item.MenuVisibility = this.m_MenuVisibility;
            item.AutoExpandOnClick = this.AutoExpandOnClick;
            item.AlternateShortCutText = this.AlternateShortCutText;
            item.SubItemsExpandWidth = this.SubItemsExpandWidth;
            item.CheckedChanged = this.CheckedChanged;
            item.OptionGroupChanging = this.OptionGroupChanging;
            if (!this.ImageFixedSize.IsEmpty)
            {
                item.ImageFixedSize = this.ImageFixedSize;
            }
            item.ImagePaddingHorizontal = this.m_ImagePaddingHorizontal;
            item.ImagePaddingVertical = this.m_ImagePaddingVertical;
            item.FixedSize = this.FixedSize;
            item.RibbonWordWrap = this.RibbonWordWrap;
            item.AutoCheckOnClick = this.AutoCheckOnClick;
            if (this.Shape != null)
            {
                item.Shape = this.Shape;
            }
            item.ColorTable = this.ColorTable;
            item.CustomColorName = this.CustomColorName;
            item.AutoExpandMenuItem = this.AutoExpandMenuItem;
            item.EnableMarkup = this.EnableMarkup;
            item.SplitButton = this.SplitButton;
            item.NotificationMarkColor = this.NotificationMarkColor;
            item.NotificationMarkPosition = this.NotificationMarkPosition;
            item.NotificationMarkSize = this.NotificationMarkSize;
            item.NotificationMarkText = this.NotificationMarkText;
            item.Symbol = this.Symbol;
            item.SymbolColor = this.SymbolColor;
            item.SymbolSize = this.SymbolSize;
        }

        protected override AccessibleObject CreateAccessibilityInstance()
        {
            this._ButtonItemAccessibleObject ??= new ButtonItemAccessibleObject(this);
            return this._ButtonItemAccessibleObject;
        }

        private void CreateDisabledImage()
        {
            if ((this.m_Image != null) || ((this.m_ImageIndex >= 0) || (this.m_Icon != null)))
            {
                if (this.m_DisabledImage != null)
                {
                    this.m_DisabledImage.Dispose();
                }
                this.m_DisabledImage = null;
                if (this.m_DisabledIcon != null)
                {
                    this.m_DisabledIcon.Dispose();
                }
                this.m_DisabledIcon = null;
                CompositeImage image = this.GetImage(ImageState.Default, Color.Black);
                if (image != null)
                {
                    if ((base.GetOwner() is IOwner) && ((IOwner) base.GetOwner()).DisabledImagesGrayScale)
                    {
                        if (image.IsIcon)
                        {
                            this.m_DisabledIcon = BarFunctions.CreateDisabledIcon(image.Icon);
                        }
                        else
                        {
                            this.m_DisabledImage = ImageHelper.CreateGrayScaleImage(image.Image as Bitmap);
                        }
                    }
                    if ((this.m_DisabledIcon == null) && (this.m_DisabledImage == null))
                    {
                        PixelFormat pixelFormat = PixelFormat.Format32bppArgb;
                        if (!image.IsIcon && (image.Image != null))
                        {
                            pixelFormat = image.Image.PixelFormat;
                        }
                        if ((pixelFormat == PixelFormat.Format1bppIndexed) || ((pixelFormat == PixelFormat.Format4bppIndexed) || (pixelFormat == PixelFormat.Format8bppIndexed)))
                        {
                            pixelFormat = PixelFormat.Format32bppArgb;
                        }
                        Bitmap bitmap = new Bitmap(image.Width, image.Height, pixelFormat);
                        this.m_DisabledImage = new Bitmap(image.Width, image.Height, pixelFormat);
                        Graphics g = Graphics.FromImage(bitmap);
                        using (SolidBrush brush = new SolidBrush(Color.White))
                        {
                            g.FillRectangle(brush, 0, 0, image.Width, image.Height);
                        }
                        image.DrawImage(g, new Rectangle(0, 0, image.Width, image.Height));
                        g.Dispose();
                        g = Graphics.FromImage(this.m_DisabledImage);
                        bitmap.MakeTransparent(Color.White);
                        eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
                        if (((effectiveStyle != eDotNetBarStyle.OfficeXP) && ((effectiveStyle != eDotNetBarStyle.Office2003) && ((effectiveStyle != eDotNetBarStyle.VS2005) && !BarFunctions.IsOffice2007Style(effectiveStyle)))) || (NativeFunctions.ColorDepth < 8))
                        {
                            ControlPaint.DrawImageDisabled(g, bitmap, 0, 0, ColorFunctions.MenuBackColor(g));
                        }
                        else
                        {
                            float[][] newColorMatrix = new float[5][];
                            newColorMatrix[0] = new float[5];
                            newColorMatrix[1] = new float[5];
                            newColorMatrix[2] = new float[5];
                            newColorMatrix[3] = new float[] { 0.5f, 0.5f, 0.5f, 0.5f, 0f };
                            newColorMatrix[4] = new float[5];
                            ImageAttributes imageAttr = new ImageAttributes();
                            imageAttr.ClearColorKey();
                            imageAttr.SetColorMatrix(new ColorMatrix(newColorMatrix));
                            g.DrawImage(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height), 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel, imageAttr);
                        }
                        g.Dispose();
                        g = null;
                        bitmap.Dispose();
                        bitmap = null;
                        image.Dispose();
                    }
                }
            }
        }

        public override void Deserialize(ItemSerializationContext context)
        {
            base.Deserialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            this.m_ImagePosition = (eImagePosition) XmlConvert.ToInt32(itemXmlElement.GetAttribute("ImagePosition"));
            this.m_ButtonStyle = (eButtonStyle) XmlConvert.ToInt32(itemXmlElement.GetAttribute("ButtonStyle"));
            this.m_Checked = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("Checked"));
            this.m_VerticalPadding = XmlConvert.ToInt32(itemXmlElement.GetAttribute("VerticalPadding"));
            this.m_HorizontalPadding = XmlConvert.ToInt32(itemXmlElement.GetAttribute("HorizontalPadding"));
            this.m_MenuVisibility = (eMenuVisibility) XmlConvert.ToInt32(itemXmlElement.GetAttribute("MenuVisibility"));
            this.m_RecentlyUsed = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("RecentlyUsed"));
            this.m_ForeColor = !itemXmlElement.HasAttribute("forecolor") ? Color.Empty : BarFunctions.ColorFromString(itemXmlElement.GetAttribute("forecolor"));
            this.m_HotTrackingStyle = !itemXmlElement.HasAttribute("hottrack") ? eHotTrackingStyle.Default : ((eHotTrackingStyle) XmlConvert.ToInt32(itemXmlElement.GetAttribute("hottrack")));
            this.m_HotForeColor = !itemXmlElement.HasAttribute("hotclr") ? Color.Empty : BarFunctions.ColorFromString(itemXmlElement.GetAttribute("hotclr"));
            this.m_HotFontBold = itemXmlElement.HasAttribute("hotfb") && XmlConvert.ToBoolean(itemXmlElement.GetAttribute("hotfb"));
            this.m_HotFontUnderline = itemXmlElement.HasAttribute("hotfu") && XmlConvert.ToBoolean(itemXmlElement.GetAttribute("hotfu"));
            this.m_OptionGroup = !itemXmlElement.HasAttribute("optiongroup") ? "" : itemXmlElement.GetAttribute("optiongroup");
            this.m_FontBold = itemXmlElement.HasAttribute("fontbold") && XmlConvert.ToBoolean(itemXmlElement.GetAttribute("fontbold"));
            this.m_FontItalic = itemXmlElement.HasAttribute("fontitalic") && XmlConvert.ToBoolean(itemXmlElement.GetAttribute("fontitalic"));
            this.m_FontUnderline = itemXmlElement.HasAttribute("fontunderline") && XmlConvert.ToBoolean(itemXmlElement.GetAttribute("fontunderline"));
            this.m_AlternateShortcutText = !itemXmlElement.HasAttribute("AlternateShortcutText") ? "" : itemXmlElement.GetAttribute("AlternateShortcutText");
            this.m_AutoExpandOnClick = itemXmlElement.HasAttribute("autoexpandclick") && XmlConvert.ToBoolean(itemXmlElement.GetAttribute("autoexpandclick"));
            this.m_CustomColorName = !itemXmlElement.HasAttribute("CustomColorName") ? "" : itemXmlElement.GetAttribute("CustomColorName");
            this.m_ColorTable = !itemXmlElement.HasAttribute("ColorTable") ? eButtonColor.Orange : ((eButtonColor) Enum.Parse(this.m_ColorTable.GetType(), itemXmlElement.GetAttribute("ColorTable")));
            this.m_ImageIndex = -1;
            this.m_HoverImageIndex = -1;
            this.m_DisabledImageIndex = -1;
            this.m_PressedImageIndex = -1;
            this.m_Icon = null;
            this.m_Image = null;
            this.m_ImageSmall = null;
            this.m_HoverImage = null;
            this.m_DisabledImage = null;
            this.m_DisabledImageCustom = false;
            this.m_PressedImage = null;
            foreach (XmlElement element2 in itemXmlElement.ChildNodes)
            {
                if (element2.Name == "images")
                {
                    if (element2.HasAttribute("imageindex"))
                    {
                        this.m_ImageIndex = XmlConvert.ToInt32(element2.GetAttribute("imageindex"));
                    }
                    if (element2.HasAttribute("hoverimageindex"))
                    {
                        this.m_HoverImageIndex = XmlConvert.ToInt32(element2.GetAttribute("hoverimageindex"));
                    }
                    if (element2.HasAttribute("disabledimageindex"))
                    {
                        this.m_DisabledImageIndex = XmlConvert.ToInt32(element2.GetAttribute("disabledimageindex"));
                    }
                    if (element2.HasAttribute("pressedimageindex"))
                    {
                        this.m_PressedImageIndex = XmlConvert.ToInt32(element2.GetAttribute("pressedimageindex"));
                    }
                    foreach (XmlElement element3 in element2.ChildNodes)
                    {
                        string attribute = element3.GetAttribute("type");
                        if (attribute != null)
                        {
                            if (attribute == "default")
                            {
                                this.m_Image = BarFunctions.DeserializeImage(element3);
                                this.m_ImageIndex = -1;
                                continue;
                            }
                            if (attribute == "icon")
                            {
                                this.m_Icon = BarFunctions.DeserializeIcon(element3);
                                this.m_ImageIndex = -1;
                                continue;
                            }
                            if (attribute == "hover")
                            {
                                this.m_HoverImage = BarFunctions.DeserializeImage(element3);
                                this.m_HoverImageIndex = -1;
                                continue;
                            }
                            if (attribute == "disabled")
                            {
                                this.m_DisabledImage = BarFunctions.DeserializeImage(element3);
                                this.m_DisabledImageIndex = -1;
                                this.m_DisabledImageCustom = true;
                                continue;
                            }
                            if (attribute == "pressed")
                            {
                                this.m_PressedImage = BarFunctions.DeserializeImage(element3);
                                this.m_PressedImageIndex = -1;
                                continue;
                            }
                            if (attribute == "small")
                            {
                                this.m_ImageSmall = BarFunctions.DeserializeImage(element3);
                            }
                        }
                    }
                    break;
                }
            }
            this.OnImageChanged();
        }

        protected override void Dispose(bool disposing)
        {
            this.StopFade();
            this.StopPulse();
            this.StopImageAnimation();
            this.DisposeMouseOverFont();
            this.DisposedCachedImageListImage();
            if ((BarUtilities.DisposeItemImages && !this.DesignMode) || this._AutoDisposeImages)
            {
                BarUtilities.DisposeImage(ref this.m_Image);
                BarUtilities.DisposeImage(ref this.m_Icon);
                BarUtilities.DisposeImage(ref this.m_ImageSmall);
                BarUtilities.DisposeImage(ref this.m_HoverImage);
                BarUtilities.DisposeImage(ref this.m_DisabledImage);
                BarUtilities.DisposeImage(ref this.m_PressedImage);
                BarUtilities.DisposeImage(ref this.m_DisabledIcon);
            }
            base.Dispose(disposing);
        }

        private void DisposedCachedImageListImage()
        {
            if (this.m_ImageCachedIdx != null)
            {
                this.m_ImageCachedIdx.Dispose();
            }
            this.m_ImageCachedIdx = null;
        }

        private void DisposeFadeImage()
        {
            bool isReaderLockHeld = this.m_FadeImageLock.IsReaderLockHeld;
            LockCookie lockCookie = new LockCookie();
            if (isReaderLockHeld)
            {
                lockCookie = this.m_FadeImageLock.UpgradeToWriterLock(-1);
            }
            else
            {
                this.m_FadeImageLock.AcquireWriterLock(-1);
            }
            try
            {
                this.m_ImageState2.Dispose();
                this.m_ImageState2 = null;
            }
            finally
            {
                if (isReaderLockHeld)
                {
                    this.m_FadeImageLock.DowngradeFromWriterLock(ref lockCookie);
                }
                else
                {
                    this.m_FadeImageLock.ReleaseWriterLock();
                }
            }
        }

        private void DisposeMouseOverFont()
        {
            if (this._MouseOverFont != null)
            {
                this._MouseOverFont.Dispose();
                this._MouseOverFont = null;
            }
        }

        internal override void DoAccesibleDefaultAction()
        {
            if ((base.VisibleSubItems <= 0) || (!base.IsOnMenu && (!this.IsOnMenuBar && (!base._AccessibleExpandAction && !this.ShouldAutoExpandOnClick))))
            {
                this.RaiseClick(eEventSource.Keyboard);
            }
            else
            {
                if (this.Expanded)
                {
                    this.Expanded = false;
                    if ((this.Parent != null) && this.IsOnMenuBar)
                    {
                        this.Parent.AutoExpand = false;
                    }
                }
                else
                {
                    if (this.IsOnMenuBar && (this.Parent != null))
                    {
                        this.Parent.AutoExpand = true;
                    }
                    this.Expanded = true;
                }
                this.Refresh();
                base._AccessibleExpandAction = false;
            }
        }

        private unsafe void DrawOfficeCheckBox(Graphics g, Rectangle r)
        {
            ControlPaint.DrawBorder3D(g, r, Border3DStyle.SunkenOuter, Border3DSide.All);
            if (!this.m_MouseOver)
            {
                r.Inflate(-1, -1);
                g.FillRectangle(ColorFunctions.GetPushedBrush(), r);
            }
            Point[] points = new Point[3];
            points[0].X = r.Left + ((r.Width - 6) / 2);
            points[0].Y = (r.Top + ((r.Height - 6) / 2)) + 3;
            points[1].X = points[0].X + 2;
            points[1].Y = points[0].Y + 2;
            points[2].X = points[1].X + 4;
            points[2].Y = points[1].Y - 4;
            g.DrawLines(SystemPens.ControlText, points);
            Point* pointPtr1 = points;
            pointPtr1.X++;
            Point* pointPtr2 = &(points[1]);
            pointPtr2.X++;
            Point* pointPtr3 = &(points[2]);
            pointPtr3.X++;
            g.DrawLines(SystemPens.ControlText, points);
        }

        internal virtual string GetColorTableName() => 
            this.m_CashedColorName;

        private Bitmap GetCurrentStateImage()
        {
            Bitmap image = new Bitmap(this.WidthInternal, this.HeightInternal, PixelFormat.Format32bppPArgb);
            image.MakeTransparent();
            using (Graphics graphics = Graphics.FromImage(image))
            {
                Control containerControl = this.ContainerControl as Control;
                bool antiAlias = false;
                ItemPaintArgs p = null;
                if (containerControl is ItemControl)
                {
                    antiAlias = ((ItemControl) containerControl).AntiAlias;
                    p = ((ItemControl) containerControl).GetItemPaintArgs(graphics);
                }
                else if (containerControl is Bar)
                {
                    antiAlias = ((Bar) containerControl).AntiAlias;
                    p = ((Bar) containerControl).GetItemPaintArgs(graphics);
                }
                else if (containerControl is ButtonX)
                {
                    antiAlias = ((ButtonX) containerControl).AntiAlias;
                    p = ((ButtonX) containerControl).GetItemPaintArgs(graphics);
                }
                Matrix matrix = new Matrix();
                matrix.Translate((float) -this.DisplayRectangle.X, (float) -this.DisplayRectangle.Y, MatrixOrder.Append);
                graphics.Transform = matrix;
                matrix.Dispose();
                matrix = null;
                if (antiAlias)
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                }
                if (p != null)
                {
                    this.Paint(p);
                }
                else
                {
                    image.Dispose();
                    return null;
                }
            }
            return image;
        }

        internal virtual Font GetFont(ItemPaintArgs pa, bool isLayout)
        {
            Font prototype = null;
            if (pa != null)
            {
                prototype = pa.Font;
            }
            if (prototype == null)
            {
                Control containerControl = null;
                if (pa != null)
                {
                    containerControl = pa.ContainerControl;
                }
                containerControl ??= (this.ContainerControl as Control);
                if (containerControl == null)
                {
                    prototype = SystemFonts.DefaultFont;
                }
                else if (containerControl.Font != null)
                {
                    prototype = containerControl.Font;
                }
            }
            if (this.m_MouseOver || (isLayout && (this.m_HotFontBold || this.m_HotFontUnderline)))
            {
                if (((this._MouseOverFont != null) && ((prototype != null) && (prototype.FontFamily.Name == this._MouseOverFont.FontFamily.Name))) && (prototype.SizeInPoints == this._MouseOverFont.SizeInPoints))
                {
                    return this._MouseOverFont;
                }
                try
                {
                    Font font2 = null;
                    FontStyle newStyle = prototype.Style;
                    if (this.m_HotFontBold)
                    {
                        newStyle |= FontStyle.Bold;
                    }
                    if (this.m_HotFontUnderline)
                    {
                        newStyle |= FontStyle.Underline;
                    }
                    font2 = new Font(prototype, newStyle);
                    this.DisposeMouseOverFont();
                    this._MouseOverFont = font2;
                    return this._MouseOverFont;
                }
                catch
                {
                }
            }
            if (this.m_FontBold || (this.m_FontItalic || this.m_FontUnderline))
            {
                FontStyle style = prototype.Style;
                if (this.m_FontBold)
                {
                    style |= FontStyle.Bold;
                }
                if (this.m_FontItalic)
                {
                    style |= FontStyle.Italic;
                }
                if (this.m_FontUnderline)
                {
                    style |= FontStyle.Underline;
                }
                Font font3 = null;
                try
                {
                    font3 = new Font(prototype, style);
                }
                catch
                {
                }
                if (font3 != null)
                {
                    prototype = font3;
                }
            }
            return prototype;
        }

        internal CompositeImage GetImage() => 
            this.GetImage(Color.Black);

        internal CompositeImage GetImage(Color textColor) => 
            (base.GetEnabled() || base.IsOnCustomizeDialog) ? ((this.m_MouseDown || (this.Checked || (this.Expanded && (this.m_HotTrackingStyle == eHotTrackingStyle.Image)))) ? this.GetImage(ImageState.Pressed, textColor) : ((!this.m_MouseOver || (this.m_MouseOverExpand || (StyleManager.IsMetro(this.EffectiveStyle) && this.Expanded))) ? this.GetImage(ImageState.Default, textColor) : this.GetImage(ImageState.Hover, textColor))) : this.GetImage(ImageState.Disabled, textColor);

        internal CompositeImage GetImage(ImageState state, Color textColor)
        {
            System.Drawing.Image imageFromImageList = null;
            if ((state == ImageState.Disabled) && ((this.m_DisabledImage != null) || ((this.m_DisabledImageIndex >= 0) || ((this.m_DisabledIcon != null) || ((this.m_Image != null) || ((this.m_ImageIndex >= 0) || (this.m_Icon != null)))))))
            {
                if (this.m_DisabledImage != null)
                {
                    return new CompositeImage(this.m_DisabledImage, false, this.m_ImageSizeOverride);
                }
                if (this.m_DisabledIcon != null)
                {
                    return new CompositeImage(this.m_DisabledIcon, false, this.m_ImageSizeOverride);
                }
                if (this.m_DisabledImageIndex < 0)
                {
                    this.CreateDisabledImage();
                    return ((this.m_DisabledImage == null) ? ((this.m_DisabledIcon == null) ? null : new CompositeImage(this.m_DisabledIcon, false, this.m_ImageSizeOverride)) : new CompositeImage(this.m_DisabledImage, false, this.m_ImageSizeOverride));
                }
                this.DisposedCachedImageListImage();
                imageFromImageList = this.GetImageFromImageList(this.m_DisabledImageIndex);
                return ((imageFromImageList == null) ? null : new CompositeImage(imageFromImageList, !ReferenceEquals(imageFromImageList, this.m_ImageCachedIdx), this.m_ImageSizeOverride));
            }
            if (this.m_Icon != null)
            {
                Size iconSize = this.IconSize;
                System.Drawing.Icon icon = null;
                try
                {
                    icon = new System.Drawing.Icon(this.m_Icon, iconSize);
                }
                catch
                {
                    icon = null;
                }
                return ((icon != null) ? new CompositeImage(icon, true, this.m_ImageSizeOverride) : new CompositeImage(this.m_Icon, false, this.m_ImageSizeOverride));
            }
            if ((state == ImageState.Hover) && ((this.m_HoverImage != null) || (this.m_HoverImageIndex >= 0)))
            {
                if (this.m_HoverImage != null)
                {
                    return new CompositeImage(this.m_HoverImage, false, this.m_ImageSizeOverride);
                }
                if (this.m_HoverImageIndex >= 0)
                {
                    this.DisposedCachedImageListImage();
                    imageFromImageList = this.GetImageFromImageList(this.m_HoverImageIndex);
                    return ((imageFromImageList == null) ? null : new CompositeImage(imageFromImageList, !ReferenceEquals(imageFromImageList, this.m_ImageCachedIdx), this.m_ImageSizeOverride));
                }
            }
            if ((state == ImageState.Pressed) && ((this.m_PressedImage != null) || (this.m_PressedImageIndex >= 0)))
            {
                if (this.m_PressedImage != null)
                {
                    return new CompositeImage(this.m_PressedImage, false, this.m_ImageSizeOverride);
                }
                if (this.m_PressedImageIndex >= 0)
                {
                    this.DisposedCachedImageListImage();
                    imageFromImageList = this.GetImageFromImageList(this.m_PressedImageIndex);
                    return ((imageFromImageList == null) ? null : new CompositeImage(imageFromImageList, !ReferenceEquals(imageFromImageList, this.m_ImageCachedIdx), this.m_ImageSizeOverride));
                }
            }
            if ((this.m_ImageSmall != null) && (this.UseSmallImageResolved || ((this.m_ImageSizeOverride.Width == this.m_ImageSmall.Width) && (this.m_ImageSizeOverride.Height == this.m_ImageSmall.Height))))
            {
                return new CompositeImage(this.m_ImageSmall, false);
            }
            if (this.m_Image != null)
            {
                return (((this._ImageAlt == null) || !(textColor == Color.White)) ? new CompositeImage(this.m_Image, false, this.m_ImageSizeOverride) : new CompositeImage(this._ImageAlt, false, this.m_ImageSizeOverride));
            }
            if (this.m_ImageIndex >= 0)
            {
                if ((this.m_DisabledImageIndex >= 0) || ((this.m_HoverImageIndex >= 0) || (this.m_PressedImageIndex >= 0)))
                {
                    this.DisposedCachedImageListImage();
                }
                imageFromImageList = this.GetImageFromImageList(this.m_ImageIndex);
                if (imageFromImageList != null)
                {
                    return new CompositeImage(imageFromImageList, !ReferenceEquals(imageFromImageList, this.m_ImageCachedIdx), this.m_ImageSizeOverride);
                }
            }
            return null;
        }

        private System.Drawing.Image GetImageFromImageList(int ImageIndex)
        {
            System.Drawing.Image imageCachedIdx;
            if (ImageIndex < 0)
            {
                goto TR_0007;
            }
            else
            {
                IOwner owner = null;
                IBarImageSize barImageSize = null;
                if (this._ItemPaintArgs != null)
                {
                    owner = this._ItemPaintArgs.Owner;
                    barImageSize = this._ItemPaintArgs.ContainerControl as IBarImageSize;
                }
                owner ??= (base.GetOwner() as IOwner);
                barImageSize ??= (this.ContainerControl as IBarImageSize);
                if (owner != null)
                {
                    try
                    {
                        eBarImageSize imageListSize = this.GetImageListSize(barImageSize);
                        if (imageListSize == eBarImageSize.Default)
                        {
                            if (!(base.m_Parent is SideBarPanelItem) || (((SideBarPanelItem) base.m_Parent).ItemImageSize == eBarImageSize.Default))
                            {
                                if (owner.Images == null)
                                {
                                    goto TR_0007;
                                }
                                else if (ImageIndex != this.m_ImageIndex)
                                {
                                    imageCachedIdx = owner.Images.Images[ImageIndex];
                                }
                                else
                                {
                                    this.m_ImageCachedIdx ??= owner.Images.Images[ImageIndex];
                                    imageCachedIdx = this.m_ImageCachedIdx;
                                }
                            }
                            else
                            {
                                eBarImageSize itemImageSize = ((SideBarPanelItem) base.m_Parent).ItemImageSize;
                                if ((itemImageSize != eBarImageSize.Medium) || (owner.ImagesMedium == null))
                                {
                                    if ((itemImageSize != eBarImageSize.Large) || (owner.ImagesLarge == null))
                                    {
                                        if (owner.Images == null)
                                        {
                                            goto TR_0007;
                                        }
                                        else
                                        {
                                            imageCachedIdx = owner.Images.Images[ImageIndex];
                                        }
                                    }
                                    else
                                    {
                                        imageCachedIdx = owner.ImagesLarge.Images[ImageIndex];
                                    }
                                }
                                else
                                {
                                    imageCachedIdx = owner.ImagesMedium.Images[ImageIndex];
                                }
                            }
                            return imageCachedIdx;
                        }
                        else if ((imageListSize != eBarImageSize.Medium) || ((owner.ImagesMedium == null) || this.UseSmallImageResolved))
                        {
                            if ((imageListSize != eBarImageSize.Large) || ((owner.ImagesLarge == null) || this.UseSmallImageResolved))
                            {
                                if (owner.Images != null)
                                {
                                    if (ImageIndex != this.m_ImageIndex)
                                    {
                                        imageCachedIdx = owner.Images.Images[ImageIndex];
                                    }
                                    else
                                    {
                                        this.m_ImageCachedIdx ??= owner.Images.Images[ImageIndex];
                                        imageCachedIdx = this.m_ImageCachedIdx;
                                    }
                                    return imageCachedIdx;
                                }
                            }
                            else
                            {
                                return owner.ImagesLarge.Images[ImageIndex];
                            }
                        }
                        else
                        {
                            return owner.ImagesMedium.Images[ImageIndex];
                        }
                    }
                    catch (Exception)
                    {
                        return null;
                    }
                }
                goto TR_0007;
            }
            return imageCachedIdx;
        TR_0007:
            return null;
        }

        private eBarImageSize GetImageListSize(IBarImageSize barImageSize)
        {
            eBarImageSize imageSize = eBarImageSize.Default;
            if (barImageSize != null)
            {
                imageSize = barImageSize.ImageSize;
            }
            if (this._ImageListSizeSelection != eButtonImageListSelection.NotSet)
            {
                imageSize = (eBarImageSize) this._ImageListSizeSelection;
            }
            return imageSize;
        }

        protected override Rectangle GetInvalidateBounds()
        {
            if (!this._NotificationMarkWasDisplayed && string.IsNullOrEmpty(this._NotificationMarkText))
            {
                return base.GetInvalidateBounds();
            }
            this._NotificationMarkWasDisplayed = false;
            Rectangle invalidateBounds = base.GetInvalidateBounds();
            invalidateBounds.Inflate(6, 6);
            return invalidateBounds;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public System.Drawing.Image GetItemImage()
        {
            CompositeImage image = this.GetImage();
            return image?.Image;
        }

        internal bool GetShouldAutoExpandOnClick() => 
            this.ShouldAutoExpandOnClick;

        private eTextFormat GetStringFormat()
        {
            eTextFormat format = eTextFormat.Default;
            format = this._FitContainer ? (format | eTextFormat.WordBreak) : (format | eTextFormat.SingleLine);
            return (format | eTextFormat.VerticalCenter);
        }

        private ThemeTextFormat GetThemeTextFormat() => 
            ThemeTextFormat.HidePrefix | ThemeTextFormat.WordEllipsis | ThemeTextFormat.VCenter;

        protected override string GetTooltipShortcutString() => 
            this.DrawShortcutText;

        internal unsafe Rectangle GetTotalSubItemsRect()
        {
            Rectangle subItemsRect = this.SubItemsRect;
            if ((this.SplitButton && ((this.ButtonStyle == eButtonStyle.ImageAndText) || ((this.ImagePosition == eImagePosition.Top) || (this.ImagePosition == eImagePosition.Bottom)))) && (((this.Image != null) || (this.ImageIndex >= 0)) && (this.Text.Length > 0)))
            {
                Rectangle textDrawRect = this.TextDrawRect;
                textDrawRect.Inflate(0, -2);
                if (this.ImagePosition == eImagePosition.Left)
                {
                    if (this.Orientation == eOrientation.Horizontal)
                    {
                        Rectangle* rectanglePtr1 = &textDrawRect;
                        rectanglePtr1.X -= 3;
                    }
                    else
                    {
                        Rectangle* rectanglePtr2 = &textDrawRect;
                        rectanglePtr2.Y -= 6;
                    }
                }
                if (!subItemsRect.IsEmpty)
                {
                    subItemsRect = Rectangle.Union(subItemsRect, textDrawRect);
                }
                else
                {
                    subItemsRect = textDrawRect;
                    if (this.m_ImagePosition == eImagePosition.Top)
                    {
                        subItemsRect.X = 0;
                        subItemsRect.Width = base.m_Rect.Width;
                        subItemsRect.Height = this.DisplayRectangle.Bottom - subItemsRect.Y;
                    }
                    else if (this.m_ImagePosition == eImagePosition.Bottom)
                    {
                        subItemsRect.X = 0;
                        subItemsRect.Width = base.m_Rect.Width;
                    }
                }
            }
            return subItemsRect;
        }

        internal void InternalCopyToItem(ButtonItem copy)
        {
            this.CopyToItem(copy);
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalDoubleClick(MouseButtons mb, Point mpos)
        {
            base.InternalDoubleClick(mb, mpos);
            if ((this.Expanded && (this.IsOnMenuBar && ((base.m_Parent != null) && (!this.DesignMode && ((this.PopupType == ePopupType.Menu) && ((this.PersonalizedMenus == ePersonalizedMenus.Both) || (this.PersonalizedMenus == ePersonalizedMenus.DisplayOnClick))))))) && (base.PopupControl is MenuPanel))
            {
                ((MenuPanel) base.PopupControl).ExpandRecentlyUsed();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalKeyDown(KeyEventArgs objArg)
        {
            base.InternalKeyDown(objArg);
            if (!this.Expanded && !objArg.Handled)
            {
                if ((objArg.KeyCode != Keys.Enter) && ((objArg.KeyCode != Keys.Enter) && ((objArg.KeyCode != Keys.Right) || !base.IsOnMenu)))
                {
                    if ((objArg.KeyCode == Keys.Escape) && ((this.SubItems.Count > 0) && this.Expanded))
                    {
                        this.Expanded = false;
                        if (base.m_Parent != null)
                        {
                            base.m_Parent.AutoExpand = false;
                        }
                        objArg.Handled = true;
                        return;
                    }
                }
                else if ((this.SubItems.Count > 0) && base.GetEnabled())
                {
                    if (this.Expanded)
                    {
                        if (base.m_Parent != null)
                        {
                            base.m_Parent.AutoExpand = false;
                        }
                        this.Expanded = false;
                    }
                    else
                    {
                        if (base.m_Parent != null)
                        {
                            base.m_Parent.AutoExpand = true;
                        }
                        this.Expanded = true;
                        if ((this.PopupType == ePopupType.Menu) && (base.PopupControl is MenuPanel))
                        {
                            ((MenuPanel) base.PopupControl).SelectFirstItem();
                        }
                    }
                    objArg.Handled = true;
                    return;
                }
                base.InternalKeyDown(objArg);
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            base.InternalMouseDown(objArg);
            this.ButtonMouseDown(objArg);
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseHover()
        {
            base.InternalMouseHover();
            if ((((this.SubItems.Count > 0) || ((this.PopupType == ePopupType.Container) && !base.IsOnCustomizeMenu)) && base.IsOnMenu) && (this.ShowSubItems && (this.AutoExpandMenuItem && (!this.Expanded && base.GetEnabled()))))
            {
                this.Expanded = true;
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseLeave()
        {
            base.InternalMouseLeave();
            this.m_MouseOverExpand = false;
            this.SetMouseOver(false);
            this.m_MouseDown = false;
            if (base.GetEnabled() || base.IsOnMenu)
            {
                this.Refresh();
            }
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            base.InternalMouseMove(objArg);
            if (this.DisplayRectangle.Contains(objArg.X, objArg.Y))
            {
                bool flag = false;
                Rectangle totalSubItemsRect = this.GetTotalSubItemsRect();
                if (!totalSubItemsRect.IsEmpty && base.GetEnabled())
                {
                    totalSubItemsRect.Offset(this.DisplayRectangle.Location);
                    if (totalSubItemsRect.Contains(objArg.X, objArg.Y))
                    {
                        if (!this.m_MouseOverExpand)
                        {
                            this.m_MouseOverExpand = true;
                            flag = true;
                        }
                    }
                    else if (this.m_MouseOverExpand)
                    {
                        this.m_MouseOverExpand = false;
                        flag = true;
                    }
                }
                if (!this.m_MouseOver)
                {
                    this.SetMouseOver(true);
                    if (base.GetEnabled() || base.IsOnMenu)
                    {
                        flag = true;
                    }
                }
                if (flag)
                {
                    this.Refresh();
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override unsafe void InternalMouseUp(MouseEventArgs objArg)
        {
            bool flag = true;
            Rectangle totalSubItemsRect = this.GetTotalSubItemsRect();
            Rectangle* rectanglePtr1 = &totalSubItemsRect;
            rectanglePtr1.Width += 2;
            Rectangle* rectanglePtr2 = &totalSubItemsRect;
            rectanglePtr2.Height += 2;
            totalSubItemsRect.Offset(base.m_Rect.X, base.m_Rect.Y);
            if (objArg.Button == MouseButtons.Left)
            {
                if (base.GetEnabled() && (!this.DesignMode && ((this.m_MenuVisibility == eMenuVisibility.VisibleIfRecentlyUsed) && (!this.m_RecentlyUsed && base.IsOnMenu))))
                {
                    this.m_RecentlyUsed = true;
                    for (BaseItem item = this.Parent; item != null; item = item.Parent)
                    {
                        IPersonalizedMenuItem item2 = item as IPersonalizedMenuItem;
                        if (item2 != null)
                        {
                            item2.RecentlyUsed = true;
                        }
                    }
                }
                if ((!base.IsOnMenu && ((this.SubItems.Count > 0) || (this.PopupType == ePopupType.Container))) && (this.ShowSubItems && ((base.m_HotSubItem == null) && (!this.DesignMode && (!this.IsOnMenuBar && !this.ShouldAutoExpandOnClick)))))
                {
                    if (!(this.ContainerControl is Control))
                    {
                        return;
                    }
                    if (!totalSubItemsRect.Contains(objArg.X, objArg.Y))
                    {
                        bool flag2 = true;
                        if ((this.PopupType == ePopupType.ToolBar) || (this.PopupType == ePopupType.Menu))
                        {
                            bool expanded = this.Expanded;
                            base.InternalMouseUp(objArg);
                            if (!expanded && this.Expanded)
                            {
                                flag2 = false;
                            }
                            flag = false;
                        }
                        if (flag2)
                        {
                            CollapseAll(this);
                        }
                    }
                }
            }
            if (((!base.IsOnMenu || (this.Parent is ItemContainer)) && (((this.SubItems.Count > 0) || ((this.PopupType == ePopupType.Container) && !base.IsOnCustomizeMenu)) && this.ShowSubItems)) && totalSubItemsRect.Contains(objArg.X, objArg.Y))
            {
                flag = false;
            }
            if (flag)
            {
                base.InternalMouseUp(objArg);
            }
            if (this.m_MouseDown)
            {
                this.m_MouseDown = false;
                if (!base.IsOnMenu || !(this.Parent is ButtonItem))
                {
                    this.Refresh();
                }
            }
        }

        protected virtual void InvokeCheckedChanged()
        {
            if (this.CheckedChanged != null)
            {
                this.CheckedChanged(this, new EventArgs());
            }
            IOwnerItemEvents iOwnerItemEvents = base.GetIOwnerItemEvents();
            if (iOwnerItemEvents != null)
            {
                iOwnerItemEvents.InvokeCheckedChanged(this, new EventArgs());
            }
        }

        protected virtual void InvokeOptionGroupChanging(OptionGroupChangingEventArgs e)
        {
            if (this.OptionGroupChanging != null)
            {
                this.OptionGroupChanging(this, e);
            }
            if (!e.Cancel)
            {
                IOwnerItemEvents iOwnerItemEvents = base.GetIOwnerItemEvents();
                if (iOwnerItemEvents != null)
                {
                    iOwnerItemEvents.InvokeOptionGroupChanging(this, e);
                }
            }
        }

        protected virtual void OnCheckedChanged()
        {
            if ((this.m_OptionGroup != "") && (this.m_Checked && (this.Parent != null)))
            {
                foreach (BaseItem item in this.Parent.SubItems)
                {
                    if (!ReferenceEquals(item, this))
                    {
                        ButtonItem item2 = item as ButtonItem;
                        if ((item2 != null) && ((item2.OptionGroup == this.m_OptionGroup) && item2.Checked))
                        {
                            item2.Checked = false;
                        }
                    }
                }
            }
            this.InvokeCheckedChanged();
        }

        protected override void OnClick()
        {
            if (this.m_AutoCheckOnClick && (this.m_OptionGroup == ""))
            {
                this.Checked = !this.Checked;
            }
            base.OnClick();
            if ((this.m_OptionGroup != "") && !this.m_Checked)
            {
                this.Checked = true;
            }
            this.ExecuteCommand();
        }

        protected override void OnCommandChanged()
        {
            if (!this.DesignMode && (this.Command == null))
            {
                this.Enabled = false;
            }
            base.OnCommandChanged();
        }

        protected internal override void OnContainerChanged(object objOldContainer)
        {
            if (this.DesignMode || (((this.m_ImageIndex >= 0) || (this.m_Icon != null)) && ((this.ImageSize.Width == ImageItem._InitalImageSize.Width) && (this.ImageSize.Height == ImageItem._InitalImageSize.Height))))
            {
                this.OnImageChanged();
            }
            base.OnContainerChanged(objOldContainer);
        }

        protected override void OnDisplayedChanged()
        {
            this.m_MouseDown = false;
            this.m_MouseOver = false;
            if (!this.Displayed && this._CurrentlyAnimatingImage)
            {
                this.StopImageAnimation();
            }
        }

        protected override void OnEnabledChanged()
        {
            if (!base.GetEnabled())
            {
                this.SetMouseOver(false);
                this.SetMouseDown(false);
            }
            base.OnEnabledChanged();
        }

        protected override void OnExternalSizeChange()
        {
            base.OnExternalSizeChange();
            if (!this.m_FixedSize.IsEmpty)
            {
                if (this.m_FixedSize.Width > 0)
                {
                    base.m_Rect.Width = this.m_FixedSize.Width;
                }
                if (this.m_FixedSize.Height > 0)
                {
                    base.m_Rect.Height = this.m_FixedSize.Height;
                }
            }
            ButtonItemLayout.Arrange(this);
        }

        private void OnFadeChanged(object sender, EventArgs e)
        {
            this.m_Alpha += this.m_Direction * (this.m_Pulse ? this.m_PulseFadeAlphaIncrement : this.m_MouseOverFadeAlphaIncrement);
            if (((this.m_Direction < 0) && (this.m_Alpha <= 0)) || ((this.m_Direction > 0) && (this.m_Alpha >= 0xff)))
            {
                if (!this.m_Pulse)
                {
                    this.StopFade();
                }
                else
                {
                    this.m_Direction *= -1;
                    this.m_Alpha = (this.m_Alpha < 0xff) ? 0 : 0xff;
                    this.m_PulseCount++;
                    if ((this.m_PulseBeats > 0) && (this.m_PulseCount > this.m_PulseBeats))
                    {
                        this.StopFade();
                        this.StopPulse();
                    }
                }
            }
            Control containerControl = this.ContainerControl as Control;
            if ((containerControl != null) && BarFunctions.IsHandleValid(containerControl))
            {
                try
                {
                    containerControl.Invalidate(this.DisplayRectangle);
                }
                catch (ObjectDisposedException)
                {
                }
                catch (Win32Exception)
                {
                }
            }
        }

        private void OnFrameChanged(object o, EventArgs e)
        {
            if (!this._CurrentlyAnimatingImage || !this.Visible)
            {
                this.StopImageAnimation();
            }
            else
            {
                this.Refresh();
                this.Update();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void OnImageChanged()
        {
            base.OnImageChanged();
            this.StopPulse();
            this.StopImageAnimation();
            if ((this.m_DisabledImage != null) && !this.m_DisabledImageCustom)
            {
                this.m_DisabledImage.Dispose();
                this.m_DisabledImage = null;
            }
            if (this.m_DisabledIcon != null)
            {
                this.m_DisabledIcon.Dispose();
                this.m_DisabledIcon = null;
            }
            CompositeImage image = this.GetImage(ImageState.Default, Color.Black);
            if (image == null)
            {
                this.ImageSize = ImageItem._InitalImageSize;
            }
            else
            {
                if (this.m_Image == null)
                {
                    this.ImageSize = new Size(image.Width, image.Height);
                }
                else
                {
                    IBarImageSize barImageSize = null;
                    if (this._ItemPaintArgs != null)
                    {
                        barImageSize = this._ItemPaintArgs.ContainerControl as IBarImageSize;
                    }
                    barImageSize ??= (this.ContainerControl as IBarImageSize);
                    eBarImageSize imageListSize = this.GetImageListSize(barImageSize);
                    this.ImageSize = ((barImageSize == null) || (imageListSize == eBarImageSize.Default)) ? new Size(image.Width, image.Height) : ((imageListSize != eBarImageSize.Medium) ? new Size(0x30, 0x30) : new Size(0x20, 0x20));
                }
                this._CanAnimateImage = ReferenceEquals(image.Image, this.m_Image) && ImageAnimator.CanAnimate(this.m_Image);
                image.Dispose();
            }
            if (base.m_Parent != null)
            {
                ImageItem parent = base.m_Parent as ImageItem;
                if (parent != null)
                {
                    parent.RefreshSubItemImageSize();
                }
            }
        }

        protected internal override void OnItemAdded(BaseItem item)
        {
            base.OnItemAdded(item);
            base.OnAppearanceChanged();
        }

        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e)
        {
            if (this.MarkupLinkClick != null)
            {
                this.MarkupLinkClick(this, e);
            }
        }

        protected virtual void OnNotificationMarkOffsetChanged(Point oldValue, Point newValue)
        {
            this.Invalidate();
        }

        protected virtual void OnNotificationMarkPositionChanged(eNotificationMarkPosition oldValue, eNotificationMarkPosition newValue)
        {
            if (!string.IsNullOrEmpty(this._NotificationMarkText))
            {
                this.Refresh();
            }
        }

        protected virtual void OnNotificationMarkSizeChanged(int oldValue, int newValue)
        {
            this.Refresh();
        }

        protected virtual void OnNotificationMarkTextChanged(string oldValue, string newValue)
        {
            if (string.IsNullOrEmpty(newValue))
            {
                this._NotificationMarkWasDisplayed = true;
            }
            this.Refresh();
        }

        protected virtual void OnSymbolChanged(string oldValue, string newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
            this.Refresh();
        }

        protected virtual void OnSymbolSizeChanged(float oldValue, float newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
            this.Refresh();
        }

        protected internal override void OnVisibleChanged(bool bVisible)
        {
            base.OnVisibleChanged(bVisible);
            if (!bVisible)
            {
                this.StopFade();
                this.StopImageAnimation();
            }
            if (!bVisible && (this.Checked && (this.m_OptionGroup != "")))
            {
                this.Checked = false;
                if (this.Parent != null)
                {
                    foreach (BaseItem item in this.Parent.SubItems)
                    {
                        if (!ReferenceEquals(item, this) && (item.GetEnabled() && item.Visible))
                        {
                            ButtonItem item2 = item as ButtonItem;
                            if ((item2 != null) && (item2.OptionGroup == this.m_OptionGroup))
                            {
                                item2.Checked = true;
                                break;
                            }
                        }
                    }
                }
            }
            else if (bVisible && ((this.m_OptionGroup != "") && (base.VisibleSubItems <= 1)))
            {
                bool flag = true;
                if (this.Parent != null)
                {
                    foreach (BaseItem item3 in this.Parent.SubItems)
                    {
                        if (!ReferenceEquals(item3, this) && (item3.GetEnabled() && item3.Visible))
                        {
                            ButtonItem item4 = item3 as ButtonItem;
                            if ((item4 != null) && ((item4.OptionGroup == this.m_OptionGroup) && item4.Checked))
                            {
                                flag = false;
                                break;
                            }
                        }
                    }
                }
                if (flag)
                {
                    this.Checked = true;
                }
            }
        }

        public override void Paint(ItemPaintArgs p)
        {
            if (!this.SuspendLayout)
            {
                bool mouseOver = this.m_MouseOver;
                this.m_FadeImageLock.AcquireReaderLock(-1);
                try
                {
                    if (this.m_ImageState2 != null)
                    {
                        this.m_MouseOver = false;
                    }
                    try
                    {
                        this._ItemPaintArgs = p;
                        if ((this.EffectiveStyle != eDotNetBarStyle.Office2000) || base.IsThemed)
                        {
                            this.RenderButton(p);
                            if ((this.m_ImageState2 != null) && !this.m_IgnoreAlpha)
                            {
                                Graphics graphics = p.Graphics;
                                Rectangle displayRectangle = this.DisplayRectangle;
                                ColorMatrix newColorMatrix = new ColorMatrix {
                                    [3, 3] = ((float) this.m_Alpha) / 255f
                                };
                                using (ImageAttributes attributes = new ImageAttributes())
                                {
                                    attributes.SetColorMatrix(newColorMatrix);
                                    graphics.DrawImage(this.m_ImageState2, displayRectangle, 0, 0, displayRectangle.Width, displayRectangle.Height, GraphicsUnit.Pixel, attributes);
                                }
                                return;
                            }
                        }
                        else
                        {
                            this.PaintOffice(p);
                        }
                    }
                    finally
                    {
                        this._ItemPaintArgs = null;
                        this.m_MouseOver = mouseOver;
                    }
                }
                finally
                {
                    this.m_FadeImageLock.ReleaseReaderLock();
                }
                base.DrawInsertMarker(p.Graphics);
            }
        }

        private unsafe void PaintDotNet(ItemPaintArgs pa)
        {
            bool isOnMenu = pa.IsOnMenu;
            bool isOnMenuBar = pa.IsOnMenuBar;
            bool isThemed = base.IsThemed;
            if (!isOnMenu && (!isOnMenuBar && isThemed))
            {
                ThemedButtonItemPainter.PaintButton(this, pa);
            }
            else
            {
                bool mouseOver = this.m_MouseOver;
                if ((isOnMenu && (this.Expanded && ((pa.ContainerControl != null) && (pa.ContainerControl.Parent != null)))) && !pa.ContainerControl.Parent.Bounds.Contains(Control.MousePosition))
                {
                    mouseOver = true;
                }
                Graphics g = pa.Graphics;
                Rectangle empty = Rectangle.Empty;
                Rectangle rectangle2 = new Rectangle(base.m_Rect.X, base.m_Rect.Y, base.m_Rect.Width, base.m_Rect.Height);
                Color itemDisabledText = Color.Empty;
                itemDisabledText = (!mouseOver || this.m_HotForeColor.IsEmpty) ? (this.m_ForeColor.IsEmpty ? ((!mouseOver || (base.m_Expanded || (this.m_HotTrackingStyle == eHotTrackingStyle.Image))) ? (!base.m_Expanded ? ((!isThemed || (!isOnMenuBar || !(pa.Colors.ItemText == SystemColors.ControlText))) ? pa.Colors.ItemText : SystemColors.MenuText) : pa.Colors.ItemExpandedText) : pa.Colors.ItemHotText) : this.m_ForeColor) : this.m_HotForeColor;
                Font font = null;
                eTextFormat buttonStringFormat = pa.ButtonStringFormat;
                CompositeImage image = this.GetImage();
                Size imageSize = Size.Empty;
                font = (this.m_Font == null) ? this.GetFont(pa, false) : this.m_Font;
                if (image != null)
                {
                    imageSize = this.ImageSize;
                    if (!isOnMenu && ((this.m_ImagePosition == eImagePosition.Top) || (this.m_ImagePosition == eImagePosition.Bottom)))
                    {
                        empty = new Rectangle(this.m_ImageDrawRect.X, this.m_ImageDrawRect.Y, rectangle2.Width, this.m_ImageDrawRect.Height);
                    }
                    else
                    {
                        empty = new Rectangle(this.m_ImageDrawRect.X, this.m_ImageDrawRect.Y, this.m_ImageDrawRect.Width, this.m_ImageDrawRect.Height);
                    }
                    empty.Offset(rectangle2.Left, rectangle2.Top);
                    empty.Offset((empty.Width - imageSize.Width) / 2, (empty.Height - imageSize.Height) / 2);
                    empty.Width = imageSize.Width;
                    empty.Height = imageSize.Height;
                }
                if (isOnMenu)
                {
                    if ((this.MenuVisibility == eMenuVisibility.VisibleIfRecentlyUsed) && !this.RecentlyUsed)
                    {
                        if (!pa.Colors.MenuUnusedSide2.IsEmpty)
                        {
                            LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(new Rectangle(base.m_Rect.Left, base.m_Rect.Top, this.m_ImageDrawRect.Right, base.m_Rect.Height), pa.Colors.MenuUnusedSide, pa.Colors.MenuUnusedSide2, (float) pa.Colors.MenuUnusedSideGradientAngle);
                            g.FillRectangle(brush, base.m_Rect.Left, base.m_Rect.Top, this.m_ImageDrawRect.Right, base.m_Rect.Height);
                            brush.Dispose();
                        }
                        else
                        {
                            using (SolidBrush brush2 = new SolidBrush(pa.Colors.MenuUnusedSide))
                            {
                                g.FillRectangle(brush2, base.m_Rect.Left, base.m_Rect.Top, this.m_ImageDrawRect.Right, base.m_Rect.Height);
                            }
                        }
                    }
                    else if (!pa.Colors.MenuSide2.IsEmpty)
                    {
                        LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(new Rectangle(base.m_Rect.Left, base.m_Rect.Top, this.m_ImageDrawRect.Right, base.m_Rect.Height), pa.Colors.MenuSide, pa.Colors.MenuSide2, (float) pa.Colors.MenuSideGradientAngle);
                        g.FillRectangle(brush, base.m_Rect.Left, base.m_Rect.Top, this.m_ImageDrawRect.Right, base.m_Rect.Height);
                        brush.Dispose();
                    }
                    else
                    {
                        using (SolidBrush brush4 = new SolidBrush(pa.Colors.MenuSide))
                        {
                            g.FillRectangle(brush4, base.m_Rect.Left, base.m_Rect.Top, this.m_ImageDrawRect.Right, base.m_Rect.Height);
                        }
                    }
                }
                else if (pa.Colors.ItemBackground.IsEmpty)
                {
                    if (!base.GetEnabled(pa.ContainerControl) && !pa.Colors.ItemDisabledBackground.IsEmpty)
                    {
                        using (SolidBrush brush7 = new SolidBrush(pa.Colors.ItemDisabledBackground))
                        {
                            g.FillRectangle(brush7, base.m_Rect);
                        }
                    }
                }
                else if (pa.Colors.ItemBackground2.IsEmpty)
                {
                    using (SolidBrush brush5 = new SolidBrush(pa.Colors.ItemBackground))
                    {
                        g.FillRectangle(brush5, base.m_Rect);
                    }
                }
                else
                {
                    using (LinearGradientBrush brush6 = BarFunctions.CreateLinearGradientBrush(this.DisplayRectangle, pa.Colors.ItemBackground, pa.Colors.ItemBackground2, (float) pa.Colors.ItemBackgroundGradientAngle))
                    {
                        g.FillRectangle(brush6, this.DisplayRectangle);
                    }
                }
                if (!base.GetEnabled(pa.ContainerControl) && !this.DesignMode)
                {
                    if (isOnMenu && (mouseOver && (this.m_HotTrackingStyle == eHotTrackingStyle.Default)))
                    {
                        Rectangle r = new Rectangle(rectangle2.Left + 1, rectangle2.Top, rectangle2.Width - 2, rectangle2.Height);
                        using (Pen pen8 = new Pen(pa.Colors.ItemHotBorder, 1f))
                        {
                            NativeFunctions.DrawRectangle(g, pen8, r);
                        }
                    }
                    if (this.m_Checked && (!base.IsOnCustomizeMenu && !base.IsOnCustomizeDialog))
                    {
                        Rectangle rectangle14;
                        if (isOnMenu)
                        {
                            rectangle14 = new Rectangle(base.m_Rect.X + 1, base.m_Rect.Y, this.m_ImageDrawRect.Width - 2, base.m_Rect.Height);
                        }
                        else if (this.m_HotTrackingStyle != eHotTrackingStyle.Image)
                        {
                            rectangle14 = new Rectangle(base.m_Rect.X, base.m_Rect.Y, base.m_Rect.Width, base.m_Rect.Height);
                        }
                        else
                        {
                            rectangle14 = empty;
                            rectangle14.Inflate(2, 2);
                        }
                        if (isOnMenu)
                        {
                            rectangle14.Inflate(-1, -1);
                        }
                        if (isOnMenu || !this.Expanded)
                        {
                            Pen pen = new Pen(pa.Colors.ItemDisabledText, 1f);
                            NativeFunctions.DrawRectangle(g, pen, rectangle14);
                            pen.Dispose();
                        }
                        if (((image == null) || (this.m_ButtonStyle == eButtonStyle.TextOnlyAlways)) && isOnMenu)
                        {
                            Pen pen = new Pen(pa.Colors.ItemDisabledText);
                            Point[] points = new Point[3];
                            points[0].X = (rectangle14.Left + ((rectangle14.Width - 5) / 2)) - 1;
                            points[0].Y = (rectangle14.Top + ((rectangle14.Height - 6) / 2)) + 3;
                            points[1].X = points[0].X + 2;
                            points[1].Y = points[0].Y + 2;
                            points[2].X = points[1].X + 4;
                            points[2].Y = points[1].Y - 4;
                            g.DrawLines(pen, points);
                            Point* pointPtr7 = points;
                            pointPtr7.X++;
                            Point* pointPtr8 = &(points[1]);
                            pointPtr8.X++;
                            Point* pointPtr9 = &(points[2]);
                            pointPtr9.X++;
                            g.DrawLines(pen, points);
                            pen.Dispose();
                        }
                    }
                    itemDisabledText = pa.Colors.ItemDisabledText;
                    if ((image != null) && (this.m_ButtonStyle != eButtonStyle.TextOnlyAlways))
                    {
                        image.DrawImage(g, empty);
                    }
                }
                else
                {
                    if (base.m_Expanded && !isOnMenu)
                    {
                        if (!pa.Colors.ItemExpandedBackground2.IsEmpty)
                        {
                            LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(new Rectangle(rectangle2.Left, rectangle2.Top, rectangle2.Width - 2, rectangle2.Height), pa.Colors.ItemExpandedBackground, pa.Colors.ItemExpandedBackground2, (float) pa.Colors.ItemExpandedBackgroundGradientAngle);
                            Rectangle rect = new Rectangle(rectangle2.Left, rectangle2.Top, rectangle2.Width, rectangle2.Height);
                            if (pa.Colors.ItemExpandedShadow.IsEmpty)
                            {
                                Rectangle* rectanglePtr2 = &rect;
                                rectanglePtr2.Width -= 2;
                            }
                            g.FillRectangle(brush, rect);
                            brush.Dispose();
                        }
                        else
                        {
                            Rectangle rect = new Rectangle(rectangle2.Left, rectangle2.Top, rectangle2.Width, rectangle2.Height);
                            if (pa.Colors.ItemExpandedShadow.IsEmpty)
                            {
                                Rectangle* rectanglePtr1 = &rect;
                                rectanglePtr1.Width -= 2;
                            }
                            using (SolidBrush brush8 = new SolidBrush(pa.Colors.ItemExpandedBackground))
                            {
                                g.FillRectangle(brush8, rect);
                            }
                        }
                        Point[] points = ((base.m_Orientation != eOrientation.Horizontal) || (this.PopupSide != ePopupSide.Default)) ? new Point[5] : new Point[4];
                        points[0].X = rectangle2.Left;
                        points[0].Y = (rectangle2.Top + rectangle2.Height) - 1;
                        points[1].X = rectangle2.Left;
                        points[1].Y = rectangle2.Top;
                        points[2].X = (base.m_Orientation != eOrientation.Horizontal) ? ((rectangle2.Left + rectangle2.Width) - 1) : ((rectangle2.Left + rectangle2.Width) - 3);
                        points[2].Y = rectangle2.Top;
                        points[3].X = (base.m_Orientation != eOrientation.Horizontal) ? ((rectangle2.Left + rectangle2.Width) - 1) : ((rectangle2.Left + rectangle2.Width) - 3);
                        points[3].Y = (rectangle2.Top + rectangle2.Height) - 1;
                        if ((base.m_Orientation == eOrientation.Vertical) || (this.PopupSide != ePopupSide.Default))
                        {
                            points[4].X = rectangle2.Left;
                            points[4].Y = (rectangle2.Top + rectangle2.Height) - 1;
                        }
                        if (!pa.Colors.ItemExpandedBorder.IsEmpty)
                        {
                            using (Pen pen = new Pen(pa.Colors.ItemExpandedBorder, 1f))
                            {
                                g.DrawLines(pen, points);
                            }
                        }
                        if (!pa.Colors.ItemExpandedShadow.IsEmpty && (base.m_Orientation == eOrientation.Horizontal))
                        {
                            using (SolidBrush brush10 = new SolidBrush(pa.Colors.ItemExpandedShadow))
                            {
                                g.FillRectangle(brush10, (rectangle2.Left + rectangle2.Width) - 2, rectangle2.Top + 2, 2, rectangle2.Height - 2);
                            }
                        }
                    }
                    if ((!mouseOver || (this.m_HotTrackingStyle == eHotTrackingStyle.None)) && (!base.m_Expanded || isOnMenu))
                    {
                        if ((image != null) && (this.m_ButtonStyle != eButtonStyle.TextOnlyAlways))
                        {
                            if (!this.m_Checked || base.IsOnCustomizeMenu)
                            {
                                if (this.m_HotTrackingStyle != eHotTrackingStyle.Color)
                                {
                                    image.DrawImage(g, empty);
                                }
                                else
                                {
                                    float[] singleArray2;
                                    float[] singleArray3;
                                    float[] singleArray4;
                                    float[][] newColorMatrix = new float[][] { singleArray2, singleArray3, singleArray4 };
                                    singleArray2 = new float[] { 0.2125f, 0.2125f, 0.2125f, 0f, 0f };
                                    singleArray3 = new float[] { 0.5f, 0.5f, 0.5f, 0f, 0f };
                                    singleArray4 = new float[] { 0.0361f, 0.0361f, 0.0361f, 0f, 0f };
                                    float[] numArray3 = new float[5];
                                    numArray3[3] = 1f;
                                    newColorMatrix[3] = numArray3;
                                    newColorMatrix[4] = new float[] { 0.2f, 0.2f, 0.2f, 0f, 1f };
                                    ImageAttributes imageAttrs = new ImageAttributes();
                                    imageAttrs.SetColorMatrix(new ColorMatrix(newColorMatrix));
                                    image.DrawImage(g, empty, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttrs);
                                }
                            }
                            else
                            {
                                if (((this.m_Checked && isOnMenu) || !this.Expanded) && !base.IsOnCustomizeDialog)
                                {
                                    Rectangle rect;
                                    Color itemCheckedBackground;
                                    if (isOnMenu)
                                    {
                                        rect = new Rectangle(base.m_Rect.X + 1, base.m_Rect.Y, this.m_ImageDrawRect.Width - 2, base.m_Rect.Height);
                                    }
                                    else if (this.m_HotTrackingStyle != eHotTrackingStyle.Image)
                                    {
                                        rect = base.m_Rect;
                                    }
                                    else
                                    {
                                        rect = empty;
                                        rect.Inflate(2, 2);
                                    }
                                    if (isOnMenu)
                                    {
                                        rect.Inflate(-1, -1);
                                    }
                                    if (!mouseOver || (this.m_HotTrackingStyle == eHotTrackingStyle.None))
                                    {
                                        if (pa.Colors.ItemCheckedBackground2.IsEmpty)
                                        {
                                            itemCheckedBackground = pa.Colors.ItemCheckedBackground;
                                        }
                                        else
                                        {
                                            LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rect, pa.Colors.ItemCheckedBackground, pa.Colors.ItemCheckedBackground2, (float) pa.Colors.ItemCheckedBackgroundGradientAngle);
                                            g.FillRectangle(brush, rect);
                                            brush.Dispose();
                                            itemCheckedBackground = Color.Empty;
                                        }
                                    }
                                    else if (this.m_Checked && !pa.Colors.ItemCheckedBackground2.IsEmpty)
                                    {
                                        LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rect, pa.Colors.ItemCheckedBackground2, pa.Colors.ItemCheckedBackground, (float) pa.Colors.ItemCheckedBackgroundGradientAngle);
                                        g.FillRectangle(brush, rect);
                                        brush.Dispose();
                                        itemCheckedBackground = Color.Empty;
                                    }
                                    else if (pa.Colors.ItemHotBackground2.IsEmpty)
                                    {
                                        itemCheckedBackground = ControlPaint.Dark(pa.Colors.ItemHotBackground);
                                    }
                                    else
                                    {
                                        LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rect, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, (float) pa.Colors.ItemHotBackgroundGradientAngle);
                                        g.FillRectangle(brush, rect);
                                        brush.Dispose();
                                        itemCheckedBackground = Color.Empty;
                                    }
                                    if (!itemCheckedBackground.IsEmpty)
                                    {
                                        SolidBrush brush = new SolidBrush(itemCheckedBackground);
                                        g.FillRectangle(brush, rect);
                                        brush.Dispose();
                                    }
                                }
                                image.DrawImage(g, empty);
                            }
                        }
                        if (isOnMenu && (base.IsOnCustomizeMenu && (base.m_Visible && !base.SystemItem)))
                        {
                            Rectangle rect = new Rectangle(base.m_Rect.Left, base.m_Rect.Top, base.m_Rect.Height, base.m_Rect.Height);
                            rect.Inflate(-1, -1);
                            if (pa.Colors.ItemCheckedBackground2.IsEmpty)
                            {
                                SolidBrush brush = new SolidBrush(pa.Colors.ItemCheckedBackground);
                                g.FillRectangle(brush, rect);
                                brush.Dispose();
                            }
                            else
                            {
                                LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rect, pa.Colors.ItemCheckedBackground, pa.Colors.ItemCheckedBackground2, (float) pa.Colors.ItemCheckedBackgroundGradientAngle);
                                g.FillRectangle(brush, rect);
                                brush.Dispose();
                            }
                        }
                        else if (this.m_Checked && (!isOnMenu && (image == null)))
                        {
                            Color itemCheckedBackground;
                            Rectangle rect = base.m_Rect;
                            if (!mouseOver || (this.m_HotTrackingStyle == eHotTrackingStyle.None))
                            {
                                if (pa.Colors.ItemCheckedBackground2.IsEmpty)
                                {
                                    itemCheckedBackground = pa.Colors.ItemCheckedBackground;
                                }
                                else
                                {
                                    LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rect, pa.Colors.ItemCheckedBackground, pa.Colors.ItemCheckedBackground2, (float) pa.Colors.ItemCheckedBackgroundGradientAngle);
                                    g.FillRectangle(brush, rect);
                                    brush.Dispose();
                                    itemCheckedBackground = Color.Empty;
                                }
                            }
                            else if (!pa.Colors.ItemCheckedBackground2.IsEmpty)
                            {
                                LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rect, pa.Colors.ItemCheckedBackground2, pa.Colors.ItemCheckedBackground, (float) pa.Colors.ItemCheckedBackgroundGradientAngle);
                                g.FillRectangle(brush, rect);
                                brush.Dispose();
                                itemCheckedBackground = Color.Empty;
                            }
                            else if (pa.Colors.ItemHotBackground2.IsEmpty)
                            {
                                itemCheckedBackground = pa.Colors.ItemHotBackground;
                            }
                            else
                            {
                                LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rect, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, (float) pa.Colors.ItemHotBackgroundGradientAngle);
                                g.FillRectangle(brush, rect);
                                brush.Dispose();
                                itemCheckedBackground = Color.Empty;
                            }
                            if (!itemCheckedBackground.IsEmpty)
                            {
                                SolidBrush brush = new SolidBrush(itemCheckedBackground);
                                g.FillRectangle(brush, rect);
                                brush.Dispose();
                            }
                        }
                    }
                    else
                    {
                        if (!base.m_Expanded || isOnMenu)
                        {
                            Rectangle r = rectangle2;
                            if (isOnMenu)
                            {
                                r = new Rectangle(rectangle2.Left + 1, rectangle2.Top, rectangle2.Width - 2, rectangle2.Height);
                            }
                            if (this.DesignMode && this.Focused)
                            {
                                r = base.m_Rect;
                                r.Inflate(-1, -1);
                                DesignTime.DrawDesignTimeSelection(g, r, pa.Colors.ItemDesignTimeBorder);
                            }
                            else if (this.m_MouseDown)
                            {
                                if (this.m_HotTrackingStyle == eHotTrackingStyle.Image)
                                {
                                    r = empty;
                                    r.Inflate(2, 2);
                                }
                                if (!pa.Colors.ItemPressedBackground2.IsEmpty)
                                {
                                    LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemPressedBackground, pa.Colors.ItemPressedBackground2, (float) pa.Colors.ItemPressedBackgroundGradientAngle);
                                    g.FillRectangle(brush, r);
                                    brush.Dispose();
                                }
                                else
                                {
                                    using (SolidBrush brush11 = new SolidBrush(pa.Colors.ItemPressedBackground))
                                    {
                                        g.FillRectangle(brush11, r);
                                    }
                                }
                                using (Pen pen2 = new Pen(pa.Colors.ItemPressedBorder, 1f))
                                {
                                    NativeFunctions.DrawRectangle(g, pen2, r);
                                }
                            }
                            else if ((this.m_HotTrackingStyle == eHotTrackingStyle.Image) && !empty.IsEmpty)
                            {
                                Rectangle rectangle6 = empty;
                                rectangle6.Inflate(2, 2);
                                if (!pa.Colors.ItemHotBackground2.IsEmpty)
                                {
                                    LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rectangle6, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, (float) pa.Colors.ItemHotBackgroundGradientAngle);
                                    g.FillRectangle(brush, rectangle6);
                                    brush.Dispose();
                                }
                                else
                                {
                                    using (SolidBrush brush14 = new SolidBrush(pa.Colors.ItemHotBackground))
                                    {
                                        g.FillRectangle(brush14, rectangle6);
                                    }
                                }
                                using (Pen pen3 = new Pen(pa.Colors.ItemHotBorder, 1f))
                                {
                                    NativeFunctions.DrawRectangle(g, pen3, rectangle6);
                                }
                            }
                            else
                            {
                                if (!pa.Colors.ItemCheckedBackground2.IsEmpty && this.m_Checked)
                                {
                                    LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemCheckedBackground2, pa.Colors.ItemCheckedBackground, (float) pa.Colors.ItemCheckedBackgroundGradientAngle);
                                    g.FillRectangle(brush, r);
                                    brush.Dispose();
                                }
                                else if (!pa.Colors.ItemHotBackground2.IsEmpty)
                                {
                                    LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, (float) pa.Colors.ItemHotBackgroundGradientAngle);
                                    g.FillRectangle(brush, r);
                                    brush.Dispose();
                                }
                                else
                                {
                                    using (SolidBrush brush17 = new SolidBrush(pa.Colors.ItemHotBackground))
                                    {
                                        g.FillRectangle(brush17, r);
                                    }
                                }
                                using (Pen pen4 = new Pen(pa.Colors.ItemHotBorder, 1f))
                                {
                                    NativeFunctions.DrawRectangle(g, pen4, r);
                                }
                            }
                        }
                        if ((image != null) && (this.m_ButtonStyle != eButtonStyle.TextOnlyAlways))
                        {
                            if (this.m_MouseDown || (this.m_Checked && (!base.IsOnCustomizeMenu && !base.IsOnCustomizeDialog)))
                            {
                                image.DrawImage(g, empty);
                            }
                            else if ((NativeFunctions.ColorDepth < 0x10) || (this.EffectiveStyle == eDotNetBarStyle.Office2003))
                            {
                                if (this.EffectiveStyle == eDotNetBarStyle.OfficeXP)
                                {
                                    empty.Offset(-1, -1);
                                }
                                image.DrawImage(g, empty);
                            }
                            else
                            {
                                float[][] newColorMatrix = new float[5][];
                                newColorMatrix[0] = new float[5];
                                newColorMatrix[1] = new float[5];
                                newColorMatrix[2] = new float[5];
                                newColorMatrix[3] = new float[] { 0.5f, 0.5f, 0.5f, 0.5f, 0f };
                                newColorMatrix[4] = new float[5];
                                ImageAttributes imageAttrs = new ImageAttributes();
                                imageAttrs.ClearColorKey();
                                imageAttrs.SetColorMatrix(new ColorMatrix(newColorMatrix));
                                empty.Offset(1, 1);
                                image.DrawImage(g, empty, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttrs);
                                empty.Offset(-2, -2);
                                image.DrawImage(g, empty);
                            }
                        }
                        if (isOnMenu && (base.IsOnCustomizeMenu && (base.m_Visible && !base.SystemItem)))
                        {
                            Rectangle r = new Rectangle(base.m_Rect.Left, base.m_Rect.Top, base.m_Rect.Height, base.m_Rect.Height);
                            r.Inflate(-1, -1);
                            Color itemCheckedBackground = pa.Colors.ItemCheckedBackground;
                            if (mouseOver && !pa.Colors.ItemHotBackground2.IsEmpty)
                            {
                                LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, (float) pa.Colors.ItemHotBackgroundGradientAngle);
                                g.FillRectangle(brush, r);
                                brush.Dispose();
                            }
                            else
                            {
                                if (mouseOver)
                                {
                                    itemCheckedBackground = pa.Colors.ItemHotBackground;
                                }
                                if (!pa.Colors.ItemCheckedBackground2.IsEmpty && !mouseOver)
                                {
                                    LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemCheckedBackground, pa.Colors.ItemCheckedBackground2, (float) pa.Colors.ItemCheckedBackgroundGradientAngle);
                                    g.FillRectangle(brush, r);
                                    brush.Dispose();
                                }
                                else
                                {
                                    SolidBrush brush = new SolidBrush(itemCheckedBackground);
                                    g.FillRectangle(brush, r);
                                    brush.Dispose();
                                }
                            }
                        }
                    }
                    if (isOnMenu && (base.IsOnCustomizeMenu && (base.m_Visible && !base.SystemItem)))
                    {
                        Rectangle r = new Rectangle(base.m_Rect.Left, base.m_Rect.Top, base.m_Rect.Height, base.m_Rect.Height);
                        r.Inflate(-1, -1);
                        Pen pen = new Pen(pa.Colors.ItemCheckedBorder, 1f);
                        NativeFunctions.DrawRectangle(g, pen, r);
                        pen.Dispose();
                        pen = new Pen(pa.Colors.ItemCheckedText);
                        Point[] points = new Point[3];
                        points[0].X = (r.Left + ((r.Width - 5) / 2)) - 1;
                        points[0].Y = (r.Top + ((r.Height - 6) / 2)) + 3;
                        points[1].X = points[0].X + 2;
                        points[1].Y = points[0].Y + 2;
                        points[2].X = points[1].X + 4;
                        points[2].Y = points[1].Y - 4;
                        g.DrawLines(pen, points);
                        Point* pointPtr1 = points;
                        pointPtr1.X++;
                        Point* pointPtr2 = &(points[1]);
                        pointPtr2.X++;
                        Point* pointPtr3 = &(points[2]);
                        pointPtr3.X++;
                        g.DrawLines(pen, points);
                        pen.Dispose();
                    }
                    if (this.m_Checked && (!base.IsOnCustomizeMenu && !base.IsOnCustomizeDialog))
                    {
                        Rectangle rectangle12;
                        if (isOnMenu)
                        {
                            rectangle12 = new Rectangle(base.m_Rect.X + 1, base.m_Rect.Y, this.m_ImageDrawRect.Width - 2, base.m_Rect.Height);
                        }
                        else if (this.m_HotTrackingStyle != eHotTrackingStyle.Image)
                        {
                            rectangle12 = new Rectangle(base.m_Rect.X, base.m_Rect.Y, base.m_Rect.Width, base.m_Rect.Height);
                        }
                        else
                        {
                            rectangle12 = empty;
                            rectangle12.Inflate(2, 2);
                        }
                        if (isOnMenu)
                        {
                            rectangle12.Inflate(-1, -1);
                        }
                        if (isOnMenu || !this.Expanded)
                        {
                            if ((image == null) || (this.m_ButtonStyle == eButtonStyle.TextOnlyAlways))
                            {
                                if (!mouseOver)
                                {
                                    if (!pa.Colors.ItemCheckedBackground2.IsEmpty)
                                    {
                                        LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rectangle12, pa.Colors.ItemCheckedBackground, pa.Colors.ItemCheckedBackground2, (float) pa.Colors.ItemCheckedBackgroundGradientAngle);
                                        g.FillRectangle(brush, rectangle12);
                                        brush.Dispose();
                                    }
                                    else
                                    {
                                        using (SolidBrush brush34 = new SolidBrush(pa.Colors.ItemCheckedBackground))
                                        {
                                            g.FillRectangle(brush34, rectangle12);
                                        }
                                    }
                                }
                                else if (this.m_Checked && !pa.Colors.ItemCheckedBackground2.IsEmpty)
                                {
                                    LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rectangle12, pa.Colors.ItemCheckedBackground2, pa.Colors.ItemCheckedBackground, (float) pa.Colors.ItemCheckedBackgroundGradientAngle);
                                    g.FillRectangle(brush, rectangle12);
                                    brush.Dispose();
                                }
                                else if (!pa.Colors.ItemHotBackground2.IsEmpty)
                                {
                                    LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(rectangle12, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, (float) pa.Colors.ItemHotBackgroundGradientAngle);
                                    g.FillRectangle(brush, rectangle12);
                                    brush.Dispose();
                                }
                                else
                                {
                                    using (SolidBrush brush33 = new SolidBrush(pa.Colors.ItemHotBackground))
                                    {
                                        g.FillRectangle(brush33, rectangle12);
                                    }
                                }
                            }
                            Pen pen = new Pen(pa.Colors.ItemCheckedBorder, 1f);
                            NativeFunctions.DrawRectangle(g, pen, rectangle12);
                            pen.Dispose();
                        }
                        if (((image == null) || (this.m_ButtonStyle == eButtonStyle.TextOnlyAlways)) && isOnMenu)
                        {
                            Pen pen = new Pen(pa.Colors.ItemCheckedText);
                            Point[] points = new Point[3];
                            points[0].X = (rectangle12.Left + ((rectangle12.Width - 5) / 2)) - 1;
                            points[0].Y = (rectangle12.Top + ((rectangle12.Height - 6) / 2)) + 3;
                            points[1].X = points[0].X + 2;
                            points[1].Y = points[0].Y + 2;
                            points[2].X = points[1].X + 4;
                            points[2].Y = points[1].Y - 4;
                            g.DrawLines(pen, points);
                            Point* pointPtr4 = points;
                            pointPtr4.X++;
                            Point* pointPtr5 = &(points[1]);
                            pointPtr5.X++;
                            Point* pointPtr6 = &(points[2]);
                            pointPtr6.X++;
                            g.DrawLines(pen, points);
                            pen.Dispose();
                        }
                    }
                }
                if (isOnMenu || ((this.m_ButtonStyle != eButtonStyle.Default) || ((image == null) || (!isOnMenu && ((this.m_ImagePosition == eImagePosition.Top) || (this.m_ImagePosition == eImagePosition.Bottom))))))
                {
                    if (isOnMenu)
                    {
                        empty = new Rectangle(this.m_TextDrawRect.X, this.m_TextDrawRect.Y, (rectangle2.Width - this.m_ImageDrawRect.Right) - 0x1a, this.m_TextDrawRect.Height);
                    }
                    else
                    {
                        empty = this.m_TextDrawRect;
                        if ((this.m_ImagePosition != eImagePosition.Top) && (this.m_ImagePosition != eImagePosition.Bottom))
                        {
                            if (isOnMenuBar && (image == null))
                            {
                                buttonStringFormat |= eTextFormat.HorizontalCenter;
                            }
                        }
                        else
                        {
                            if (base.m_Orientation == eOrientation.Vertical)
                            {
                                empty = new Rectangle(this.m_TextDrawRect.X, this.m_TextDrawRect.Y, this.m_TextDrawRect.Width, this.m_TextDrawRect.Height);
                            }
                            else
                            {
                                empty = new Rectangle(this.m_TextDrawRect.X, this.m_TextDrawRect.Y, rectangle2.Width, this.m_TextDrawRect.Height);
                                if (((this.SubItems.Count > 0) || (this.PopupType == ePopupType.Container)) && this.ShowSubItems)
                                {
                                    Rectangle* rectanglePtr3 = &empty;
                                    rectanglePtr3.Width -= 10;
                                }
                            }
                            buttonStringFormat |= eTextFormat.HorizontalCenter;
                        }
                        if (this.m_MouseDown && (this.m_HotTrackingStyle != eHotTrackingStyle.Image))
                        {
                            itemDisabledText = !this.m_ForeColor.IsEmpty ? ControlPaint.Light(this.m_ForeColor) : pa.Colors.ItemPressedText;
                        }
                    }
                    empty.Offset(rectangle2.Left, rectangle2.Top);
                    if ((base.m_Orientation == eOrientation.Vertical) && !isOnMenu)
                    {
                        g.RotateTransform(90f);
                        TextDrawing.DrawStringLegacy(g, base.m_Text, font, itemDisabledText, new Rectangle(empty.Top, -empty.Right, empty.Height, empty.Width), buttonStringFormat);
                        g.ResetTransform();
                    }
                    else
                    {
                        if (empty.Right > base.m_Rect.Right)
                        {
                            empty.Width = base.m_Rect.Right - empty.Left;
                        }
                        TextDrawing.DrawString(g, base.m_Text, font, itemDisabledText, empty, buttonStringFormat);
                        if (!this.DesignMode && (this.Focused && (!isOnMenu && !isOnMenuBar)))
                        {
                            ControlPaint.DrawFocusRectangle(g, empty);
                        }
                    }
                }
                if ((this.DrawShortcutText != "") && (isOnMenu && !base.IsOnCustomizeDialog))
                {
                    TextDrawing.DrawString(g, this.DrawShortcutText, font, itemDisabledText, empty, buttonStringFormat | (eTextFormat.HidePrefix | eTextFormat.Right));
                }
                if (((this.SubItems.Count > 0) || (this.PopupType == ePopupType.Container)) && this.ShowSubItems)
                {
                    if (isOnMenu)
                    {
                        Point[] points = new Point[3];
                        points[0].X = (rectangle2.Left + rectangle2.Width) - 12;
                        points[0].Y = rectangle2.Top + ((rectangle2.Height - 8) / 2);
                        points[1].X = points[0].X;
                        points[1].Y = points[0].Y + 8;
                        points[2].X = points[0].X + 4;
                        points[2].Y = points[0].Y + 4;
                        using (SolidBrush brush36 = new SolidBrush(itemDisabledText))
                        {
                            g.FillPolygon(brush36, points);
                        }
                    }
                    else if (!this.m_SubItemsRect.IsEmpty)
                    {
                        if ((base.GetEnabled(pa.ContainerControl) && (mouseOver || this.m_Checked)) && (!base.m_Expanded && ((this.m_HotTrackingStyle != eHotTrackingStyle.None) && (this.m_HotTrackingStyle != eHotTrackingStyle.Image))))
                        {
                            if (base.m_Orientation == eOrientation.Horizontal)
                            {
                                using (Pen pen11 = new Pen(pa.Colors.ItemHotBorder))
                                {
                                    g.DrawLine(pen11, rectangle2.Left + this.m_SubItemsRect.Left, rectangle2.Top, rectangle2.Left + this.m_SubItemsRect.Left, rectangle2.Bottom - 1);
                                }
                            }
                            else
                            {
                                using (Pen pen12 = new Pen(pa.Colors.ItemHotBorder))
                                {
                                    g.DrawLine(pen12, rectangle2.Left, rectangle2.Top + this.m_SubItemsRect.Top, rectangle2.Right - 2, rectangle2.Top + this.m_SubItemsRect.Top);
                                }
                            }
                        }
                        Point[] points = new Point[3];
                        if (this.PopupSide == ePopupSide.Default)
                        {
                            if (base.m_Orientation == eOrientation.Horizontal)
                            {
                                points[0].X = (rectangle2.Left + this.m_SubItemsRect.Left) + ((this.m_SubItemsRect.Width - 5) / 2);
                                points[0].Y = (rectangle2.Top + ((this.m_SubItemsRect.Height - 3) / 2)) + 1;
                                points[1].X = points[0].X + 5;
                                points[1].Y = points[0].Y;
                                points[2].X = points[0].X + 2;
                                points[2].Y = points[0].Y + 3;
                            }
                            else
                            {
                                points[0].X = (rectangle2.Left + ((this.m_SubItemsRect.Width - 3) / 2)) + 1;
                                points[0].Y = (rectangle2.Top + this.m_SubItemsRect.Top) + ((this.m_SubItemsRect.Height - 5) / 2);
                                points[1].X = points[0].X;
                                points[1].Y = points[0].Y + 6;
                                points[2].X = points[0].X - 3;
                                points[2].Y = points[0].Y + 3;
                            }
                        }
                        else
                        {
                            switch (this.PopupSide)
                            {
                                case ePopupSide.Left:
                                    points[0].X = (rectangle2.Left + this.m_SubItemsRect.Left) + (this.m_SubItemsRect.Width / 2);
                                    points[0].Y = (rectangle2.Top + (this.m_SubItemsRect.Height / 2)) - 3;
                                    points[1].X = points[0].X;
                                    points[1].Y = points[0].Y + 6;
                                    points[2].X = points[0].X + 3;
                                    points[2].Y = points[0].Y + 3;
                                    break;

                                case ePopupSide.Right:
                                    points[0].X = ((rectangle2.Left + this.m_SubItemsRect.Left) + (this.m_SubItemsRect.Width / 2)) + 3;
                                    points[0].Y = (rectangle2.Top + (this.m_SubItemsRect.Height / 2)) - 3;
                                    points[1].X = points[0].X;
                                    points[1].Y = points[0].Y + 6;
                                    points[2].X = points[0].X - 3;
                                    points[2].Y = points[0].Y + 3;
                                    break;

                                case ePopupSide.Top:
                                    points[0].X = (rectangle2.Left + this.m_SubItemsRect.Left) + ((this.m_SubItemsRect.Width - 5) / 2);
                                    points[0].Y = (rectangle2.Top + ((this.m_SubItemsRect.Height - 3) / 2)) + 4;
                                    points[1].X = points[0].X + 6;
                                    points[1].Y = points[0].Y;
                                    points[2].X = points[0].X + 3;
                                    points[2].Y = points[0].Y - 4;
                                    break;

                                case ePopupSide.Bottom:
                                    points[0].X = ((rectangle2.Left + this.m_SubItemsRect.Left) + ((this.m_SubItemsRect.Width - 5) / 2)) + 1;
                                    points[0].Y = (rectangle2.Top + ((this.m_SubItemsRect.Height - 3) / 2)) + 1;
                                    points[1].X = points[0].X + 5;
                                    points[1].Y = points[0].Y;
                                    points[2].X = points[0].X + 2;
                                    points[2].Y = points[0].Y + 3;
                                    break;

                                default:
                                    break;
                            }
                        }
                        if (base.GetEnabled(pa.ContainerControl))
                        {
                            using (SolidBrush brush37 = new SolidBrush(pa.Colors.ItemText))
                            {
                                g.FillPolygon(brush37, points);
                            }
                        }
                        else
                        {
                            using (SolidBrush brush38 = new SolidBrush(pa.Colors.ItemDisabledText))
                            {
                                g.FillPolygon(brush38, points);
                            }
                        }
                    }
                }
                if (this.Focused && this.DesignMode)
                {
                    Rectangle r = rectangle2;
                    r.Inflate(-1, -1);
                    DesignTime.DrawDesignTimeSelection(g, r, pa.Colors.ItemDesignTimeBorder);
                }
                if (image != null)
                {
                    image.Dispose();
                }
            }
        }

        private unsafe void PaintOffice(ItemPaintArgs pa)
        {
            Graphics graphics = pa.Graphics;
            Rectangle empty = Rectangle.Empty;
            Rectangle rect = base.m_Rect;
            Rectangle r = Rectangle.Empty;
            Color controlText = SystemColors.ControlText;
            Color control = SystemColors.Control;
            if ((base.m_Parent is GenericItemContainer) && !((GenericItemContainer) base.m_Parent).BackColor.IsEmpty)
            {
                control = ((GenericItemContainer) base.m_Parent).BackColor;
            }
            else if ((base.m_Parent is SideBarPanelItem) && !((SideBarPanelItem) base.m_Parent).BackgroundStyle.BackColor1.IsEmpty)
            {
                control = ((SideBarPanelItem) base.m_Parent).BackgroundStyle.BackColor1.GetCompositeColor();
            }
            if (this.m_MouseOver && !this.m_HotForeColor.IsEmpty)
            {
                controlText = this.m_HotForeColor;
            }
            else if (!this.m_ForeColor.IsEmpty)
            {
                controlText = this.m_ForeColor;
            }
            Font font = null;
            bool isOnMenu = pa.IsOnMenu;
            bool flag2 = pa.ContainerControl is ButtonX;
            eTextFormat buttonStringFormat = pa.ButtonStringFormat;
            CompositeImage image = this.GetImage();
            font = (this.m_Font == null) ? this.GetFont(pa, false) : this.m_Font;
            if (image != null)
            {
                if (!isOnMenu && ((this.m_ImagePosition == eImagePosition.Top) || (this.m_ImagePosition == eImagePosition.Bottom)))
                {
                    empty = new Rectangle(this.m_ImageDrawRect.X, this.m_ImageDrawRect.Y + 1, rect.Width, this.m_ImageDrawRect.Height);
                }
                else
                {
                    empty = this.m_ImageDrawRect;
                }
                empty.Offset(rect.Left, rect.Top);
                empty.Offset((empty.Width - this.ImageSize.Width) / 2, (empty.Height - this.ImageSize.Height) / 2);
                empty.Width = this.ImageSize.Width;
                empty.Height = this.ImageSize.Height;
            }
            if (isOnMenu && (!this.DesignMode && ((this.MenuVisibility == eMenuVisibility.VisibleIfRecentlyUsed) && !this.RecentlyUsed)))
            {
                graphics.FillRectangle(new SolidBrush(ColorFunctions.RecentlyUsedOfficeBackColor()), base.m_Rect);
            }
            else if (flag2)
            {
                ButtonState normal = ButtonState.Normal;
                if (this.m_MouseDown)
                {
                    normal = ButtonState.Pushed;
                }
                else if (this.m_Checked || base.m_Expanded)
                {
                    normal = ButtonState.Checked;
                }
                ControlPaint.DrawButton(graphics, rect, normal);
            }
            if (!base.GetEnabled(pa.ContainerControl) && !this.DesignMode)
            {
                controlText = SystemColors.ControlDark;
                if ((image != null) && (this.m_ButtonStyle != eButtonStyle.TextOnlyAlways))
                {
                    image.DrawImage(graphics, empty);
                }
            }
            else
            {
                if (base.m_Expanded && !isOnMenu)
                {
                    graphics.FillRectangle(SystemBrushes.Control, rect);
                    BarFunctions.DrawBorder3D(graphics, rect, Border3DStyle.SunkenOuter, Border3DSide.All, control);
                }
                if (((!this.m_MouseOver || (this.m_HotTrackingStyle == eHotTrackingStyle.None)) && !base.m_Expanded) && (!this.m_Checked || (base.IsOnCustomizeMenu || base.IsOnCustomizeDialog)))
                {
                    if ((image != null) && (this.m_ButtonStyle != eButtonStyle.TextOnlyAlways))
                    {
                        if (this.m_HotTrackingStyle != eHotTrackingStyle.Color)
                        {
                            image.DrawImage(graphics, empty);
                        }
                        else if (this.m_HotTrackingStyle == eHotTrackingStyle.Color)
                        {
                            float[] singleArray1;
                            float[] singleArray2;
                            float[] singleArray3;
                            float[][] newColorMatrix = new float[][] { singleArray1, singleArray2, singleArray3 };
                            singleArray1 = new float[] { 0.2125f, 0.2125f, 0.2125f, 0f, 0f };
                            singleArray2 = new float[] { 0.5f, 0.5f, 0.5f, 0f, 0f };
                            singleArray3 = new float[] { 0.0361f, 0.0361f, 0.0361f, 0f, 0f };
                            float[] numArray2 = new float[5];
                            numArray2[3] = 1f;
                            newColorMatrix[3] = numArray2;
                            newColorMatrix[4] = new float[] { 0.2f, 0.2f, 0.2f, 0f, 1f };
                            ImageAttributes imageAttrs = new ImageAttributes();
                            imageAttrs.SetColorMatrix(new ColorMatrix(newColorMatrix));
                            image.DrawImage(graphics, empty, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttrs);
                        }
                    }
                }
                else
                {
                    if (isOnMenu || base.IsOnCustomizeDialog)
                    {
                        if (((this.m_MouseOver && (this.m_HotTrackingStyle != eHotTrackingStyle.None)) || base.m_Expanded) && (!this.m_MouseOver || (!this.DesignMode || base.IsOnCustomizeDialog)))
                        {
                            graphics.FillRectangle(SystemBrushes.Highlight, rect);
                        }
                    }
                    else if ((!this.m_MouseDown && (!this.m_Checked || (base.IsOnCustomizeMenu || base.IsOnCustomizeDialog))) && (!this.Expanded || (this.ShowSubItems && !this.IsOnMenuBar)))
                    {
                        if (!this.DesignMode)
                        {
                            if (this.m_SubItemsRect.IsEmpty)
                            {
                                if (!flag2)
                                {
                                    BarFunctions.DrawBorder3D(graphics, rect, Border3DStyle.RaisedInner, Border3DSide.All, control);
                                }
                            }
                            else
                            {
                                Rectangle rectangle6;
                                if (base.m_Orientation == eOrientation.Horizontal)
                                {
                                    rectangle6 = new Rectangle(rect.X, rect.Y, rect.Width - this.m_SubItemsRect.Width, rect.Height);
                                }
                                else
                                {
                                    rectangle6 = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height - this.m_SubItemsRect.Height);
                                }
                                BarFunctions.DrawBorder3D(graphics, rectangle6, Border3DStyle.RaisedInner, Border3DSide.All, control);
                            }
                        }
                    }
                    else if (this.m_SubItemsRect.IsEmpty)
                    {
                        if (!flag2)
                        {
                            BarFunctions.DrawBorder3D(graphics, rect, Border3DStyle.SunkenOuter, Border3DSide.All, control);
                            if (this.m_Checked && (!this.m_MouseOver && (!base.IsOnCustomizeMenu && !base.IsOnCustomizeDialog)))
                            {
                                Rectangle rectangle4 = rect;
                                rectangle4.Inflate(-1, -1);
                                graphics.FillRectangle(ColorFunctions.GetPushedBrush(this), rectangle4);
                            }
                        }
                    }
                    else if (!flag2)
                    {
                        Rectangle rectangle5;
                        if (base.m_Orientation == eOrientation.Horizontal)
                        {
                            rectangle5 = new Rectangle(rect.X, rect.Y, rect.Width - this.m_SubItemsRect.Width, rect.Height);
                        }
                        else
                        {
                            rectangle5 = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height - this.m_SubItemsRect.Height);
                        }
                        BarFunctions.DrawBorder3D(graphics, rectangle5, Border3DStyle.SunkenOuter, Border3DSide.All, control);
                        if (!this.m_MouseOver)
                        {
                            rectangle5.Inflate(-1, -1);
                            graphics.FillRectangle(ColorFunctions.GetPushedBrush(this), rectangle5);
                        }
                    }
                    if ((image == null) || (this.m_ButtonStyle == eButtonStyle.TextOnlyAlways))
                    {
                        if ((((image == null) || (this.m_ButtonStyle == eButtonStyle.TextOnlyAlways)) && this.m_Checked) && (!base.IsOnCustomizeMenu && (!base.IsOnCustomizeDialog && isOnMenu)))
                        {
                            r = new Rectangle(this.m_ImageDrawRect.X, this.m_ImageDrawRect.Y, this.m_ImageDrawRect.Width, rect.Height);
                            r.Offset(rect.Left, rect.Top);
                            this.DrawOfficeCheckBox(graphics, r);
                        }
                    }
                    else
                    {
                        r = new Rectangle(this.m_ImageDrawRect.X, this.m_ImageDrawRect.Y, this.m_ImageDrawRect.Width, rect.Height);
                        r.Offset(rect.Left, rect.Top);
                        if (!isOnMenu)
                        {
                            if (this.m_MouseDown)
                            {
                                empty.Offset(1, 1);
                            }
                        }
                        else if (!this.m_Checked || (base.IsOnCustomizeMenu || base.IsOnCustomizeDialog))
                        {
                            BarFunctions.DrawBorder3D(graphics, r, Border3DStyle.RaisedInner, Border3DSide.All, control);
                        }
                        else
                        {
                            BarFunctions.DrawBorder3D(graphics, r, Border3DStyle.SunkenOuter, Border3DSide.All, control);
                            if (!this.m_MouseOver)
                            {
                                r.Inflate(-1, -1);
                                graphics.FillRectangle(ColorFunctions.GetPushedBrush(this), r);
                            }
                        }
                        image.DrawImage(graphics, empty);
                    }
                }
                if (isOnMenu && (base.IsOnCustomizeMenu && (base.m_Visible && !base.SystemItem)))
                {
                    Rectangle rectangle7 = new Rectangle(base.m_Rect.Left, base.m_Rect.Top, base.m_Rect.Height, base.m_Rect.Height);
                    this.DrawOfficeCheckBox(graphics, rectangle7);
                }
            }
            if (isOnMenu || ((this.m_ButtonStyle != eButtonStyle.Default) || ((image == null) || (!isOnMenu && ((this.m_ImagePosition == eImagePosition.Top) || (this.m_ImagePosition == eImagePosition.Bottom))))))
            {
                if (isOnMenu)
                {
                    empty = new Rectangle(this.m_TextDrawRect.X, this.m_TextDrawRect.Y, (rect.Width - this.m_ImageDrawRect.Right) - 0x18, this.m_TextDrawRect.Height);
                }
                else
                {
                    empty = this.m_TextDrawRect;
                    if ((this.m_ImagePosition == eImagePosition.Top) || (this.m_ImagePosition == eImagePosition.Bottom))
                    {
                        if (base.m_Orientation == eOrientation.Horizontal)
                        {
                            empty = new Rectangle(this.m_TextDrawRect.X, this.m_TextDrawRect.Y, rect.Width, this.m_TextDrawRect.Height);
                        }
                        if (((this.SubItems.Count > 0) || (this.PopupType == ePopupType.Container)) && ((base.m_Orientation == eOrientation.Horizontal) && this.ShowSubItems))
                        {
                            Rectangle* rectanglePtr1 = &empty;
                            rectanglePtr1.Width -= 12;
                        }
                        buttonStringFormat |= eTextFormat.HorizontalCenter;
                    }
                }
                if ((((this.m_MouseOver && (this.m_HotTrackingStyle != eHotTrackingStyle.None)) || base.m_Expanded) && isOnMenu) && !this.DesignMode)
                {
                    controlText = SystemColors.HighlightText;
                }
                empty.Offset(rect.Left, rect.Top);
                if (!isOnMenu && (this.m_MouseDown || (this.Expanded && this.IsOnMenuBar)))
                {
                    empty.Offset(1, 1);
                }
                if (flag2)
                {
                    buttonStringFormat |= eTextFormat.HorizontalCenter;
                    Rectangle* rectanglePtr2 = &empty;
                    rectanglePtr2.Height--;
                }
                if (!base.GetEnabled(pa.ContainerControl) && !this.DesignMode)
                {
                    if ((base.m_Orientation != eOrientation.Vertical) || isOnMenu)
                    {
                        ControlPaint.DrawStringDisabled(graphics, base.m_Text, font, SystemColors.Control, empty, TextDrawing.GetStringFormat(buttonStringFormat));
                    }
                    else
                    {
                        graphics.RotateTransform(90f);
                        ControlPaint.DrawStringDisabled(graphics, base.m_Text, font, SystemColors.Control, new Rectangle(empty.Top, -empty.Right, empty.Height, empty.Width), TextDrawing.GetStringFormat(buttonStringFormat));
                        graphics.ResetTransform();
                    }
                }
                else if ((base.m_Orientation == eOrientation.Vertical) && !isOnMenu)
                {
                    graphics.RotateTransform(90f);
                    TextDrawing.DrawStringLegacy(graphics, base.m_Text, font, controlText, new Rectangle(empty.Top, -empty.Right, empty.Height, empty.Width), buttonStringFormat);
                    graphics.ResetTransform();
                }
                else
                {
                    TextDrawing.DrawString(graphics, base.m_Text, font, controlText, empty, buttonStringFormat);
                    if (!this.DesignMode && (this.Focused && (!isOnMenu && !pa.IsOnMenuBar)))
                    {
                        ControlPaint.DrawFocusRectangle(graphics, empty);
                    }
                }
            }
            if ((this.DrawShortcutText != "") && isOnMenu)
            {
                buttonStringFormat |= eTextFormat.HidePrefix | eTextFormat.Right;
                if (!base.GetEnabled(pa.ContainerControl) && !this.DesignMode)
                {
                    ControlPaint.DrawStringDisabled(graphics, this.DrawShortcutText, font, SystemColors.Control, empty, TextDrawing.GetStringFormat(buttonStringFormat));
                }
                else
                {
                    TextDrawing.DrawString(graphics, this.DrawShortcutText, font, controlText, empty, buttonStringFormat);
                }
            }
            if (((this.SubItems.Count > 0) || (this.PopupType == ePopupType.Container)) && this.ShowSubItems)
            {
                if (isOnMenu)
                {
                    Point[] points = new Point[3];
                    points[0].X = (rect.Left + rect.Width) - 12;
                    points[0].Y = rect.Top + ((rect.Height - 8) / 2);
                    points[1].X = points[0].X;
                    points[1].Y = points[0].Y + 8;
                    points[2].X = points[0].X + 4;
                    points[2].Y = points[0].Y + 4;
                    using (SolidBrush brush = new SolidBrush(controlText))
                    {
                        graphics.FillPolygon(brush, points);
                    }
                }
                else if (!this.m_SubItemsRect.IsEmpty)
                {
                    if (this.m_MouseOver && (!base.m_Expanded && (this.m_HotTrackingStyle != eHotTrackingStyle.None)))
                    {
                        Rectangle rectangle9 = new Rectangle(this.m_SubItemsRect.X, this.m_SubItemsRect.Y, this.m_SubItemsRect.Width, this.m_SubItemsRect.Height);
                        rectangle9.Offset(rect.X, rect.Y);
                        BarFunctions.DrawBorder3D(graphics, rectangle9, Border3DStyle.RaisedInner, Border3DSide.All, control);
                    }
                    else if (base.m_Expanded)
                    {
                        Rectangle rectangle10 = new Rectangle(this.m_SubItemsRect.X, this.m_SubItemsRect.Y, this.m_SubItemsRect.Width, this.m_SubItemsRect.Height);
                        rectangle10.Offset(rect.X, rect.Y);
                        BarFunctions.DrawBorder3D(graphics, rectangle10, Border3DStyle.SunkenOuter, Border3DSide.All, control);
                    }
                    Point[] points = new Point[3];
                    if (base.m_Orientation == eOrientation.Horizontal)
                    {
                        points[0].X = (rect.Left + this.m_SubItemsRect.Left) + ((this.m_SubItemsRect.Width - 5) / 2);
                        points[0].Y = (rect.Top + ((this.m_SubItemsRect.Height - 3) / 2)) + 1;
                        points[1].X = points[0].X + 5;
                        points[1].Y = points[0].Y;
                        points[2].X = points[0].X + 2;
                        points[2].Y = points[0].Y + 3;
                    }
                    else
                    {
                        points[0].X = (rect.Left + ((this.m_SubItemsRect.Width - 3) / 2)) + 1;
                        points[0].Y = (rect.Top + this.m_SubItemsRect.Top) + ((this.m_SubItemsRect.Height - 5) / 2);
                        points[1].X = points[0].X;
                        points[1].Y = points[0].Y + 6;
                        points[2].X = points[0].X - 3;
                        points[2].Y = points[0].Y + 3;
                    }
                    graphics.FillPolygon(SystemBrushes.ControlText, points);
                }
            }
            if (this.Focused && this.DesignMode)
            {
                Rectangle rectangle11 = rect;
                rectangle11.Inflate(-1, -1);
                graphics.DrawRectangle(new Pen(SystemColors.ControlText, 2f), rectangle11);
            }
            if (image != null)
            {
                image.Dispose();
            }
        }

        private unsafe void PaintThemed(ItemPaintArgs pa)
        {
            Graphics g = pa.Graphics;
            ThemeToolbar themeToolbar = pa.ThemeToolbar;
            ThemeToolbarParts button = ThemeToolbarParts.Button;
            ThemeToolbarStates normal = ThemeToolbarStates.Normal;
            eTextFormat buttonStringFormat = pa.ButtonStringFormat;
            Color controlText = SystemColors.ControlText;
            Rectangle empty = Rectangle.Empty;
            Rectangle rect = base.m_Rect;
            Font font = null;
            CompositeImage image = this.GetImage();
            font = (this.m_Font == null) ? this.GetFont(pa, false) : this.m_Font;
            bool flag = (((this.SubItems.Count > 0) || (this.PopupType == ePopupType.Container)) && this.ShowSubItems) && !this.m_SubItemsRect.IsEmpty;
            if (flag)
            {
                button = ThemeToolbarParts.SplitButton;
            }
            if (image != null)
            {
                if ((this.m_ImagePosition != eImagePosition.Top) && (this.m_ImagePosition != eImagePosition.Bottom))
                {
                    empty = new Rectangle(this.m_ImageDrawRect.X, this.m_ImageDrawRect.Y, this.m_ImageDrawRect.Width, this.m_ImageDrawRect.Height);
                }
                else
                {
                    empty = new Rectangle(this.m_ImageDrawRect.X, this.m_ImageDrawRect.Y, rect.Width, this.m_ImageDrawRect.Height);
                }
                empty.Offset(rect.Left, rect.Top);
                empty.Offset((empty.Width - this.ImageSize.Width) / 2, (empty.Height - this.ImageSize.Height) / 2);
                empty.Width = this.ImageSize.Width;
                empty.Height = this.ImageSize.Height;
            }
            if (!base.GetEnabled(pa.ContainerControl))
            {
                normal = ThemeToolbarStates.Disabled;
                controlText = pa.Colors.ItemDisabledText;
            }
            else if (this.m_MouseDown)
            {
                normal = ThemeToolbarStates.Pressed;
                controlText = pa.Colors.ItemPressedText;
            }
            else if (this.m_MouseOver && this.m_Checked)
            {
                normal = ThemeToolbarStates.HotChecked;
                controlText = pa.Colors.ItemHotText;
            }
            else if (this.m_MouseOver || base.m_Expanded)
            {
                normal = ThemeToolbarStates.Hot;
                controlText = pa.Colors.ItemHotText;
            }
            else if (!this.m_Checked)
            {
                controlText = pa.Colors.ItemText;
            }
            else
            {
                normal = ThemeToolbarStates.Checked;
                controlText = pa.Colors.ItemCheckedText;
            }
            Rectangle r = base.m_Rect;
            if ((this.m_HotTrackingStyle == eHotTrackingStyle.Image) && (image != null))
            {
                r = empty;
                r.Inflate(3, 3);
            }
            else if (flag)
            {
                r.Width -= this.m_SubItemsRect.Width;
            }
            if (this.m_HotTrackingStyle != eHotTrackingStyle.None)
            {
                themeToolbar.DrawBackground(g, button, normal, r);
            }
            if ((image != null) && (this.m_ButtonStyle != eButtonStyle.TextOnlyAlways))
            {
                if (!ReferenceEquals(normal, ThemeToolbarStates.Normal) || (this.m_HotTrackingStyle != eHotTrackingStyle.Color))
                {
                    if (!ReferenceEquals(normal, ThemeToolbarStates.Normal) || image.IsIcon)
                    {
                        image.DrawImage(g, empty);
                    }
                    else
                    {
                        ImageAttributes imageAttrs = new ImageAttributes();
                        imageAttrs.SetGamma(0.7f, ColorAdjustType.Bitmap);
                        image.DrawImage(g, empty, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttrs);
                    }
                }
                else
                {
                    float[] singleArray1;
                    float[] singleArray2;
                    float[] singleArray3;
                    float[][] newColorMatrix = new float[][] { singleArray1, singleArray2, singleArray3 };
                    singleArray1 = new float[] { 0.2125f, 0.2125f, 0.2125f, 0f, 0f };
                    singleArray2 = new float[] { 0.5f, 0.5f, 0.5f, 0f, 0f };
                    singleArray3 = new float[] { 0.0361f, 0.0361f, 0.0361f, 0f, 0f };
                    float[] numArray2 = new float[5];
                    numArray2[3] = 1f;
                    newColorMatrix[3] = numArray2;
                    newColorMatrix[4] = new float[] { 0.2f, 0.2f, 0.2f, 0f, 1f };
                    ImageAttributes imageAttrs = new ImageAttributes();
                    imageAttrs.SetColorMatrix(new ColorMatrix(newColorMatrix));
                    image.DrawImage(g, empty, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttrs);
                }
            }
            if ((this.m_ButtonStyle == eButtonStyle.ImageAndText) || ((this.m_ButtonStyle == eButtonStyle.TextOnlyAlways) || (image == null)))
            {
                Rectangle textDrawRect = this.m_TextDrawRect;
                if ((this.m_ImagePosition == eImagePosition.Top) || (this.m_ImagePosition == eImagePosition.Bottom))
                {
                    if (base.m_Orientation == eOrientation.Vertical)
                    {
                        textDrawRect = new Rectangle(this.m_TextDrawRect.X, this.m_TextDrawRect.Y, this.m_TextDrawRect.Width, this.m_TextDrawRect.Height);
                    }
                    else
                    {
                        textDrawRect = new Rectangle(this.m_TextDrawRect.X, this.m_TextDrawRect.Y, rect.Width, this.m_TextDrawRect.Height);
                        if (((this.SubItems.Count > 0) || (this.PopupType == ePopupType.Container)) && this.ShowSubItems)
                        {
                            Rectangle* rectanglePtr1 = &textDrawRect;
                            rectanglePtr1.Width -= 10;
                        }
                    }
                    buttonStringFormat |= eTextFormat.HorizontalCenter;
                }
                textDrawRect.Offset(rect.Left, rect.Top);
                if (base.m_Orientation == eOrientation.Vertical)
                {
                    g.RotateTransform(90f);
                    TextDrawing.DrawStringLegacy(g, base.m_Text, font, controlText, new Rectangle(textDrawRect.Top, -textDrawRect.Right, textDrawRect.Height, textDrawRect.Width), buttonStringFormat);
                    g.ResetTransform();
                }
                else
                {
                    if (textDrawRect.Right > base.m_Rect.Right)
                    {
                        textDrawRect.Width = base.m_Rect.Right - textDrawRect.Left;
                    }
                    TextDrawing.DrawString(g, base.m_Text, font, controlText, textDrawRect, buttonStringFormat);
                    if (!this.DesignMode && (this.Focused && (!pa.IsOnMenu && !pa.IsOnMenuBar)))
                    {
                        ControlPaint.DrawFocusRectangle(g, textDrawRect);
                    }
                }
            }
            if (flag)
            {
                button = ThemeToolbarParts.SplitButtonDropDown;
                normal = base.GetEnabled(pa.ContainerControl) ? ThemeToolbarStates.Normal : ThemeToolbarStates.Disabled;
                if ((this.m_HotTrackingStyle != eHotTrackingStyle.None) && ((this.m_HotTrackingStyle != eHotTrackingStyle.Image) && base.GetEnabled(pa.ContainerControl)))
                {
                    if (base.m_Expanded || this.m_MouseDown)
                    {
                        normal = ThemeToolbarStates.Pressed;
                    }
                    else if (this.m_MouseOver && this.m_Checked)
                    {
                        normal = ThemeToolbarStates.HotChecked;
                    }
                    else if (this.m_Checked)
                    {
                        normal = ThemeToolbarStates.Checked;
                    }
                    else if (this.m_MouseOver)
                    {
                        normal = ThemeToolbarStates.Hot;
                    }
                }
                if (base.m_Orientation == eOrientation.Horizontal)
                {
                    Rectangle subItemsRect = this.m_SubItemsRect;
                    subItemsRect.Offset(rect.X, rect.Y);
                    themeToolbar.DrawBackground(g, button, normal, subItemsRect);
                }
                else
                {
                    Rectangle subItemsRect = this.m_SubItemsRect;
                    subItemsRect.Offset(rect.X, rect.Y);
                    themeToolbar.DrawBackground(g, button, normal, subItemsRect);
                }
            }
            if (this.Focused && this.DesignMode)
            {
                Rectangle rectangle8 = rect;
                rectangle8.Inflate(-1, -1);
                DesignTime.DrawDesignTimeSelection(g, rectangle8, pa.Colors.ItemDesignTimeBorder);
            }
            if (image != null)
            {
                image.Dispose();
            }
        }

        public void Pulse()
        {
            this.Pulse(0);
        }

        public void Pulse(int pulseBeatCount)
        {
            if (!this.DesignMode && ((this.m_HotTrackingStyle != eHotTrackingStyle.None) && this.IsPulseEnabed))
            {
                this.m_PulseBeats = pulseBeatCount;
                this.m_PulseCount = 0;
                if (!this.m_Pulse)
                {
                    this.m_Pulse = true;
                    if (!this.m_MouseOver)
                    {
                        this.StartFade(1, 0);
                    }
                }
            }
        }

        public override void RecalcSize()
        {
            if (!this.SuspendLayout)
            {
                bool pulse = false;
                int pulseBeats = this.m_PulseBeats;
                if (this.m_FadeAnimation)
                {
                    this.StopFade();
                    pulse = this.m_Pulse;
                    this.m_Pulse = false;
                }
                if ((this.EffectiveStyle == eDotNetBarStyle.Office2000) && !base.IsThemed)
                {
                    this.RecalcSizeOffice();
                }
                else
                {
                    this.RecalcSizeDotNet();
                }
                base.RecalcSize();
                if (pulse)
                {
                    base.InvokeDelayed(() => this.Pulse(pulseBeats), 500);
                }
            }
        }

        private void RecalcSizeDotNet()
        {
            ButtonItemLayout.LayoutButton(this);
        }

        private unsafe void RecalcSizeOffice()
        {
            Control containerControl = this.ContainerControl as Control;
            if (IsHandleValid(containerControl))
            {
                Size imageSize;
                Graphics g = Graphics.FromHwnd(containerControl.Handle);
                g.PageUnit = GraphicsUnit.Pixel;
                this.m_TextDrawRect = Rectangle.Empty;
                this.m_ImageDrawRect = Rectangle.Empty;
                base.m_Rect = Rectangle.Empty;
                this.m_SubItemsRect = Rectangle.Empty;
                bool flag = false;
                if (this.GetImage(ImageState.Default, Color.Black) != null)
                {
                    flag = true;
                }
                if (base.m_Parent == null)
                {
                    imageSize = this.ImageSize;
                }
                else
                {
                    ImageItem parent = base.m_Parent as ImageItem;
                    if (parent == null)
                    {
                        imageSize = this.ImageSize;
                    }
                    else if (!flag || base.IsOnMenu)
                    {
                        imageSize = new Size(parent.SubItemsImageSize.Width, parent.SubItemsImageSize.Height);
                    }
                    else if (this.Orientation == eOrientation.Horizontal)
                    {
                        imageSize = new Size(this.ImageSize.Width, parent.SubItemsImageSize.Height);
                    }
                    else
                    {
                        imageSize = new Size(parent.SubItemsImageSize.Width, this.ImageSize.Height);
                    }
                }
                Font font = null;
                font = (this.m_Font == null) ? this.GetFont(null, true) : this.m_Font;
                eTextFormat stringFormat = this.GetStringFormat();
                Size size2 = ((base.m_Orientation != eOrientation.Vertical) || base.IsOnMenu) ? TextDrawing.MeasureString(g, base.m_Text, font, 0, stringFormat) : TextDrawing.MeasureStringLegacy(g, base.m_Text, font, Size.Empty, stringFormat);
                if (base.IsOnMenu)
                {
                    Size* sizePtr1 = &imageSize;
                    sizePtr1.Width += 4;
                    base.m_Rect.Height = (size2.Height <= imageSize.Height) ? (imageSize.Height + 4) : (size2.Height + 4);
                    Rectangle* rectanglePtr1 = &base.m_Rect;
                    rectanglePtr1.Height += this.m_VerticalPadding;
                    this.m_ImageDrawRect = !base.IsOnCustomizeMenu ? new Rectangle(0, 0, imageSize.Width, base.m_Rect.Height) : new Rectangle(base.m_Rect.Height, 0, base.m_Rect.Height, base.m_Rect.Height);
                    base.m_Rect.Width = size2.Width;
                    if (this.DrawShortcutText != "")
                    {
                        Size size3 = TextDrawing.MeasureString(g, this.DrawShortcutText, font, 0, stringFormat);
                        Rectangle* rectanglePtr2 = &base.m_Rect;
                        rectanglePtr2.Width += size3.Width + 14;
                    }
                    this.m_TextDrawRect = new Rectangle(this.m_ImageDrawRect.Right + 2, (base.m_Rect.Height - size2.Height) / 2, base.m_Rect.Width, size2.Height);
                    Rectangle* rectanglePtr3 = &base.m_Rect;
                    rectanglePtr3.Width += (this.m_ImageDrawRect.Right + 2) + 0x18;
                    Rectangle* rectanglePtr4 = &base.m_Rect;
                    rectanglePtr4.Width += this.m_HorizontalPadding;
                }
                else
                {
                    if ((base.m_Orientation == eOrientation.Horizontal) && ((this.m_ImagePosition == eImagePosition.Left) || (this.m_ImagePosition == eImagePosition.Right)))
                    {
                        Size* sizePtr2 = &imageSize;
                        sizePtr2.Width += 10;
                        base.m_Rect.Height = (size2.Height <= imageSize.Height) ? (imageSize.Height + 6) : (size2.Height + 6);
                        Rectangle* rectanglePtr5 = &base.m_Rect;
                        rectanglePtr5.Height += this.m_VerticalPadding;
                        this.m_ImageDrawRect = Rectangle.Empty;
                        if ((this.m_ButtonStyle != eButtonStyle.TextOnlyAlways) && flag)
                        {
                            this.m_ImageDrawRect = new Rectangle(0, (base.m_Rect.Height - imageSize.Height) / 2, imageSize.Width, imageSize.Height);
                        }
                        this.m_TextDrawRect = Rectangle.Empty;
                        if ((this.m_ButtonStyle != eButtonStyle.Default) || !flag)
                        {
                            if (this.m_ImageDrawRect.Right > 0)
                            {
                                base.m_Rect.Width = size2.Width + 1;
                                this.m_TextDrawRect = new Rectangle(this.m_ImageDrawRect.Right - 2, 2, base.m_Rect.Width, base.m_Rect.Height - 4);
                            }
                            else
                            {
                                base.m_Rect.Width = size2.Width + 6;
                                this.m_TextDrawRect = new Rectangle(3, 2, base.m_Rect.Width, base.m_Rect.Height - 4);
                            }
                        }
                        Rectangle* rectanglePtr6 = &base.m_Rect;
                        rectanglePtr6.Width += this.m_ImageDrawRect.Right;
                        Rectangle* rectanglePtr7 = &base.m_Rect;
                        rectanglePtr7.Width += this.m_HorizontalPadding;
                    }
                    else if (base.m_Orientation == eOrientation.Horizontal)
                    {
                        base.m_Rect.Width = (size2.Width <= imageSize.Width) ? (imageSize.Width + 6) : (size2.Width + 6);
                        base.m_Rect.Height = (imageSize.Height + size2.Height) + 10;
                        Rectangle* rectanglePtr8 = &base.m_Rect;
                        rectanglePtr8.Width += this.m_HorizontalPadding;
                        Rectangle* rectanglePtr9 = &base.m_Rect;
                        rectanglePtr9.Height += this.m_VerticalPadding;
                        if (this.m_ImagePosition == eImagePosition.Top)
                        {
                            this.m_ImageDrawRect = new Rectangle(0, this.m_VerticalPadding / 2, base.m_Rect.Width, imageSize.Height + 2);
                            this.m_TextDrawRect = new Rectangle((base.m_Rect.Width - size2.Width) / 2, this.m_ImageDrawRect.Bottom + 2, size2.Width, size2.Height + 5);
                        }
                        else
                        {
                            this.m_TextDrawRect = new Rectangle((base.m_Rect.Width - size2.Width) / 2, this.m_VerticalPadding / 2, size2.Width, size2.Height + 2);
                            this.m_ImageDrawRect = new Rectangle(0, this.m_TextDrawRect.Bottom + 2, base.m_Rect.Width, imageSize.Height + 5);
                        }
                    }
                    else
                    {
                        base.m_Rect.Width = ((size2.Height <= imageSize.Height) || (this.m_ButtonStyle == eButtonStyle.Default)) ? (imageSize.Width + 6) : (size2.Height + 6);
                        Rectangle* rectanglePtr10 = &base.m_Rect;
                        rectanglePtr10.Width += this.m_HorizontalPadding;
                        base.m_Rect.Height = ((this.m_ButtonStyle != eButtonStyle.Default) || !flag) ? (!flag ? (size2.Width + 6) : ((imageSize.Height + size2.Width) + 12)) : (imageSize.Height + 6);
                        if ((this.m_ImagePosition != eImagePosition.Top) && (this.m_ImagePosition != eImagePosition.Left))
                        {
                            this.m_TextDrawRect = new Rectangle((base.m_Rect.Width - size2.Height) / 2, 0, size2.Height, size2.Width + 5);
                            if (flag)
                            {
                                this.m_ImageDrawRect = new Rectangle(0, this.m_TextDrawRect.Bottom + 2, base.m_Rect.Width, imageSize.Height + 5);
                            }
                        }
                        else
                        {
                            if (flag)
                            {
                                this.m_ImageDrawRect = new Rectangle(0, 0, base.m_Rect.Width, imageSize.Height + 5);
                            }
                            this.m_TextDrawRect = new Rectangle((base.m_Rect.Width - size2.Height) / 2, this.m_ImageDrawRect.Bottom + 2, size2.Height, size2.Width + 5);
                        }
                        Rectangle* rectanglePtr11 = &base.m_Rect;
                        rectanglePtr11.Height += this.m_VerticalPadding;
                    }
                    if (((this.SubItems.Count > 0) || (this.PopupType == ePopupType.Container)) && (this.ShowSubItems && (!this.IsOnMenuBar || (this.GetImage() != null))))
                    {
                        if (base.m_Orientation == eOrientation.Horizontal)
                        {
                            this.m_SubItemsRect = new Rectangle(base.m_Rect.Right, 0, 12, base.m_Rect.Height);
                            Rectangle* rectanglePtr12 = &base.m_Rect;
                            rectanglePtr12.Width += this.m_SubItemsRect.Width;
                        }
                        else
                        {
                            this.m_SubItemsRect = new Rectangle(0, base.m_Rect.Bottom, base.m_Rect.Width, 12);
                            Rectangle* rectanglePtr13 = &base.m_Rect;
                            rectanglePtr13.Height += this.m_SubItemsRect.Height;
                        }
                    }
                }
                g.Dispose();
                containerControl = null;
            }
        }

        protected virtual void RenderButton(ItemPaintArgs p)
        {
            BaseRenderer renderer = p.Renderer;
            if (renderer != null)
            {
                p.ButtonItemRendererEventArgs.Graphics = p.Graphics;
                p.ButtonItemRendererEventArgs.ButtonItem = this;
                p.ButtonItemRendererEventArgs.ItemPaintArgs = p;
                renderer.DrawButtonItem(p.ButtonItemRendererEventArgs);
            }
            else
            {
                ButtonItemPainter painter = PainterFactory.CreateButtonPainter(this);
                if (painter != null)
                {
                    painter.PaintButton(this, p);
                }
                else if (this.EffectiveStyle == eDotNetBarStyle.Office2000)
                {
                    this.PaintOffice(p);
                }
                else
                {
                    this.PaintDotNet(p);
                }
            }
            if (!string.IsNullOrEmpty(this._NotificationMarkText))
            {
                NotificationMarkPainter.Paint(p.Graphics, this.Bounds, this._NotificationMarkPosition, this._NotificationMarkText, new Size(this._NotificationMarkSize, this._NotificationMarkSize), this._NotificationMarkOffset, this._NotificationMarkColor);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFixedSize()
        {
            TypeDescriptor.GetProperties(this)["FixedSize"].SetValue(this, Size.Empty);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetImageFixedSize()
        {
            Size size = new Size();
            this.ImageFixedSize = size;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetNotificationMarkColor()
        {
            this.NotificationMarkColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetNotificationMarkOffset()
        {
            this.NotificationMarkOffset = DefaultNotificationMarkOffset;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSymbolColor()
        {
            this.SymbolColor = Color.Empty;
        }

        protected internal override void Serialize(ItemSerializationContext context)
        {
            base.Serialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            itemXmlElement.SetAttribute("ImagePosition", XmlConvert.ToString((int) this.m_ImagePosition));
            itemXmlElement.SetAttribute("ButtonStyle", XmlConvert.ToString((int) this.m_ButtonStyle));
            itemXmlElement.SetAttribute("Checked", XmlConvert.ToString(this.m_Checked));
            itemXmlElement.SetAttribute("VerticalPadding", XmlConvert.ToString(this.m_VerticalPadding));
            itemXmlElement.SetAttribute("HorizontalPadding", XmlConvert.ToString(this.m_HorizontalPadding));
            itemXmlElement.SetAttribute("MenuVisibility", XmlConvert.ToString((int) this.m_MenuVisibility));
            itemXmlElement.SetAttribute("RecentlyUsed", XmlConvert.ToString(this.m_RecentlyUsed));
            if (this.m_AlternateShortcutText != "")
            {
                itemXmlElement.SetAttribute("AlternateShortcutText", this.m_AlternateShortcutText);
            }
            if (!this.m_ForeColor.IsEmpty)
            {
                itemXmlElement.SetAttribute("forecolor", BarFunctions.ColorToString(this.m_ForeColor));
            }
            if (this.m_HotTrackingStyle != eHotTrackingStyle.Default)
            {
                itemXmlElement.SetAttribute("hottrack", XmlConvert.ToString((int) this.m_HotTrackingStyle));
            }
            if (this.m_HotFontBold)
            {
                itemXmlElement.SetAttribute("hotfb", XmlConvert.ToString(this.m_HotFontBold));
            }
            if (this.m_HotFontUnderline)
            {
                itemXmlElement.SetAttribute("hotfu", XmlConvert.ToString(this.m_HotFontUnderline));
            }
            if (!this.m_HotForeColor.IsEmpty)
            {
                itemXmlElement.SetAttribute("hotclr", BarFunctions.ColorToString(this.m_HotForeColor));
            }
            if (this.m_OptionGroup != "")
            {
                itemXmlElement.SetAttribute("optiongroup", this.m_OptionGroup);
            }
            if (this.m_FontBold)
            {
                itemXmlElement.SetAttribute("fontbold", XmlConvert.ToString(this.m_FontBold));
            }
            if (this.m_FontItalic)
            {
                itemXmlElement.SetAttribute("fontitalic", XmlConvert.ToString(this.m_FontItalic));
            }
            if (this.m_FontUnderline)
            {
                itemXmlElement.SetAttribute("fontunderline", XmlConvert.ToString(this.m_FontUnderline));
            }
            if (this.m_AutoExpandOnClick)
            {
                itemXmlElement.SetAttribute("autoexpandclick", XmlConvert.ToString(this.m_AutoExpandOnClick));
            }
            if (this.m_CustomColorName != "")
            {
                itemXmlElement.SetAttribute("CustomColorName", this.m_CustomColorName);
            }
            if (this.m_ColorTable != eButtonColor.Orange)
            {
                itemXmlElement.SetAttribute("ColorTable", Enum.GetName(this.m_ColorTable.GetType(), this.m_ColorTable));
            }
            XmlElement newChild = null;
            XmlElement element3 = null;
            if ((this.m_Image != null) || ((this.m_ImageIndex >= 0) || ((this.m_HoverImage != null) || ((this.m_HoverImageIndex >= 0) || ((this.m_DisabledImage != null) || ((this.m_DisabledImageIndex >= 0) || ((this.m_PressedImage != null) || ((this.m_PressedImageIndex >= 0) || ((this.m_Icon != null) || (this.m_ImageSmall != null))))))))))
            {
                newChild = itemXmlElement.OwnerDocument.CreateElement("images");
                itemXmlElement.AppendChild(newChild);
                if (this.m_ImageIndex >= 0)
                {
                    newChild.SetAttribute("imageindex", XmlConvert.ToString(this.m_ImageIndex));
                }
                if (this.m_HoverImageIndex >= 0)
                {
                    newChild.SetAttribute("hoverimageindex", XmlConvert.ToString(this.m_HoverImageIndex));
                }
                if (this.m_DisabledImageIndex >= 0)
                {
                    newChild.SetAttribute("disabledimageindex", XmlConvert.ToString(this.m_DisabledImageIndex));
                }
                if (this.m_PressedImageIndex >= 0)
                {
                    newChild.SetAttribute("pressedimageindex", XmlConvert.ToString(this.m_PressedImageIndex));
                }
                if (this.m_Image != null)
                {
                    element3 = itemXmlElement.OwnerDocument.CreateElement("image");
                    element3.SetAttribute("type", "default");
                    newChild.AppendChild(element3);
                    BarFunctions.SerializeImage(this.m_Image, element3);
                }
                if (this.m_ImageSmall != null)
                {
                    element3 = itemXmlElement.OwnerDocument.CreateElement("imagesmall");
                    element3.SetAttribute("type", "small");
                    newChild.AppendChild(element3);
                    BarFunctions.SerializeImage(this.m_ImageSmall, element3);
                }
                if (this.m_HoverImage != null)
                {
                    element3 = itemXmlElement.OwnerDocument.CreateElement("image");
                    element3.SetAttribute("type", "hover");
                    newChild.AppendChild(element3);
                    BarFunctions.SerializeImage(this.m_HoverImage, element3);
                }
                if ((this.m_DisabledImage != null) && this.m_DisabledImageCustom)
                {
                    element3 = itemXmlElement.OwnerDocument.CreateElement("image");
                    element3.SetAttribute("type", "disabled");
                    newChild.AppendChild(element3);
                    BarFunctions.SerializeImage(this.m_DisabledImage, element3);
                }
                if (this.m_PressedImage != null)
                {
                    element3 = itemXmlElement.OwnerDocument.CreateElement("image");
                    element3.SetAttribute("type", "pressed");
                    newChild.AppendChild(element3);
                    BarFunctions.SerializeImage(this.m_PressedImage, element3);
                }
                if (this.m_Icon != null)
                {
                    element3 = itemXmlElement.OwnerDocument.CreateElement("image");
                    element3.SetAttribute("type", "icon");
                    newChild.AppendChild(element3);
                    BarFunctions.SerializeIcon(this.m_Icon, element3);
                }
            }
        }

        internal void SetChecked(bool b)
        {
            this.m_Checked = b;
        }

        internal void SetImageIndex(int iImageIndex)
        {
            this.m_ImageIndex = iImageIndex;
        }

        internal void SetMouseDown(bool mouseDown)
        {
            this.m_MouseDown = mouseDown;
        }

        private void SetMouseOver(bool value)
        {
            if (value != this.m_MouseOver)
            {
                if (this.m_Pulse)
                {
                    if (this.m_StopPulseOnMouseOver)
                    {
                        this.m_Pulse = false;
                    }
                    this.StopFade();
                }
                if (((this.IsFadeEnabled || this.m_Pulse) && (base.GetEnabled() && (this.Displayed && (this.Visible && (this.WidthInternal > 0))))) && (this.HeightInternal > 0))
                {
                    int direction = value ? 1 : -1;
                    this.m_MouseOver = value;
                    this.StartFade(direction, value ? 10 : 0xff);
                }
                else
                {
                    this.m_MouseOver = value;
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFixedSize() => 
            !this.m_FixedSize.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeForeColor() => 
            !this.m_ForeColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeHotForeColor() => 
            !this.m_HotForeColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImageFixedSize() => 
            !this.m_ImageSizeOverride.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeNotificationMarkColor() => 
            !this._NotificationMarkColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeNotificationMarkOffset() => 
            this._NotificationMarkOffset != DefaultNotificationMarkOffset;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSymbolColor() => 
            !this._SymbolColor.IsEmpty;

        private void StartFade(int direction, int initialAlpha)
        {
            bool flag = false;
            this.m_FadeImageLock.AcquireReaderLock(-1);
            try
            {
                flag = ReferenceEquals(this.m_ImageState2, null);
            }
            finally
            {
                this.m_FadeImageLock.ReleaseReaderLock();
            }
            if (flag)
            {
                bool mouseOver = this.m_MouseOver;
                this.m_MouseOver = true;
                try
                {
                    bool isReaderLockHeld = this.m_FadeImageLock.IsReaderLockHeld;
                    LockCookie lockCookie = new LockCookie();
                    if (isReaderLockHeld)
                    {
                        lockCookie = this.m_FadeImageLock.UpgradeToWriterLock(-1);
                    }
                    else
                    {
                        this.m_FadeImageLock.AcquireWriterLock(-1);
                    }
                    try
                    {
                        this.m_ImageState2 = this.GetCurrentStateImage();
                    }
                    finally
                    {
                        if (isReaderLockHeld)
                        {
                            this.m_FadeImageLock.DowngradeFromWriterLock(ref lockCookie);
                        }
                        else
                        {
                            this.m_FadeImageLock.ReleaseWriterLock();
                        }
                    }
                }
                finally
                {
                    this.m_MouseOver = mouseOver;
                }
            }
            this.m_Direction = direction;
            this.m_Alpha = initialAlpha;
            FadeAnimator.Fade(this, new EventHandler(this.OnFadeChanged));
            this.m_FadeAnimation = true;
        }

        internal void StartImageAnimation(System.Drawing.Image image)
        {
            if (ImageAnimator.CanAnimate(image))
            {
                this._CurrentlyAnimatingImage = true;
                this._AnimateImage = image;
                ImageAnimator.Animate(image, new EventHandler(this.OnFrameChanged));
            }
        }

        internal void StopFade()
        {
            if (this.m_FadeAnimation)
            {
                this.m_FadeAnimation = false;
                FadeAnimator.StopFade(this, new EventHandler(this.OnFadeChanged));
                bool flag = false;
                this.m_FadeImageLock.AcquireReaderLock(-1);
                try
                {
                    flag = !ReferenceEquals(this.m_ImageState2, null);
                }
                finally
                {
                    this.m_FadeImageLock.ReleaseReaderLock();
                }
                if (flag)
                {
                    this.DisposeFadeImage();
                }
                if (this.m_Alpha > 230)
                {
                    this.m_Alpha = 0xff;
                }
                else if (this.m_Alpha < 0)
                {
                    this.m_Alpha = 0;
                }
                this.Invalidate();
            }
        }

        internal void StopImageAnimation()
        {
            if (this._CurrentlyAnimatingImage)
            {
                this._CurrentlyAnimatingImage = false;
                System.Drawing.Image image = this._AnimateImage;
                this._AnimateImage = null;
                if (image != null)
                {
                    ImageAnimator.StopAnimate(image, new EventHandler(this.OnFrameChanged));
                    image.SelectActiveFrame(new FrameDimension(image.FrameDimensionsList[0]), 0);
                }
            }
        }

        public void StopPulse()
        {
            if (this.m_Pulse)
            {
                this.m_Pulse = false;
                if (this.m_MouseOver)
                {
                    this.SetMouseOver(false);
                }
                this.StopFade();
            }
        }

        protected override void TextMarkupLinkClick(object sender, EventArgs e)
        {
            HyperLink link = sender as HyperLink;
            if (link != null)
            {
                this.OnMarkupLinkClick(new MarkupLinkClickEventArgs(link.Name, link.HRef));
            }
            base.TextMarkupLinkClick(sender, e);
        }

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether images assigned to the button are disposed when button is disposed. Default value is false.")]
        public bool AutoDisposeImages
        {
            get => 
                this._AutoDisposeImages;
            set => 
                this._AutoDisposeImages = value;
        }

        [DefaultValue(""), Description("Specifies maximum of 2 character text displayed inside of the notification mark on top of the button."), Category("Appearance")]
        public string NotificationMarkText
        {
            get => 
                this._NotificationMarkText;
            set
            {
                if (value != this._NotificationMarkText)
                {
                    string oldValue = this._NotificationMarkText;
                    this._NotificationMarkText = value;
                    this.OnNotificationMarkTextChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates the position of the notification marker within the bounds of the button."), DefaultValue(1), Category("Appearance")]
        public eNotificationMarkPosition NotificationMarkPosition
        {
            get => 
                this._NotificationMarkPosition;
            set
            {
                if (value != this._NotificationMarkPosition)
                {
                    eNotificationMarkPosition oldValue = this._NotificationMarkPosition;
                    this._NotificationMarkPosition = value;
                    this.OnNotificationMarkPositionChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Description("Specifies diameter of notification mark. When set to 0 system default value is used."), DefaultValue(0)]
        public int NotificationMarkSize
        {
            get => 
                this._NotificationMarkSize;
            set
            {
                if (value != this._NotificationMarkSize)
                {
                    int oldValue = this._NotificationMarkSize;
                    this._NotificationMarkSize = value;
                    this.OnNotificationMarkSizeChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Description("Indicates background color of the notification mark.")]
        public Color NotificationMarkColor
        {
            get => 
                this._NotificationMarkColor;
            set
            {
                this._NotificationMarkColor = value;
                this.Refresh();
            }
        }

        [Description("Specifies the offset for the notification mark relative to its position."), Category("Appearance")]
        public Point NotificationMarkOffset
        {
            get => 
                this._NotificationMarkOffset;
            set
            {
                if (value != this._NotificationMarkOffset)
                {
                    Point oldValue = this._NotificationMarkOffset;
                    this._NotificationMarkOffset = value;
                    this.OnNotificationMarkOffsetChanged(oldValue, value);
                }
            }
        }

        [DevCoBrowsable(true), Browsable(true), Description("The alignment of the image in relation to text displayed by this item."), DefaultValue(0), Category("Appearance")]
        public virtual eImagePosition ImagePosition
        {
            get => 
                this.m_ImagePosition;
            set
            {
                if (this.m_ImagePosition != value)
                {
                    this.m_ImagePosition = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "ImagePosition");
                    }
                    this.NeedRecalcSize = true;
                    if (this.Parent != null)
                    {
                        this.Parent.NeedRecalcSize = true;
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [Browsable(true), DefaultValue(""), Description("Indicates custom color table name for the button when Office 2007 style is used."), DevCoBrowsable(false), Category("Appearance")]
        public virtual string CustomColorName
        {
            get => 
                this.m_CustomColorName;
            set
            {
                this.m_CustomColorName = value;
                this.Refresh();
            }
        }

        [DefaultValue(2), Browsable(true), DevCoBrowsable(false), Category("Appearance"), Description("Indicates predefined color of button when Office 2007 style is used.")]
        public virtual eButtonColor ColorTable
        {
            get => 
                this.m_ColorTable;
            set
            {
                if (this.m_ColorTable != value)
                {
                    this.m_ColorTable = value;
                    this.m_CashedColorName = Enum.GetName(typeof(eButtonColor), this.m_ColorTable);
                    this.Refresh();
                }
            }
        }

        [Browsable(true), Description("Determines the style of the button."), DefaultValue(0), Category("Appearance"), DevCoBrowsable(true)]
        public virtual eButtonStyle ButtonStyle
        {
            get => 
                this.m_ButtonStyle;
            set
            {
                if (this.m_ButtonStyle != value)
                {
                    this.m_ButtonStyle = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "ButtonStyle");
                    }
                    this.NeedRecalcSize = true;
                    if (this.Displayed && (base.m_Parent != null))
                    {
                        this.RecalcSize();
                        base.m_Parent.SubItemSizeChanged(this);
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [DevCoBrowsable(true), Category("Behavior"), DefaultValue(false), Browsable(true), Description("Indicates whether the item will auto-expand (display pop-up menu or toolbar) when clicked.")]
        public virtual bool AutoExpandOnClick
        {
            get => 
                this.m_AutoExpandOnClick;
            set => 
                this.m_AutoExpandOnClick = value;
        }

        [Category("Appearance"), Description("Indicates color of the Symbol.")]
        public Color SymbolColor
        {
            get => 
                this._SymbolColor;
            set
            {
                this._SymbolColor = value;
                this.Refresh();
            }
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the symbol displayed on face of the button instead of the image. Setting the symbol overrides the image setting."), DefaultValue(""), Category("Appearance")]
        public string Symbol
        {
            get => 
                this._Symbol;
            set
            {
                if (value != this._Symbol)
                {
                    string oldValue = this._Symbol;
                    this._Symbol = value;
                    this.OnSymbolChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), DefaultValue((float) 0f), Description("Indicates the size of the symbol in points.")]
        public float SymbolSize
        {
            get => 
                this._SymbolSize;
            set
            {
                if (value != this._SymbolSize)
                {
                    float oldValue = this._SymbolSize;
                    this._SymbolSize = value;
                    this.OnSymbolSizeChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Description("Specifies the Button icon. Icons support multiple image sizes and alpha blending."), DefaultValue((string) null), DevCoBrowsable(true), Browsable(true)]
        public virtual System.Drawing.Icon Icon
        {
            get => 
                this.m_Icon;
            set
            {
                this.NeedRecalcSize = true;
                this.m_Icon = value;
                this.OnImageChanged();
                base.OnAppearanceChanged();
                this.Refresh();
            }
        }

        [Browsable(true), Category("Appearance"), Description("Specifies the Button image which is used when button background is black or very dark. Image is used when button text is white. This is provided for Metro style applications."), DefaultValue((string) null), DevCoBrowsable(true)]
        public System.Drawing.Image ImageAlt
        {
            get => 
                this._ImageAlt;
            set
            {
                this._ImageAlt = value;
                base.OnAppearanceChanged();
                this.Refresh();
            }
        }

        [Category("Appearance"), Browsable(true), DefaultValue((string) null), DevCoBrowsable(true), Description("The image that will be displayed on the face of the item.")]
        public System.Drawing.Image Image
        {
            get => 
                this.m_Image;
            set
            {
                this.NeedRecalcSize = true;
                this.m_Image = value;
                this.OnImageChanged();
                base.OnAppearanceChanged();
                this.Refresh();
            }
        }

        [Browsable(true), Category("Appearance"), Description("Specifies the small Button image used by Ribbon control when small image variant is needed"), DefaultValue((string) null), DevCoBrowsable(true)]
        public virtual System.Drawing.Image ImageSmall
        {
            get => 
                this.m_ImageSmall;
            set
            {
                this.m_ImageSmall = value;
                if (!this.m_ImageSizeOverride.IsEmpty || this.UseSmallImageResolved)
                {
                    this.NeedRecalcSize = true;
                    base.OnAppearanceChanged();
                    this.OnImageChanged();
                    this.Refresh();
                }
            }
        }

        private bool UseSmallImageResolved =>
            this.m_UseSmallImage;

        [Description("Indicates image size that is used by the button when multiple ImageList controls are used as source for button image."), DefaultValue(-1), Category("Image")]
        public virtual eButtonImageListSelection ImageListSizeSelection
        {
            get => 
                this._ImageListSizeSelection;
            set
            {
                this._ImageListSizeSelection = value;
                this.NeedRecalcSize = true;
                this.OnImageChanged();
                base.OnAppearanceChanged();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseSmallImage
        {
            get => 
                this.m_UseSmallImage;
            set
            {
                if (this.m_UseSmallImage != value)
                {
                    this.m_UseSmallImage = value;
                    if (this.m_ImageSmall != null)
                    {
                        this.NeedRecalcSize = true;
                        this.OnImageChanged();
                        base.OnAppearanceChanged();
                    }
                }
            }
        }

        [Browsable(true), Description("The image list image index of the image that will be displayed on the face of the item."), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter)), DefaultValue(-1), DevCoBrowsable(true), Category("Appearance")]
        public int ImageIndex
        {
            get => 
                this.m_ImageIndex;
            set
            {
                if (this.m_ImageCachedIdx != null)
                {
                    this.m_ImageCachedIdx.Dispose();
                }
                this.m_ImageCachedIdx = null;
                if (this.m_ImageIndex != value)
                {
                    this.m_ImageIndex = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "ImageIndex");
                    }
                    if (base.m_Parent != null)
                    {
                        this.OnImageChanged();
                        this.NeedRecalcSize = true;
                        this.Refresh();
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        internal bool CanAnimateImage =>
            this._CanAnimateImage;

        internal bool CurrentlyAnimatingImage =>
            this._CurrentlyAnimatingImage;

        [Browsable(true), Category("Appearance"), DefaultValue((string) null), Description("The image that will be displayed when mouse hovers over the item."), DevCoBrowsable(true)]
        public virtual System.Drawing.Image HoverImage
        {
            get => 
                this.m_HoverImage;
            set
            {
                this.m_HoverImage = value;
                base.OnAppearanceChanged();
            }
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DevCoBrowsable(true), TypeConverter(typeof(ImageIndexConverter)), DefaultValue(-1), Browsable(true), Description("The image list image index of the image that will be displayed when mouse hovers over the item."), Category("Appearance")]
        public virtual int HoverImageIndex
        {
            get => 
                this.m_HoverImageIndex;
            set
            {
                if (this.m_HoverImageIndex != value)
                {
                    this.m_HoverImageIndex = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "HoverImageIndex");
                    }
                    this.Refresh();
                    base.OnAppearanceChanged();
                }
            }
        }

        [Category("Appearance"), DevCoBrowsable(true), Description("The image that will be displayed when item is pressed."), DefaultValue((string) null), Browsable(true)]
        public virtual System.Drawing.Image PressedImage
        {
            get => 
                this.m_PressedImage;
            set
            {
                this.m_PressedImage = value;
                base.OnAppearanceChanged();
            }
        }

        [DevCoBrowsable(true), Browsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue(-1), Description("The image list image index of the image that will be displayed when item is pressed."), Category("Appearance"), TypeConverter(typeof(ImageIndexConverter))]
        public virtual int PressedImageIndex
        {
            get => 
                this.m_PressedImageIndex;
            set
            {
                if (this.m_PressedImageIndex != value)
                {
                    this.m_PressedImageIndex = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "PressedImageIndex");
                    }
                    base.OnAppearanceChanged();
                    this.Refresh();
                }
            }
        }

        [Browsable(true), DefaultValue((string) null), DevCoBrowsable(true), Description("The image that will be displayed when item is disabled."), Category("Appearance")]
        public System.Drawing.Image DisabledImage
        {
            get => 
                this.m_DisabledImageCustom ? this.m_DisabledImage : null;
            set
            {
                this.m_DisabledImage = value;
                this.m_DisabledImageCustom = value != null;
                base.OnAppearanceChanged();
            }
        }

        [Category("Appearance"), DefaultValue(-1), TypeConverter(typeof(ImageIndexConverter)), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true), Description("The image list image index of the image that will be displayed when item is disabled."), DevCoBrowsable(true)]
        public int DisabledImageIndex
        {
            get => 
                this.m_DisabledImageIndex;
            set
            {
                if (this.m_DisabledImageIndex != value)
                {
                    if (this.m_DisabledImage != null)
                    {
                        this.m_DisabledImage.Dispose();
                    }
                    this.m_DisabledImage = null;
                    this.m_DisabledImageIndex = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "DisabledImageIndex");
                    }
                    this.Refresh();
                }
            }
        }

        internal bool IgnoreAlpha
        {
            get => 
                this.m_IgnoreAlpha;
            set => 
                this.m_IgnoreAlpha = value;
        }

        [Browsable(true), DevCoBrowsable(false)]
        public Size ImageFixedSize
        {
            get => 
                this.m_ImageSizeOverride;
            set
            {
                this.m_ImageSizeOverride = value;
                this.OnImageChanged();
                if ((base.m_Parent != null) && (base.m_Parent is ImageItem))
                {
                    ((ImageItem) base.m_Parent).RefreshImageSize();
                }
            }
        }

        [Browsable(true), Category("Layout"), DevCoBrowsable(false), Description("Indicates fixed size of the button.")]
        public virtual Size FixedSize
        {
            get => 
                this.m_FixedSize;
            set
            {
                if (value.Width < 0)
                {
                    value.Width = 0;
                }
                if (value.Height < 0)
                {
                    value.Height = 0;
                }
                this.m_FixedSize = value;
                this.NeedRecalcSize = true;
                base.OnAppearanceChanged();
            }
        }

        private Size IconSize
        {
            get
            {
                Size size = new Size(0x10, 0x10);
                IBarImageSize barImageSize = null;
                if (this._ItemPaintArgs != null)
                {
                    barImageSize = this._ItemPaintArgs.ContainerControl as IBarImageSize;
                }
                if (barImageSize == null)
                {
                    barImageSize = this.ContainerControl as IBarImageSize;
                }
                try
                {
                    eBarImageSize imageListSize = this.GetImageListSize(barImageSize);
                    if ((barImageSize != null) && (imageListSize != eBarImageSize.Default))
                    {
                        if (imageListSize == eBarImageSize.Medium)
                        {
                            size = new Size(0x18, 0x18);
                        }
                        else if (imageListSize == eBarImageSize.Large)
                        {
                            size = new Size(0x20, 0x20);
                        }
                    }
                    else if ((base.m_Parent is SideBarPanelItem) && (((SideBarPanelItem) base.m_Parent).ItemImageSize != eBarImageSize.Default))
                    {
                        eBarImageSize itemImageSize = ((SideBarPanelItem) base.m_Parent).ItemImageSize;
                        if (itemImageSize == eBarImageSize.Medium)
                        {
                            size = new Size(0x18, 0x18);
                        }
                        else if (itemImageSize == eBarImageSize.Large)
                        {
                            size = new Size(0x20, 0x20);
                        }
                    }
                }
                catch (Exception)
                {
                }
                return size;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool UseParentSubItemsImageSize =>
            true;

        protected virtual bool IsFadeEnabled
        {
            get
            {
                eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
                if (this.DesignMode || ((this.m_HotTrackingStyle == eHotTrackingStyle.None) || (!this._FadeEnabled || (TextDrawing.UseTextRenderer || ((effectiveStyle == eDotNetBarStyle.Office2010) || ((effectiveStyle == eDotNetBarStyle.Windows7) || StyleManager.IsMetro(effectiveStyle)))))))
                {
                    return false;
                }
                if (WinApi.IsGlassEnabled && ((this.Parent is CaptionItemContainer) || ((this.Parent is RibbonTabItemContainer) && (effectiveStyle == eDotNetBarStyle.Office2010))))
                {
                    return false;
                }
                Control containerControl = this.ContainerControl as Control;
                return ((containerControl != null) && (!(containerControl is ItemControl) ? (!(containerControl is Bar) ? ((containerControl is ButtonX) && ((ButtonX) containerControl).IsFadeEnabled) : ((Bar) containerControl).IsFadeEnabled) : ((ItemControl) containerControl).IsFadeEnabled));
            }
        }

        protected virtual bool IsPulseEnabed =>
            true;

        [Browsable(false)]
        public bool IsPulsing =>
            this.m_Pulse;

        [Category("Behavior"), Description("Indicates whether pulse effect started with Pulse method stops automatically when mouse moves over the button."), DefaultValue(true), Browsable(true)]
        public virtual bool StopPulseOnMouseOver
        {
            get => 
                this.m_StopPulseOnMouseOver;
            set => 
                this.m_StopPulseOnMouseOver = value;
        }

        [Description("Indicates pulse speed. The value must be greater than 0 and less than 128."), Browsable(true), DefaultValue(12), Category("Behavior")]
        public virtual int PulseSpeed
        {
            get => 
                this.m_PulseFadeAlphaIncrement;
            set
            {
                if ((value <= 0) || (value >= 0x80))
                {
                    throw new ArgumentOutOfRangeException("PulseSpeed value must be greater than 0 and less than 128");
                }
                this.m_PulseFadeAlphaIncrement = value;
            }
        }

        internal bool MouseIsOver
        {
            get => 
                this.m_MouseOver;
            set => 
                this.m_MouseOver = value;
        }

        internal bool MouseIsOverExpand
        {
            get => 
                this.m_MouseOverExpand;
            set => 
                this.m_MouseOverExpand = value;
        }

        internal bool MouseIsDown
        {
            get => 
                this.m_MouseDown;
            set => 
                this.m_MouseDown = value;
        }

        internal bool ButtonIsExpanded
        {
            get => 
                base.m_Expanded;
            set => 
                base.m_Expanded = value;
        }

        [Browsable(false), Category("Behavior"), DefaultValue(true), Description("Indicates whether button auto-expands on mouse hover when button is used as menu-item and displayed on menu.")]
        public bool AutoExpandMenuItem
        {
            get => 
                this._AutoExpandMenuItem;
            set => 
                this._AutoExpandMenuItem = value;
        }

        protected virtual bool CanShowPopup =>
            (this.ShowSubItems || this.ShouldAutoExpandOnClick) ? ((this.SubItems.Count > 0) || (this.PopupType == ePopupType.Container)) : false;

        protected virtual bool ShouldAutoExpandOnClick =>
            this.m_AutoExpandOnClick;

        [Browsable(true), DefaultValue(false), Category("Behavior"), Description("Indicates whether Checked property is automatically inverted when button is clicked.")]
        public virtual bool AutoCheckOnClick
        {
            get => 
                this.m_AutoCheckOnClick;
            set => 
                this.m_AutoCheckOnClick = value;
        }

        [Browsable(true), Bindable(true), DevCoBrowsable(true), Category("Appearance"), Description("Indicates whether item is checked or not."), DefaultValue(false)]
        public virtual bool Checked
        {
            get => 
                this.m_Checked;
            set
            {
                if (this.m_Checked != value)
                {
                    if (value && ((this.m_OptionGroup.Length > 0) && (this.Parent != null)))
                    {
                        ButtonItem oldchecked = null;
                        foreach (BaseItem item2 in this.Parent.SubItems)
                        {
                            if (!ReferenceEquals(item2, this))
                            {
                                oldchecked = item2 as ButtonItem;
                                if ((oldchecked != null) && ((oldchecked.OptionGroup == this.m_OptionGroup) && oldchecked.Checked))
                                {
                                    break;
                                }
                            }
                        }
                        OptionGroupChangingEventArgs e = new OptionGroupChangingEventArgs(oldchecked, this);
                        this.InvokeOptionGroupChanging(e);
                        if (e.Cancel)
                        {
                            return;
                        }
                    }
                    this.m_Checked = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "Checked");
                    }
                    this.OnCheckedChanged();
                    if (this.Displayed)
                    {
                        this.Refresh();
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [DefaultValue(""), Browsable(true), Localizable(true), DevCoBrowsable(true), Category("Design"), Description("Gets or set the alternative Shortcut Text.  This text appears next to the Text instead of any shortcuts")]
        public virtual string AlternateShortCutText
        {
            get => 
                this.m_AlternateShortcutText;
            set
            {
                this.m_AlternateShortcutText = value;
                base.OnAppearanceChanged();
            }
        }

        internal string DrawShortcutText =>
            (this.AlternateShortCutText == "") ? base.ShortcutString : this.AlternateShortCutText;

        internal Rectangle ImageDrawRect
        {
            get => 
                this.m_ImageDrawRect;
            set => 
                this.m_ImageDrawRect = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public Rectangle SubItemsRect
        {
            get => 
                this.m_SubItemsRect;
            set => 
                this.m_SubItemsRect = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Rectangle TextDrawRect
        {
            get => 
                this.m_TextDrawRect;
            set => 
                this.m_TextDrawRect = value;
        }

        [Description("Gets or set the Group item belongs to. The groups allows a user to choose from mutually exclusive options within the group."), Category("Behavior"), Browsable(true), DevCoBrowsable(true), DefaultValue("")]
        public virtual string OptionGroup
        {
            get => 
                this.m_OptionGroup;
            set
            {
                if (this.m_OptionGroup != value)
                {
                    this.m_OptionGroup = value;
                    if ((this.m_OptionGroup != "") && (this.m_Checked && (this.Parent != null)))
                    {
                        foreach (BaseItem item in this.Parent.SubItems)
                        {
                            if (!ReferenceEquals(item, this))
                            {
                                ButtonItem item2 = item as ButtonItem;
                                if ((item2 != null) && ((item2.OptionGroup == this.m_OptionGroup) && item2.Checked))
                                {
                                    this.Checked = false;
                                }
                            }
                        }
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        internal eColorSchemePart ForeColorColorSchemePart
        {
            get => 
                this._ForeColorColorSchemePart;
            set => 
                this._ForeColorColorSchemePart = value;
        }

        [Description("The foreground color used to display text."), DevCoBrowsable(true), Browsable(true), Category("Appearance")]
        public virtual Color ForeColor
        {
            get => 
                this.m_ForeColor;
            set
            {
                if (this.m_ForeColor != value)
                {
                    this.m_ForeColor = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "ForeColor");
                    }
                    if (this.Displayed)
                    {
                        this.Refresh();
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [Browsable(true), DevCoBrowsable(true), Description("The foreground color used to display text when mouse is over the item."), Category("Appearance")]
        public virtual Color HotForeColor
        {
            get => 
                this.m_HotForeColor;
            set
            {
                if (this.m_HotForeColor != value)
                {
                    this.m_HotForeColor = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "HotForeColor");
                    }
                    if (this.Displayed && this.m_MouseOver)
                    {
                        this.Refresh();
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [DevCoBrowsable(true), DefaultValue(false), Category("Appearance"), Description("Specifies that text font is underlined when mouse is over the item."), Browsable(true)]
        public virtual bool HotFontUnderline
        {
            get => 
                this.m_HotFontUnderline;
            set
            {
                if (this.m_HotFontUnderline != value)
                {
                    this.DisposeMouseOverFont();
                    this.m_HotFontUnderline = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "HotFontUnderline");
                    }
                    if (this.Displayed && this.m_MouseOver)
                    {
                        this.Refresh();
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [DevCoBrowsable(true), Browsable(true), Category("Appearance"), DefaultValue(false), Description("Specifies that text font is bold when mouse is over the item.")]
        public virtual bool HotFontBold
        {
            get => 
                this.m_HotFontBold;
            set
            {
                if (this.m_HotFontBold != value)
                {
                    this.DisposeMouseOverFont();
                    this.m_HotFontBold = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "HotFontBold");
                    }
                    if (this.Displayed && this.m_MouseOver)
                    {
                        this.Refresh();
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [Description("Specifies whether the font used to draw the item text is bold."), DefaultValue(false), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public virtual bool FontBold
        {
            get => 
                this.m_FontBold;
            set
            {
                if (this.m_FontBold != value)
                {
                    this.m_FontBold = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "FontBold");
                    }
                    if (this.Displayed)
                    {
                        this.Refresh();
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Specifies whether the font used to draw the item text is italic."), DefaultValue(false)]
        public virtual bool FontItalic
        {
            get => 
                this.m_FontItalic;
            set
            {
                if (this.m_FontItalic != value)
                {
                    this.m_FontItalic = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "FontItalic");
                    }
                    if (this.Displayed)
                    {
                        this.Refresh();
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [Description("Specifies whether the font used to draw the item text is underlined."), Category("Appearance"), Browsable(true), DevCoBrowsable(true), DefaultValue(false)]
        public virtual bool FontUnderline
        {
            get => 
                this.m_FontUnderline;
            set
            {
                if (this.m_FontUnderline != value)
                {
                    this.m_FontUnderline = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "FontUnderline");
                    }
                    if (this.Displayed)
                    {
                        this.Refresh();
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [Browsable(true), DevCoBrowsable(true), Category("Behavior"), Description("Indicates the width of the expand part of the button item."), DefaultValue(12)]
        public virtual int SubItemsExpandWidth
        {
            get => 
                this.m_SubItemsExpandWidth;
            set
            {
                this.m_SubItemsExpandWidth = value;
                this.NeedRecalcSize = true;
                if (this.DesignMode)
                {
                    this.Refresh();
                }
                base.OnAppearanceChanged();
            }
        }

        [Category("Data"), DevCoBrowsable(false), Editor("FastReport.DevComponents.DotNetBar.Design.ButtonItemEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Collection of sub items."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true)]
        public override SubItemsCollection SubItems =>
            base.SubItems;

        [Description("Indicates whether button appears as split button. Use AutoExpandOnClick=true if you want to make complete surface of the button display popup when clicked."), Category("Appearance"), Browsable(true), DefaultValue(false)]
        public virtual bool SplitButton
        {
            get => 
                this.m_SplitButton;
            set
            {
                this.m_SplitButton = value;
                base.OnAppearanceChanged();
            }
        }

        [Description("The text contained in the item."), DefaultValue(""), Category("Appearance"), Localizable(true), DevCoBrowsable(true), Browsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        internal int VerticalPadding
        {
            get => 
                this.m_VerticalPadding;
            set => 
                this.m_VerticalPadding = value;
        }

        internal int HorizontalPadding
        {
            get => 
                this.m_HorizontalPadding;
            set => 
                this.m_HorizontalPadding = value;
        }

        [Browsable(true), Description("Indicates amount of padding added horizontally to the button images when not on menus"), DefaultValue(8), Category("Layout")]
        public virtual int ImagePaddingHorizontal
        {
            get => 
                this.m_ImagePaddingHorizontal;
            set
            {
                this.m_ImagePaddingHorizontal = value;
                base.OnAppearanceChanged();
            }
        }

        [DefaultValue(6), Browsable(true), Description("Indicates amount of padding added vertically to the button images when not on menus"), Category("Layout")]
        public virtual int ImagePaddingVertical
        {
            get => 
                this.m_ImagePaddingVertical;
            set
            {
                this.m_ImagePaddingVertical = value;
                base.OnAppearanceChanged();
            }
        }

        [MergableProperty(false), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ShapeStringConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultValue((string) null), Editor("FastReport.DevComponents.DotNetBar.Design.ShapeTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public virtual ShapeDescriptor Shape
        {
            get => 
                this._Shape;
            set
            {
                if (!ReferenceEquals(this._Shape, value))
                {
                    this._Shape = value;
                    base.OnAppearanceChanged();
                }
            }
        }

        [DevCoBrowsable(true), DefaultValue(0), Category("Appearance"), Browsable(true), Description("Indicates item's visiblity when on pop-up menu.")]
        public virtual eMenuVisibility MenuVisibility
        {
            get => 
                this.m_MenuVisibility;
            set
            {
                if (this.m_MenuVisibility != value)
                {
                    this.m_MenuVisibility = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "MenuVisibility");
                    }
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool RecentlyUsed
        {
            get => 
                this.m_RecentlyUsed;
            set
            {
                if (this.m_RecentlyUsed != value)
                {
                    this.m_RecentlyUsed = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "RecentlyUsed");
                    }
                    base.OnAppearanceChanged();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsMouseOver =>
            this.m_MouseOver;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsMouseOverExpand =>
            this.m_MouseOverExpand;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsMouseDown =>
            this.m_MouseDown;

        [Category("Appearance"), DevCoBrowsable(true), Description("Indicates the way item is painting the picture when mouse is over it. Setting the value to Color will render the image in gray-scale when mouse is not over the item."), DefaultValue(0), Browsable(true)]
        public virtual eHotTrackingStyle HotTrackingStyle
        {
            get => 
                this.m_HotTrackingStyle;
            set
            {
                if (this.m_HotTrackingStyle != value)
                {
                    this.m_HotTrackingStyle = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "HotTrackingStyle");
                    }
                    this.Refresh();
                    base.OnAppearanceChanged();
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public System.Windows.Forms.ImageList ImageList
        {
            get
            {
                IOwner owner = base.GetOwner() as IOwner;
                return owner?.Images;
            }
        }

        [Browsable(true), Category("Ribbon"), Description("Indicates whether the button text is automatically wrapped over multiple lines when button is used on RibbonBar control."), DefaultValue(true), Localizable(true)]
        public virtual bool RibbonWordWrap
        {
            get => 
                this.m_RibbonWordWrap;
            set
            {
                if (this.m_RibbonWordWrap != value)
                {
                    this.m_RibbonWordWrap = value;
                    base.OnAppearanceChanged();
                }
            }
        }

        [DefaultValue(false), Category("Appearance"), Description("Indicates whether image animation is enabled."), DevCoBrowsable(true), Browsable(true)]
        public bool EnableImageAnimation
        {
            get => 
                this._EnableImageAnimation;
            set
            {
                if (this._EnableImageAnimation != value)
                {
                    this._EnableImageAnimation = value;
                    this.Refresh();
                }
            }
        }

        protected override bool IsMarkupSupported =>
            this._EnableMarkup;

        [Description("Indicates whether text-markup support is enabled for items Text property."), Category("Appearance"), DefaultValue(true)]
        public bool EnableMarkup
        {
            get => 
                this._EnableMarkup;
            set
            {
                if (this._EnableMarkup != value)
                {
                    this._EnableMarkup = value;
                    this.NeedRecalcSize = true;
                    this.OnTextChanged();
                }
            }
        }

        public class ButtonItemAccessibleObject : BaseItem.ItemAccessibleObject
        {
            private FastReport.DevComponents.DotNetBar.ButtonItem.ButtonItemPartAccessibleObject m_PushButtonPart;
            private FastReport.DevComponents.DotNetBar.ButtonItem.ButtonItemPartAccessibleObject m_ExpandPart;

            public ButtonItemAccessibleObject(BaseItem owner) : base(owner)
            {
            }

            public override void DoDefaultAction()
            {
                if (!this.IsSplitButton)
                {
                    base.DoDefaultAction();
                }
            }

            public override AccessibleObject GetChild(int iIndex)
            {
                if (this.IsSplitButton)
                {
                    if (iIndex == 0)
                    {
                        return this.AccessiblePushButtonPart;
                    }
                    if (iIndex == 1)
                    {
                        return this.AccessibleExpandPart;
                    }
                }
                return base.GetChild(iIndex);
            }

            public override int GetChildCount() => 
                !this.IsSplitButton ? base.GetChildCount() : 2;

            public override AccessibleObject GetSelected() => 
                !this.IsSplitButton ? base.GetSelected() : (!this.ButtonItem.IsMouseOverExpand ? (!this.ButtonItem.IsMouseOver ? null : this.AccessiblePushButtonPart) : this.AccessibleExpandPart);

            public override AccessibleObject HitTest(int x, int y) => 
                !this.IsSplitButton ? base.HitTest(x, y) : (!this.AccessiblePushButtonPart.Bounds.Contains(x, y) ? (!this.AccessibleExpandPart.Bounds.Contains(x, y) ? null : this.AccessibleExpandPart) : this.AccessiblePushButtonPart);

            public override AccessibleObject Navigate(AccessibleNavigation navdir) => 
                !this.IsSplitButton ? base.Navigate(navdir) : null;

            internal FastReport.DevComponents.DotNetBar.ButtonItem ButtonItem =>
                base.Owner as FastReport.DevComponents.DotNetBar.ButtonItem;

            private FastReport.DevComponents.DotNetBar.ButtonItem.ButtonItemPartAccessibleObject AccessiblePushButtonPart
            {
                get
                {
                    this.m_PushButtonPart ??= new FastReport.DevComponents.DotNetBar.ButtonItem.ButtonItemPartAccessibleObject(this.ButtonItem, true);
                    return this.m_PushButtonPart;
                }
            }

            private FastReport.DevComponents.DotNetBar.ButtonItem.ButtonItemPartAccessibleObject AccessibleExpandPart
            {
                get
                {
                    this.m_ExpandPart ??= new FastReport.DevComponents.DotNetBar.ButtonItem.ButtonItemPartAccessibleObject(this.ButtonItem, false);
                    return this.m_ExpandPart;
                }
            }

            public override AccessibleRole Role =>
                !this.IsSplitButton ? base.Role : AccessibleRole.Grouping;

            private bool IsSplitButton
            {
                get
                {
                    FastReport.DevComponents.DotNetBar.ButtonItem buttonItem = this.ButtonItem;
                    return ((buttonItem.VisibleSubItems > 0) && (!buttonItem.AutoExpandOnClick && (!buttonItem.IsOnMenu && !buttonItem.IsOnMenuBar)));
                }
            }

            public override AccessibleStates State
            {
                get
                {
                    if (!this.IsSplitButton)
                    {
                        AccessibleStates state = base.State;
                        if (this.ButtonItem.GetEnabled() && (this.ButtonItem.Checked || this.ButtonItem.IsMouseDown))
                        {
                            state |= AccessibleStates.Pressed;
                        }
                        return state;
                    }
                    if ((base.Owner == null) || !base.Owner.IsAccessible)
                    {
                        return AccessibleStates.Unavailable;
                    }
                    AccessibleStates none = AccessibleStates.None;
                    if (!base.Owner.Displayed || !base.Owner.Visible)
                    {
                        none |= AccessibleStates.Invisible;
                    }
                    else if (!base.Owner.GetEnabled())
                    {
                        return AccessibleStates.Unavailable;
                    }
                    return AccessibleStates.Default;
                }
            }

            public override string DefaultAction =>
                !this.IsSplitButton ? base.DefaultAction : "";

            public override string KeyboardShortcut =>
                "";
        }

        public class ButtonItemPartAccessibleObject : AccessibleObject
        {
            private ButtonItem m_Button;
            private bool m_PushButtonPart = true;

            public ButtonItemPartAccessibleObject(ButtonItem owner, bool pushButtonPart)
            {
                this.m_Button = owner;
                this.m_PushButtonPart = pushButtonPart;
            }

            public override void DoDefaultAction()
            {
                if (this.m_Button != null)
                {
                    this.m_Button._AccessibleExpandAction = !this.m_PushButtonPart;
                    Control containerControl = this.m_Button.ContainerControl as Control;
                    if ((containerControl is MenuPanel) && !(containerControl is IAccessibilitySupport))
                    {
                        containerControl = ((MenuPanel) containerControl).ParentItem.ContainerControl as Control;
                    }
                    IAccessibilitySupport support = containerControl as IAccessibilitySupport;
                    if (support != null)
                    {
                        support.DoDefaultActionItem = this.m_Button;
                        NativeFunctions.PostMessage(containerControl.Handle, 0x46b, IntPtr.Zero, IntPtr.Zero);
                    }
                    base.DoDefaultAction();
                }
            }

            public override AccessibleObject GetChild(int iIndex) => 
                ((this.m_Button == null) || this.m_PushButtonPart) ? null : this.m_Button.SubItems[iIndex].AccessibleObject;

            public override int GetChildCount() => 
                !this.m_PushButtonPart ? this.m_Button.SubItems.Count : 0;

            private BaseItem GetFirstVisible(SubItemsCollection col, int startIndex)
            {
                int count = col.Count;
                if (count != 0)
                {
                    if (startIndex >= col.Count)
                    {
                        startIndex = col.Count - 1;
                    }
                    for (int i = startIndex; i < count; i++)
                    {
                        if (col[i].Visible)
                        {
                            return col[i];
                        }
                    }
                }
                return null;
            }

            private BaseItem GetFirstVisibleReverse(SubItemsCollection col, int startIndex)
            {
                if (col.Count != 0)
                {
                    if (startIndex >= col.Count)
                    {
                        startIndex = col.Count - 1;
                    }
                    for (int i = startIndex; i >= 0; i--)
                    {
                        if (col[i].Visible)
                        {
                            return col[i];
                        }
                    }
                }
                return null;
            }

            public override AccessibleObject GetSelected()
            {
                AccessibleObject accessibleObject;
                if ((this.m_Button == null) || this.m_PushButtonPart)
                {
                    return base.GetSelected();
                }
                using (IEnumerator enumerator = this.m_Button.SubItems.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            BaseItem current = (BaseItem) enumerator.Current;
                            if ((current.AccessibleObject.State & AccessibleStates.HotTracked) != AccessibleStates.HotTracked)
                            {
                                continue;
                            }
                            accessibleObject = current.AccessibleObject;
                        }
                        else
                        {
                            return base.GetSelected();
                        }
                        break;
                    }
                }
                return accessibleObject;
            }

            public override AccessibleObject HitTest(int x, int y)
            {
                AccessibleObject accessibleObject;
                if (this.m_Button == null)
                {
                    return base.HitTest(x, y);
                }
                Point p = new Point(x, y);
                using (IEnumerator enumerator = this.m_Button.SubItems.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            BaseItem current = (BaseItem) enumerator.Current;
                            Control containerControl = current.ContainerControl as Control;
                            if ((containerControl == null) || !current.DisplayRectangle.Contains(containerControl.PointToClient(p)))
                            {
                                continue;
                            }
                            accessibleObject = current.AccessibleObject;
                        }
                        else
                        {
                            return base.HitTest(x, y);
                        }
                        break;
                    }
                }
                return accessibleObject;
            }

            public override AccessibleObject Navigate(AccessibleNavigation navdir)
            {
                if ((this.m_Button == null) || this.m_PushButtonPart)
                {
                    return base.Navigate(navdir);
                }
                BaseItem firstVisible = null;
                if ((navdir == AccessibleNavigation.Down) || ((navdir == AccessibleNavigation.Right) || (navdir == AccessibleNavigation.Next)))
                {
                    if (this.m_Button.Parent != null)
                    {
                        BaseItem parent = this.m_Button.Parent;
                        firstVisible = this.GetFirstVisible(parent.SubItems, parent.SubItems.IndexOf(this.m_Button) + 1);
                    }
                }
                else if (navdir == AccessibleNavigation.FirstChild)
                {
                    firstVisible = this.GetFirstVisible(this.m_Button.SubItems, 0);
                }
                else if (navdir == AccessibleNavigation.LastChild)
                {
                    firstVisible = this.GetFirstVisibleReverse(this.m_Button.SubItems, this.m_Button.SubItems.Count - 1);
                }
                else if ((navdir == AccessibleNavigation.Up) || ((navdir == AccessibleNavigation.Left) || (navdir == AccessibleNavigation.Previous)))
                {
                    BaseItem parent = this.m_Button.Parent;
                    firstVisible = this.GetFirstVisibleReverse(this.m_Button.SubItems, parent.SubItems.IndexOf(this.m_Button) - 1);
                }
                return ((firstVisible == null) ? base.Navigate(navdir) : firstVisible.AccessibleObject);
            }

            public override string Name
            {
                get => 
                    this.m_PushButtonPart ? ((this.m_Button != null) ? ((this.m_Button.AccessibleName == "") ? ((this.m_Button.Text == null) ? this.m_Button.Tooltip : this.m_Button.Text.Replace("&", "")) : this.m_Button.AccessibleName) : "") : "Open";
                set => 
                    this.m_Button.AccessibleName = value;
            }

            public override string Description =>
                (this.m_Button != null) ? ((this.m_Button.AccessibleDescription == "") ? (this.Name + " button") : this.m_Button.AccessibleDescription) : "";

            public override AccessibleRole Role =>
                !this.m_PushButtonPart ? AccessibleRole.ButtonDropDown : AccessibleRole.SplitButton;

            public override AccessibleStates State
            {
                get
                {
                    if (this.m_Button == null)
                    {
                        return AccessibleStates.Unavailable;
                    }
                    AccessibleStates none = AccessibleStates.None;
                    if (!this.m_Button.IsAccessible)
                    {
                        return AccessibleStates.Unavailable;
                    }
                    if (!this.m_Button.Displayed || !this.m_Button.Visible)
                    {
                        none |= AccessibleStates.Invisible;
                    }
                    else if (!this.m_Button.GetEnabled())
                    {
                        none = AccessibleStates.Unavailable;
                    }
                    else if (this.m_PushButtonPart)
                    {
                        none = (!this.m_Button.IsMouseOver || this.m_Button.IsMouseOverExpand) ? (none | AccessibleStates.Focusable) : (none | (AccessibleStates.HotTracked | AccessibleStates.Focused));
                    }
                    else
                    {
                        if (this.m_Button.Expanded || this.m_Button.IsMouseOverExpand)
                        {
                            none |= AccessibleStates.HotTracked | AccessibleStates.Focused;
                        }
                        none = !this.m_Button.Expanded ? (none | AccessibleStates.Collapsed) : (none | AccessibleStates.Expanded);
                    }
                    return none;
                }
            }

            public override AccessibleObject Parent =>
                this.m_Button.AccessibleObject;

            public override Rectangle Bounds
            {
                get
                {
                    Control containerControl = this.m_Button.ContainerControl as Control;
                    Rectangle empty = Rectangle.Empty;
                    if (!this.m_PushButtonPart)
                    {
                        empty = this.m_Button.SubItemsRect;
                        empty.Offset(this.m_Button.Bounds.Location);
                    }
                    else
                    {
                        Rectangle subItemsRect = this.m_Button.SubItemsRect;
                        subItemsRect.Offset(this.m_Button.Bounds.Location);
                        empty = this.m_Button.Bounds;
                        if ((subItemsRect.X == empty.X) && (subItemsRect.Y == empty.Y))
                        {
                            Rectangle* rectanglePtr1 = &empty;
                            rectanglePtr1.X += subItemsRect.Width;
                            Rectangle* rectanglePtr2 = &empty;
                            rectanglePtr2.Width -= subItemsRect.Width;
                        }
                        else if ((subItemsRect.X != empty.X) || ((subItemsRect.Bottom != empty.Bottom) || (subItemsRect.Y <= empty.Y)))
                        {
                            Rectangle* rectanglePtr5 = &empty;
                            rectanglePtr5.Width -= subItemsRect.Width;
                        }
                        else
                        {
                            Rectangle* rectanglePtr3 = &empty;
                            rectanglePtr3.Y += subItemsRect.Height;
                            Rectangle* rectanglePtr4 = &empty;
                            rectanglePtr4.Height -= subItemsRect.Height;
                        }
                    }
                    if (containerControl != null)
                    {
                        empty.Location = containerControl.PointToScreen(empty.Location);
                    }
                    return empty;
                }
            }

            public override string DefaultAction =>
                (this.m_Button.AccessibleDefaultActionDescription == "") ? (!this.m_PushButtonPart ? "Open" : "Press") : this.m_Button.AccessibleDefaultActionDescription;

            public override string KeyboardShortcut =>
                this.m_Button.ShortcutString;
        }
    }
}

