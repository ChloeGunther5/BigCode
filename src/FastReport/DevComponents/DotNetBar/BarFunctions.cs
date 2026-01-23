namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.ComponentModel.Design;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Resources;
    using System.Windows.Forms;
    using System.Xml;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class BarFunctions
    {
        public const int ANIMATION_INTERVAL = 100;
        private const string DEFAULT_RESOURCE = ".Strings";
        private static string ms_ResourceName;
        private static bool m_ThemedOS;
        private static bool m_IsVista;
        private static bool _IsWindows7;
        private static bool _IsWindows8;
        private static bool m_SupportsAnimation;
        private static bool _IsWindowsXP;
        private static ArrayList m_Screens;

        static BarFunctions();
        public static void AnimateControl(Control control, bool show, int animationTime, Rectangle rectStart, Rectangle rectEnd);
        public static void ApplyAutoDocumentBarStyle(Bar bar);
        public static Color ColorFromString(string sclr);
        public static string ColorToString(Color clr);
        internal static Icon CreateDisabledIcon(Icon ico);
        public static Bar CreateDuplicateDockBar(Bar instance);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Bar CreateDuplicateDockBar(Bar instance, Bar bar);
        public static Graphics CreateGraphics(Control objCtrl);
        internal static BaseItem CreateItemFromXml(XmlElement xmlItem);
        internal static BaseItem CreateItemFromXml(XmlElement xmlItem, IDesignerHost dh, string name);
        internal static LinearGradientBrush CreateLinearGradientBrush(Rectangle r, Color color1, Color color2, float gradientAngle);
        internal static LinearGradientBrush CreateLinearGradientBrush(RectangleF r, Color color1, Color color2, float gradientAngle);
        internal static LinearGradientBrush CreateLinearGradientBrush(Rectangle r, Color color1, Color color2, float gradientAngle, bool isAngleScalable);
        public static Form CreateOutlineForm();
        public static StringFormat CreateStringFormat();
        public static Color Darken(Color color, int percent);
        public static Icon DeserializeIcon(XmlElement xml);
        public static Image DeserializeImage(XmlElement xml);
        internal static void DrawBorder(Graphics g, eBorderType bordertype, Rectangle r, Color singleLineColor);
        internal static void DrawBorder(Graphics g, eBorderType bordertype, Rectangle r, Color singleLineColor, eBorderSide side);
        internal static void DrawBorder(Graphics g, eBorderType bordertype, Rectangle r, Color singleLineColor, eBorderSide side, DashStyle borderDashStyle);
        internal static void DrawBorder(Graphics g, eBorderType bordertype, Rectangle r, Color singleLineColor, eBorderSide side, DashStyle borderDashStyle, int lineWidth);
        internal static void DrawBorder3D(Graphics g, Rectangle r, Border3DStyle style);
        internal static void DrawBorder3D(Graphics g, Rectangle r, Border3DStyle style, Border3DSide side, Color baseColor);
        internal static void DrawBorder3D(Graphics g, Rectangle r, Border3DStyle style, Border3DSide side, Color baseColor, bool bFillInner);
        internal static void DrawBorder3D(Graphics g, int x, int y, int width, int height, Border3DStyle style);
        internal static void DrawBorder3D(Graphics g, int x, int y, int width, int height, Border3DStyle style, Color clr);
        internal static void DrawBorder3D(Graphics g, int x, int y, int width, int height, Border3DStyle style, Border3DSide side);
        internal static void DrawBorder3D(Graphics g, int x, int y, int width, int height, Border3DStyle style, Border3DSide side, Color baseColor);
        internal static void DrawBorder3D(Graphics g, int x, int y, int width, int height, Border3DStyle style, Border3DSide side, Color baseColor, bool bFillInner);
        public static void DrawDesignTimeSelection(Graphics g, Rectangle r, Color backColor, Color border, int penWidth);
        public static void DrawMenuCheckBox(ItemPaintArgs pa, Rectangle r, eDotNetBarStyle style, bool MouseOver);
        internal static char GetCharForKeyValue(int keyValue);
        private static int GetDWORD(ref byte[] array, int offset);
        internal static string GetItemErrorInfo(XmlElement xmlItem);
        public static MdiClient GetMdiClient(Form MdiForm);
        private static object GetOwner(BaseItem item);
        internal static ResourceManager GetResourceManager();
        internal static ResourceManager GetResourceManager(bool bDefault);
        public static BaseItem GetSubItemByName(BaseItem objParent, string ItemName);
        public static BaseItem GetSubItemByName(BaseItem objParent, string ItemName, bool useGlobalName);
        public static void GetSubItemsByName(BaseItem objParent, string ItemName, ArrayList list);
        public static void GetSubItemsByName(BaseItem objParent, string ItemName, ArrayList list, bool useGlobalName);
        public static void GetSubItemsByNameAndType(BaseItem objParent, string ItemName, ArrayList list, Type itemType);
        public static void GetSubItemsByNameAndType(BaseItem objParent, string ItemName, ArrayList list, Type itemType, bool useGlobalName);
        private static int GetWORD(ref byte[] array, int offset);
        public static bool InvokeRecalcLayout(Control c, bool invalidate);
        public static bool IsFormActive(Form f);
        public static bool IsHandleValid(Control objCtrl);
        public static bool IsOffice2007Style(eDotNetBarStyle style);
        public static bool IsOffice2007StyleOnly(eDotNetBarStyle style);
        public static bool IsOffice2010Style(eDotNetBarStyle style);
        public static bool IsSystemKey(Keys key);
        public static Color Ligten(Color color, int percent);
        internal static Bitmap LoadBitmap(string imageName);
        internal static Icon LoadIcon(string imageName);
        internal static void PaintBackgroundImage(Graphics g, Rectangle targetRect, Image backgroundImage, eBackgroundImagePosition backgroundImagePosition, int backgroundImageAlpha);
        internal static void PaintBackgroundImage(Graphics g, Rectangle targetRect, Image backgroundImage, eStyleBackgroundImage backgroundImagePosition, int backgroundImageAlpha);
        internal static void PaintSystemButton(Graphics g, SystemButton btn, Rectangle r, bool MouseDown, bool MouseOver, bool Disabled);
        public static bool ProcessItemsShortcuts(eShortcut key, Hashtable itemsShortcuts);
        public static void RefreshScreens();
        public static void RestoreAutoDocumentBarStyle(Bar bar);
        internal static ScreenInformation ScreenFromControl(Control control);
        internal static ScreenInformation ScreenFromPoint(Point pScreen);
        public static void SerializeIcon(Icon icon, XmlElement xml);
        public static void SerializeImage(Image image, XmlElement xml);
        public static void SetControlVisible(Control c, bool visible);
        public static void SetExplorerBarStyle(ButtonItem item, eExplorerBarStockStyle stockStyle);
        public static void SetExplorerBarStyle(ExplorerBar bar, eExplorerBarStockStyle stockStyle);
        public static void SetExplorerBarStyle(ExplorerBarGroupItem group, eExplorerBarStockStyle stockStyle);
        internal static void SetProperty(object owner, Type itemType, string itemName, PropertyDescriptor prop, object value);
        internal static void SetPropertyByGlobalName(object owner, Type itemType, string itemName, PropertyDescriptor prop, object value);
        internal static void SyncProperty(BaseItem item, string propertyName);

        public static bool IsWindowsXP { get; }

        public static bool IsVista { get; }

        public static bool IsWindows7 { get; }

        public static bool IsWindows8 { get; }

        public static bool ThemedOS { get; set; }

        public static bool SupportsAnimation { get; }

        internal static eWinXPColorScheme WinXPColorScheme { get; }
    }
}

