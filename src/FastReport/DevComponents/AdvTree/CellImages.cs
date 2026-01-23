namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [TypeConverter(typeof(ExpandableObjectConverter)), ToolboxItem(false)]
    public class CellImages
    {
        private System.Drawing.Image m_Image;
        private System.Drawing.Image m_DisabledImageGenerated;
        private int m_ImageIndex = -1;
        private System.Drawing.Image m_ImageMouseOver;
        private int m_ImageMouseOverIndex = -1;
        private System.Drawing.Image m_ImageDisabled;
        private int m_ImageDisabledIndex = -1;
        private System.Drawing.Image m_ImageExpanded;
        private int m_ImageExpandedIndex = -1;
        private Cell m_ParentCell;
        private Size m_LargestImageSize = Size.Empty;
        private string _ImageKey = "";
        private string _ImageMouseOverKey = "";
        private string _ImageDisabledKey = "";
        private string _ImageExpandedKey = "";
        private bool _AutoDispose;

        public CellImages(Cell parentCell)
        {
            this.m_ParentCell = parentCell;
        }

        private void AdjustSize(System.Drawing.Image image, ref Size size)
        {
            if (image != null)
            {
                if (image.Width > size.Width)
                {
                    size.Width = image.Width;
                }
                if (image.Height > size.Height)
                {
                    size.Height = image.Height;
                }
            }
        }

        private void ChangeImage(ref System.Drawing.Image currentImage, System.Drawing.Image newImage)
        {
            if (currentImage != newImage)
            {
                System.Drawing.Image image = currentImage;
                currentImage = newImage;
                if ((image == null) || ((currentImage == null) || (this.GetImageSize(image) != this.GetImageSize(currentImage))))
                {
                    this.RefreshLargestImageSize();
                    if (this.Parent != null)
                    {
                        this.Parent.OnImageChanged();
                    }
                }
                this.DisposeGeneratedDisabledImage();
            }
        }

        public virtual CellImages Copy() => 
            new CellImages(null) { 
                Image = this.Image,
                ImageExpanded = (this.ImageExpanded == null) ? null : ((System.Drawing.Image) this.ImageExpanded.Clone()),
                ImageExpandedIndex = this.ImageExpandedIndex,
                ImageIndex = this.ImageIndex,
                ImageMouseOver = (this.ImageMouseOver == null) ? null : ((System.Drawing.Image) this.ImageMouseOver.Clone()),
                ImageMouseOverIndex = this.ImageMouseOverIndex,
                ImageDisabledKey = this.ImageDisabledKey,
                ImageExpandedKey = this.ImageExpandedKey,
                ImageKey = this.ImageKey,
                ImageMouseOverKey = this.ImageMouseOverKey
            };

        public void Dispose()
        {
            this.DisposeGeneratedDisabledImage();
            if (BarUtilities.DisposeItemImages || this._AutoDispose)
            {
                BarUtilities.DisposeImage(ref this.m_Image);
                BarUtilities.DisposeImage(ref this.m_ImageDisabled);
                BarUtilities.DisposeImage(ref this.m_ImageExpanded);
                BarUtilities.DisposeImage(ref this.m_ImageMouseOver);
            }
        }

        internal void DisposeGeneratedDisabledImage()
        {
            if (this.m_DisabledImageGenerated != null)
            {
                this.m_DisabledImageGenerated.Dispose();
                this.m_DisabledImageGenerated = null;
            }
        }

        internal System.Drawing.Image GetImageByIndex(int imageIndex)
        {
            if ((imageIndex < 0) || ((this.Parent == null) || ((this.Parent.TreeControl == null) || ((this.Parent.TreeControl.ImageList == null) || (this.Parent.TreeControl.ImageList.Images.Count <= 0)))))
            {
                return null;
            }
            try
            {
                return this.Parent.TreeControl.ImageList.Images[imageIndex];
            }
            catch
            {
                return null;
            }
        }

        internal System.Drawing.Image GetImageByKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            Cell parent = this.Parent;
            if (parent == null)
            {
                return null;
            }
            FastReport.DevComponents.AdvTree.AdvTree treeControl = parent.TreeControl;
            return (((treeControl == null) || ((treeControl.ImageList == null) || !treeControl.ImageList.Images.ContainsKey(key))) ? null : treeControl.ImageList.Images[key]);
        }

        private Size GetImageSize(System.Drawing.Image image)
        {
            try
            {
                return image.Size;
            }
            catch
            {
                return Size.Empty;
            }
        }

        private void OnImageChanged()
        {
            this.RefreshLargestImageSize();
            if (this.Parent != null)
            {
                this.Parent.OnImageChanged();
            }
            this.DisposeGeneratedDisabledImage();
        }

        internal void RefreshLargestImageSize()
        {
            this.m_LargestImageSize = Size.Empty;
            this.AdjustSize(this.m_Image, ref this.m_LargestImageSize);
            this.AdjustSize(this.m_ImageDisabled, ref this.m_LargestImageSize);
            this.AdjustSize(this.m_ImageExpanded, ref this.m_LargestImageSize);
            this.AdjustSize(this.m_ImageMouseOver, ref this.m_LargestImageSize);
            this.AdjustSize(this.GetImageByIndex(this.m_ImageIndex), ref this.m_LargestImageSize);
            this.AdjustSize(this.GetImageByIndex(this.m_ImageDisabledIndex), ref this.m_LargestImageSize);
            this.AdjustSize(this.GetImageByIndex(this.m_ImageExpandedIndex), ref this.m_LargestImageSize);
            this.AdjustSize(this.GetImageByIndex(this.m_ImageMouseOverIndex), ref this.m_LargestImageSize);
            this.AdjustSize(this.GetImageByKey(this._ImageKey), ref this.m_LargestImageSize);
            this.AdjustSize(this.GetImageByKey(this._ImageDisabledKey), ref this.m_LargestImageSize);
            this.AdjustSize(this.GetImageByKey(this._ImageExpandedKey), ref this.m_LargestImageSize);
            this.AdjustSize(this.GetImageByKey(this._ImageMouseOverKey), ref this.m_LargestImageSize);
        }

        public void ResetImage()
        {
            TypeDescriptor.GetProperties(this)["Image"].SetValue(this, null);
        }

        public void ResetImageDisabled()
        {
            this.ImageDisabled = null;
        }

        public void ResetImageExpanded()
        {
            TypeDescriptor.GetProperties(this)["ImageExpanded"].SetValue(this, null);
        }

        public void ResetImageMouseOver()
        {
            TypeDescriptor.GetProperties(this)["ImageMouseOver"].SetValue(this, null);
        }

        internal System.Drawing.Image DisabledImageGenerated
        {
            get => 
                this.m_DisabledImageGenerated;
            set => 
                this.m_DisabledImageGenerated = value;
        }

        [DefaultValue((string) null), DevCoSerialize, Browsable(true), Category("Images"), Description("Indicates default cell image")]
        public System.Drawing.Image Image
        {
            get => 
                this.m_Image;
            set => 
                this.ChangeImage(ref this.m_Image, value);
        }

        [Category("Images"), DefaultValue((string) null), Description("Indicates cell image when mouse is over the cell"), DevCoSerialize, Browsable(true)]
        public System.Drawing.Image ImageMouseOver
        {
            get => 
                this.m_ImageMouseOver;
            set => 
                this.ChangeImage(ref this.m_ImageMouseOver, value);
        }

        [Description("Indicates disabled cell image"), Category("Images"), Browsable(true), DefaultValue((string) null)]
        public System.Drawing.Image ImageDisabled
        {
            get => 
                this.m_ImageDisabled;
            set => 
                this.ChangeImage(ref this.m_ImageDisabled, value);
        }

        [Browsable(true), DefaultValue((string) null), Category("Images"), Description("Indicates cell image when node associtaed with this cell is expanded"), DevCoSerialize]
        public System.Drawing.Image ImageExpanded
        {
            get => 
                this.m_ImageExpanded;
            set => 
                this.ChangeImage(ref this.m_ImageExpanded, value);
        }

        [Category("ImageList Images"), Browsable(true), Description("Indicates default cell image"), DevCoSerialize, DefaultValue(-1)]
        public int ImageIndex
        {
            get => 
                this.m_ImageIndex;
            set
            {
                this.m_ImageIndex = value;
                this.OnImageChanged();
            }
        }

        [DefaultValue(""), Category("ImageList Images"), DevCoSerialize, Description("Indicates the default cell image key")]
        public string ImageKey
        {
            get => 
                this._ImageKey;
            set
            {
                this._ImageKey = value;
                this.OnImageChanged();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public System.Windows.Forms.ImageList ImageList
        {
            get
            {
                if (this.Parent != null)
                {
                    FastReport.DevComponents.AdvTree.AdvTree treeControl = this.Parent.TreeControl;
                    if (treeControl != null)
                    {
                        return treeControl.ImageList;
                    }
                }
                return null;
            }
        }

        [DefaultValue(-1), Browsable(true), Category("ImageList Images"), Description("Indicates cell image when mouse is over the cell"), DevCoSerialize]
        public int ImageMouseOverIndex
        {
            get => 
                this.m_ImageMouseOverIndex;
            set
            {
                this.m_ImageMouseOverIndex = value;
                this.OnImageChanged();
            }
        }

        [Category("ImageList Images"), DefaultValue(""), Browsable(true), Description("Indicates cell image when mouse is over the cell"), DevCoSerialize]
        public string ImageMouseOverKey
        {
            get => 
                this._ImageMouseOverKey;
            set
            {
                this._ImageMouseOverKey = value;
                this.OnImageChanged();
            }
        }

        [Browsable(true), DefaultValue(-1), Category("ImageList Images"), Description("Indicates disabled cell image")]
        public int ImageDisabledIndex
        {
            get => 
                this.m_ImageDisabledIndex;
            set
            {
                this.m_ImageDisabledIndex = value;
                this.OnImageChanged();
            }
        }

        [Browsable(true), Description("Indicates disabled cell image"), DefaultValue(""), Category("ImageList Images")]
        public string ImageDisabledKey
        {
            get => 
                this._ImageDisabledKey;
            set
            {
                this._ImageDisabledKey = value;
                this.OnImageChanged();
            }
        }

        [Browsable(true), DevCoSerialize, DefaultValue(-1), Category("ImageList Images"), Description("Indicates expanded cell image")]
        public int ImageExpandedIndex
        {
            get => 
                this.m_ImageExpandedIndex;
            set
            {
                this.m_ImageExpandedIndex = value;
                this.OnImageChanged();
            }
        }

        [Category("ImageList Images"), Browsable(true), DefaultValue(""), Description("Indicates expanded cell image"), DevCoSerialize]
        public string ImageExpandedKey
        {
            get => 
                this._ImageExpandedKey;
            set
            {
                this._ImageExpandedKey = value;
                this.OnImageChanged();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Cell Parent
        {
            get => 
                this.m_ParentCell;
            set => 
                this.m_ParentCell = value;
        }

        internal bool ShouldSerialize =>
            (this.m_Image != null) || ((this.m_ImageDisabled != null) || ((this.m_ImageDisabledIndex != -1) || ((this.m_ImageExpanded != null) || ((this.m_ImageExpandedIndex != -1) || ((this.m_ImageIndex != -1) || ((this.m_ImageMouseOver != null) || (this.m_ImageMouseOverIndex != -1)))))));

        internal Size LargestImageSize =>
            this.m_LargestImageSize;

        [Browsable(false), DefaultValue(false)]
        public bool AutoDispose
        {
            get => 
                this._AutoDispose;
            set => 
                this._AutoDispose = value;
        }
    }
}

