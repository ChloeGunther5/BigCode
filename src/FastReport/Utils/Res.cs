namespace FastReport.Utils
{
    using FastReport;
    using FastReport.DevComponents.DotNetBar;
    using Microsoft.Win32;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public static class Res
    {
        private static ImageList d0v21d9Ak8M;
        private static List<Bitmap> ahj216EXlVM;
        private static XmlDocument qNJ21BAAyfs;
        private static XmlDocument utY21y4A00M;
        private static bool kal21utBB5j = false;
        private static bool Qac21rA7YmN = false;
        private static string MyY21cHutWE = "NOT LOCALIZED!";

        [MethodImpl(MethodImplOptions.NoInlining)]
        static Res()
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.ManifestModule.Name == "FastReport.Bars.dll")
                {
                    Aq721PtTPvZ();
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Aq721PtTPvZ()
        {
            LocalizationKeys.add_LocalizeString(new DotNetBarManager.LocalizeStringEventHandler(null, HyA21Hrk4cP));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string e3Z210JpYml(string  , XmlDocument  )
        {
            XmlItem root =  .Root;
            foreach (string str in  .Split(new char[] { ',' }))
            {
                int num = root.Find(str);
                if (num == -1)
                {
                    return (  + " " + MyY21cHutWE);
                }
                root = root[num];
            }
            string prop = root.GetProp("Text");
            if (prop == "")
            {
                prop =   + " " + MyY21cHutWE;
            }
            return prop;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static string gD921xBJ7SF() => 
            Config.Root.FindItem("Language").GetProp("Name");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Get(string id)
        {
            if (!kal21utBB5j)
            {
                OLZ21qTw1Vj();
            }
            string str = e3Z210JpYml(id, qNJ21BAAyfs);
            if ((str.IndexOf(MyY21cHutWE) != -1) && !ReferenceEquals(qNJ21BAAyfs, utY21y4A00M))
            {
                str = e3Z210JpYml(id, utY21y4A00M);
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Icon GetIcon(int index) => 
            Icon.FromHandle(GetImage(index).GetHicon());

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Bitmap GetImage(int index)
        {
            if (!Qac21rA7YmN)
            {
                OC621Kxb03k();
            }
            return ahj216EXlVM[index];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ImageList GetImages()
        {
            if (!Qac21rA7YmN)
            {
                OC621Kxb03k();
            }
            if (d0v21d9Ak8M == null)
            {
                WKT21as5OAP();
            }
            return d0v21d9Ak8M;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void HyA21Hrk4cP(object  , LocalizeEventArgs  )
        {
            string key =  .Key;
            if (key != null)
            {
                if (key == "barsys_autohide_tooltip")
                {
                     .LocalizedValue = Get("Designer,ToolWindow,AutoHide");
                     .Handled = true;
                }
                else if (key == "barsys_close_tooltip")
                {
                     .LocalizedValue = Get("Designer,ToolWindow,Close");
                     .Handled = true;
                }
                else if (key == "cust_mnu_addremove")
                {
                     .LocalizedValue = Get("Designer,Toolbar,AddOrRemove");
                     .Handled = true;
                }
                else if (key == "sys_morebuttons")
                {
                     .LocalizedValue = Get("Designer,Toolbar,MoreButtons");
                     .Handled = true;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void i8g21f9jwxy(string value)
        {
            Config.Root.FindItem("Language").SetProp("Name", value);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void jcx21mjgp2q()
        {
            if (Directory.Exists(LocaleFolder))
            {
                if (!string.IsNullOrEmpty(gD921xBJ7SF()))
                {
                    LoadLocale(LocaleFolder + gD921xBJ7SF() + ".frl");
                }
                else
                {
                    CultureInfo currentCulture = CultureInfo.CurrentCulture;
                    string[] files = Directory.GetFiles(LocaleFolder, "*.frl");
                    int index = 0;
                    while (index < files.Length)
                    {
                        string path = files[index];
                        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
                        CultureInfo info2 = null;
                        CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.NeutralCultures);
                        int num2 = 0;
                        while (true)
                        {
                            if (num2 < cultures.Length)
                            {
                                CultureInfo info3 = cultures[num2];
                                if (string.Compare(info3.EnglishName, fileNameWithoutExtension, true) != 0)
                                {
                                    num2++;
                                    continue;
                                }
                                info2 = info3;
                            }
                            if (!currentCulture.Equals(info2) && ((currentCulture.Parent == null) || !currentCulture.Parent.Equals(info2)))
                            {
                                index++;
                                break;
                            }
                            LoadLocale(path);
                            return;
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void LoadEnglishLocale()
        {
            OLZ21qTw1Vj();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void LoadLocale(Stream stream)
        {
            Report.rjNgMhn1sU2();
            if (!kal21utBB5j)
            {
                OLZ21qTw1Vj();
            }
            qNJ21BAAyfs = new XmlDocument();
            qNJ21BAAyfs.Load(stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void LoadLocale(string fileName)
        {
            Report.rjNgMhn1sU2();
            if (!kal21utBB5j)
            {
                OLZ21qTw1Vj();
            }
            if (!File.Exists(fileName))
            {
                qNJ21BAAyfs = utY21y4A00M;
            }
            else
            {
                qNJ21BAAyfs = new XmlDocument();
                qNJ21BAAyfs.Load(fileName);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void OC621Kxb03k()
        {
            Qac21rA7YmN = true;
            ahj216EXlVM = new List<Bitmap>();
            using (Bitmap bitmap = ResourceLoader.GetBitmap("buttons.png"))
            {
                int x = 0;
                int y = 0;
                do
                {
                    Bitmap image = new Bitmap(0x10, 0x10);
                    using (Graphics graphics = Graphics.FromImage(image))
                    {
                        graphics.DrawImage(bitmap, 0, 0, new Rectangle(x, y, 0x10, 0x10), GraphicsUnit.Pixel);
                    }
                    ahj216EXlVM.Add(image);
                    if ((x + 0x10) >= bitmap.Width)
                    {
                        x = 0;
                        y += 0x10;
                    }
                }
                while (y <= bitmap.Height);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void OLZ21qTw1Vj()
        {
            qNJ21BAAyfs = new XmlDocument();
            utY21y4A00M = qNJ21BAAyfs;
            using (Stream stream = ResourceLoader.GetStream("en.xml"))
            {
                qNJ21BAAyfs.Load(stream);
            }
            kal21utBB5j = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Set(string id, string value)
        {
            if (!kal21utBB5j)
            {
                OLZ21qTw1Vj();
            }
            XmlItem root = qNJ21BAAyfs.Root;
            foreach (string str in id.Split(new char[] { ',' }))
            {
                root = root.FindItem(str);
            }
            root.SetProp("Text", value);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool StringExists(string id) => 
            Get(id).IndexOf(MyY21cHutWE) == -1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string TryGet(string id)
        {
            string str = Get(id);
            if (str.IndexOf(MyY21cHutWE) != -1)
            {
                str = id;
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void WKT21as5OAP()
        {
            d0v21d9Ak8M = new ImageList();
            d0v21d9Ak8M.ImageSize = new Size(0x10, 0x10);
            d0v21d9Ak8M.ColorDepth = ColorDepth.Depth32Bit;
            foreach (Bitmap bitmap in ahj216EXlVM)
            {
                d0v21d9Ak8M.Images.Add(bitmap);
            }
        }

        public static string LocaleFolder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                Report.rjNgMhn1sU2();
                string prop = Config.Root.FindItem("Language").GetProp("Folder");
                if (string.IsNullOrEmpty(prop))
                {
                    RegistryKey key = Registry.CurrentUser.OpenSubKey("Software").OpenSubKey("FastReports");
                    if (key != null)
                    {
                        key = key.OpenSubKey("FastReport.Net");
                        if (key != null)
                        {
                            prop = (string) key.GetValue("LocalizationFolder", "");
                        }
                    }
                }
                if (string.IsNullOrEmpty(prop))
                {
                    prop = Config.ApplicationFolder;
                }
                if (!prop.EndsWith(@"\"))
                {
                    prop = prop + @"\";
                }
                return prop;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                Config.Root.FindItem("Language").SetProp("Folder", value);
        }

        public static string LocaleName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (!kal21utBB5j)
                {
                    OLZ21qTw1Vj();
                }
                return qNJ21BAAyfs.Root.GetProp("Name");
            }
        }
    }
}

