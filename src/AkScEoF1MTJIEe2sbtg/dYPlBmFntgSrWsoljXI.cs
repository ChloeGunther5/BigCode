namespace AkScEoF1MTJIEe2sbtg
{
    using FastReport.Export.OoXML;
    using LZiA8HA591HYXOLRBMy;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;
    using UDVCqqf7l4GPQkmaFZk;

    internal class dYPlBmFntgSrWsoljXI : GZQpuwAmKu9xibXG3C2
    {
        private List<string> mqUIXEthbl9 = new List<string>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DYhIXj9Kuyj(Excel2007Export  )
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, string.Concat(new object[] { "<sst xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" count=\"", this.mqUIXEthbl9.Count, "\" uniqueCount=\"", this.mqUIXEthbl9.Count, "\">" }));
            int num = 0;
            StringBuilder builder = new StringBuilder(0x2000);
            foreach (string str in this.mqUIXEthbl9)
            {
                builder.Append("<si>").Append(str).Append("</si>");
                if (num++ >= 100)
                {
                    this.vSRIXCmg880(builder, stream);
                    num = 0;
                }
            }
            this.vSRIXCmg880(builder, stream);
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</sst>");
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream("xl/" + this.FileName, stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string e9ZIXtsdMTM(string  )
        {
            int startIndex = 0;
            int length = 0;
            int num3 = 0;
            HJ0tJdFgby50roiGqEQ item = new HJ0tJdFgby50roiGqEQ {
                i2QIXUVuHgm = 10,
                rnyIX9FKkcE = false,
                ptSIXGSHfTC = false,
                HuaIX3EjAJk = false,
                eJhIXwY9p8t = Color.FromName("Black"),
                pmFIXWPR4yc = false,
                eOCIXe5llAY = false,
                unTIXbAEoZL = false
            };
            StringBuilder builder = new StringBuilder( .Length + 7);
            Stack<HJ0tJdFgby50roiGqEQ> stack = new Stack<HJ0tJdFgby50roiGqEQ>();
            length =  .IndexOfAny(new char[] { '<' }, startIndex);
            goto TR_001E;
        TR_0000:
            return builder.ToString();
        TR_0001:
            throw new Exception("Unsupported HTML TAG");
        TR_001E:
            while (true)
            {
                if (length != -1)
                {
                    if ((length != 0) && ((startIndex == 0) && (startIndex == 0)))
                    {
                        builder.Append("<r><t>").Append( .Substring(startIndex, length)).Append("</t></r>");
                    }
                    num3 =  .IndexOfAny(new char[] { '>' }, length + 1);
                    if (num3 == -1)
                    {
                        goto TR_0000;
                    }
                    else
                    {
                        string str =  .Substring(length + 1, (num3 - length) - 1);
                        bool flag = str.StartsWith("/");
                        if (flag)
                        {
                            str = str.Remove(0, 1);
                        }
                        string[] strArray = str.Split(new char[] { ' ' });
                        str = strArray[0].ToUpper();
                        if (flag)
                        {
                            HJ0tJdFgby50roiGqEQ qeq2 = stack.Pop();
                            if (qeq2.TrMIXhJjNA9 != str)
                            {
                                throw new Exception("Unaligned HTML TAGS");
                            }
                            item = qeq2;
                        }
                        else
                        {
                            item.TrMIXhJjNA9 = str;
                            stack.Push(item);
                            string key = str;
                            if (key != null)
                            {
                                int num4;
                                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6002487-1 == null)
                                {
                                    Dictionary<string, int> dictionary1 = new Dictionary<string, int>(7);
                                    dictionary1.Add("B", 0);
                                    dictionary1.Add("I", 1);
                                    dictionary1.Add("U", 2);
                                    dictionary1.Add("STRIKE", 3);
                                    dictionary1.Add("SUB", 4);
                                    dictionary1.Add("SUP", 5);
                                    dictionary1.Add("FONT", 6);
                                    <PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6002487-1 = dictionary1;
                                }
                                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6002487-1.TryGetValue(key, out num4))
                                {
                                    switch (num4)
                                    {
                                        case 0:
                                            item.rnyIX9FKkcE = true;
                                            break;

                                        case 1:
                                            item.ptSIXGSHfTC = true;
                                            break;

                                        case 2:
                                            item.HuaIX3EjAJk = true;
                                            break;

                                        case 3:
                                            item.pmFIXWPR4yc = true;
                                            break;

                                        case 4:
                                            item.eOCIXe5llAY = true;
                                            break;

                                        case 5:
                                            item.unTIXbAEoZL = true;
                                            break;

                                        case 6:
                                            this.niwIXsjoi60(strArray[1], item, out item);
                                            break;

                                        default:
                                            goto TR_0001;
                                    }
                                    break;
                                }
                            }
                            goto TR_0001;
                        }
                    }
                }
                else
                {
                    goto TR_0000;
                }
                break;
            }
            startIndex = num3 + 1;
            length =  .IndexOfAny(new char[] { '<' }, startIndex);
            string str2 = (length != -1) ?  .Substring(startIndex, length - startIndex) :  .Substring(startIndex);
            builder.Append("<r>").Append(this.YIGIXT0ULmL(item)).Append("<t xml:space=\"preserve\">").Append(str2).Append("</t></r>");
            goto TR_001E;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void niwIXsjoi60(string  , HJ0tJdFgby50roiGqEQ  , out HJ0tJdFgby50roiGqEQ  )
        {
            string str2;
              =  ;
            string[] strArray =  .Split(new char[] { '=' });
            string str = strArray[0].ToUpper();
            if (((str2 = str) == null) || (str2 != "COLOR"))
            {
                throw new Exception("Unsupported font item: " + str);
            }
            string[] strArray2 = strArray[1].Split(new char[] { '"' });
             .eJhIXwY9p8t = Color.FromName(strArray2[1]);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int UKnIXR5uZRX(string  , bool  )
        {
            string str = string.Empty;
            if ( )
            {
                str = this.e9ZIXtsdMTM( );
            }
              = string.IsNullOrEmpty(str) ? ("<t>" +   + "</t>") : str;
            int num = (this.mqUIXEthbl9.Count <= 100) ? this.mqUIXEthbl9.IndexOf( ) : this.mqUIXEthbl9.IndexOf( , this.mqUIXEthbl9.Count - 100);
            if (num == -1)
            {
                this.mqUIXEthbl9.Add( );
                num = this.mqUIXEthbl9.Count - 1;
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vSRIXCmg880(StringBuilder  , Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( ,  .ToString());
             .Length = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string YIGIXT0ULmL(HJ0tJdFgby50roiGqEQ  )
        {
            StringBuilder builder = new StringBuilder(0x100);
            builder.Append("<rPr>");
            if ( .rnyIX9FKkcE)
            {
                builder.Append("<b />");
            }
            if ( .ptSIXGSHfTC)
            {
                builder.Append("<i />");
            }
            if ( .HuaIX3EjAJk)
            {
                builder.Append("<u />");
            }
            object[] args = new object[] {  .i2QIXUVuHgm };
            builder.Append(string.Format(CultureInfo.InvariantCulture, "<sz val=\"{0}\" />", args));
            object[] objArray2 = new object[] {  .eJhIXwY9p8t.A,  .eJhIXwY9p8t.R,  .eJhIXwY9p8t.G,  .eJhIXwY9p8t.B };
            builder.Append(string.Format(CultureInfo.InvariantCulture, "<color rgb=\"{0:X2}{1:X2}{2:X2}{3:X2}\" /> ", objArray2));
            builder.Append("<rFont val=\"Calibri\" /> ");
            builder.Append("<family val=\"2\" /> ");
            builder.Append("<charset val=\"204\" /> ");
            builder.Append("<scheme val=\"minor\" /> ");
            builder.Append("</rPr>");
            builder.AppendLine();
            return builder.ToString();
        }

        public override string FileName =>
            "sharedStrings.xml";

        [StructLayout(LayoutKind.Sequential)]
        private struct HJ0tJdFgby50roiGqEQ
        {
            public int i2QIXUVuHgm;
            public bool rnyIX9FKkcE;
            public bool ptSIXGSHfTC;
            public bool HuaIX3EjAJk;
            public bool pmFIXWPR4yc;
            public bool eOCIXe5llAY;
            public bool unTIXbAEoZL;
            public Color eJhIXwY9p8t;
            public string TrMIXhJjNA9;
        }
    }
}

