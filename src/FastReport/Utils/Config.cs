namespace FastReport.Utils
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Export.Email;
    using System;
    using System.Drawing;
    using System.Drawing.Text;
    using System.Globalization;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Security;
    using System.Web;
    using System.Windows.Forms;

    public static class Config
    {
        private static XmlDocument Ng0SP6Q5hv = new XmlDocument();
        private static string ahvSHHjJK8 = null;
        private static string x97SxxR83u = null;
        private static string g1uSfbCbMq = "";
        private static bool qjQSQFu37O;
        private static FastReport.ReportSettings a4GSdfTSsE = new FastReport.ReportSettings();
        private static FastReport.PreviewSettings oUrS6lfRW5 = new FastReport.PreviewSettings();
        private static FastReport.Design.DesignerSettings ot1SBWngbo = new FastReport.Design.DesignerSettings();
        private static FastReport.Export.Email.EmailSettings Xm5SysMR6E = new FastReport.Export.Email.EmailSettings();
        private static FastReport.Utils.UIStyle BsHSuU19kX = FastReport.Utils.UIStyle.VisualStudio2012Light;
        private static bool nQ5SrX71ev = true;
        private static CultureInfo enjScfTvrd = new CultureInfo("en-US");

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static string axvSKXcivO(string  )
        {
            if (string.IsNullOrEmpty( ))
            {
                return Path.GetTempFileName();
            }
            if ( [ .Length - 1] != '\\')
            {
                  =   + '\\';
            }
            return (  + Path.GetRandomFileName());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void B3ISFVPdFX()
        {
            XmlItem item = Root.FindItem("UIStyleNew");
            string prop = item.GetProp("Style");
            if (!string.IsNullOrEmpty(prop))
            {
                try
                {
                    UIStyle = (FastReport.Utils.UIStyle) Converter.FromString(typeof(FastReport.Utils.UIStyle), prop);
                }
                catch
                {
                    UIStyle = FastReport.Utils.UIStyle.VisualStudio2012Light;
                }
            }
            string str2 = item.GetProp("Ribbon");
            if (!string.IsNullOrEmpty(str2))
            {
                nQ5SrX71ev = str2 != "False";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static bool H05S0IoyYb(Form  , bool  )
        {
            XmlItem item = Ng0SP6Q5hv.Root.FindItem("Forms").FindItem( .Name);
            if (! )
            {
                 .WindowState = (item.GetProp("Maximized") == "1") ? FormWindowState.Maximized : FormWindowState.Normal;
            }
            string prop = item.GetProp("Left");
            string s = item.GetProp("Top");
            string str3 = item.GetProp("Width");
            string str4 = item.GetProp("Height");
            if ((prop != "") && (s != ""))
            {
                 .Location = new Point(int.Parse(prop), int.Parse(s));
            }
            if ((str3 != "") && (str4 != ""))
            {
                 .Size = new Size(int.Parse(str3), int.Parse(str4));
            }
            return (item.GetProp("Maximized") == "1");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void J5rSwj7jux(object  , EventArgs  )
        {
            Ng0SP6Q5hv.Root.Name = "Config";
            Ng0SP6Q5hv.AutoIndent = true;
            WxyShqPDc4();
            if (!WebMode)
            {
                try
                {
                    if (!Directory.Exists(Folder))
                    {
                        Directory.CreateDirectory(Folder);
                    }
                    Ng0SP6Q5hv.Save(Path.Combine(Folder, "FastReport.config"));
                    if (g1uSfbCbMq != "")
                    {
                        File.WriteAllText(Path.Combine(Folder, "FastReport.logs"), g1uSfbCbMq);
                    }
                }
                catch
                {
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void mFNSebYxNK()
        {
            AssemblyInitializer initializer1 = new AssemblyInitializer();
            XmlItem item = Root.FindItem("Plugins");
            for (int i = 0; i < item.Count; i++)
            {
                string prop = item[i].GetProp("Name");
                try
                {
                    qb0SWKi77e(Assembly.LoadFrom(prop));
                }
                catch
                {
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ofTS3b295U()
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                qb0SWKi77e(assembly);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void PP5SbCBWSn()
        {
            bool flag = false;
            if (!WebMode)
            {
                try
                {
                    if (Folder == null)
                    {
                        Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FastReport");
                    }
                    else if (Folder == "")
                    {
                        Folder = ApplicationFolder;
                    }
                }
                catch
                {
                }
                string path = Path.Combine(Folder, "FastReport.config");
                if (File.Exists(path))
                {
                    try
                    {
                        Ng0SP6Q5hv.Load(path);
                        flag = true;
                    }
                    catch
                    {
                    }
                }
                B3ISFVPdFX();
                Res.jcx21mjgp2q();
                AppDomain.CurrentDomain.ProcessExit += new EventHandler(Config.J5rSwj7jux);
            }
            if (!flag)
            {
                using (Stream stream = ResourceLoader.GetStream("FastReport.config"))
                {
                    Ng0SP6Q5hv.Load(stream);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static AspNetHostingPermissionLevel PwISG1Ha7G()
        {
            AspNetHostingPermissionLevel[] levelArray2 = new AspNetHostingPermissionLevel[] { AspNetHostingPermissionLevel.Unrestricted, AspNetHostingPermissionLevel.High, AspNetHostingPermissionLevel.Medium, AspNetHostingPermissionLevel.Low, AspNetHostingPermissionLevel.Minimal };
            int index = 0;
            while (true)
            {
                while (true)
                {
                    if (index >= levelArray2.Length)
                    {
                        return AspNetHostingPermissionLevel.None;
                    }
                    AspNetHostingPermissionLevel level = levelArray2[index];
                    try
                    {
                        new AspNetHostingPermission(level).Demand();
                    }
                    catch (SecurityException)
                    {
                        break;
                    }
                    return level;
                }
                index++;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void qb0SWKi77e(Assembly  )
        {
            foreach (Type type in  .GetTypes())
            {
                if ((type != typeof(AssemblyInitializerBase)) && type.IsSubclassOf(typeof(AssemblyInitializerBase)))
                {
                    Activator.CreateInstance(type);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static string QpgSa9ZxdV() => 
            (TempFolder == null) ? Path.GetTempPath() : TempFolder;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void R8mSDUP3IT(string  )
        {
            sibSqpYr4g( , false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void RestoreFormState(Form form)
        {
            H05S0IoyYb(form, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void SaveFormState(Form form)
        {
            XmlItem item = Ng0SP6Q5hv.Root.FindItem("Forms").FindItem(form.Name);
            item.SetProp("Maximized", (form.WindowState == FormWindowState.Maximized) ? "1" : "0");
            "Left".SetProp((string) item, (form.WindowState == FormWindowState.Minimized) ? "0" : form.Location.X.ToString());
            item.SetProp("Top", (form.WindowState == FormWindowState.Minimized) ? "0" : form.Location.Y.ToString());
            item.SetProp("Width", form.Size.Width.ToString());
            item.SetProp("Height", form.Size.Height.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void sibSqpYr4g(string  , bool  )
        {
            if (!  || (g1uSfbCbMq.IndexOf(  + "\r\n") == -1))
            {
                g1uSfbCbMq = g1uSfbCbMq +   + "\r\n";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void VvSSm2X3dv()
        {
            if (!WebMode)
            {
                PP5SbCBWSn();
            }
            mFNSebYxNK();
            using (Bitmap bitmap = new Bitmap(1, 1))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.TextRenderingHint = TextRenderingHint.SystemDefault;
                    graphics.DrawString(" ", SystemFonts.DefaultFont, Brushes.Black, (float) 0f, (float) 0f);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void WxyShqPDc4()
        {
            XmlItem item = Root.FindItem("UIStyleNew");
            item.SetProp("Style", Converter.ToString(UIStyle));
            item.SetProp("Ribbon", Converter.ToString(UseRibbon));
        }

        public static bool FullTrust =>
            PwISG1Ha7G() == AspNetHostingPermissionLevel.Unrestricted;

        public static FastReport.ReportSettings ReportSettings
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                a4GSdfTSsE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                a4GSdfTSsE = value;
        }

        public static FastReport.PreviewSettings PreviewSettings
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                oUrS6lfRW5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                oUrS6lfRW5 = value;
        }

        public static FastReport.Design.DesignerSettings DesignerSettings
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                ot1SBWngbo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                ot1SBWngbo = value;
        }

        public static FastReport.Export.Email.EmailSettings EmailSettings
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                Xm5SysMR6E;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                Xm5SysMR6E = value;
        }

        public static FastReport.Utils.UIStyle UIStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                BsHSuU19kX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                BsHSuU19kX = value;
        }

        public static bool UseRibbon
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                nQ5SrX71ev;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                nQ5SrX71ev = value;
        }

        public static string Version =>
            typeof(Report).Assembly.GetName().Version.ToString(3);

        public static XmlItem Root =>
            Ng0SP6Q5hv.Root;

        public static string Folder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                ahvSHHjJK8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                ahvSHHjJK8 = value;
        }

        public static string TempFolder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                x97SxxR83u;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                x97SxxR83u = value;
        }

        public static string ApplicationFolder =>
            AppDomain.CurrentDomain.BaseDirectory;

        public static string AutoSaveFolder =>
            Path.Combine(Path.GetTempPath(), "FastReport");

        public static string AutoSaveFile =>
            Path.Combine(AutoSaveFolder, "autosave.frx");

        public static string AutoSaveFileName =>
            Path.Combine(AutoSaveFolder, "autosave.txt");

        public static bool WebMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                qjQSQFu37O;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                qjQSQFu37O = value;
                if (value)
                {
                    ReportSettings.ShowProgress = false;
                }
            }
        }

        public static CultureInfo EngCultureInfo =>
            enjScfTvrd;
    }
}

