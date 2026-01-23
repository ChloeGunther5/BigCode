namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential)]
    public struct SideBarImage
    {
        public Image Picture;
        public Color BackColor;
        public Color GradientColor1;
        public Color GradientColor2;
        public float GradientAngle;
        public eAlignment Alignment;
        public bool StretchPicture;
    }
}

