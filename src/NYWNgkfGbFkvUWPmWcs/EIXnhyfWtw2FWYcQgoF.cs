namespace NYWNgkfGbFkvUWPmWcs
{
    using FastReport;
    using FastReport.Code;
    using FastReport.Engine;
    using FastReport.Utils;
    using m9xXa7P79g5nUncPwEZ;
    using System;
    using System.CodeDom.Compiler;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Text;
    using ySwhEPxkj615viGueVq;

    internal class EIXnhyfWtw2FWYcQgoF
    {
        private Assembly a5oIjdkeSod;
        private object sMsIj6Xr2BS;
        private FastReport.Report aR6IjB3OIV5;
        private StringBuilder vnKIjyWJBSg;
        private Hashtable HqHIjuLi2AW;
        private List<G4lJoAfygG2DtWNj2K8> IKFIjrF38eM;
        private int AX7IjcUsTCm;
        private int tEQIjJAvful;
        private bool GwVIjzCfBAs;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EIXnhyfWtw2FWYcQgoF(FastReport.Report  , string  )
        {
            this.aR6IjB3OIV5 =  ;
            this.vnKIjyWJBSg = new StringBuilder( );
            this.HqHIjuLi2AW = new Hashtable();
            this.IKFIjrF38eM = new List<G4lJoAfygG2DtWNj2K8>();
            this.tEQIjJAvful = this.Report.RdWgMqf6b8O().AKGjmeeGTuq( );
            if (this.tEQIjJAvful == -1)
            {
                string str = Res.Get("Messages,ClassError");
                if (this.Report.Designer != null)
                {
                    this.Report.Designer.qef27ZEvCnP(str, null);
                }
                throw new CompilerException(str);
            }
            string[] strArray =  .Substring(0, this.tEQIjJAvful).Split(new char[] { '\r' });
            this.AX7IjcUsTCm = strArray.Length;
            if (  != this.Report.RdWgMqf6b8O().TOrjmtxFltP())
            {
                this.GwVIjzCfBAs = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BL0IjEQOMFv(StringCollection  )
        {
            List<ObjectInfo> list = new List<ObjectInfo>();
            RegisteredObjects.Objects.EnumItems(list);
            foreach (ObjectInfo info in list)
            {
                string location = "";
                if (info.Object != null)
                {
                    location = info.Object.Assembly.Location;
                }
                else if (info.Function != null)
                {
                    location = info.Function.DeclaringType.Assembly.Location;
                }
                if ((location != "") && !this.en8IjjZEuu0( , location))
                {
                     .Add(location);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CDoIjbSgwWS()
        {
            List<ObjectInfo> list = new List<ObjectInfo>();
            RegisteredObjects.Objects.EnumItems(list);
            foreach (ObjectInfo info in list)
            {
                if (info.Function != null)
                {
                    this.hBNIjLIHHwO(this.Report.RdWgMqf6b8O().KhojF799BtL(info.Function), "Function");
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EKaIjaIsg6O(string  , object[]  )
        {
            if (!string.IsNullOrEmpty( ))
            {
                string str = "event_" +  ;
                if (!this.UxVIjq2oP3r(str))
                {
                    tFpouZx4TWN10CfsOs5 os = new tFpouZx4TWN10CfsOs5(this);
                    this.HqHIjuLi2AW.Add(str, os);
                    os.cyLRIEtmm7( );
                }
                try
                {
                    (this.HqHIjuLi2AW[str] as tFpouZx4TWN10CfsOs5).O7bRZXqANn( );
                }
                catch (TargetInvocationException exception1)
                {
                    throw exception1.InnerException;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool en8IjjZEuu0(StringCollection  , string  )
        {
            bool flag;
            string fileName = Path.GetFileName( );
            using (StringEnumerator enumerator =  .GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        string current = enumerator.Current;
                        string strB = Path.GetFileName(current);
                        if (string.Compare(fileName, strB, true) != 0)
                        {
                            continue;
                        }
                        flag = true;
                    }
                    else
                    {
                        return false;
                    }
                    break;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ENXIjDbEnnX(object  )
        {
            this.sMsIj6Xr2BS =  ;
            this.xy0IjsPPkQH();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object fXsIjP3ZP23() => 
            this.sMsIj6Xr2BS;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void gxLIjeARZtC()
        {
            this.hBNIjLIHHwO(this.Report.RdWgMqf6b8O().Jt6jmsHIDvy(), "");
            ObjectCollection allObjects = this.Report.AllObjects;
            foreach (Base base2 in this.Report.Dictionary.AllObjects)
            {
                allObjects.Add(base2);
            }
            foreach (Base base3 in allObjects)
            {
                string[] expressions = base3.GetExpressions();
                if (expressions != null)
                {
                    foreach (string str in expressions)
                    {
                        this.xHSIjGBxH2x(str, base3, false);
                    }
                }
            }
            this.hBNIjLIHHwO(this.Report.RdWgMqf6b8O().eO3jmLTLXXP(), "");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hBNIjLIHHwO(string  , string  )
        {
            string[] strArray =  .Split(new char[] { '\r' });
            this.vnKIjyWJBSg.Insert(this.tEQIjJAvful,  );
            G4lJoAfygG2DtWNj2K8 item = new G4lJoAfygG2DtWNj2K8( , this.AX7IjcUsTCm, (this.AX7IjcUsTCm + strArray.Length) - 2);
            this.IKFIjrF38eM.Add(item);
            this.AX7IjcUsTCm += strArray.Length - 1;
            this.tEQIjJAvful +=  .Length;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string hrxIjCp7UnS(string  )
        {
            FindTextArgs args = new FindTextArgs {
                Text = new StringBuilder( ),
                OpenBracket = "[",
                CloseBracket = "]"
            };
            while (true)
            {
                if (args.StartIndex < args.Text.Length)
                {
                      = CodeUtils.GetExpression(args, true);
                    if (  != "")
                    {
                        if (!waqwZJPTj7IgHv4T2gk.vVh2NBp4LMZ(this.Report.Dictionary,  ))
                        {
                              = !waqwZJPTj7IgHv4T2gk.gYr2Nuk0doA(this.Report.Dictionary,  ) ? (!waqwZJPTj7IgHv4T2gk.CZe2Nr87otl(this.Report.Dictionary,  ) ? ("[" + this.hrxIjCp7UnS( ) + "]") : this.Report.RdWgMqf6b8O().un8jF3fr5nL( )) : this.Report.RdWgMqf6b8O().k7vjmV2cPAL(waqwZJPTj7IgHv4T2gk.GE82NcPexBv(this.Report.Dictionary,  ));
                        }
                        else
                        {
                            Type type = waqwZJPTj7IgHv4T2gk.VU62LZwhasR(this.Report.Dictionary,  );
                              = this.Report.RdWgMqf6b8O().m5LjmZqRmva( , type);
                        }
                        args.Text = args.Text.Remove(args.StartIndex, args.EndIndex - args.StartIndex);
                        args.Text = args.Text.Insert(args.StartIndex,  );
                        args.StartIndex +=  .Length;
                        continue;
                    }
                }
                return args.Text.ToString();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Assembly KaFIjm4VwgT() => 
            this.a5oIjdkeSod;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OjrIjhD5UOx()
        {
            if (this.GwVIjzCfBAs)
            {
                this.w84IjFX8d8O();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string oTtIj9EVEf9(string  , string  )
        {
            if ((  == null) || ( .Trim() == ""))
            {
                return "";
            }
            string strB =  ;
            if ((string.Compare( .Substring( .Length - 4), ".dll", true) == 0) || (string.Compare( .Substring( .Length - 4), ".exe", true) == 0))
            {
                strB =  .Substring(0,  .Length - 4);
            }
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (string.Compare(assembly.GetName().Name, strB, true) == 0)
                {
                    return assembly.Location;
                }
            }
            return Path.Combine( ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OtTIjT4dfLX(string  , object  )
        {
            this.fXsIjP3ZP23().GetType().GetField( , BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).SetValue(this.fXsIjP3ZP23(),  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PTeIjWVH48V(string  )
        {
            this.hBNIjLIHHwO(this.Report.RdWgMqf6b8O().Jt6jmsHIDvy(), "");
            this.xHSIjGBxH2x( , null, true);
            this.hBNIjLIHHwO(this.Report.RdWgMqf6b8O().eO3jmLTLXXP(), "");
            this.GwVIjzCfBAs = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int q7xIjRTKT2i(int  )
        {
            int num = this.IKFIjrF38eM[0].w0oIE2vhAUA;
            int num2 = this.IKFIjrF38eM[this.IKFIjrF38eM.Count - 1].K68IEIRWGBg;
            return (((  < num) || (  > num2)) ? ((  <= num2) ?   : (  - ((num2 - num) + 1))) : -1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Hashtable QnaIjfq79bH() => 
            this.HqHIjuLi2AW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object RB9IjKJxOw3(string  , Variant  )
        {
            object[] objArray = new object[] {  ,   };
            return (this.HqHIjuLi2AW[ ] as tFpouZx4TWN10CfsOs5).O7bRZXqANn(objArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string sDxIjw1uExS(string  )
        {
            this.hBNIjLIHHwO(this.Report.RdWgMqf6b8O().NiNjFX91Ijh(), "");
            return this.Report.RdWgMqf6b8O().mn1jFMvB6JK(this.vnKIjyWJBSg.ToString(),  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string UbeIjtY0RVk(int  )
        {
            string str;
            using (List<G4lJoAfygG2DtWNj2K8>.Enumerator enumerator = this.IKFIjrF38eM.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        G4lJoAfygG2DtWNj2K8 current = enumerator.Current;
                        if ((  < current.w0oIE2vhAUA) || (  > current.K68IEIRWGBg))
                        {
                            continue;
                        }
                        str = current.TcIIEZLLg2r;
                    }
                    else
                    {
                        return "";
                    }
                    break;
                }
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool UxVIjq2oP3r(string  ) => 
            this.HqHIjuLi2AW.ContainsKey( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void w84IjFX8d8O()
        {
            string applicationFolder = Config.ApplicationFolder;
            if (Config.WebMode)
            {
                try
                {
                    if (Directory.Exists(applicationFolder + @"Bin\"))
                    {
                        applicationFolder = applicationFolder + @"Bin\";
                    }
                }
                catch
                {
                }
            }
            using (CodeDomProvider provider = this.Report.RdWgMqf6b8O().u1ljm83Ur2u())
            {
                CompilerParameters options = new CompilerParameters();
                this.BL0IjEQOMFv(options.ReferencedAssemblies);
                this.yU0IjUHQcPH(options.ReferencedAssemblies, applicationFolder);
                options.GenerateInMemory = true;
                if (Config.TempFolder != null)
                {
                    options.TempFiles = new TempFileCollection(Config.TempFolder, false);
                }
                string[] sources = new string[] { this.vnKIjyWJBSg.ToString() };
                CompilerResults results = provider.CompileAssemblyFromSource(options, sources);
                this.a5oIjdkeSod = null;
                this.sMsIj6Xr2BS = null;
                if (results.Errors.Count > 0)
                {
                    string message = "";
                    foreach (CompilerError error in results.Errors)
                    {
                        int num = this.q7xIjRTKT2i(error.Line);
                        if (num != -1)
                        {
                            message = message + string.Format("({0},{1}): " + Res.Get("Messages,Error") + " {2}: {3}", new object[] { num, error.Column, error.ErrorNumber, error.ErrorText }) + "\r\n";
                            if (this.Report.Designer == null)
                            {
                                continue;
                            }
                            string[] strArray3 = new string[] { Res.Get("Messages,Error"), " ", error.ErrorNumber, ": ", error.ErrorText };
                            this.Report.Designer.YvF272CYEo3(string.Concat(strArray3), num, error.Column);
                            continue;
                        }
                        string str3 = this.UbeIjtY0RVk(error.Line);
                        message = message + string.Format("({0}): " + Res.Get("Messages,Error") + " {1}: {2}", new object[] { str3, error.ErrorNumber, error.ErrorText }) + "\r\n";
                        if (this.Report.Designer != null)
                        {
                            string[] strArray2 = new string[] { str3, ": ", Res.Get("Messages,Error"), " ", error.ErrorNumber, ": ", error.ErrorText };
                            this.Report.Designer.qef27ZEvCnP(string.Concat(strArray2), str3);
                        }
                    }
                    throw new CompilerException(message);
                }
                this.a5oIjdkeSod = results.CompiledAssembly;
                this.ENXIjDbEnnX(this.a5oIjdkeSod.CreateInstance("FastReport.ReportScript"));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void WKSIj3PF2N0()
        {
            ObjectCollection allObjects = this.Report.AllObjects;
            SortedList<string, Base> list = new SortedList<string, Base>();
            this.hBNIjLIHHwO(this.Report.RdWgMqf6b8O().RrtjmCBmu5m(typeof(FastReport.Report), "Report") + this.Report.RdWgMqf6b8O().RrtjmCBmu5m(typeof(ReportEngine), "Engine"), "Report");
            foreach (Base base2 in allObjects)
            {
                if (!string.IsNullOrEmpty(base2.Name) && !list.ContainsKey(base2.Name))
                {
                    list.Add(base2.Name, base2);
                }
            }
            foreach (Base base3 in list.Values)
            {
                this.hBNIjLIHHwO(this.Report.RdWgMqf6b8O().RrtjmCBmu5m(base3.GetType(), base3.Name), base3.Name);
            }
            string str = "";
            foreach (Base base4 in list.Values)
            {
                string customScript = base4.GetCustomScript();
                if (!string.IsNullOrEmpty(customScript) && (str.IndexOf(customScript) == -1))
                {
                    this.hBNIjLIHHwO(customScript, base4.Name);
                    str = str + customScript;
                    this.GwVIjzCfBAs = true;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xHSIjGBxH2x(string  , Base  , bool  )
        {
            if (( .Trim() != "") && !this.HqHIjuLi2AW.ContainsKey( ))
            {
                string str =  ;
                if (str.StartsWith("[") && str.EndsWith("]"))
                {
                    str = str.Substring(1, str.Length - 2);
                }
                if (  || (!waqwZJPTj7IgHv4T2gk.dfw2NybsJ8k(this.Report.Dictionary, str) && (!waqwZJPTj7IgHv4T2gk.gYr2Nuk0doA(this.Report.Dictionary, str) && !waqwZJPTj7IgHv4T2gk.CZe2Nr87otl(this.Report.Dictionary, str))))
                {
                    tFpouZx4TWN10CfsOs5 os = new tFpouZx4TWN10CfsOs5(this);
                    this.HqHIjuLi2AW.Add( , os);
                    os.cyLRIEtmm7("CalcExpression");
                    str = !waqwZJPTj7IgHv4T2gk.vVh2NBp4LMZ(this.Report.Dictionary, str) ?   : ("[" + str + "]");
                    string str2 = this.hrxIjCp7UnS(str);
                    this.hBNIjLIHHwO(this.Report.RdWgMqf6b8O().aMTjmvEpLnE( , str2), (  == null) ? "" :  .Name);
                    this.GwVIjzCfBAs = true;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xy0IjsPPkQH()
        {
            this.OtTIjT4dfLX("Report", this.Report);
            this.OtTIjT4dfLX("Engine", this.Report.Engine);
            foreach (Base base2 in this.Report.AllObjects)
            {
                if (!string.IsNullOrEmpty(base2.Name))
                {
                    this.OtTIjT4dfLX(base2.Name, base2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yU0IjUHQcPH(StringCollection  , string  )
        {
            foreach (string str in this.Report.ReferencedAssemblies)
            {
                string str2 = this.oTtIj9EVEf9(str,  );
                if ((str2 != "") && !this.en8IjjZEuu0( , str2))
                {
                     .Add(str2);
                }
            }
        }

        public FastReport.Report Report =>
            this.aR6IjB3OIV5;

        private class G4lJoAfygG2DtWNj2K8
        {
            public string TcIIEZLLg2r;
            public int w0oIE2vhAUA;
            public int K68IEIRWGBg;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public G4lJoAfygG2DtWNj2K8(string  , int  , int  )
            {
                this.TcIIEZLLg2r =  ;
                this.w0oIE2vhAUA =  ;
                this.K68IEIRWGBg =  ;
            }
        }
    }
}

