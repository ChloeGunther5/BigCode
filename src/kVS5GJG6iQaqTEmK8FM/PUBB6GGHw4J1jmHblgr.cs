namespace kVS5GJG6iQaqTEmK8FM
{
    using FastReport;
    using FastReport.Data;
    using FastReport.Editor.Syntax;
    using FastReport.Editor.Syntax.Parsers;
    using FastReport.Utils;
    using FMCENJfHrGa00UfobBL;
    using gHaJ1q0Jws7qR8EFu0U;
    using Microsoft.CSharp;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.CodeDom.Compiler;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    internal class PUBB6GGHw4J1jmHblgr : KWd2xR0FLiOOWGhwgVY
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public PUBB6GGHw4J1jmHblgr(Report  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int AKGjmeeGTuq(string  )
        {
            int index =  .IndexOf("public class ReportScript");
            return ((index != -1) ? ( .IndexOf('{', index) + 3) : -1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string aMTjmvEpLnE(string  , string  )
        {
              =  .Replace(@"\", @"\\");
              =  .Replace("\"", "\\\"");
            string[] strArray = new string[] { "if (expression == \"",  , "\")\r\n        return ",  , ";\r\n      " };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string dB4jFjORm9F(MethodInfo  , bool  )
        {
            string str =  .Name + "(";
            string str2 = "<font color=\"Blue\">";
            string str3 = "</font>";
            if ( )
            {
                string[] strArray = new string[] { str2, this.TLLIrckubkw( .ReturnType.Name), str3, " ", str };
                str = string.Concat(strArray);
            }
            foreach (ParameterInfo info in  .GetParameters())
            {
                if (info.Name != "thisReport")
                {
                    string str4 = "";
                    if (info.GetCustomAttributes(typeof(ParamArrayAttribute), false).Length > 0)
                    {
                        str4 = "params ";
                    }
                    str = (str + (  ? str2 : "") + (str4 + this.TLLIrckubkw(info.ParameterType.Name)) + (  ? str3 : "")) + (  ? (" " + info.Name) : "") + ", ";
                }
            }
            if (str.EndsWith(", "))
            {
                str = str.Substring(0, str.Length - 2);
            }
            return (str + ")");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void DNujmlZcj7j(string  )
        {
            List<ISyntaxNode> list = new List<ISyntaxNode>();
            base.wkB2Q2VI7hc(list, base.Ai52QY6TsEi().get_SyntaxTree().get_Root(), 0x11);
            foreach (ISyntaxNode node in list)
            {
                if (node.get_Name() ==  )
                {
                    base.Editor.Focus();
                    base.Editor.set_Position(node.get_Position());
                    base.Editor.set_Position(new Point(node.get_Position().X + 2, node.get_Position().Y + 2));
                    break;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string eJoIrJyAV3s(string  )
        {
            string key =  ;
            if (key != null)
            {
                int num;
                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6003060-1 == null)
                {
                    Dictionary<string, int> dictionary1 = new Dictionary<string, int>(15);
                    dictionary1.Add("Object", 0);
                    dictionary1.Add("String", 1);
                    dictionary1.Add("Char", 2);
                    dictionary1.Add("Byte", 3);
                    dictionary1.Add("SByte", 4);
                    dictionary1.Add("Int16", 5);
                    dictionary1.Add("UInt16", 6);
                    dictionary1.Add("Int32", 7);
                    dictionary1.Add("UInt32", 8);
                    dictionary1.Add("Int64", 9);
                    dictionary1.Add("UInt64", 10);
                    dictionary1.Add("Single", 11);
                    dictionary1.Add("Double", 12);
                    dictionary1.Add("Decimal", 13);
                    dictionary1.Add("Boolean", 14);
                    <PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6003060-1 = dictionary1;
                }
                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6003060-1.TryGetValue(key, out num))
                {
                    switch (num)
                    {
                        case 0:
                            return "object";

                        case 1:
                            return "string";

                        case 2:
                            return "char";

                        case 3:
                            return "byte";

                        case 4:
                            return "sbyte";

                        case 5:
                            return "short";

                        case 6:
                            return "ushort";

                        case 7:
                            return "int";

                        case 8:
                            return "uint";

                        case 9:
                            return "long";

                        case 10:
                            return "ulong";

                        case 11:
                            return "float";

                        case 12:
                            return "double";

                        case 13:
                            return "decimal";

                        case 14:
                            return "bool";

                        default:
                            break;
                    }
                }
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string eO3jmLTLXXP() => 
            "return null;\r\n    }\r\n\r\n";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string Jt6jmsHIDvy() => 
            "    private object CalcExpression(string expression, Variant Value)\r\n    {\r\n      ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string k7vjmV2cPAL(Parameter  )
        {
            string[] strArray = new string[] { "((", this.rRhjmcIF6JV( .DataType), ")Report.GetParameterValue(\"",  .FullName, "\"))" };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string KhojF799BtL(MethodInfo  )
        {
            string str =  .Name + "(";
            str = "    private " + this.rRhjmcIF6JV( .ReturnType) + " " + str;
            ParameterInfo[] parameters =  .GetParameters();
            foreach (ParameterInfo info in parameters)
            {
                if (info.Name != "thisReport")
                {
                    string str2 = "";
                    if (info.GetCustomAttributes(typeof(ParamArrayAttribute), false).Length > 0)
                    {
                        str2 = "params ";
                    }
                    str = (str + (str2 + this.rRhjmcIF6JV(info.ParameterType))) + " " + info.Name + ", ";
                }
            }
            if (str.EndsWith(", "))
            {
                str = str.Substring(0, str.Length - 2);
            }
            string[] strArray = new string[] { (str + ")") + "\r\n" + "    {\r\n", "      return ",  .ReflectedType.Namespace, ".",  .ReflectedType.Name, ".",  .Name, "(" };
            str = string.Concat(strArray);
            foreach (ParameterInfo info2 in parameters)
            {
                string name = info2.Name;
                if (name == "thisReport")
                {
                    name = "Report";
                }
                str = str + name + ", ";
            }
            if (str.EndsWith(", "))
            {
                str = str.Substring(0, str.Length - 2);
            }
            return ((str + ");\r\n") + "    }\r\n" + "\r\n");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override NetSyntaxParser kQijmRyMmhD()
        {
            NetSyntaxParser parser = new CsParser();
            parser.set_Options(0x2f);
            parser.set_CodeCompletionChars(SyntaxConsts.ExtendedNetCodeCompletionChars.ToCharArray());
            return parser;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string m5LjmZqRmva(string  , Type  )
        {
            string[] strArray = new string[] { "((", this.rRhjmcIF6JV( ), ")Report.GetColumnValue(\"",  , "\"" };
            return (string.Concat(strArray) + "))");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string mn1jFMvB6JK(string  , string  ) => 
             .Replace("class ReportScript", "class " +   + " : Report").Replace("public ReportScript()", "public " +   + "()").Replace("private object CalcExpression", "protected override object CalcExpression");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string NiNjFX91Ijh()
        {
            Hashtable hashtable = new Hashtable();
            string str = base.wyJ2QIccg09(hashtable);
            string str2 = "" + "    private void InitializeComponent()\r\n    {\r\n      " + "string reportString = \r\n        ";
            int num = 0;
            while (str.Length > 0)
            {
                string str3 = "";
                if (str.Length > 80)
                {
                    str3 = str.Substring(0, 80);
                    str = str.Substring(80);
                }
                else
                {
                    str3 = str;
                    str = "";
                }
                str3 = str3.Replace(@"\", @"\\").Replace("\"", "\\\"").Replace("\r", @"\r").Replace("\n", @"\n");
                str2 = str2 + "\"" + str3 + "\"";
                if (str == "")
                {
                    str2 = str2 + ";\r\n      ";
                }
                else
                {
                    if (num <= 0x400)
                    {
                        str2 = str2 + " +\r\n        ";
                    }
                    else
                    {
                        num = 0;
                        str2 = str2 + ";\r\n      reportString += ";
                    }
                    num += str3.Length;
                }
            }
            str2 = str2 + "LoadFromString(reportString);\r\n      " + "InternalInit();\r\n      ";
            foreach (DictionaryEntry entry in hashtable)
            {
                string str4 = str2;
                string[] strArray = new string[] { str4, entry.Key.ToString(), " += ", entry.Value.ToString(), ";\r\n      " };
                str2 = string.Concat(strArray);
            }
            return (str2 + "\r\n    }\r\n\r\n" + "    public ReportScript()\r\n    {\r\n      InitializeComponent();\r\n    }\r\n");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool oXxjmnDuISb(Type  , string  )
        {
            bool flag;
            ParameterInfo[] parameters =  .GetMethod("Invoke").GetParameters();
            string str = "";
            if (parameters.Length != 2)
            {
                Dyta3Wx934djXSeCRgt.trRSE409WX(string.Format(Res.Get("Messages,DelegateError"),  .ToString()));
                return false;
            }
            str = "(object sender, " + parameters[1].ParameterType.Name + " e)";
            List<ISyntaxNode> list = new List<ISyntaxNode>();
            base.wkB2Q2VI7hc(list, base.Ai52QY6TsEi().get_SyntaxTree().get_Root(), 8);
            using (List<ISyntaxNode>.Enumerator enumerator = list.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        ISyntaxNode current = enumerator.Current;
                        if (current.get_Name() != "ReportScript")
                        {
                            continue;
                        }
                        Point point = current.get_Position();
                        Point point2 = new Point(0, point.Y + current.get_Size().Height);
                        base.Editor.get_Lines().Insert(point2.Y, "");
                        base.Editor.get_Lines().Insert(point2.Y + 1, base.vZj2QgnZvDj(2) + "private void " +   + str);
                        base.Editor.get_Lines().Insert(point2.Y + 2, base.vZj2QgnZvDj(2) + "{");
                        base.Editor.get_Lines().Insert(point2.Y + 3, base.vZj2QgnZvDj(3));
                        base.Editor.get_Lines().Insert(point2.Y + 4, base.vZj2QgnZvDj(2) + "}");
                        base.Editor.Focus();
                        base.Editor.set_Position(new Point(3 * WAJ7OPfdNOvYXNxlxbv.TabSize, point2.Y + 3));
                        flag = true;
                    }
                    else
                    {
                        Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Messages,EventError"));
                        return false;
                    }
                    break;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void rjPjmavpo9B(string  , string  , List<string> Fed3UpGPcUwg2HHQsBt)
        {
            string[] separator = new string[] { " ", ",", "(", ")", "private", "public", "protected", "virtual", "override" };
            separator[9] = "void";
            string[] strArray =  .Split(separator, StringSplitOptions.RemoveEmptyEntries);
            int index = 0;
            if (index < strArray.Length)
            {
                string item = strArray[index];
                string strB = "";
                index++;
                if (index < strArray.Length)
                {
                    strB = strArray[index] + ",";
                }
                index += 2;
                if (index < strArray.Length)
                {
                    string str3 = strArray[index];
                    if (str3.IndexOf('.') != -1)
                    {
                        string[] strArray2 = str3.Split(new char[] { '.' });
                        str3 = strArray2[strArray2.Length - 1];
                    }
                    strB = strB + str3 + ",";
                }
                if (string.Compare( , strB, true) == 0)
                {
                    Fed3UpGPcUwg2HHQsBt.Add(item);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string rRhjmcIF6JV(Type  )
        {
            if (! .IsGenericType)
            {
                return  .Name;
            }
            string name =  .Name;
            name = name.Substring(0, name.IndexOf('`')) + "<";
            foreach (Type type in  .GetGenericArguments())
            {
                name = name + this.rRhjmcIF6JV(type) + ",";
            }
            return (name.Substring(0, name.Length - 1) + ">");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string RrtjmCBmu5m(Type  , string  )
        {
              =  .Replace(" ", "_");
            string[] strArray = new string[] { "    public ",  .FullName, " ",  , ";\r\n" };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string TLLIrckubkw(string  ) => 
            ! .EndsWith("[]") ? this.eJoIrJyAV3s( ) : (this.eJoIrJyAV3s( .Substring(0,  .Length - 2)) + "[]");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string TOrjmtxFltP() => 
            "using System;\r\nusing System.Collections;\r\nusing System.Collections.Generic;\r\nusing System.ComponentModel;\r\nusing System.Windows.Forms;\r\nusing System.Drawing;\r\nusing System.Data;\r\nusing FastReport;\r\nusing FastReport.Data;\r\nusing FastReport.Dialog;\r\nusing FastReport.Barcode;\r\nusing FastReport.Table;\r\nusing FastReport.Utils;\r\n\r\nnamespace FastReport\r\n{\r\n  public class ReportScript\r\n  {\r\n  }\r\n}\r\n";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string Tr3jmzM51TF(Parameter  )
        {
            string[] strArray = new string[] { "((", this.rRhjmcIF6JV( .DataType), ")Report.GetVariableValue(\"",  .FullName, "\"))" };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override CodeDomProvider u1ljm83Ur2u() => 
            new CSharpCodeProvider();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string un8jF3fr5nL(string  ) => 
            "Report.GetTotalValue(\"" +   + "\")";
    }
}

