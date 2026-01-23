namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false), TypeConverter(typeof(ExpandableObjectConverter))]
    public class RatingImages
    {
        private RatingItem _Parent;
        private Image _Unrated;
        private Image _UnratedMouseOver;
        private Image _Rated;
        private Image _AverageRated;
        private Image _RatedMouseOver;
        private Size _LargestImageSize;

        internal RatingImages(RatingItem parentItem);
        public void Dispose();
        private void OnImageChanged();

        [Description("Gets or sets the image used for unrated rating part."), DefaultValue((string) null)]
        public Image Unrated { get; set; }

        [DefaultValue((string) null), Description("Gets or sets the image used for unrated rating part when mouse is over the control.")]
        public Image UnratedMouseOver { get; set; }

        [Description("Gets or sets the image used for rated part of the control."), DefaultValue((string) null)]
        public Image Rated { get; set; }

        [DefaultValue((string) null), Description("Gets or sets the image used for Average Rated part of the control.")]
        public Image AverageRated { get; set; }

        [Description("Gets or sets the image used for rated part of the control when mouse is over the control."), DefaultValue((string) null)]
        public Image RatedMouseOver { get; set; }

        internal Size LargestImageSize { get; }
    }
}

