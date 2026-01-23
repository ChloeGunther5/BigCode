namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    internal class SimpleElementLayout
    {
        private static Rectangle AlignContent(Size contentSize, ref Rectangle boundingRectangle, SimpleElementLayout.eHorizontalAlign horizAlign, SimpleElementLayout.eVerticalAlign vertAlign, int contentSpacing);
        private static Rectangle AlignContentVertical(Size contentSize, ref Rectangle boundingRectangle, SimpleElementLayout.eHorizontalAlign horizAlign, SimpleElementLayout.eVerticalAlign vertAlign, int contentSpacing);
        private static SimpleElementLayout.eHorizontalAlign GetImageHorizontalAlign(eSimplePartAlignment align, bool leftToRight);
        private static SimpleElementLayout.eVerticalAlign GetImageVerticalAlign(eSimplePartAlignment align);
        internal static void LayoutSimpleElement(SimpleElementLayoutInfo info);

        private enum eHorizontalAlign
        {
            public const SimpleElementLayout.eHorizontalAlign Left = SimpleElementLayout.eHorizontalAlign.Left;,
            public const SimpleElementLayout.eHorizontalAlign Center = SimpleElementLayout.eHorizontalAlign.Center;,
            public const SimpleElementLayout.eHorizontalAlign Right = SimpleElementLayout.eHorizontalAlign.Right;
        }

        private enum eVerticalAlign
        {
            public const SimpleElementLayout.eVerticalAlign Top = SimpleElementLayout.eVerticalAlign.Top;,
            public const SimpleElementLayout.eVerticalAlign Middle = SimpleElementLayout.eVerticalAlign.Middle;,
            public const SimpleElementLayout.eVerticalAlign Bottom = SimpleElementLayout.eVerticalAlign.Bottom;
        }
    }
}

