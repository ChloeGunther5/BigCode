namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.ColorPickerButtonDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultEvent("SelectedColorChanged"), ToolboxBitmap(typeof(ColorPickerButton), "Controls.ColorPickerButton.ico"), ComVisible(false), ToolboxItem(true)]
    public class ColorPickerButton : ButtonX
    {
        private EventHandler SelectedColorChanged;
        private ColorPreviewEventHandler ColorPreview;

        [Description("Occurs when mouse is moving over the colors presented by the color picker")]
        public event ColorPreviewEventHandler ColorPreview
        {
            add
            {
                ColorPreviewEventHandler colorPreview = this.ColorPreview;
                while (true)
                {
                    ColorPreviewEventHandler comparand = colorPreview;
                    ColorPreviewEventHandler handler3 = comparand + value;
                    colorPreview = Interlocked.CompareExchange<ColorPreviewEventHandler>(ref this.ColorPreview, handler3, comparand);
                    if (ReferenceEquals(colorPreview, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ColorPreviewEventHandler colorPreview = this.ColorPreview;
                while (true)
                {
                    ColorPreviewEventHandler comparand = colorPreview;
                    ColorPreviewEventHandler handler3 = comparand - value;
                    colorPreview = Interlocked.CompareExchange<ColorPreviewEventHandler>(ref this.ColorPreview, handler3, comparand);
                    if (ReferenceEquals(colorPreview, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when color is chosen from drop-down color picker or from Custom Colors dialog box.")]
        public event EventHandler SelectedColorChanged
        {
            add
            {
                EventHandler selectedColorChanged = this.SelectedColorChanged;
                while (true)
                {
                    EventHandler comparand = selectedColorChanged;
                    EventHandler handler3 = comparand + value;
                    selectedColorChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectedColorChanged, handler3, comparand);
                    if (ReferenceEquals(selectedColorChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler selectedColorChanged = this.SelectedColorChanged;
                while (true)
                {
                    EventHandler comparand = selectedColorChanged;
                    EventHandler handler3 = comparand - value;
                    selectedColorChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectedColorChanged, handler3, comparand);
                    if (ReferenceEquals(selectedColorChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ColorPickerButton()
        {
            ColorPickerDropDown colorPickerDropDown = this.GetColorPickerDropDown();
            colorPickerDropDown.SelectedColorChanged += new EventHandler(this.InternalSelectedColorChanged);
            colorPickerDropDown.ColorPreview += new ColorPreviewEventHandler(this.InternalColorPreview);
        }

        protected override ButtonItem CreateButtonItem() => 
            new ColorPickerDropDown();

        public DialogResult DisplayMoreColorsDialog() => 
            this.GetColorPickerDropDown().DisplayMoreColorsDialog();

        private ColorPickerDropDown GetColorPickerDropDown() => 
            base.InternalItem as ColorPickerDropDown;

        private void InternalColorPreview(object sender, ColorPreviewEventArgs e)
        {
            this.OnColorPreview(e);
        }

        private void InternalSelectedColorChanged(object sender, EventArgs e)
        {
            this.OnSelectedColorChanged(e);
            this.ExecuteCommand();
        }

        public void InvokeColorPreview(ColorPreviewEventArgs e)
        {
            this.GetColorPickerDropDown().InvokeColorPreview(e);
        }

        protected virtual void OnColorPreview(ColorPreviewEventArgs e)
        {
            if (this.ColorPreview != null)
            {
                this.ColorPreview(this, e);
            }
        }

        protected virtual void OnSelectedColorChanged(EventArgs e)
        {
            if (this.SelectedColorChanged != null)
            {
                this.SelectedColorChanged(this, e);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectedColorImageRectangle()
        {
            this.GetColorPickerDropDown().ResetSelectedColorImageRectangle();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSelectedColorImageRectangle() => 
            this.GetColorPickerDropDown().ShouldSerializeSelectedColorImageRectangle();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSubItems() => 
            false;

        public void UpdateSelectedColorImage()
        {
            this.GetColorPickerDropDown().UpdateSelectedColorImage();
        }

        [Browsable(false), DefaultValue((string) null), Category("Colors"), Description("Array of ColorItem objects that will be used as standard colors instead of built-in color palette.")]
        public ColorItem[][] CustomStandardColors
        {
            get => 
                this.GetColorPickerDropDown().CustomStandardColors;
            set => 
                this.GetColorPickerDropDown().CustomStandardColors = value;
        }

        [DefaultValue((string) null), Category("Colors"), Description("Array of ColorItem objects that will be used as theme colors instead of built-in color palette."), Browsable(false)]
        public ColorItem[][] CustomThemeColors
        {
            get => 
                this.GetColorPickerDropDown().CustomThemeColors;
            set => 
                this.GetColorPickerDropDown().CustomThemeColors = value;
        }

        protected virtual bool ExecuteCommandOnClick =>
            false;

        [DefaultValue((string) null), Browsable(false)]
        public IWin32Window OwnerWindow
        {
            get => 
                this.GetColorPickerDropDown().OwnerWindow;
            set => 
                this.GetColorPickerDropDown().OwnerWindow = value;
        }

        [DevCoSerialize, Browsable(true), DefaultValue(true), Category("Appearance"), Description("Indicates more colors menu item is visible which allows user to open Custom Colors dialog box.")]
        public bool DisplayMoreColors
        {
            get => 
                this.GetColorPickerDropDown().DisplayMoreColors;
            set => 
                this.GetColorPickerDropDown().DisplayMoreColors = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SelectedColor
        {
            get => 
                this.GetColorPickerDropDown().SelectedColor;
            set => 
                this.GetColorPickerDropDown().SelectedColor = value;
        }

        [DevCoSerialize, Browsable(true), DefaultValue(true), Category("Appearance"), Description("Indicates whether theme colors are displayed on drop-down.")]
        public bool DisplayThemeColors
        {
            get => 
                this.GetColorPickerDropDown().DisplayThemeColors;
            set => 
                this.GetColorPickerDropDown().DisplayThemeColors = value;
        }

        [DefaultValue(true), Browsable(true), Description("Indicates whether standard colors are displayed on drop-down."), DevCoSerialize, Category("Appearance")]
        public bool DisplayStandardColors
        {
            get => 
                this.GetColorPickerDropDown().DisplayStandardColors;
            set => 
                this.GetColorPickerDropDown().DisplayStandardColors = value;
        }

        [Category("Behaviour"), Browsable(true), Description("Indicates rectangle in Image coordinates where selected color will be painted. Property will have effect only if Image property is used to set the image.")]
        public Rectangle SelectedColorImageRectangle
        {
            get => 
                this.GetColorPickerDropDown().SelectedColorImageRectangle;
            set => 
                this.GetColorPickerDropDown().SelectedColorImageRectangle = value;
        }
    }
}

