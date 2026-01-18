namespace JgtwZB0WD4lIndN3AB2
{
    using FastReport;
    using FastReport.Data;
    using FastReport.Editor.Syntax;
    using FastReport.Editor.Syntax.Parsers;
    using FastReport.Utils;
    using FMCENJfHrGa00UfobBL;
    using gHaJ1q0Jws7qR8EFu0U;
    using Microsoft.VisualBasic;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.CodeDom.Compiler;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    internal class MOh1Zv0RRUDNua45G7Y : KWd2xR0FLiOOWGhwgVY
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public MOh1Zv0RRUDNua45G7Y(Report  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string a2R2QXhKBPA(string  ) => 
            ! .EndsWith("[]") ? this.hcb2QMctDr4( ) : (this.hcb2QMctDr4( .Substring(0,  .Length - 2)) + "()");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int AKGjmeeGTuq(string  )
        {
            int index =  .IndexOf("Public Class ReportScript");
            return ((index != -1) ? ( .IndexOf('\n', index) + 1) : -1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string aMTjmvEpLnE(string  , string  )
        {
              =  .Replace("\"", "\"\"");
            string[] strArray = new string[] { "If expression = \"",  , "\" Then\r\n        Return ",  , "\r\n      End If\r\n      " };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string dB4jFjORm9F(MethodInfo  , bool  )
        {
            string str =  .Name + "(";
            string str2 = "<font color=\"Blue\">";
            string str3 = "</font>";
            foreach (ParameterInfo info in  .GetParameters())
            {
                if (info.Name != "thisReport")
                {
                    string text2;
                    string str4 = "ByVal";
                    if (info.GetCustomAttributes(typeof(ParamArrayAttribute), false).Length > 0)
                    {
                        str4 = str4 + " ParamArray";
                    }
                    if (! )
                    {
                        text2 = "";
                    }
                    else
                    {
                        string[] strArray = new string[] { str2, str4, str3, " ", info.Name, " ", str2, "As", str3 };
                        strArray[9] = " ";
                        text2 = string.Concat(strArray);
                    }
                    string[] strArray2 = new string[] { str + text2 };
                    strArray2[1] =   ? str2 : "";
                    strArray2[2] = this.a2R2QXhKBPA(info.ParameterType.Name);
                    strArray2[3] =   ? str3 : "";
                    strArray2[4] = ", ";
                    str = string.Concat(strArray2);
                }
            }
            if (str.EndsWith(", "))
            {
                str = str.Substring(0, str.Length - 2);
            }
            str = str + ")";
            if ( )
            {
                string[] strArray3 = new string[] { str, " ", str2, "As ",  .ReturnType.Name, str3 };
                str = string.Concat(strArray3);
            }
            return str;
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
                    base.Editor.set_Position(new Point(node.get_Position().X + 2, node.get_Position().Y + 1));
                    break;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string eO3jmLTLXXP() => 
            "Return Nothing\r\n    End Function\r\n\r\n";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string hcb2QMctDr4(string  )
        {
            string key =  ;
            if (key != null)
            {
                int num;
                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001e07-1 == null)
                {
                    Dictionary<string, int> dictionary1 = new Dictionary<string, int>(7);
                    dictionary1.Add("DateTime", 0);
                    dictionary1.Add("Int16", 1);
                    dictionary1.Add("UInt16", 2);
                    dictionary1.Add("Int32", 3);
                    dictionary1.Add("UInt32", 4);
                    dictionary1.Add("Int64", 5);
                    dictionary1.Add("UInt64", 6);
                    <PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001e07-1 = dictionary1;
                }
                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001e07-1.TryGetValue(key, out num))
                {
                    switch (num)
                    {
                        case 0:
                            return "Date";

                        case 1:
                            return "Short";

                        case 2:
                            return "UShort";

                        case 3:
                            return "Integer";

                        case 4:
                            return "UInteger";

                        case 5:
                            return "Long";

                        case 6:
                            return "ULong";

                        default:
                            break;
                    }
                }
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string Jt6jmsHIDvy() => 
            "    Private Function CalcExpression(ByVal expression As String, ByVal Value as Global.FastReport.Variant) As Object\r\n      ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string k7vjmV2cPAL(Parameter  )
        {
            string[] strArray = new string[] { "CType(Report.GetParameterValue(\"",  .FullName, "\"), ", this.rRhjmcIF6JV( .DataType), ")" };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string KhojF799BtL(MethodInfo  )
        {
            string str =  .Name + "(";
            str = "    Private Function " + str;
            ParameterInfo[] parameters =  .GetParameters();
            foreach (ParameterInfo info in parameters)
            {
                if (info.Name != "thisReport")
                {
                    string str2 = "_" + info.Name;
                    string str3 = "ByVal";
                    if (info.GetCustomAttributes(typeof(ParamArrayAttribute), false).Length > 0)
                    {
                        str3 = str3 + " ParamArray";
                    }
                    str = (str + str3 + " " + str2 + " As ") + this.rRhjmcIF6JV(info.ParameterType) + ", ";
                }
            }
            if (str.EndsWith(", "))
            {
                str = str.Substring(0, str.Length - 2);
            }
            string[] strArray2 = new string[] { ((str + ")") + " As " + this.rRhjmcIF6JV( .ReturnType)) + "\r\n", "      Return Global.",  .ReflectedType.Namespace, ".",  .ReflectedType.Name, ".",  .Name, "(" };
            str = string.Concat(strArray2);
            foreach (ParameterInfo info2 in parameters)
            {
                string str4 = "_" + info2.Name;
                if (str4 == "_thisReport")
                {
                    str4 = "Report";
                }
                str = str + str4 + ", ";
            }
            if (str.EndsWith(", "))
            {
                str = str.Substring(0, str.Length - 2);
            }
            return ((str + ")\r\n") + "    End Function\r\n" + "\r\n");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override NetSyntaxParser kQijmRyMmhD()
        {
            NetSyntaxParser parser = new VbParser();
            parser.set_Options(0x2f);
            parser.set_CodeCompletionChars(SyntaxConsts.ExtendedNetCodeCompletionChars.ToCharArray());
            return parser;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string m5LjmZqRmva(string  , Type  )
        {
            string str = this.rRhjmcIF6JV( );
            return (("CType(Report.GetColumnValue(\"" +   + "\"") + "), " + str + ")");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string mn1jFMvB6JK(string  , string  )
        {
            string str = "Class ReportScript";
            int index =  .IndexOf(str);
              =  .Remove(index, str.Length);
              =  .Insert(index, "Class " +   + "\r\n    Inherits Report");
            return  .Replace("Private Function CalcExpression", "Protected Overrides Function CalcExpression");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string NiNjFX91Ijh()
        {
            Hashtable hashtable = new Hashtable();
            string str = base.wyJ2QIccg09(hashtable);
            string str2 = "    Private Sub InitializeComponent\r\n      " + "Dim reportString As String = _\r\n        ";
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
                str3 = ("\"" + str3.Replace("\"", "\"\"").Replace("“", "\"\"").Replace("”", "\"\"") + "\"").Replace("\r\n", "\" + ChrW(13) + ChrW(10) + \"").Replace("\r", "\" + ChrW(13) + \"").Replace("\n", "\" + ChrW(10) + \"");
                str2 = str2 + str3;
                if (str == "")
                {
                    str2 = str2 + "\r\n      ";
                }
                else
                {
                    if (num <= 0x400)
                    {
                        str2 = str2 + " + _\r\n        ";
                    }
                    else
                    {
                        num = 0;
                        str2 = str2 + "\r\n      reportString = reportString + ";
                    }
                    num += str3.Length;
                }
            }
            str2 = str2 + "LoadFromString(reportString)\r\n      " + "InternalInit()\r\n      ";
            foreach (DictionaryEntry entry in hashtable)
            {
                string str4 = str2;
                string[] strArray = new string[] { str4, "AddHandler ", entry.Key.ToString(), ", AddressOf ", entry.Value.ToString(), "\r\n      " };
                str2 = string.Concat(strArray);
            }
            return (str2 + "\r\n    End Sub\r\n\r\n" + "    Public Sub New()\r\n      InitializeComponent()\r\n    End Sub\r\n");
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
            str = "(ByVal sender As object, ByVal e As " + parameters[1].ParameterType.Name + ")";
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
                        base.Editor.get_Lines().Insert(point2.Y + 1, base.vZj2QgnZvDj(2) + "Private Sub " +   + str);
                        base.Editor.get_Lines().Insert(point2.Y + 2, base.vZj2QgnZvDj(3));
                        base.Editor.get_Lines().Insert(point2.Y + 3, base.vZj2QgnZvDj(2) + "End Sub");
                        base.Editor.Focus();
                        base.Editor.set_Position(new Point(3 * WAJ7OPfdNOvYXNxlxbv.TabSize, point2.Y + 2));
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
        protected override void rjPjmavpo9B(string  , string  , List<string> PKKTQj0Gqe2ewBSnuyI)
        {
            string[] separator = new string[] { " ", ",", "(", ")", "Private", "Public", "Protected", "Virtual", "Override" };
            separator[9] = "Sub";
            separator[10] = "ByVal";
            separator[11] = "As";
            string[] strArray =  .Split(separator, StringSplitOptions.RemoveEmptyEntries);
            int index = 0;
            if (index < strArray.Length)
            {
                string item = strArray[index];
                string strB = "";
                index += 2;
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
                    PKKTQj0Gqe2ewBSnuyI.Add(item);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string rRhjmcIF6JV(Type  )
        {
            if (! .IsGenericType)
            {
                return  .Name.Replace("[]", "()");
            }
            string name =  .Name;
            name = name.Substring(0, name.IndexOf('`')) + "(Of ";
            foreach (Type type in  .GetGenericArguments())
            {
                name = name + this.rRhjmcIF6JV(type) + ",";
            }
            return (name.Substring(0, name.Length - 1) + ")");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string RrtjmCBmu5m(Type  , string  )
        {
              =  .Replace(" ", "_");
            string[] strArray = new string[] { "    Public ",  , " as Global.",  .FullName, "\r\n" };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string TOrjmtxFltP() => 
            "Imports System\r\nImports System.Collections\r\nImports System.Collections.Generic\r\nImports System.ComponentModel\r\nImports System.Windows.Forms\r\nImports System.Drawing\r\nImports Microsoft.VisualBasic\r\nImports FastReport\r\nImports FastReport.Data\r\nImports FastReport.Dialog\r\nImports FastReport.Table\r\nImports FastReport.Barcode\r\nImports FastReport.Utils\r\n\r\nNamespace FastReport\r\n  Public Class ReportScript\r\n\r\n  End Class\r\nEnd Namespace\r\n";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string Tr3jmzM51TF(Parameter  )
        {
            string[] strArray = new string[] { "CType(Report.GetVariableValue(\"",  .FullName, "\"), ", this.rRhjmcIF6JV( .DataType), ")" };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override CodeDomProvider u1ljm83Ur2u() => 
            new VBCodeProvider();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string un8jF3fr5nL(string  ) => 
            "Report.GetTotalValue(\"" +   + "\")";
    }
}

