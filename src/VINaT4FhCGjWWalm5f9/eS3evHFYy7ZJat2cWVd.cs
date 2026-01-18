namespace VINaT4FhCGjWWalm5f9
{
    using BvhK1nP5wGFNfbTyi6x;
    using FastReport.Export.OoXML;
    using ksPGAQdAwU01Arm0xUb;
    using LZiA8HA591HYXOLRBMy;
    using System;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;
    using UDVCqqf7l4GPQkmaFZk;

    internal class eS3evHFYy7ZJat2cWVd : GZQpuwAmKu9xibXG3C2
    {
        private NumberFormatInfo PXwIMsVtkVq = new NumberFormatInfo();
        private IMwb4VdPQMPdd1XvOR1 QcLIMtmxHah;
        private string vydIMRaivcn;
        private int JCZIMC3qSca;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public eS3evHFYy7ZJat2cWVd(IMwb4VdPQMPdd1XvOR1  , string  , int  )
        {
            this.PXwIMsVtkVq.NumberGroupSeparator = string.Empty;
            this.PXwIMsVtkVq.NumberDecimalSeparator = ".";
            this.QcLIMtmxHah =  ;
            this.vydIMRaivcn =  ;
            this.JCZIMC3qSca =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string EBkIMMKQQlw(double  ) => 
            Convert.ToString(Math.Round( , 2), this.PXwIMsVtkVq);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void fcKIMLC76Op(int  )
        {
            this.JCZIMC3qSca =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string hniIMShyFjS(int  , int  )
        {
            string str;
            if (  < 0x1a)
            {
                str = ((char) (0x41 + ((ushort)  ))).ToString();
            }
            else
            {
                  -= 0x1a;
                str = ((char) (0x41 + ((ushort) (  / 0x1a)))).ToString() + ((char) (0x41 + ((ushort) (  % 0x1a)))).ToString();
            }
            return (str +  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void MB2IM4BgiJV(Excel2007Export  , int  , bool  )
        {
            int num5 = 0;
            MemoryStream stream = new MemoryStream();
            StringBuilder builder = new StringBuilder(0x2000);
            StringBuilder builder2 = new StringBuilder(0x100);
            builder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            builder.AppendLine("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");
            builder.AppendLine( .VnkIM3fS9oj(this.QcLIMtmxHah));
            builder.Append("<sheetViews>");
            builder.Append("<sheetView tabSelected=\"1\" workbookViewId=\"0\" />");
            builder.AppendLine("</sheetViews>");
            builder.AppendLine("<sheetFormatPr defaultRowHeight=\"15\" />");
            if (this.QcLIMtmxHah.Me0ElL6jYP() > 0)
            {
                builder.Append("<cols>");
                int num6 = 1;
                while (true)
                {
                    if (num6 >= this.QcLIMtmxHah.Width)
                    {
                        builder.AppendLine("</cols>");
                        break;
                    }
                    builder.Append("<col min=\"").Append(num6.ToString()).Append("\" max=\"").Append(num6).Append("\" width=\"").Append(w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ((this.QcLIMtmxHah.I5FCJIribH(num6) - this.QcLIMtmxHah.I5FCJIribH(num6 - 1)) /  .o3ZIMaFNTHK()))).Append("\" customWidth=\"1\" />");
                    num6++;
                }
            }
            builder.AppendLine("<sheetData>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, builder.ToString());
            builder.Length = 0;
            int num7 = 0;
            while (num7 < (this.QcLIMtmxHah.Height - 1))
            {
                StringBuilder builder3 = new StringBuilder(0x80);
                float num8 = (this.QcLIMtmxHah.SAhCzPVACK(num7 + 1) - this.QcLIMtmxHah.SAhCzPVACK(num7)) /  .SjjIMq5bJtS();
                int num14 = num7 + 1;
                builder3.Append("<row r=\"").Append(num14.ToString()).Append("\" ht=\"").Append(w263TxfTVOCeGs55XTA.u4RIEiciERA((double) num8)).Append("\" customHeight=\"1\">");
                int num9 = 0;
                while (true)
                {
                    if (num9 >= this.QcLIMtmxHah.Width)
                    {
                        builder3.AppendLine("</row>");
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, builder3.ToString());
                        if ((num7 % 0x3e8) == 0)
                        {
                            Application.DoEvents();
                        }
                        num7++;
                        break;
                    }
                    int num10 = this.QcLIMtmxHah.kjCCrGAU8g(num9, num7);
                    if (num10 != -1)
                    {
                        int num;
                        int num2;
                        int num3;
                        int num4;
                        this.QcLIMtmxHah.PXWjSlHW1M(num10, out num, out num2, out num3, out num4);
                        F2sCl6Pmk3QkymV57UT mvut = this.QcLIMtmxHah.Ua7Cc2bBei(num10);
                        if (mvut.iZX2Cu65Zlv() < num4)
                        {
                            if (!mvut.KKD2Cwmfk3E())
                            {
                                if ((mvut.Width > 0f) && (mvut.iZX2Cu65Zlv() == 0))
                                {
                                     .CL3IMedLgO8().QywIXiZF9vg(mvut, num, num2, num3, num4);
                                }
                            }
                            else
                            {
                                if ((num4 != 1) && (mvut.iZX2Cu65Zlv() != 0))
                                {
                                    builder3.Append("<c r=\"").Append( .lDtIMGkKCwf(num9, num7 + 1)).Append("\" s=").Append(base.L5L2FVJTfs3((long) ((mvut.H8C2CWsRuQF() +  ) + 1))).Append(" />");
                                }
                                else
                                {
                                    builder3.Append(this.S9dIMiUQEE7( , mvut, num9, num7,  ));
                                }
                                for (int i = 1; i < num3; i++)
                                {
                                    num9++;
                                    builder3.Append("<c r=\"").Append( .lDtIMGkKCwf(num9, num7 + 1)).Append("\" s=").Append(base.L5L2FVJTfs3((long) ((mvut.H8C2CWsRuQF() +  ) + 1))).Append(" />");
                                }
                            }
                            mvut.WQq2CrFNC9i(mvut.iZX2Cu65Zlv() + 1);
                            if ((mvut.iZX2Cu65Zlv() == num4) && ((num3 > 1) || (num4 > 1)))
                            {
                                num5++;
                                builder2.Append("<mergeCell ref=").Append(this.RIYIM7Uhl7V(num10)).Append("/>");
                            }
                        }
                    }
                    num9++;
                }
            }
            builder.Append("</sheetData>\n");
            if (num5 != 0)
            {
                builder.Append("<mergeCells count=\"").Append(num5).Append("\">");
                builder.Append(builder2);
                builder.Append("</mergeCells>");
            }
            if ( .xXcIMFOykIa().Count != 0)
            {
                builder.Append( .xXcIMFOykIa().Ga7IXDBSxCA( ));
            }
            builder.Append("<pageMargins left=\"").Append(this.EBkIMMKQQlw((double) (this.QcLIMtmxHah.pHpjvybLni(0) / 25.4f))).Append("\" right=\"").Append(this.EBkIMMKQQlw((double) (this.QcLIMtmxHah.U6djLU8vtV(0) / 25.4f))).Append("\" top=\"").Append(this.EBkIMMKQQlw((double) (this.QcLIMtmxHah.HwXjN3GqYN(0) / 25.4f))).Append("\" bottom=\"").Append(this.EBkIMMKQQlw((double) (this.QcLIMtmxHah.AAAjTeV9yl(0) / 25.4f))).AppendLine("\" header=\"0\" footer=\"0\" />");
            builder.Append("<pageSetup paperSize=").Append(base.L5L2FVJTfs3((long) this.QcLIMtmxHah.IkXjOd8lmV(0))).Append(" orientation=").Append(this.s3O2Fgidygv(this.QcLIMtmxHah.UWLjsOGxxV(0) ? "landscape" : "portrait")).Append(" horizontalDpi=").Append(base.L5L2FVJTfs3(300L)).Append(" verticalDpi=").Append(base.L5L2FVJTfs3(300L)).AppendLine(" />");
            if ( )
            {
                builder2 = null;
                builder2 = new StringBuilder(0x400);
                int num12 = 0;
                int num13 = 0;
                while (true)
                {
                    if (num13 > (this.QcLIMtmxHah.Height - 1))
                    {
                        builder.AppendFormat("<rowBreaks count=\"{0}\" manualBreakCount=\"{0}\">", num12, num12);
                        builder.Append(builder2);
                        builder.AppendLine("</rowBreaks>");
                        break;
                    }
                    if (this.QcLIMtmxHah.SAhCzPVACK(num13) >= this.QcLIMtmxHah.Q98j7SuLZV(num12))
                    {
                        builder2.AppendLine($"<brk id="{num13}" max="16383" man="1" />");
                        num12++;
                    }
                    num13++;
                }
            }
            if ( .CL3IMedLgO8().oqDIX4YPMHe() != 0)
            {
                builder.Append("<drawing r:id=\"rId1\" />");
            }
            if (( .xXcIMFOykIa().Count != 0) || ( .CL3IMedLgO8().oqDIX4YPMHe() != 0))
            {
                MemoryStream stream2 = new MemoryStream();
                StreamWriter writer = new StreamWriter(stream2);
                writer.WriteLine("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                writer.WriteLine("<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
                if ( .CL3IMedLgO8().oqDIX4YPMHe() != 0)
                {
                    writer.WriteLine("<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/drawing\" Target=\"../drawings/drawing" + this.n3GIMvn6JkO() + ".xml\"/>");
                }
                if ( .xXcIMFOykIa().Count != 0)
                {
                    writer.WriteLine( .xXcIMFOykIa().VikIXqBJ9KJ());
                }
                writer.WriteLine("</Relationships>");
                writer.Flush();
                stream2.Position = 0L;
                 .dr12FfqwiY9().AddStream("xl/worksheets/_rels/sheet" + this.n3GIMvn6JkO() + ".xml.rels", stream2);
            }
            builder.Append("</worksheet>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, builder.ToString());
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream("xl/worksheets/sheet" + this.n3GIMvn6JkO() + ".xml", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string n3GIMvn6JkO() => 
            this.JCZIMC3qSca.ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string RIYIM7Uhl7V(int  )
        {
            int num;
            int num2;
            int num3;
            int num4;
            this.QcLIMtmxHah.PXWjSlHW1M( , out num, out num2, out num3, out num4);
            string[] strArray = new string[] { "\"", this.hniIMShyFjS(num, num2 + 1), ":", this.hniIMShyFjS((num + num3) - 1, num2 + num4), "\"" };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string S9dIMiUQEE7(Excel2007Export  , F2sCl6Pmk3QkymV57UT  , int  , int  , int  )
        {
            StringBuilder builder = new StringBuilder( .Text.Length + 30);
            if ( .HpJ2jAgdZfd())
            {
                builder.Append("<c r=\"").Append( .lDtIMGkKCwf( ,   + 1)).Append("\" s=\"").Append((( .H8C2CWsRuQF() +  ) + 1).ToString()).Append("\"><v>").Append(Convert.ToString( .Value, CultureInfo.InvariantCulture.NumberFormat)).Append("</v></c>");
            }
            else
            {
                string str = w263TxfTVOCeGs55XTA.kE0IEtOARbc( .Text,  .HtmlTags);
                int num =  .PbBIMw8ytWy().UKnIXR5uZRX(str,  .HtmlTags);
                if (!string.IsNullOrEmpty( .URL))
                {
                     .xXcIMFOykIa().ELKIXFh4JW2( ,  ,  .URL);
                }
                builder.Append("<c r=\"").Append( .lDtIMGkKCwf( ,   + 1)).Append("\" s=\"").Append((( .H8C2CWsRuQF() +  ) + 1).ToString()).Append("\" t=\"s\"><v>").Append(num.ToString()).Append("</v></c>");
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet";

        internal IMwb4VdPQMPdd1XvOR1 Matrix =>
            this.QcLIMtmxHah;

        internal string Name =>
            this.vydIMRaivcn;

        public override string FileName =>
            "worksheets/sheet" + this.JCZIMC3qSca.ToString() + ".xml";
    }
}

