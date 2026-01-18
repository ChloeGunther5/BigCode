namespace FastReport.Export.RichText
{
    using BvhK1nP5wGFNfbTyi6x;
    using FastReport;
    using FastReport.Export;
    using FastReport.Utils;
    using kEUBsQGmxeV7HQxOXVZ;
    using ksPGAQdAwU01Arm0xUb;
    using M60gaJnhwAgdB48YE9;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Windows.Forms;
    using UDVCqqf7l4GPQkmaFZk;

    public class RTFExport : ExportBase
    {
        private List<string> t102Bbxo1Bc;
        private bool OVa2BwGyhDd = true;
        private List<string> JeX2Bh4sdG2;
        private IMwb4VdPQMPdd1XvOR1 uBi2BFdIi9I;
        private bool Tm32BDAB70s = true;
        private string OBg2Bqg1OJO = "FastReport";
        private bool OVw2BKilWNi = false;
        private MyRes WjI2BaEhcyn = new MyRes("Export,Misc");
        private RTFImageFormat HSM2Bm8fWGQ = RTFImageFormat.Metafile;
        private bool mlN2B0LkH1X = true;
        private string agL2BPmlaN2;
        private int hUe2BH08PrJ = 90;
        private float fnP2BxWyyP8 = (96f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X()));
        private float U6u2BfwdO51;
        private Color x1W2BQVLq3Y;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string aut2B1xL85F(string  )
        {
            string str;
            int index = this.JeX2Bh4sdG2.IndexOf( );
            if (index != -1)
            {
                str = index.ToString();
            }
            else
            {
                this.JeX2Bh4sdG2.Add( );
                str = (this.JeX2Bh4sdG2.Count - 1).ToString();
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string B7f2BvvgP5G(VertAlign  )
        {
            switch ( )
            {
                case VertAlign.Top:
                    return @"\clvertalt";

                case VertAlign.Center:
                    return @"\clvertalc";
            }
            return @"\clvertalb";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string BH52BOjsCKJ(HorzAlign  )
        {
            switch ( )
            {
                case HorzAlign.Center:
                    return @"\qc";

                case HorzAlign.Right:
                    return @"\qr";

                case HorzAlign.Justify:
                    return @"\qj";
            }
            return @"\ql";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string due2B7kfu39(FontStyle  )
        {
            StringBuilder builder = new StringBuilder(8);
            if ((  & FontStyle.Italic) != FontStyle.Regular)
            {
                builder.Append(@"\i");
            }
            if ((  & FontStyle.Bold) != FontStyle.Regular)
            {
                builder.Append(@"\b");
            }
            if ((  & FontStyle.Underline) != FontStyle.Regular)
            {
                builder.Append(@"\ul");
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string dx02BN7LIxI(string  )
        {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i <  .Length; i++)
            {
                if ( [i] == '\\')
                {
                    builder.Append(@"\\");
                }
                else if ( [i] == '{')
                {
                    builder.Append(@"\{");
                }
                else if ( [i] == '}')
                {
                    builder.Append(@"\}");
                }
                else if (( [i] != '\r') || ((i >= ( .Length - 1)) || ( [i + 1] != '\n')))
                {
                    builder.Append( [i]);
                }
                else
                {
                    builder.Append("\\line\r\n");
                    i++;
                }
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string E5i2BTwBXtr(string  , bool  )
        {
              = this.k6J2BsMlWuE(this.dx02BN7LIxI( ));
            if ( )
            {
                  = this.TMm2BLrea8w( );
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string e9V2BS6to2W(Color  )
        {
            StringBuilder builder = new StringBuilder(0x40);
            builder.Append(@"\red").Append(Convert.ToString( .R)).Append(@"\green").Append(Convert.ToString( .G)).Append(@"\blue").Append(Convert.ToString( .B)).Append(";");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EWw2BCiOCjH(Stream  , string  )
        {
            byte[] buffer = Converter.StringToByteArray( );
             .Write(buffer, 0, buffer.Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            using (ReportPage page = base.GetPage(pageNo))
            {
                this.uBi2BFdIi9I.OyQjntXh2l(page);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string f9E2B3hGkbq()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(@"{\rtf1\ansi");
            builder.Append(@"{\fonttbl");
            for (int i = 0; i < this.JeX2Bh4sdG2.Count; i++)
            {
                builder.Append(@"{\f" + Convert.ToString(i) + " " + this.JeX2Bh4sdG2[i] + "}");
            }
            builder.Append("}");
            builder.Append(@"{\colortbl;");
            for (int j = 0; j < this.t102Bbxo1Bc.Count; j++)
            {
                builder.Append(this.t102Bbxo1Bc[j]);
            }
            builder.Append("}");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            this.uBi2BFdIi9I.LAJjiqjpD5();
            this.XjV2BeCCb9D(base.Stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("RtfFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string GKy2B9QOer5(C418fcGle5B61VhHYFl  , string  , float  , bool  )
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(this.BH52BOjsCKJ( .PQBg2HKPXQ5())).Append("{");
            builder.Append(@"\f").Append(this.aut2B1xL85F( .Font.Name));
            string str = this.E5i2BTwBXtr(w263TxfTVOCeGs55XTA.XIrIENJySsb( ),  );
            double num = (( .Font.Height * this.fnP2BxWyyP8) * this.U6u2BfwdO51) * 0.98;
            double num2 =  .LineHeight * 8.0;
            if (str.Length <= 0)
            {
                int num3 = (int) (  / 15f);
                num3 = (num3 > 20) ? 20 : num3;
                builder.Append(@"\fs").Append(num3.ToString());
            }
            else
            {
                builder.Append(@"\fs").Append(Math.Round((double) ( .Font.Size * 2f)).ToString());
                builder.Append(this.due2B7kfu39( .Font.Style)).Append(@"\cf");
                builder.Append(this.yos2B4w6X9b(this.e9V2BS6to2W( .TextColor)));
                builder.Append( .yffg2FL3MOw() ? @"\rtlch" : string.Empty);
                builder.Append(@"\sb").Append(((int) Math.Round((double) ( .Padding.Top * this.U6u2BfwdO51))).ToString()).Append(@"\sa").Append(((int) Math.Round((double) ( .Padding.Bottom * this.U6u2BfwdO51))).ToString()).Append(@"\li").Append(((int) Math.Round((double) ( .Padding.Left * 15.05f))).ToString()).Append(@"\ri").Append(((int) Math.Round((double) ( .Padding.Right * 15.05f))).ToString()).Append(@"\sl-").Append(((int) Math.Round((double) (num + num2))).ToString()).Append(@"\slmult0 ");
                if (str.StartsWith("\t") && ( .FirstTabOffset != 0f))
                {
                    str = (@"\fi" + ((int) Math.Round((double) ( .FirstTabOffset * 15.05f))).ToString() + " " + str.Remove(0, 1)).Replace("\\line\r\n\t", @"\par ");
                }
                builder.Append(str);
            }
            builder.Append(@"\cell}");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string hmX2Bi5q0gL(LineStyle  )
        {
            switch ( )
            {
                case LineStyle.Dash:
                    return @"\brdrdash";

                case LineStyle.Dot:
                    return @"\brdrdot";

                case LineStyle.DashDot:
                    return @"\brdrdashd";

                case LineStyle.DashDotDot:
                    return @"\brdrdashdd";

                case LineStyle.Double:
                    return @"\brdrdb";
            }
            return @"\brdrs";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void j8t2BtrRw3T()
        {
            int num2 = 0;
            while (num2 < this.uBi2BFdIi9I.Height)
            {
                int num3 = 0;
                while (true)
                {
                    if (num3 >= this.uBi2BFdIi9I.Width)
                    {
                        num2++;
                        break;
                    }
                    int num = this.uBi2BFdIi9I.kjCCrGAU8g(num3, num2);
                    if (num != -1)
                    {
                        F2sCl6Pmk3QkymV57UT mvut = this.uBi2BFdIi9I.Ua7Cc2bBei(num);
                        if (mvut.iZX2Cu65Zlv() != -1)
                        {
                            mvut.WQq2CrFNC9i(-1);
                            if (mvut.Style != null)
                            {
                                this.yos2B4w6X9b(this.e9V2BS6to2W(mvut.Style.FillColor));
                                this.yos2B4w6X9b(this.e9V2BS6to2W(mvut.Style.Border.LeftLine.Color));
                                this.yos2B4w6X9b(this.e9V2BS6to2W(mvut.Style.Border.RightLine.Color));
                                this.yos2B4w6X9b(this.e9V2BS6to2W(mvut.Style.Border.TopLine.Color));
                                this.yos2B4w6X9b(this.e9V2BS6to2W(mvut.Style.Border.BottomLine.Color));
                                this.yos2B4w6X9b(this.e9V2BS6to2W(mvut.Style.TextColor));
                                this.aut2B1xL85F(mvut.Style.Font.Name);
                            }
                        }
                    }
                    num3++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string k6J2BsMlWuE(string  )
        {
            StringBuilder builder = new StringBuilder(0x80);
            string str =  ;
            for (int i = 0; i < str.Length; i++)
            {
                ushort num = str[i];
                if (num > 0x7f)
                {
                    builder.Append(@"\u").Append(num.ToString()).Append(@"\'3f");
                }
                else
                {
                    builder.Append((char) num);
                }
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Stream kCE2BE7MCm9()
        {
            this.agL2BPmlaN2 = Path.GetTempPath() + Path.GetRandomFileName();
            return new FileStream(this.agL2BPmlaN2, FileMode.Create);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string nD62BRDcJVR(int  )
        {
            StringBuilder builder = new StringBuilder(0x40);
            builder.Append(@"\pgwsxn").Append(((int) Math.Round((double) (this.uBi2BFdIi9I.Euoj4Mi808( ) * 56.69524f))).ToString()).Append(@"\pghsxn").Append(((int) Math.Round((double) (this.uBi2BFdIi9I.JQfj1bQGhv( ) * 56.69524f))).ToString()).Append(@"\marglsxn").Append(((int) Math.Round((double) (this.uBi2BFdIi9I.pHpjvybLni( ) * 56.69524f))).ToString()).Append(@"\margrsxn").Append(((int) Math.Round((double) (this.uBi2BFdIi9I.U6djLU8vtV( ) * 56.69524f))).ToString()).Append(@"\margtsxn").Append(((int) Math.Round((double) (this.uBi2BFdIi9I.HwXjN3GqYN( ) * 56.69524f))).ToString()).Append(@"\margbsxn").Append(((int) Math.Round((double) (this.uBi2BFdIi9I.AAAjTeV9yl( ) * 56.69524f))).ToString()).Append(this.uBi2BFdIi9I.UWLjsOGxxV( ) ? @"\lndscpsxn" : string.Empty);
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NF02BjKMiU4(Stream  , string  )
        {
            this.EWw2BCiOCjH( ,  );
            this.EWw2BCiOCjH( , "\r\n");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QsD2BUayZhv()
        {
            if (File.Exists(this.agL2BPmlaN2))
            {
                File.Delete(this.agL2BPmlaN2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteBool("Wysiwyg", this.Wysiwyg);
            writer.WriteBool("PageBreaks", this.PageBreaks);
            writer.WriteBool("Pictures", this.Pictures);
            writer.WriteValue("ImageFormat", this.ImageFormat);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (XIZkwkShstECt0nVNy ny = new XIZkwkShstECt0nVNy())
            {
                ny.Init(this);
                return (ny.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            this.t102Bbxo1Bc = new List<string>();
            this.JeX2Bh4sdG2 = new List<string>();
            this.uBi2BFdIi9I = new IMwb4VdPQMPdd1XvOR1();
            if (this.Tm32BDAB70s)
            {
                this.uBi2BFdIi9I.Dn5E5wQpQW(0.5f);
            }
            else
            {
                this.uBi2BFdIi9I.Dn5E5wQpQW(10f);
            }
            this.uBi2BFdIi9I.u7vEMDljGI(false);
            this.uBi2BFdIi9I.Nf7E7QlLaI(false);
            this.uBi2BFdIi9I.jvmEOeK7D5(true);
            this.uBi2BFdIi9I.E8XELO11wh(true);
            this.uBi2BFdIi9I.KX4jc6U37C(base.ShowProgress);
            this.uBi2BFdIi9I.Report = base.Report;
            if (this.HSM2Bm8fWGQ != RTFImageFormat.Metafile)
            {
                this.uBi2BFdIi9I.LkijmO49Lp(false);
                this.uBi2BFdIi9I.ImageFormat = (this.HSM2Bm8fWGQ == RTFImageFormat.Jpeg) ? System.Drawing.Imaging.ImageFormat.Jpeg : System.Drawing.Imaging.ImageFormat.Png;
                this.uBi2BFdIi9I.JpegQuality = this.hUe2BH08PrJ;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string TMm2BLrea8w(string  )
        {
            string str3;
            bool flag2;
            int startIndex = 0;
            int length = 0;
            int num3 = 0;
            string str4 = "";
            lYNFvo0KHtgeBniYBn4 item = new lYNFvo0KHtgeBniYBn4 {
                cPh2Bdag6lo = 10,
                ncc2B6ywmUj = false,
                aas2BBU6nKT = false,
                YL42ByaxY84 = false,
                Ked2BJYT4OC = Color.FromName("Black"),
                Ji42BumckOW = false,
                Bbh2BrwIlS4 = false,
                Nfu2BcQPdhe = false
            };
            Stack<lYNFvo0KHtgeBniYBn4> stack = new Stack<lYNFvo0KHtgeBniYBn4>();
            length =  .IndexOfAny(new char[] { '<' }, startIndex);
            if (length != -1)
            {
                str3 = "";
            }
            else
            {
                return  ;
            }
            goto TR_002E;
        TR_0002:
            startIndex = num3 + 1;
            length =  .IndexOfAny(new char[] { '<' }, startIndex);
            string str2 = (length != -1) ?  .Substring(startIndex, length - startIndex) :  .Substring(startIndex);
            str3 = str3 + str4 + str2;
            goto TR_002E;
        TR_0004:
            if (flag2)
            {
                stack.Push(item);
            }
            goto TR_0002;
        TR_0017:
            throw new Exception("Unsupported HTML TAG");
        TR_002E:
            while (true)
            {
                if (length != -1)
                {
                    if ((length != 0) && ((startIndex == 0) && (startIndex == 0)))
                    {
                        str3 = str3 +  .Substring(startIndex, length);
                    }
                    num3 =  .IndexOfAny(new char[] { '>' }, length + 1);
                    if (num3 == -1)
                    {
                        return str3;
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
                        str4 = "";
                        flag2 = true;
                        if (flag)
                        {
                            lYNFvo0KHtgeBniYBn4 bn2 = stack.Pop();
                            if (bn2.vaw2Bz3PnQV != str)
                            {
                                throw new Exception("Unaligned HTML TAGS");
                            }
                            string key = str;
                            if (key != null)
                            {
                                int num5;
                                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001ebf-2 == null)
                                {
                                    Dictionary<string, int> dictionary2 = new Dictionary<string, int>(7);
                                    dictionary2.Add("B", 0);
                                    dictionary2.Add("I", 1);
                                    dictionary2.Add("U", 2);
                                    dictionary2.Add("STRIKE", 3);
                                    dictionary2.Add("SUB", 4);
                                    dictionary2.Add("SUP", 5);
                                    dictionary2.Add("FONT", 6);
                                    <PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001ebf-2 = dictionary2;
                                }
                                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001ebf-2.TryGetValue(key, out num5))
                                {
                                    switch (num5)
                                    {
                                        case 0:
                                            str4 = @"\b0 ";
                                            break;

                                        case 1:
                                            str4 = @"\i0 ";
                                            break;

                                        case 2:
                                            str4 = @"\ul0 ";
                                            break;

                                        case 3:
                                        case 4:
                                        case 5:
                                            break;

                                        case 6:
                                            str4 = @"\cf" + this.yos2B4w6X9b(this.e9V2BS6to2W(this.x1W2BQVLq3Y)) + " ";
                                            break;

                                        default:
                                            goto TR_0017;
                                    }
                                    item = bn2;
                                    goto TR_0002;
                                }
                            }
                            goto TR_0017;
                        }
                        else
                        {
                            item.vaw2Bz3PnQV = str;
                            string key = str;
                            if (key != null)
                            {
                                int num4;
                                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001ebf-1 == null)
                                {
                                    Dictionary<string, int> dictionary1 = new Dictionary<string, int>(7);
                                    dictionary1.Add("B", 0);
                                    dictionary1.Add("I", 1);
                                    dictionary1.Add("U", 2);
                                    dictionary1.Add("STRIKE", 3);
                                    dictionary1.Add("SUB", 4);
                                    dictionary1.Add("SUP", 5);
                                    dictionary1.Add("FONT", 6);
                                    <PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001ebf-1 = dictionary1;
                                }
                                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001ebf-1.TryGetValue(key, out num4))
                                {
                                    switch (num4)
                                    {
                                        case 0:
                                            item.ncc2B6ywmUj = true;
                                            str4 = @"\b ";
                                            goto TR_0004;

                                        case 1:
                                            item.aas2BBU6nKT = true;
                                            str4 = @"\i ";
                                            goto TR_0004;

                                        case 2:
                                            item.YL42ByaxY84 = true;
                                            str4 = @"\ul ";
                                            goto TR_0004;

                                        case 3:
                                            item.Ji42BumckOW = true;
                                            goto TR_0004;

                                        case 4:
                                            item.Bbh2BrwIlS4 = true;
                                            goto TR_0004;

                                        case 5:
                                            item.Nfu2BcQPdhe = true;
                                            goto TR_0004;

                                        case 6:
                                            if (strArray.Length > 1)
                                            {
                                                string[] strArray2 = strArray[1].Split(new char[] { '=' });
                                                if (strArray2[0] == "color")
                                                {
                                                    str4 = @"\cf" + this.yos2B4w6X9b(this.e9V2BS6to2W(ColorTranslator.FromHtml(strArray2[1].Replace("\"", "")))) + " ";
                                                }
                                            }
                                            goto TR_0004;

                                        default:
                                            break;
                                    }
                                }
                            }
                            str4 = str;
                            flag2 = false;
                        }
                    }
                }
                else
                {
                    return str3;
                }
                break;
            }
            goto TR_0004;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string vCY2BMqGemk(C418fcGle5B61VhHYFl  )
        {
            StringBuilder builder = new StringBuilder(0x100);
            if (( .Border.Lines & BorderLines.Top) > BorderLines.None)
            {
                builder.Append(@"\clbrdrt").Append(this.hmX2Bi5q0gL( .Border.TopLine.Style)).Append(@"\brdrw").Append(((int) Math.Round((double) ( .Border.TopLine.Width * 20f))).ToString()).Append(@"\brdrcf").Append(this.yos2B4w6X9b(this.e9V2BS6to2W( .Border.TopLine.Color)));
            }
            if (( .Border.Lines & BorderLines.Left) > BorderLines.None)
            {
                builder.Append(@"\clbrdrl").Append(this.hmX2Bi5q0gL( .Border.LeftLine.Style)).Append(@"\brdrw").Append(((int) Math.Round((double) ( .Border.LeftLine.Width * 20f))).ToString()).Append(@"\brdrcf").Append(this.yos2B4w6X9b(this.e9V2BS6to2W( .Border.LeftLine.Color)));
            }
            if (( .Border.Lines & BorderLines.Bottom) > BorderLines.None)
            {
                builder.Append(@"\clbrdrb").Append(this.hmX2Bi5q0gL( .Border.BottomLine.Style)).Append(@"\brdrw").Append(((int) Math.Round((double) ( .Border.BottomLine.Width * 20f))).ToString()).Append(@"\brdrcf").Append(this.yos2B4w6X9b(this.e9V2BS6to2W( .Border.BottomLine.Color)));
            }
            if (( .Border.Lines & BorderLines.Right) > BorderLines.None)
            {
                builder.Append(@"\clbrdrr").Append(this.hmX2Bi5q0gL( .Border.RightLine.Style)).Append(@"\brdrw").Append(((int) Math.Round((double) ( .Border.RightLine.Width * 20f))).ToString()).Append(@"\brdrcf").Append(this.yos2B4w6X9b(this.e9V2BS6to2W( .Border.RightLine.Color)));
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string W312BGp7URM(F2sCl6Pmk3QkymV57UT  )
        {
            byte[] buffer = new byte[0x200];
            string str = ((int) (100f / this.fnP2BxWyyP8)).ToString();
            StringBuilder builder = new StringBuilder(0x100);
            builder.Append("{");
             .mYu2jZYknf1().Position = 0L;
            if (!this.mlN2B0LkH1X || (!Config.FullTrust || (this.HSM2Bm8fWGQ != RTFImageFormat.Metafile)))
            {
                if (!this.mlN2B0LkH1X || (this.HSM2Bm8fWGQ == RTFImageFormat.Metafile))
                {
                    goto TR_0000;
                }
                else
                {
                    builder.Append(@"\sb0\li0\sl0\slmult0\qc\clvertalc {");
                    float width = (int)  .Width;
                    float height = (int)  .Height;
                    builder.Append(@"\pict\picw").Append(width.ToString());
                    builder.Append(@"\pich").Append(height.ToString());
                    builder.Append(@"\picscalex").Append(str);
                    builder.Append(@"\picscaley").Append(str);
                    builder.Append(@"\");
                    builder.Append((this.HSM2Bm8fWGQ == RTFImageFormat.Jpeg) ? "jpegblip\r\n" : "pngblip\r\n");
                }
            }
            else
            {
                builder.Append(@"\sb0\li0\sl0\slmult0\qc\clvertalc {");
                float width =  .Metafile.Width;
                float height =  .Metafile.Height;
                builder.Append(@"\pict\picw").Append(width.ToString());
                builder.Append(@"\pich").Append(height.ToString());
                builder.Append(@"\picscalex").Append(str);
                builder.Append(@"\picscaley").Append(str);
                builder.Append(@"\picwGoal").Append(Convert.ToString((float) (width * 15f)));
                builder.Append(@"\pichGoal").Append(Convert.ToString((float) (height * 15f)));
                builder.Append("\\emfblip\r\n");
                while (true)
                {
                    int num3 =  .mYu2jZYknf1().Read(buffer, 0, 0x200);
                    int index = 0;
                    while (true)
                    {
                        if (index < num3)
                        {
                            builder.Append("0123456789ABCDEF"[buffer[index] >> 4]);
                            builder.Append("0123456789ABCDEF"[buffer[index] & 15]);
                            index++;
                            continue;
                        }
                        builder.Append("\r\n");
                        if (num3 == 0x200)
                        {
                            continue;
                        }
                        else
                        {
                            builder.Append("}");
                        }
                        break;
                    }
                    break;
                }
                goto TR_0000;
            }
            while (true)
            {
                int num7 =  .mYu2jZYknf1().Read(buffer, 0, 0x200);
                int index = 0;
                while (true)
                {
                    if (index < num7)
                    {
                        builder.Append("0123456789ABCDEF"[buffer[index] >> 4]);
                        builder.Append("0123456789ABCDEF"[buffer[index] & 15]);
                        index++;
                        continue;
                    }
                    builder.Append("\r\n");
                    if (num7 == 0x200)
                    {
                        continue;
                    }
                    else
                    {
                        builder.Append("}");
                    }
                    break;
                }
                break;
            }
        TR_0000:
            builder.Append("\\cell}\r\n");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XjV2BeCCb9D(Stream  )
        {
            this.j8t2BtrRw3T();
            int num8 = 0;
            this.EWw2BCiOCjH( , this.nD62BRDcJVR(num8));
            if (base.ShowProgress)
            {
                Config.ReportSettings.s4q23deTZ5J(base.Report, this.WjI2BaEhcyn.Get("SavePage") + " " + (num8 + 1).ToString());
            }
            int num12 = 0;
            while (num12 < (this.uBi2BFdIi9I.Height - 1))
            {
                if (this.OVa2BwGyhDd && ((num8 < this.uBi2BFdIi9I.dspEoEZIk2()) && (this.uBi2BFdIi9I.Q98j7SuLZV(num8) <= this.uBi2BFdIi9I.SAhCzPVACK(num12))))
                {
                    this.NF02BjKMiU4( , @"\pard\sect");
                    num8++;
                    if (num8 < this.uBi2BFdIi9I.dspEoEZIk2())
                    {
                        this.EWw2BCiOCjH( , this.nD62BRDcJVR(num8));
                    }
                    if (base.ShowProgress)
                    {
                        Config.ReportSettings.s4q23deTZ5J(base.Report, this.WjI2BaEhcyn.Get("SavePage") + " " + (num8 + 1).ToString());
                    }
                }
                this.U6u2BfwdO51 = (num8 != (this.uBi2BFdIi9I.dspEoEZIk2() - 1)) ? ((num8 <= 0) ? 14.8f : 14.8f) : 14.7f;
                int num10 = (int) Math.Round((double) ((this.uBi2BFdIi9I.SAhCzPVACK(num12 + 1) - this.uBi2BFdIi9I.SAhCzPVACK(num12)) * this.U6u2BfwdO51));
                StringBuilder builder = new StringBuilder(0x200);
                builder.Append(this.OVw2BKilWNi ? @"\trrh" : (@"\trrh-" + num10.ToString() + @"\trgaph15"));
                int num11 = (int) Math.Round((double) this.uBi2BFdIi9I.I5FCJIribH(0));
                StringBuilder builder2 = new StringBuilder();
                int num3 = 0;
                while (true)
                {
                    if (num3 > (this.uBi2BFdIi9I.Width - 2))
                    {
                        if (builder2.Length > 0)
                        {
                            this.NF02BjKMiU4( , @"\trowd");
                            this.NF02BjKMiU4( , builder.ToString());
                            this.NF02BjKMiU4( , @"\pard\intbl");
                            this.NF02BjKMiU4( , builder2.ToString());
                            this.NF02BjKMiU4( , @"\pard\intbl{\trowd");
                            this.NF02BjKMiU4( , builder.ToString());
                            this.NF02BjKMiU4( , @"\row}");
                        }
                        num12++;
                        break;
                    }
                    int num = this.uBi2BFdIi9I.kjCCrGAU8g(num3, num12);
                    if (num != -1)
                    {
                        int num4;
                        int num5;
                        int num6;
                        int num7;
                        int num9;
                        F2sCl6Pmk3QkymV57UT mvut = this.uBi2BFdIi9I.Ua7Cc2bBei(num);
                        this.uBi2BFdIi9I.PXWjSlHW1M(num, out num4, out num5, out num6, out num7);
                        if (mvut.iZX2Cu65Zlv() != -1)
                        {
                            if ((num7 > 1) && (mvut.iZX2Cu65Zlv() != (num12 + 1)))
                            {
                                builder.Append(@"\clvmrg").Append((mvut.Style != null) ? this.vCY2BMqGemk(mvut.Style) : string.Empty).Append(@"\cltxlrtb");
                                num9 = (int) Math.Round((double) (((mvut.Left + mvut.Width) - num11) * 15.05f));
                                builder.Append(@"\cellx").Append(num9.ToString());
                                int num2 = (int) (((float) num10) / 15f);
                                num2 = (num2 > 20) ? 20 : num2;
                                builder2.Append(@"{\fs").Append(num2.ToString());
                                builder2.AppendLine(@"\cell}");
                                mvut.WQq2CrFNC9i(num12 + 1);
                            }
                        }
                        else
                        {
                            if (num7 > 1)
                            {
                                builder.Append(@"\clvmgf");
                            }
                            if (mvut.Style != null)
                            {
                                builder.Append(@"\clcbpat").Append(this.yos2B4w6X9b(this.e9V2BS6to2W(mvut.Style.FillColor)));
                                builder.Append(this.B7f2BvvgP5G(mvut.Style.sGPg2mRUEF0())).Append(this.vCY2BMqGemk(mvut.Style)).Append(@"\cltxlrtb");
                                if (mvut.Style.Angle == 90)
                                {
                                    builder.Append(@" \cltxtbrl ");
                                }
                                else if (mvut.Style.Angle == 270)
                                {
                                    builder.Append(@" \cltxbtlr ");
                                }
                            }
                            num9 = (int) Math.Round((double) (((mvut.Left + mvut.Width) - num11) * 15.05f));
                            builder.Append(@"\cellx").Append(num9.ToString());
                            if (!mvut.KKD2Cwmfk3E())
                            {
                                builder2.Append(this.W312BGp7URM(mvut));
                            }
                            else
                            {
                                this.x1W2BQVLq3Y = mvut.Style.TextColor;
                                builder2.AppendLine(this.GKy2B9QOer5(mvut.Style, mvut.Text, (float) num10, mvut.HtmlTags));
                            }
                            mvut.WQq2CrFNC9i(num12 + 1);
                        }
                    }
                    num3++;
                }
            }
            this.NF02BjKMiU4( , "}");
            byte[] buffer = new byte[ .Length];
             .Position = 0L;
             .Read(buffer, 0, (int)  .Length);
             .SetLength(0L);
            this.NF02BjKMiU4( , this.f9E2B3hGkbq());
            this.NF02BjKMiU4( , this.YNF2BWef9Hv());
             .Write(buffer, 0, buffer.Length);
             .Flush();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string YNF2BWef9Hv()
        {
            StringBuilder builder = new StringBuilder(0x100);
            builder.Append(@"{\info{\title ").Append(this.E5i2BTwBXtr(base.Report.ReportInfo.Name, false)).Append(@"}{\author ").Append(this.E5i2BTwBXtr(this.OBg2Bqg1OJO, false)).Append(@"}{\creatim\yr").Append($"{DateTime.Now:yyyy}").Append(@"\mo").Append($"{DateTime.Now:MM}").Append(@"\dy").Append($"{DateTime.Now:dd}").Append(@"\hr").Append($"{DateTime.Now:HH}").Append(@"\min").Append($"{DateTime.Now:mm}").AppendLine("}}");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string yos2B4w6X9b(string  )
        {
            string str;
            int index = this.t102Bbxo1Bc.IndexOf( );
            if (index != -1)
            {
                str = (index + 1).ToString();
            }
            else
            {
                this.t102Bbxo1Bc.Add( );
                str = this.t102Bbxo1Bc.Count.ToString();
            }
            return str;
        }

        public int JpegQuality
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hUe2BH08PrJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hUe2BH08PrJ = value;
        }

        public RTFImageFormat ImageFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HSM2Bm8fWGQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HSM2Bm8fWGQ = value;
        }

        public bool Pictures
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mlN2B0LkH1X;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mlN2B0LkH1X = value;
        }

        public bool PageBreaks
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OVa2BwGyhDd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OVa2BwGyhDd = value;
        }

        public bool Wysiwyg
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Tm32BDAB70s;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Tm32BDAB70s = value;
        }

        public string Creator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OBg2Bqg1OJO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OBg2Bqg1OJO = value;
        }

        public bool AutoSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OVw2BKilWNi;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OVw2BKilWNi = value;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct lYNFvo0KHtgeBniYBn4
        {
            public int cPh2Bdag6lo;
            public bool ncc2B6ywmUj;
            public bool aas2BBU6nKT;
            public bool YL42ByaxY84;
            public bool Ji42BumckOW;
            public bool Bbh2BrwIlS4;
            public bool Nfu2BcQPdhe;
            public Color Ked2BJYT4OC;
            public string vaw2Bz3PnQV;
        }
    }
}

