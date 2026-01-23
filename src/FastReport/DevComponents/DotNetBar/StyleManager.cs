namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Metro.ColorTables;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(true), ToolboxBitmap(typeof(StyleManager), "StyleManager.ico")]
    public class StyleManager : Component
    {
        private static eStyle _PreviousStyle;
        private static FastReport.DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters _MetroColorGeneratorParameters;
        private static eStyle _Style;
        private static eDotNetBarStyle _EffectiveStyle;
        private static Color _ColorTint;
        private static ReaderWriterLock _ReadWriteClientsListLock;
        private static ArrayList _RegisteredControls;
        private static ArrayList _RegisteredAmbients;
        private static ReaderWriterLock _ReadWriteAmbientListLock;

        static StyleManager();
        public StyleManager();
        public StyleManager(IContainer container);
        private static void ChangeColorTable(eStyle style);
        private static void ChangeColorTable(eStyle style, bool colorBlendChanged);
        public static void ChangeStyle(eStyle newStyle, Color colorTint);
        private static eOffice2007ColorScheme ColorSchemeFromStyle(eStyle style);
        private static eDotNetBarStyle DotNetBarStyleFromStyle(eStyle value);
        private static WeakReference GetAmbientReference(StyleManagerAmbient ambientProvider);
        private static eAmbientSettings GetAmbientSettings(Control control);
        private static WeakReference GetControlReference(Control control);
        public static eDotNetBarStyle GetEffectiveStyle();
        private static MetroColorTable GetMetroColorTable();
        private static void InvokeStyleManagerStyleChanged(object target, eDotNetBarStyle newStyle);
        private static bool IsEditControl(Control item);
        public static bool IsMetro(eDotNetBarStyle style);
        public static bool IsMetro(eStyle style);
        internal static bool IsVisualStudio2012(eStyle style);
        private static void NotifyOnStyleChange();
        private static void OnColorTintChanged(Color oldValue, Color newValue);
        private static void OnStyleChanged(eStyle oldValue, eStyle newValue);
        public static void Register(Control control);
        internal static void RegisterAmbientManager(StyleManagerAmbient ambientProvider);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetManagerColorTint();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeManagerColorTint();
        private static bool ShouldUpdateAmbientPanel(Panel item);
        private static bool ShouldUpdateAmbientProperties(Control item);
        public static void Unregister(Control control);
        internal static void UnregisterAmbientManager(StyleManagerAmbient ambientProvider);
        public static void UpdateAmbientColors(Control c);
        private static void UpdateAmbientProperties(Control item, MetroColorTable colorTable);
        internal static void UpdateMetroAmbientColors(Control control);

        [Category("Appearance"), Description("Indicates global style for the controls that have Style=ManagerControlled."), DefaultValue(4)]
        public eStyle ManagerStyle { get; set; }

        [Description("Indicates color current style is tinted with."), Category("Appearance")]
        public Color ManagerColorTint { get; set; }

        public static eStyle PreviousStyle { get; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.Metro.MetroColorThemeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public FastReport.DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters MetroColorParameters { get; set; }

        public static FastReport.DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters MetroColorGeneratorParameters { get; set; }

        public static eStyle Style { get; set; }

        public static Color ColorTint { get; set; }
    }
}

