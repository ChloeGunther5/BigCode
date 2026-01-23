namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public interface ISimpleTab
    {
        Font GetTabFont();

        [Category("Appearance"), DevCoBrowsable(true), Browsable(true), Description("Indicates the text displayed on the tab.")]
        string Text { get; set; }

        [Browsable(true), DefaultValue(true), Description("Indicates whether the tab is visible."), DevCoBrowsable(true), Category("Behavior")]
        bool Visible { get; set; }

        [Browsable(false)]
        Rectangle DisplayRectangle { get; }

        [Browsable(true), Category("Style"), Description("Indicates the inactive tab background color.")]
        Color BackColor { get; set; }

        [Browsable(true), Description("Indicates the inactive tab target gradient background color."), Category("Style")]
        Color BackColor2 { get; set; }

        [Category("Style"), DefaultValue(90), Description("Indicates the gradient angle."), Browsable(true)]
        int BackColorGradientAngle { get; set; }

        [Category("Style"), Browsable(true), Description("Indicates the inactive tab light border color.")]
        Color LightBorderColor { get; set; }

        [Category("Style"), Description("Indicates the inactive tab dark border color."), Browsable(true)]
        Color DarkBorderColor { get; set; }

        [Category("Style"), Browsable(true), Description("Indicates the inactive tab border color.")]
        Color BorderColor { get; set; }

        [Browsable(true), Category("Style"), Description("Indicates the inactive tab text color.")]
        Color TextColor { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Design"), Description("Indicates the name used to identify item.")]
        string Name { get; set; }

        [Browsable(true), DefaultValue(0), Category("Style"), Description("Applies predefined color to tab.")]
        eTabItemColor PredefinedColor { get; set; }

        bool IsSelected { get; }

        bool IsMouseOver { get; }

        eTabStripAlignment TabAlignment { get; }
    }
}

