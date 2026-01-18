namespace gHaJ1q0Jws7qR8EFu0U
{
    using FastReport;
    using FastReport.Data;
    using FastReport.Editor;
    using FastReport.Editor.Syntax;
    using FastReport.Editor.Syntax.Parsers;
    using FastReport.Engine;
    using FastReport.Utils;
    using FMCENJfHrGa00UfobBL;
    using MemXXHJeim9sI0EXOeg;
    using System;
    using System.CodeDom.Compiler;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    internal abstract class KWd2xR0FLiOOWGhwgVY
    {
        private NetSyntaxParser ePN2Q5FNeRV;
        private FastReport.Report vC92QnffahV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public KWd2xR0FLiOOWGhwgVY(FastReport.Report  )
        {
            this.vC92QnffahV =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public NetSyntaxParser Ai52QY6TsEi()
        {
            this.ePN2Q5FNeRV ??= this.kQijmRyMmhD();
            return this.ePN2Q5FNeRV;
        }

        public abstract int AKGjmeeGTuq(string  );
        public abstract string aMTjmvEpLnE(string  , string  );
        public abstract string dB4jFjORm9F(MethodInfo  , bool  );
        public abstract void DNujmlZcj7j(string  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public List<string> eeK2QVS44wI(Type  )
        {
            string str = "";
            foreach (ParameterInfo info2 in  .GetMethod("Invoke").GetParameters())
            {
                str = str + info2.ParameterType.Name + ",";
            }
            (this.Report.Designer.hAp27oTompN().Plugins.Find("Code") as e2aK0oJvrewt68IdeCL).wYkI4AB3erR();
            List<string> list = new List<string>();
            List<ISyntaxNode> list2 = new List<ISyntaxNode>();
            this.wkB2Q2VI7hc(list2, this.ePN2Q5FNeRV.get_SyntaxTree().get_Root(), 0x11);
            foreach (ISyntaxNode node in list2)
            {
                Point point = node.get_Position();
                string str2 = this.Editor.get_Lines().get_Item(point.Y).Trim();
                this.rjPjmavpo9B(str, str2, list);
            }
            return list;
        }

        public abstract string eO3jmLTLXXP();
        public abstract string Jt6jmsHIDvy();
        public abstract string k7vjmV2cPAL(Parameter  );
        public abstract string KhojF799BtL(MethodInfo  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual NetSyntaxParser kQijmRyMmhD() => 
            null;

        public abstract string m5LjmZqRmva(string  , Type  );
        public abstract string mn1jFMvB6JK(string  , string  );
        public abstract string NiNjFX91Ijh();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void NLh2QAhxTQt(NetSyntaxParser  )
        {
            this.ePN2Q5FNeRV =  ;
        }

        public abstract bool oXxjmnDuISb(Type  , string  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void pSX2QpdKl8D()
        {
            NetSyntaxParser parser = this.Ai52QY6TsEi();
            string[] referencedAssemblies = this.Report.ReferencedAssemblies;
            int index = 0;
            while (true)
            {
                while (true)
                {
                    if (index < referencedAssemblies.Length)
                    {
                        string str = referencedAssemblies[index];
                        try
                        {
                            parser.RegisterAssembly(str.Replace(".dll", "").Replace(".exe", ""));
                        }
                        catch
                        {
                            try
                            {
                                string path = str;
                                if (!Path.IsPathRooted(path))
                                {
                                    path = Config.ApplicationFolder + str;
                                }
                                parser.RegisterAssembly(path);
                            }
                            catch
                            {
                            }
                        }
                        break;
                    }
                    parser.RegisterAssembly(base.GetType().Assembly);
                    foreach (Base base2 in this.Report.AllObjects)
                    {
                        parser.RegisterObject(base2.Name, base2);
                    }
                    parser.RegisterObject("Report", this.Report);
                    parser.RegisterObject("Engine", new ReportEngine(this.Report));
                    return;
                }
                index++;
            }
        }

        protected abstract void rjPjmavpo9B(string  , string  , List<string> RKAf3U02Kfgc5RMW4IQ);
        protected abstract string rRhjmcIF6JV(Type  );
        public abstract string RrtjmCBmu5m(Type  , string  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Thy2Qorik0X(int  , int  )
        {
            this.Editor.Focus();
            this.Editor.set_Position(new Point(  - 1,   - 1));
        }

        public abstract string TOrjmtxFltP();
        public abstract string Tr3jmzM51TF(Parameter  );
        public abstract CodeDomProvider u1ljm83Ur2u();
        public abstract string un8jF3fr5nL(string  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected string vZj2QgnZvDj(int  ) => 
            "".PadLeft(  * WAJ7OPfdNOvYXNxlxbv.TabSize, ' ');

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void wkB2Q2VI7hc(List<ISyntaxNode> ik1gqT0f1XZ7LFL5YyC, ISyntaxNode  , NetNodeType  )
        {
            if ( .get_NodeType() ==  )
            {
                ik1gqT0f1XZ7LFL5YyC.Add( );
            }
            if ((( .get_NodeType() != 8) || (string.Compare( .get_Name(), "ReportScript", true) == 0)) && ( .get_ChildList() != null))
            {
                foreach (ISyntaxNode node in  .get_ChildList())
                {
                    this.wkB2Q2VI7hc(ik1gqT0f1XZ7LFL5YyC, node,  );
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected string wyJ2QIccg09(Hashtable  )
        {
            using (FastReport.Report report = new FastReport.Report())
            {
                report.LoadFromString(this.Report.SaveToString());
                report.ScriptText = this.TOrjmtxFltP();
                List<Base> list = new List<Base>();
                foreach (Base base2 in report.AllObjects)
                {
                    list.Add(base2);
                }
                list.Add(report);
                foreach (Base base3 in list)
                {
                    PropertyInfo[] properties = base3.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                    foreach (PropertyInfo info in properties)
                    {
                        if ((info.PropertyType == typeof(string)) && info.Name.EndsWith("Event"))
                        {
                            string str = (string) info.GetValue(base3, null);
                            if (!string.IsNullOrEmpty(str))
                            {
                                string str2 = base3.Name + ".";
                                if (base3 is FastReport.Report)
                                {
                                    str2 = "";
                                }
                                 .Add(str2 + info.Name.Replace("Event", ""), str);
                                info.SetValue(base3, "", null);
                            }
                        }
                    }
                }
                return report.SaveToString();
            }
        }

        public FastReport.Report Report =>
            this.vC92QnffahV;

        public SyntaxEdit Editor =>
            this.Report.Designer.Editor.Edit;
    }
}

