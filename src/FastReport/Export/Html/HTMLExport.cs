namespace FastReport.Export.Html
{
    using BvhK1nP5wGFNfbTyi6x;
    using dWCSmv03UGokktdaCA6;
    using FastReport;
    using FastReport.Export;
    using FastReport.Table;
    using FastReport.Utils;
    using kEUBsQGmxeV7HQxOXVZ;
    using ksPGAQdAwU01Arm0xUb;
    using kVrw81JMLqt8pm2Fxkd;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Threading;
    using System.Windows.Forms;
    using UDVCqqf7l4GPQkmaFZk;

    public class HTMLExport : ExportBase
    {
        private string MmUX4E2Qe5;
        private bool Mf9X1fAuiS;
        private bool VbIXOI9AB7;
        private bool ffhXvBW24K;
        private MyRes sVrXNUY4Bc;
        private HtmlTemplates qDWXLGVFYK;
        private string C3tXTwkYGh;
        private string jPCXs0OfcM;
        private string EdkXt1feK4;
        private string TkKXRMyGk9;
        private string kh5XCabOcs;
        private string Y1sXjuMVdV;
        private int wsnXEdhK9d;
        private string cuyXUh7C31;
        private FastReport.Export.Html.ImageFormat NG9X9vdw6C;
        private ManualResetEvent qrXXGjFibK;
        private bool W11X3RrKHj;
        private bool oeZXWw67JD;
        private bool KG8XeQ7AK0;
        private bool jxRXb1ssVI;
        private bool n7sXw5K7Ys;
        private bool hsVXhvQLaq;
        private List<HTMLPageData> J1jXFc1oTd;
        private HTMLPageData yjkXDU5TnM;
        private int SviXqyoIJN;
        private string JAkXKN9Gt6;
        private string oCWXa03tRM;
        private string n0MXmvw16C;
        private bool UWtX0N0jyP;
        private string aX2XP9HIfE;
        private long wq8XHISkE4;
        private HtmlSizeUnits dUuXxT8eGk;
        private HtmlSizeUnits rrTXfdTm5Z;
        private string BE5XQTGyrs;
        private string qe4XdYfmrI;
        private HTMLExportFormat SMIX6AgBFA;
        private MemoryStream WVLXBWVMaO;
        private string KcMXyKpnr4;
        private List<YmtXCQxGJCUq4b5KZil> OjUXuP8VRl;
        private List<C418fcGle5B61VhHYFl> dAtXrqhEvT;
        private int AEsXco0ycm;
        private bool Mw3XJTbc1A;
        private bool WspXzxIR0f;
        private bool celMZ4gxxA;
        private List<string> QMbM2TWEwD;
        private float HGpMIq8qmr;
        private NumberFormatInfo DJ9Mg3Kg5w;
        private List<Stream> id8MV7XSPD;
        private bool Ft0MoGh8pT;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HTMLExport()
        {
            base.Zoom = 1f;
            base.HasMultipleFiles = true;
            this.VbIXOI9AB7 = false;
            this.ffhXvBW24K = true;
            this.jxRXb1ssVI = true;
            this.hsVXhvQLaq = false;
            this.W11X3RrKHj = true;
            this.oeZXWw67JD = true;
            this.KG8XeQ7AK0 = false;
            this.UWtX0N0jyP = false;
            this.dUuXxT8eGk = HtmlSizeUnits.Pixel;
            this.rrTXfdTm5Z = HtmlSizeUnits.Pixel;
            this.NG9X9vdw6C = FastReport.Export.Html.ImageFormat.Png;
            this.qDWXLGVFYK = new HtmlTemplates();
            this.SMIX6AgBFA = HTMLExportFormat.HTML;
            this.OjUXuP8VRl = new List<YmtXCQxGJCUq4b5KZil>();
            this.dAtXrqhEvT = null;
            this.AEsXco0ycm = 0;
            this.Mw3XJTbc1A = true;
            this.WspXzxIR0f = false;
            this.celMZ4gxxA = false;
            this.id8MV7XSPD = new List<Stream>();
            this.Ft0MoGh8pT = false;
            this.DJ9Mg3Kg5w = new NumberFormatInfo();
            this.DJ9Mg3Kg5w.NumberGroupSeparator = string.Empty;
            this.DJ9Mg3Kg5w.NumberDecimalSeparator = ".";
            this.sVrXNUY4Bc = new MyRes("Export,Html");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ABHXgf3Jjf(StringBuilder  , Font  , Color  , Color  , HorzAlign  , VertAlign  , Border  , Padding  , bool  , bool  )
        {
            this.v50nyxooQq( ,  );
             .Append("color:").Append(w263TxfTVOCeGs55XTA.iaXIE1yRMo4( )).Append(";");
             .Append("background-color:");
             .Append((  == Color.Transparent) ? "transparent" : w263TxfTVOCeGs55XTA.iaXIE1yRMo4( )).Append(";");
            this.ApKnzXCDvG( ,  ,  ,  );
            this.K63nJWyOd5( ,  );
            this.snnnunRVBK( ,  );
            this.QQnXZPay6v( ,  );
             .AppendLine("}");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string AmMX2h5Inb(int  )
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("<style type=\"text/css\"><!-- ");
            if (this.KG8XeQ7AK0 && ((  > 0) && this.Mw3XJTbc1A))
            {
                builder.AppendLine(".page_break { page-break-before:always; } ");
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ApKnzXCDvG(StringBuilder  , HorzAlign  , VertAlign  , bool  )
        {
             .Append("text-align:");
            if (  == HorzAlign.Left)
            {
                 .Append("Left");
            }
            else if (  == HorzAlign.Right)
            {
                 .Append("Right");
            }
            else if (  == HorzAlign.Center)
            {
                 .Append("Center");
            }
            else if (  == HorzAlign.Justify)
            {
                 .Append("Justify");
            }
             .Append(";vertical-align:");
            if (  == VertAlign.Top)
            {
                 .Append("Top");
            }
            else if (  == VertAlign.Bottom)
            {
                 .Append("Bottom");
            }
            else if (  == VertAlign.Center)
            {
                 .Append("Middle");
            }
            if ( )
            {
                 .Append(";word-wrap:break-word");
            }
             .Append(";overflow:hidden;");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string apwXVnxd2f() => 
            "--></style>";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aqMn0nDYqK(object  )
        {
            wDMHc0xW08SYJi68VdY dy = (wDMHc0xW08SYJi68VdY)  ;
            if (this.VbIXOI9AB7)
            {
                this.iElnqMAlNq(dy);
            }
            else
            {
                this.V84XMOXnZ7(dy);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int C6SXnm19Uh(StringBuilder  , IMwb4VdPQMPdd1XvOR1  , int  , int  , int  )
        {
            string str = !this.KG8XeQ7AK0 ? ("-" +  .ToString()) : string.Empty;
            int num = 0;
            while (num < ( .Height - 1))
            {
                int num2 = (int) Math.Round((double) ( .SAhCzPVACK(num + 1) -  .SAhCzPVACK(num)));
                num2 ??= 1;
                 .Append("<tr style=\"height:").Append(this.V1Qndu68xh((double) num2, (double)  .MaxHeight, this.rrTXfdTm5Z)).AppendLine("\">");
                int num3 = 0;
                while (true)
                {
                    if (num3 >= ( .Width - 1))
                    {
                         .AppendLine("</tr>");
                        num++;
                        break;
                    }
                    int num4 =  .kjCCrGAU8g(num3, num);
                    if (num4 == -1)
                    {
                         .AppendLine("</td>");
                    }
                    else
                    {
                        F2sCl6Pmk3QkymV57UT mvut =  .Ua7Cc2bBei(num4);
                        if (mvut.iZX2Cu65Zlv() == 0)
                        {
                            int num5;
                            int num6;
                            int num7;
                            int num8;
                             .PXWjSlHW1M(num4, out num5, out num6, out num7, out num8);
                            mvut.WQq2CrFNC9i(1);
                             .Append("<td").Append((num7 > 1) ? (" colspan=\"" + num7.ToString() + "\"") : string.Empty).Append((num8 > 1) ? (" rowspan=\"" + num8.ToString() + "\"") : string.Empty).Append(" class=\"").Append(this.n0MXmvw16C).Append("s").Append(mvut.H8C2CWsRuQF().ToString()).Append(str).Append("\"");
                            StringBuilder builder = new StringBuilder(0x100);
                            if (mvut.Text.Length == 0)
                            {
                                builder.Append("font-size:1px;");
                            }
                            if ((mvut.mYu2jZYknf1() != null) && mvut.KKD2Cwmfk3E())
                            {
                                builder.Append("background-image: url(").Append(this.R9DXYVRIP3( ,  ,  ++, mvut.wwQ2CLvFhWC(), mvut.jgw2COgBMQH(), mvut.Metafile, mvut.mYu2jZYknf1())).Append(");");
                            }
                            if (builder.Length > 0)
                            {
                                 .Append(" style=\"").Append(builder).Append("\"");
                            }
                            if (!mvut.Style.WordWrap)
                            {
                                 .Append(" nowrap ");
                            }
                             .Append(">");
                            if (!mvut.KKD2Cwmfk3E())
                            {
                                 .Append(this.dNvXlombTu(mvut,  ,  ,  ++));
                            }
                            else if (mvut.Text.Length <= 0)
                            {
                                 .Append("&nbsp;");
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(mvut.URL))
                                {
                                     .Append("<a href=\"" + mvut.URL + "\">");
                                }
                                 .Append(w263TxfTVOCeGs55XTA.LYQIEsnjbdU(mvut.Text, mvut.HtmlTags));
                                if (!string.IsNullOrEmpty(mvut.URL))
                                {
                                     .Append("</a>");
                                }
                            }
                             .AppendLine("</td>");
                        }
                    }
                    num3++;
                }
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string dNvXlombTu(F2sCl6Pmk3QkymV57UT  , int  , int  , int  ) => 
            !this.jxRXb1ssVI ? string.Empty : this.kraXpWBxCx(this.R9DXYVRIP3( ,  ,  ,  .wwQ2CLvFhWC(),  .jgw2COgBMQH(),  .Metafile,  .mYu2jZYknf1()));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DTqn62WfHU(Stream  , string  , string  , string  )
        {
            string str;
            StringBuilder builder = new StringBuilder();
            builder.Append("--").AppendLine(this.KcMXyKpnr4);
            builder.Append("Content-Type: ").Append( ).Append(";");
            if (  != string.Empty)
            {
                builder.Append(" charset=\"").Append( ).AppendLine("\"");
            }
            else
            {
                builder.AppendLine();
            }
            byte[] buffer = new byte[ .Length];
             .Position = 0L;
             .Read(buffer, 0, buffer.Length);
            if (  == "text/html")
            {
                builder.AppendLine("Content-Transfer-Encoding: quoted-printable");
                str = w263TxfTVOCeGs55XTA.DKGIETVdwkE(buffer);
            }
            else
            {
                builder.AppendLine("Content-Transfer-Encoding: base64");
                str = Convert.ToBase64String(buffer, Base64FormattingOptions.InsertLineBreaks);
            }
            builder.Append("Content-Location: ").AppendLine(w263TxfTVOCeGs55XTA.RqRIECOR2Ur( ));
            builder.AppendLine();
            builder.AppendLine(str);
            builder.AppendLine();
            base.Stream.Write(Encoding.ASCII.GetBytes(builder.ToString()), 0, builder.Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            this.wsnXEdhK9d++;
            if (!this.KG8XeQ7AK0)
            {
                if (!this.hsVXhvQLaq)
                {
                    this.ProcessPage(this.wsnXEdhK9d - 1, pageNo);
                }
            }
            else
            {
                wDMHc0xW08SYJi68VdY dy = new wDMHc0xW08SYJi68VdY {
                    nmtMpnhMHP = pageNo,
                    vAaMYs69QQ = this.wsnXEdhK9d
                };
                if (!this.oeZXWw67JD)
                {
                    dy.GZYMlunQaY = (this.SMIX6AgBFA != HTMLExportFormat.HTML) ? this.WVLXBWVMaO : base.Stream;
                    this.aqMn0nDYqK(dy);
                }
                else if (this.Ft0MoGh8pT)
                {
                    dy.GZYMlunQaY = new MemoryStream();
                    this.aqMn0nDYqK(dy);
                    this.RIrnKWKiGa(this.BE5XQTGyrs, dy.GZYMlunQaY);
                }
                else
                {
                    base.GeneratedFiles.Add(this.BE5XQTGyrs);
                    using (dy.GZYMlunQaY = new FileStream(this.BE5XQTGyrs, FileMode.Append))
                    {
                        this.aqMn0nDYqK(dy);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            if (!this.KG8XeQ7AK0 && (!this.hsVXhvQLaq && this.UWtX0N0jyP))
            {
                while (!this.qrXXGjFibK.WaitOne(10, true))
                {
                    Application.DoEvents();
                }
            }
            if (this.hsVXhvQLaq)
            {
                return;
            }
            else if (!this.oeZXWw67JD)
            {
                if (this.SMIX6AgBFA == HTMLExportFormat.MessageHTML)
                {
                    w263TxfTVOCeGs55XTA.U70IEEOthpL(this.WVLXBWVMaO, "</body>");
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx(this.WVLXBWVMaO, this.qDWXLGVFYK.PageTemplateFooter);
                    this.tEwnBvv3tD(base.Stream, base.FileName);
                    this.DTqn62WfHU(this.WVLXBWVMaO, "text/html", "utf-8", "index.html");
                    for (int i = 0; i < this.OjUXuP8VRl.Count; i++)
                    {
                        string str = this.OjUXuP8VRl[i].BU3MkeEChj;
                        this.DTqn62WfHU(this.OjUXuP8VRl[i].YUmM8VTkTJ, "image/" + str.Substring(str.LastIndexOf('.') + 1), "utf-8", str);
                    }
                    string s = "--" + this.KcMXyKpnr4 + "--";
                    base.Stream.Write(Encoding.ASCII.GetBytes(s), 0, s.Length);
                    return;
                }
                if (this.Ft0MoGh8pT)
                {
                    if (!string.IsNullOrEmpty(this.BE5XQTGyrs))
                    {
                        int index = base.GeneratedFiles.IndexOf(this.BE5XQTGyrs);
                        w263TxfTVOCeGs55XTA.U70IEEOthpL(this.id8MV7XSPD[index], "</body>");
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx(this.id8MV7XSPD[index], this.qDWXLGVFYK.PageTemplateFooter);
                        return;
                    }
                }
                else
                {
                    int num5 = 0;
                    foreach (string str3 in base.GeneratedFiles)
                    {
                        string extension = Path.GetExtension(str3);
                        if ((extension == ".html") && (str3 != base.FileName))
                        {
                            string fileName = Path.GetFileName(str3);
                            if (this.W11X3RrKHj)
                            {
                                fileName = Path.Combine(this.qe4XdYfmrI, fileName);
                            }
                            w263TxfTVOCeGs55XTA.U70IEEOthpL(base.Stream, $"<a href="{fileName}">Page {++num5}</a><br />");
                        }
                    }
                    w263TxfTVOCeGs55XTA.U70IEEOthpL(base.Stream, "</body>");
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx(base.Stream, this.qDWXLGVFYK.PageTemplateFooter);
                }
                return;
            }
            else
            {
                if (this.Ft0MoGh8pT)
                {
                    MemoryStream stream1 = new MemoryStream();
                    int index = base.GeneratedFiles.IndexOf(this.BE5XQTGyrs);
                    this.rI8nHAINHG(this.id8MV7XSPD[index]);
                    MemoryStream stream = new MemoryStream();
                    this.HMunxnBdEi(stream);
                    this.RIrnKWKiGa(this.jPCXs0OfcM + this.kh5XCabOcs, stream);
                    return;
                }
                if (this.KG8XeQ7AK0)
                {
                    if (this.Ft0MoGh8pT)
                    {
                        int index = base.GeneratedFiles.IndexOf(this.BE5XQTGyrs);
                        Stream stream2 = this.id8MV7XSPD[index];
                        w263TxfTVOCeGs55XTA.U70IEEOthpL(stream2, "</body>");
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream2, this.qDWXLGVFYK.PageTemplateFooter);
                    }
                    else
                    {
                        using (Stream stream3 = new FileStream(this.BE5XQTGyrs, FileMode.Append))
                        {
                            using (StreamWriter writer = new StreamWriter(stream3))
                            {
                                writer.WriteLine("</body>");
                                writer.Write(this.qDWXLGVFYK.PageTemplateFooter);
                            }
                        }
                    }
                }
            }
            this.rI8nHAINHG(base.Stream);
            base.GeneratedFiles.Add(this.jPCXs0OfcM + this.kh5XCabOcs);
            using (FileStream stream4 = new FileStream(this.jPCXs0OfcM + this.kh5XCabOcs, FileMode.Create))
            {
                this.HMunxnBdEi(stream4);
            }
            base.GeneratedFiles.Add(this.jPCXs0OfcM + this.Y1sXjuMVdV);
            using (FileStream stream5 = new FileStream(this.jPCXs0OfcM + this.Y1sXjuMVdV, FileMode.Create))
            {
                this.zwxnP2o6tI(stream5);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int fK8nCTZ5U7(ReportComponentBase  )
        {
            string str;
            if (  is TextObject)
            {
                TextObject obj2 =   as TextObject;
                str = this.WnjnRD1IRu(obj2.Font, obj2.TextColor, obj2.FillColor, obj2.RightToLeft, obj2.HorzAlign, obj2.Border, obj2.WordWrap);
            }
            else
            {
                str = this.WnjnRD1IRu(null, Color.White,  .FillColor, false, HorzAlign.Center,  .Border, false);
            }
            return this.xpGnjVlXWo(str);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float frbncyQdH0(BorderLine  ) => 
            ( .Style != LineStyle.Double) ? ( .Width * base.Zoom) : (( .Width * 3f) * base.Zoom);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            (this.Format != HTMLExportFormat.HTML) ? new MyRes("FileFilters").Get("MhtFile") : new MyRes("FileFilters").Get("HtmlFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool gx1Xi9TZc0() => 
            this.hsVXhvQLaq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gXynmdv49W(StringBuilder  , StringBuilder  , wDMHc0xW08SYJi68VdY  , float  , float  )
        {
            if (this.hsVXhvQLaq)
            {
                this.J1jXFc1oTd[ .oVjMASOEc4].Width =   / base.Zoom;
                this.J1jXFc1oTd[ .oVjMASOEc4].Height =   / base.Zoom;
                this.J1jXFc1oTd[ .oVjMASOEc4].PageText =  .ToString();
                this.J1jXFc1oTd[ .oVjMASOEc4].PageEvent.Set();
            }
            else
            {
                if (!this.KG8XeQ7AK0)
                {
                     .AppendLine("</body>");
                }
                if ( .GZYMlunQaY != null)
                {
                    if (!this.KG8XeQ7AK0)
                    {
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx( .GZYMlunQaY, string.Format(this.qDWXLGVFYK.PageTemplateTitle, this.cuyXUh7C31));
                    }
                    if (  != null)
                    {
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx( .GZYMlunQaY,  .ToString());
                    }
                    if (  != null)
                    {
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx( .GZYMlunQaY,  .ToString());
                    }
                    if (!this.KG8XeQ7AK0)
                    {
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx( .GZYMlunQaY, this.qDWXLGVFYK.PageTemplateFooter);
                    }
                }
                else if (this.Ft0MoGh8pT)
                {
                    string item = !this.KG8XeQ7AK0 ? (this.jPCXs0OfcM + this.EdkXt1feK4 +  .vAaMYs69QQ.ToString() + ".html") : this.BE5XQTGyrs;
                    int index = base.GeneratedFiles.IndexOf(item);
                    Stream stream = (index != -1) ? this.id8MV7XSPD[index] : new MemoryStream();
                    if (!this.KG8XeQ7AK0)
                    {
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, string.Format(this.qDWXLGVFYK.PageTemplateTitle, this.cuyXUh7C31));
                    }
                    if (  != null)
                    {
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream,  .ToString());
                    }
                    if (  != null)
                    {
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream,  .ToString());
                    }
                    if (!this.KG8XeQ7AK0)
                    {
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, this.qDWXLGVFYK.PageTemplateFooter);
                    }
                    this.RIrnKWKiGa(item, stream);
                }
                else
                {
                    string item = this.jPCXs0OfcM + this.EdkXt1feK4 +  .vAaMYs69QQ.ToString() + ".html";
                    base.GeneratedFiles.Add(item);
                    using (FileStream stream2 = new FileStream(item, FileMode.Create))
                    {
                        using (StreamWriter writer = new StreamWriter(stream2))
                        {
                            if (!this.KG8XeQ7AK0)
                            {
                                writer.Write(string.Format(this.qDWXLGVFYK.PageTemplateTitle, this.cuyXUh7C31));
                            }
                            if (  != null)
                            {
                                writer.Write( .ToString());
                            }
                            if (  != null)
                            {
                                writer.Write( .ToString());
                            }
                            if (!this.KG8XeQ7AK0)
                            {
                                writer.Write(this.qDWXLGVFYK.PageTemplateFooter);
                            }
                        }
                    }
                }
            }
            if (!this.KG8XeQ7AK0 && (this.UWtX0N0jyP && ( .vAaMYs69QQ == 1)))
            {
                this.qrXXGjFibK.Set();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HMunxnBdEi(Stream  )
        {
            object[] args = new object[] { this.wsnXEdhK9d.ToString(), this.cuyXUh7C31 };
            args[2] = this.KG8XeQ7AK0 ? "0" : "1";
            args[3] = w263TxfTVOCeGs55XTA.RqRIECOR2Ur(this.TkKXRMyGk9);
            args[4] = this.sVrXNUY4Bc.Get("First");
            args[5] = this.sVrXNUY4Bc.Get("Prev");
            args[6] = this.sVrXNUY4Bc.Get("Next");
            args[7] = this.sVrXNUY4Bc.Get("Last");
            args[8] = this.sVrXNUY4Bc.Get("Total");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Format(this.qDWXLGVFYK.NavigatorTemplate, args));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string iC8nU5dh37(int  )
        {
            string[] strArray = new string[] { "class=\"", this.n0MXmvw16C, "s",  .ToString(), "\"" };
            return string.Join(string.Empty, strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iElnqMAlNq(wDMHc0xW08SYJi68VdY  )
        {
            float num = 0f;
            float num2 = 0f;
            if (!this.KG8XeQ7AK0)
            {
                this.QMbM2TWEwD.Clear();
            }
            this.Mf9X1fAuiS = (this.KG8XeQ7AK0 && ( .vAaMYs69QQ > 1)) && this.Mw3XJTbc1A;
            using (ReportPage page = base.GetPage( .nmtMpnhMHP))
            {
                StringBuilder builder = new StringBuilder(0x100);
                StringBuilder builder2 = new StringBuilder(0x800);
                this.yDinaVgBBq(builder2,  .vAaMYs69QQ,  .oVjMASOEc4);
                this.MmUX4E2Qe5 = this.qDhXopYA5B( .vAaMYs69QQ.ToString());
                if (page.Watermark.Enabled && !page.Watermark.ShowImageOnTop)
                {
                    this.JLRnDJtll7(builder2, page, false);
                }
                if (page.Watermark.Enabled && !page.Watermark.ShowTextOnTop)
                {
                    this.JLRnDJtll7(builder2, page, true);
                }
                foreach (Base base2 in page.AllObjects)
                {
                    if (base2 is ReportComponentBase)
                    {
                        ReportComponentBase base3 = base2 as ReportComponentBase;
                        float num3 = base3.AbsTop + base3.Height;
                        if (num3 > num2)
                        {
                            num2 = num3;
                        }
                        num3 = base3.AbsLeft + base3.Width;
                        if (num3 > num)
                        {
                            num = num3;
                        }
                        if (base3 is CellularTextObject)
                        {
                            base3 = (base3 as CellularTextObject).EXf22UbSxIM();
                        }
                        if (!(base3 is TableCell))
                        {
                            if (!(base3 is TableBase))
                            {
                                if (this.vsXnFaKE7R(base3))
                                {
                                    this.rfnn3DBA6w(builder2, base3 as TextObject);
                                }
                                else if (base3 is BandBase)
                                {
                                    this.noPnwFqWt2(builder2, base3, string.Empty);
                                }
                                else if (base3 is LineObject)
                                {
                                    this.zknneiocJe(builder2, base3, string.Empty);
                                }
                                else if ((base3 is ShapeObject) && (((base3 as ShapeObject).Shape == ShapeKind.Rectangle) || ((base3 as ShapeObject).Shape == ShapeKind.RoundRectangle)))
                                {
                                    this.iWHnbkn8lC(builder2, base3 as ShapeObject, string.Empty);
                                }
                                else
                                {
                                    this.noPnwFqWt2(builder2, base3, string.Empty);
                                    this.zknneiocJe(builder2, base3, string.Empty);
                                }
                            }
                            else
                            {
                                TableBase base4 = base3 as TableBase;
                                if ((base4.ColumnCount > 0) && (base4.RowCount > 0))
                                {
                                    using (TextObject obj2 = new TextObject())
                                    {
                                        obj2.Border = base4.Border;
                                        obj2.Fill = base4.Fill;
                                        obj2.FillColor = base4.FillColor;
                                        obj2.Left = base4.AbsLeft;
                                        obj2.Top = base4.AbsTop;
                                        float num4 = 0f;
                                        float num5 = 0f;
                                        int num6 = 0;
                                        while (true)
                                        {
                                            if (num6 >= base4.ColumnCount)
                                            {
                                                int num7 = 0;
                                                while (true)
                                                {
                                                    if (num7 >= base4.RowCount)
                                                    {
                                                        obj2.Width = (num4 < base4.Width) ? num4 : base4.Width;
                                                        obj2.Height = num5;
                                                        this.rfnn3DBA6w(builder2, obj2);
                                                        break;
                                                    }
                                                    num5 += base4.Rows[num7].Height;
                                                    num7++;
                                                }
                                                break;
                                            }
                                            num4 += base4[num6, 0].Width;
                                            num6++;
                                        }
                                    }
                                    this.k49nh5vnlr(builder2, base4);
                                }
                            }
                        }
                    }
                }
                if (page.Watermark.Enabled && page.Watermark.ShowImageOnTop)
                {
                    this.JLRnDJtll7(builder2, page, false);
                }
                if (page.Watermark.Enabled && page.Watermark.ShowTextOnTop)
                {
                    this.JLRnDJtll7(builder2, page, true);
                }
                this.v2bnEPVKYv(builder,  .vAaMYs69QQ);
                if (this.KG8XeQ7AK0)
                {
                    this.HGpMIq8qmr += num2;
                    this.AEsXco0ycm = this.QMbM2TWEwD.Count;
                }
                this.gXynmdv49W(builder, builder2,  , num, num2);
            }
            if (!this.KG8XeQ7AK0 && (this.UWtX0N0jyP && ( .vAaMYs69QQ == 1)))
            {
                this.qrXXGjFibK.Set();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Init_WebMode()
        {
            this.W11X3RrKHj = false;
            this.J1jXFc1oTd = new List<HTMLPageData>();
            this.hsVXhvQLaq = true;
            base.OpenAfterExport = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iWHnbkn8lC(StringBuilder  , ShapeObject  , string  )
        {
            float num2;
            float num3;
            int num = this.fK8nCTZ5U7( );
            string str = this.iC8nU5dh37(num);
            this.x23nWG6s6o( , out num2, out num3);
            string str2 = "";
            string str3 = "";
            string str4 = "";
            string str5 = "";
            string str6 = "";
            if (( .Shape == ShapeKind.Rectangle) || ( .Shape == ShapeKind.RoundRectangle))
            {
                if ( .FillColor != Color.Transparent)
                {
                    str3 = "background:" + ColorTranslator.ToHtml( .FillColor) + ";";
                }
                if ( .Border.Width != 3f)
                {
                    str4 = "border-width:" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double)  .Border.Width) + "px;";
                }
                str5 = "border-color:" + ColorTranslator.ToHtml( .Border.Color) + ";";
                if ( .Shape == ShapeKind.RoundRectangle)
                {
                    str6 = "border-radius:15px;";
                }
                string[] strArray = new string[] { str3, "border-style:solid;", str4, str5, str6 };
                str2 = string.Concat(strArray);
            }
            if (string.IsNullOrEmpty( ))
            {
                  = "&nbsp;";
            }
            float num4 = ( .Width > 0f) ?  .AbsLeft : ( .AbsLeft + ((float) Math.Truncate((double)  .Width)));
            this.KZan92p474( , num4, ( .Height > 0f) ? (this.HGpMIq8qmr +  .AbsTop) : ((this.HGpMIq8qmr +  .AbsTop) + ((float) Math.Truncate((double)  .Height))), (float) Math.Abs(Math.Truncate((double)  .Width)), (float) Math.Abs(Math.Truncate((double)  .Height)),  , str, str2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JLRnDJtll7(StringBuilder  , ReportPage  , bool  )
        {
            using (PictureObject obj2 = new PictureObject())
            {
                obj2.Left = 0f;
                obj2.Top = 0f;
                obj2.Width = (( .PaperWidth -  .LeftMargin) -  .RightMargin) * Units.Millimeters;
                obj2.Height = (( .PaperHeight -  .TopMargin) -  .BottomMargin) * Units.Millimeters;
                obj2.SizeMode = PictureBoxSizeMode.Normal;
                obj2.Image = new Bitmap((int) obj2.Width, (int) obj2.Height);
                using (Graphics graphics = Graphics.FromImage(obj2.Image))
                {
                    graphics.Clear(Color.Transparent);
                    if ( )
                    {
                         .Watermark.dOR22QY6Opw(new FRPaintEventArgs(graphics, base.Zoom, base.Zoom, base.Report.GraphicCache), new RectangleF(0f, 0f, obj2.Width, obj2.Height), base.Report, true);
                    }
                    else
                    {
                         .Watermark.qwX22fd3AV9(new FRPaintEventArgs(graphics, base.Zoom, base.Zoom, base.Report.GraphicCache), new RectangleF(0f, 0f, obj2.Width, obj2.Height), base.Report, true);
                    }
                    obj2.Transparency =  .Watermark.ImageTransparency;
                    this.noPnwFqWt2( , obj2, string.Empty);
                    this.zknneiocJe( , obj2, string.Empty);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string JXKnQBusgm(double  )
        {
            string[] strArray = new string[] { Convert.ToString(Math.Round( , 2), this.DJ9Mg3Kg5w), "px;" };
            return string.Join(string.Empty, strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void k49nh5vnlr(StringBuilder  , TableBase  )
        {
            float num = 0f;
            int num2 = 0;
            while (num2 <  .RowCount)
            {
                float num3 = 0f;
                int num4 = 0;
                while (true)
                {
                    if (num4 >=  .ColumnCount)
                    {
                        num +=  .Rows[num2].Height;
                        num2++;
                        break;
                    }
                    if (! .N9128DmGeAF( [num4, num2]))
                    {
                        TableCell cell =  [num4, num2];
                        cell.Left = num3;
                        cell.Top = num;
                        if (cell != null)
                        {
                            this.rfnn3DBA6w( , cell);
                        }
                        else
                        {
                            this.noPnwFqWt2( , cell, string.Empty);
                            this.zknneiocJe( , cell, string.Empty);
                        }
                    }
                    num3 +=  .Columns[num4].Width;
                    num4++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void K63nJWyOd5(StringBuilder  , Border  )
        {
             .Append("border-collapse: separate;");
            if ( .Lines <= BorderLines.None)
            {
                 .Append("border:none;");
            }
            else
            {
                if (( .Lines & BorderLines.Bottom) > BorderLines.None)
                {
                     .Append("border-bottom-width:").Append(this.JXKnQBusgm((double) this.frbncyQdH0( .BottomLine))).Append("border-bottom-color:").Append(w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .BottomLine.Color)).Append(";").Append("border-bottom-style:").Append(this.TEFnrLrBQS( .BottomLine)).Append(";");
                }
                else
                {
                     .Append("border-bottom:none;");
                }
                if (( .Lines & BorderLines.Top) > BorderLines.None)
                {
                     .Append("border-top-width:").Append(this.JXKnQBusgm((double) this.frbncyQdH0( .TopLine))).Append("border-top-color:").Append(w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .TopLine.Color)).Append(";").Append("border-top-style:").Append(this.TEFnrLrBQS( .TopLine)).Append(";");
                }
                else
                {
                     .Append("border-top:none;");
                }
                if (( .Lines & BorderLines.Left) > BorderLines.None)
                {
                     .Append("border-left-width:").Append(this.JXKnQBusgm((double) this.frbncyQdH0( .LeftLine))).Append("border-left-color:").Append(w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .LeftLine.Color)).Append(";").Append("border-left-style:").Append(this.TEFnrLrBQS( .LeftLine)).Append(";");
                }
                else
                {
                     .Append("border-left:none;");
                }
                if (( .Lines & BorderLines.Right) > BorderLines.None)
                {
                     .Append("border-right-width:").Append(this.JXKnQBusgm((double) this.frbncyQdH0( .RightLine))).Append("border-right-color:").Append(w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .RightLine.Color)).Append(";").Append(" border-right-style:").Append(this.TEFnrLrBQS( .RightLine)).Append(";");
                }
                else
                {
                     .Append("border-right:none;");
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string kraXpWBxCx(string  ) => 
            "<img src=\"" +   + "\" alt=\"\"/>";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KZan92p474(StringBuilder  , float  , float  , float  , float  , string  , string  , string  )
        {
            string[] strArray = new string[] { "<div ",  , " style=\"", "left:", this.JXKnQBusgm((double) (  * base.Zoom)), "top:", this.JXKnQBusgm((double) (  * base.Zoom)) };
             .Append(string.Join(string.Empty, strArray));
            if (  != 0f)
            {
                 .Append("width:").Append(this.JXKnQBusgm((double) (  * base.Zoom)));
            }
            if (  != 0f)
            {
                 .Append("height:").Append(this.JXKnQBusgm((double) (  * base.Zoom)));
            }
             .Append( );
             .Append("\">");
            if (!string.IsNullOrEmpty(this.MmUX4E2Qe5))
            {
                 .Append(this.MmUX4E2Qe5);
                this.MmUX4E2Qe5 = string.Empty;
            }
             .Append(string.IsNullOrEmpty( ) ? "&nbsp;" :  );
             .AppendLine("</div>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mjRXXWOOHq(StringBuilder  )
        {
             .AppendLine("</table>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void noPnwFqWt2(StringBuilder  , ReportComponentBase  , string  )
        {
            if ( .Border.Shadow)
            {
                using (TextObject obj2 = new TextObject())
                {
                    obj2.Left =  .AbsLeft +  .Border.ShadowWidth;
                    obj2.Top =  .AbsTop +  .Height;
                    obj2.Width =  .Width;
                    obj2.Height =  .Border.ShadowWidth;
                    obj2.FillColor =  .Border.ShadowColor;
                    obj2.Border.Lines = BorderLines.None;
                    this.noPnwFqWt2( , obj2, string.Empty);
                    obj2.Left =  .AbsLeft +  .Width;
                    obj2.Top =  .AbsTop +  .Border.ShadowWidth;
                    obj2.Width =  .Border.ShadowWidth;
                    obj2.Height =  .Height;
                    this.noPnwFqWt2( , obj2, string.Empty);
                }
            }
            if ( .Fill is SolidFill)
            {
                this.KZan92p474( ,  .AbsLeft, this.HGpMIq8qmr +  .AbsTop,  .Width,  .Height,  , this.iC8nU5dh37(this.fK8nCTZ5U7( )), string.Empty);
            }
            else
            {
                this.zknneiocJe( ,  ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NqvXktHjEb(IMwb4VdPQMPdd1XvOR1  )
        {
            if (this.KG8XeQ7AK0 && (this.dAtXrqhEvT != null))
            {
                 .Styles = this.dAtXrqhEvT;
            }
            if (this.ffhXvBW24K)
            {
                 .Dn5E5wQpQW(0.5f);
            }
            else
            {
                 .Dn5E5wQpQW(10f);
            }
            if (this.hsVXhvQLaq)
            {
                this.KG8XeQ7AK0 = false;
                this.oeZXWw67JD = false;
            }
             .uxKj9Xr25m(true);
             .rLNjWQHCtm(true);
             .UrLjwuAvL8(true);
             .Zoom = base.Zoom;
             .u7vEMDljGI(true);
             .Nf7E7QlLaI(true);
             .E8XELO11wh(false);
             .jvmEOeK7D5(true);
             .Report = base.Report;
             .BxFEt1udJA(true);
             .KX4jc6U37C(false);
             .LkijmO49Lp(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int OIcX5tSgNf(StringBuilder  , IMwb4VdPQMPdd1XvOR1  , int  , int  , int  )
        {
             .Append("<table width=\"").Append(this.V1Qndu68xh(Math.Round((double)  .MaxWidth), Math.Round((double)  .MaxWidth), this.dUuXxT8eGk)).Append("\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"border-collapse:separate;border:none;padding:0;margin:0;table-layout:fixed;");
            if ( .Pages[0].eeNIhKjnGmr() != null)
            {
                if (this.wq8XHISkE4 !=  .Pages[0].eeNIhKjnGmr().Length)
                {
                    F2sCl6Pmk3QkymV57UT mvut = new F2sCl6Pmk3QkymV57UT {
                        Width = (( .Pages[0].Width -  .Pages[0].LeftMargin) -  .Pages[0].RightMargin) * Units.Millimeters,
                        Height = (( .Pages[0].Height -  .Pages[0].TopMargin) -  .Pages[0].BottomMargin) * Units.Millimeters
                    };
                    mvut.KeJ2j2QinyU( .Pages[0].eeNIhKjnGmr());
                    this.wq8XHISkE4 =  .Pages[0].eeNIhKjnGmr().Length;
                     .Xn0jMeLlQ5(mvut);
                    this.aX2XP9HIfE = this.R9DXYVRIP3( ,  ,  ++, mvut.wwQ2CLvFhWC(), mvut.jgw2COgBMQH(), mvut.Metafile, mvut.mYu2jZYknf1());
                }
                string str = this.aX2XP9HIfE;
                 .Append(" background: url(").Append(str).Append(") no-repeat;");
            }
            if (this.KG8XeQ7AK0 && ((  > 1) && this.Mw3XJTbc1A))
            {
                 .Append("\" class=\"page_break");
            }
             .AppendLine("\" >");
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string pCdXI7FGCq(long  , long  )
        {
            StringBuilder builder = new StringBuilder();
            string str = (this.KG8XeQ7AK0 || this.VbIXOI9AB7) ? string.Empty : ("-" +  .ToString());
            return builder.Append(".").Append(this.n0MXmvw16C).Append("s").Append( .ToString()).Append(str).Append(" { ").ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ProcessPage(int p, int ReportPage)
        {
            wDMHc0xW08SYJi68VdY state = new wDMHc0xW08SYJi68VdY {
                nmtMpnhMHP = ReportPage,
                vAaMYs69QQ = this.wsnXEdhK9d,
                GZYMlunQaY = null,
                oVjMASOEc4 = p
            };
            if (!this.hsVXhvQLaq && this.UWtX0N0jyP)
            {
                ThreadPool.QueueUserWorkItem(new WaitCallback(this.aqMn0nDYqK), state);
            }
            else
            {
                this.aqMn0nDYqK(state);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string qDhXopYA5B(string  ) => 
            new StringBuilder().Append("<a name=\"PageN").Append( ).Append("\" style=\"padding:0;margin:0;font-size:1px;\"></a>").ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void QFbnfIivGa()
        {
            this.J1jXFc1oTd.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QQnXZPay6v(StringBuilder  , bool  )
        {
            if ( )
            {
                 .Append("direction:rtl;");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string R9DXYVRIP3(int  , int  , int  , string  , bool  , Image  , MemoryStream  )
        {
            if (!this.jxRXb1ssVI)
            {
                return string.Empty;
            }
            System.Drawing.Imaging.ImageFormat bmp = System.Drawing.Imaging.ImageFormat.Bmp;
            if (this.NG9X9vdw6C == FastReport.Export.Html.ImageFormat.Png)
            {
                bmp = System.Drawing.Imaging.ImageFormat.Png;
            }
            else if (this.NG9X9vdw6C == FastReport.Export.Html.ImageFormat.Jpeg)
            {
                bmp = System.Drawing.Imaging.ImageFormat.Jpeg;
            }
            else if (this.NG9X9vdw6C == FastReport.Export.Html.ImageFormat.Gif)
            {
                bmp = System.Drawing.Imaging.ImageFormat.Gif;
            }
            StringBuilder builder = new StringBuilder(0x30);
            if (!this.Ft0MoGh8pT)
            {
                builder.Append(Path.GetFileName(this.EdkXt1feK4)).Append(".");
            }
            builder.Append( ).Append(".").Append(bmp.ToString().ToLower());
            string str = builder.ToString();
            if (this.hsVXhvQLaq || (this.celMZ4gxxA || this.WspXzxIR0f))
            {
                if (this.EmbedPictures)
                {
                    return ("data:image/jpg;base64," + Convert.ToBase64String( .ToArray()));
                }
                if (this.WspXzxIR0f || this.celMZ4gxxA)
                {
                    this.yjkXDU5TnM.Pictures.Add( );
                    this.yjkXDU5TnM.Guids.Add( );
                }
                else if ( )
                {
                    this.J1jXFc1oTd[ ].Pictures.Add( );
                    this.J1jXFc1oTd[ ].Guids.Add( );
                }
                return (this.JAkXKN9Gt6 + "=" +   + this.oCWXa03tRM);
            }
            if ( )
            {
                if ((  != null) && !this.EmbedPictures)
                {
                    if (this.Ft0MoGh8pT)
                    {
                        MemoryStream stream = new MemoryStream();
                         .Save(stream, bmp);
                        this.RIrnKWKiGa(this.C3tXTwkYGh + str, stream);
                    }
                    else
                    {
                        using (FileStream stream2 = new FileStream(this.C3tXTwkYGh + str, FileMode.Create))
                        {
                             .Save(stream2, bmp);
                        }
                    }
                }
                else if ((  != null) && !this.EmbedPictures)
                {
                    if (this.SMIX6AgBFA != HTMLExportFormat.HTML)
                    {
                        YmtXCQxGJCUq4b5KZil zil;
                        zil.BU3MkeEChj = str;
                        zil.YUmM8VTkTJ =  ;
                        bool flag = false;
                        int num = 0;
                        while (true)
                        {
                            if (num < this.OjUXuP8VRl.Count)
                            {
                                if (zil.BU3MkeEChj != this.OjUXuP8VRl[num].BU3MkeEChj)
                                {
                                    num++;
                                    continue;
                                }
                                flag = true;
                            }
                            if (!flag)
                            {
                                this.OjUXuP8VRl.Add(zil);
                            }
                            break;
                        }
                    }
                    else
                    {
                        string fileName = this.C3tXTwkYGh + str;
                        FileInfo info = new FileInfo(fileName);
                        if (!info.Exists || (info.Length !=  .Length))
                        {
                            if (this.Ft0MoGh8pT)
                            {
                                this.RIrnKWKiGa(this.C3tXTwkYGh + str,  );
                            }
                            else
                            {
                                using (FileStream stream3 = new FileStream(fileName, FileMode.Create))
                                {
                                     .WriteTo(stream3);
                                }
                            }
                        }
                    }
                }
                if (!this.Ft0MoGh8pT)
                {
                    base.GeneratedFiles.Add(this.C3tXTwkYGh + str);
                }
            }
            return (!this.EmbedPictures ? ((!this.W11X3RrKHj || (!this.KG8XeQ7AK0 || this.oeZXWw67JD)) ? w263TxfTVOCeGs55XTA.RqRIECOR2Ur(str) : w263TxfTVOCeGs55XTA.RqRIECOR2Ur(this.qe4XdYfmrI + str)) : ("data:image/jpg;base64," + Convert.ToBase64String( .ToArray())));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rfnn3DBA6w(StringBuilder  , TextObject  )
        {
            float num = 0f;
            if ( .VertAlign != VertAlign.Top)
            {
                using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
                {
                    using (Font font = new Font( .Font.Name,  .Font.Size,  .Font.Style))
                    {
                        RectangleF ef = new RectangleF( .AbsLeft,  .AbsTop,  .Width,  .Height);
                        WVkqXOJp4YCsooDZ2vT vt = new WVkqXOJp4YCsooDZ2vT( .Text, graphics, font, base.Report.GraphicCache.GetBrush( .TextColor), null, ef,  .AaB2ZuNyGyK(base.Report.GraphicCache, 0),  .HorzAlign,  .VertAlign,  .LineHeight,  .Angle,  .FontWidthRatio,  .ForceJustify,  .Wysiwyg,  .HtmlTags, false);
                        if ((vt.t1UIOWMdg0m().Count > 0) && (vt.t1UIOWMdg0m()[0].CGoIvUVYxv1().Count > 0))
                        {
                            num = vt.t1UIOWMdg0m()[0].CGoIvUVYxv1()[0].Top -  .AbsTop;
                        }
                    }
                }
            }
            this.noPnwFqWt2( ,  , this.wDFnGGQPoW(w263TxfTVOCeGs55XTA.LYQIEsnjbdU( .Text,  .HtmlTags),  .Hyperlink.Value, num +  .Padding.Top,  .Width -  .Padding.Horizontal,  .Padding));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rI8nHAINHG(Stream  )
        {
            object[] args = new object[] { this.cuyXUh7C31, w263TxfTVOCeGs55XTA.RqRIECOR2Ur(this.kh5XCabOcs) };
            args[2] = w263TxfTVOCeGs55XTA.RqRIECOR2Ur(this.EdkXt1feK4 + (this.KG8XeQ7AK0 ? ".main" : "1") + ".html");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Format(this.qDWXLGVFYK.IndexTemplate, args));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RIrnKWKiGa(string  , Stream  )
        {
            int index = base.GeneratedFiles.IndexOf( );
            if (index != -1)
            {
                this.id8MV7XSPD[index] =  ;
            }
            else
            {
                base.GeneratedFiles.Add( );
                this.id8MV7XSPD.Add( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteBool("Layers", this.Layers);
            writer.WriteBool("Wysiwyg", this.Wysiwyg);
            writer.WriteBool("Pictures", this.Pictures);
            writer.WriteBool("EmbedPictures", this.EmbedPictures);
            writer.WriteBool("SubFolder", this.SubFolder);
            writer.WriteBool("Navigator", this.Navigator);
            writer.WriteBool("SinglePage", this.SinglePage);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            if (this.hsVXhvQLaq)
            {
                return true;
            }
            using (aiH9dp0IqwkgIuFw7BL fwbl = new aiH9dp0IqwkgIuFw7BL())
            {
                fwbl.Init(this);
                return (fwbl.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void snnnunRVBK(StringBuilder  , Padding  )
        {
             .Append("padding-left:").Append(this.JXKnQBusgm((double)  .Left));
             .Append("padding-right:").Append(this.JXKnQBusgm((double)  .Right));
             .Append("padding-top:").Append(this.JXKnQBusgm((double)  .Top));
             .Append("padding-bottom:").Append(this.JXKnQBusgm((double)  .Bottom));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            this.QMbM2TWEwD = new List<string>();
            this.HGpMIq8qmr = 0f;
            this.SviXqyoIJN = base.Report.PreparedPages.Count;
            this.wsnXEdhK9d = 0;
            this.aX2XP9HIfE = string.Empty;
            this.wq8XHISkE4 = 0L;
            this.dAtXrqhEvT = null;
            this.AEsXco0ycm = 0;
            if (this.Ft0MoGh8pT)
            {
                if (this.KG8XeQ7AK0)
                {
                    this.RIrnKWKiGa("index.html", null);
                }
                this.W11X3RrKHj = false;
                this.oeZXWw67JD = false;
            }
            if (this.hsVXhvQLaq)
            {
                this.J1jXFc1oTd.Clear();
                for (int i = 0; i < this.SviXqyoIJN; i++)
                {
                    this.J1jXFc1oTd.Add(new HTMLPageData());
                }
            }
            else
            {
                if (this.SMIX6AgBFA == HTMLExportFormat.MessageHTML)
                {
                    this.W11X3RrKHj = false;
                    this.KG8XeQ7AK0 = true;
                    this.oeZXWw67JD = false;
                    this.WVLXBWVMaO = new MemoryStream();
                    this.KcMXyKpnr4 = w263TxfTVOCeGs55XTA.uOIIEbapShW();
                }
                if ((base.FileName != "") || (base.Stream == null))
                {
                    this.EdkXt1feK4 = Path.GetFileNameWithoutExtension(base.FileName);
                    this.TkKXRMyGk9 = this.EdkXt1feK4;
                    this.jPCXs0OfcM = !string.IsNullOrEmpty(base.FileName) ? Path.GetDirectoryName(base.FileName) : base.FileName;
                }
                else
                {
                    this.EdkXt1feK4 = "html";
                    this.KG8XeQ7AK0 = true;
                    this.oeZXWw67JD = false;
                    if ((this.SMIX6AgBFA == HTMLExportFormat.HTML) && !this.n7sXw5K7Ys)
                    {
                        this.jxRXb1ssVI = false;
                    }
                }
                if (!string.IsNullOrEmpty(this.jPCXs0OfcM))
                {
                    this.jPCXs0OfcM = this.jPCXs0OfcM + Path.DirectorySeparatorChar;
                }
                if (this.celMZ4gxxA)
                {
                    this.jxRXb1ssVI = true;
                    this.yjkXDU5TnM = new HTMLPageData();
                }
                else if (!this.W11X3RrKHj)
                {
                    this.C3tXTwkYGh = this.jPCXs0OfcM;
                }
                else
                {
                    this.qe4XdYfmrI = this.EdkXt1feK4 + ".files" + Path.DirectorySeparatorChar;
                    this.C3tXTwkYGh = this.jPCXs0OfcM + this.qe4XdYfmrI;
                    this.EdkXt1feK4 = this.qe4XdYfmrI + this.EdkXt1feK4;
                    if (!Directory.Exists(this.C3tXTwkYGh))
                    {
                        Directory.CreateDirectory(this.C3tXTwkYGh);
                    }
                }
                this.kh5XCabOcs = this.EdkXt1feK4 + ".nav.html";
                this.Y1sXjuMVdV = this.EdkXt1feK4 + ".outline.html";
                this.cuyXUh7C31 = !string.IsNullOrEmpty(base.Report.ReportInfo.Name) ? base.Report.ReportInfo.Name : Path.GetFileNameWithoutExtension(base.FileName);
                if (this.KG8XeQ7AK0)
                {
                    if (!this.oeZXWw67JD)
                    {
                        Stream stream3;
                        this.BE5XQTGyrs = string.IsNullOrEmpty(base.FileName) ? "index.html" : base.FileName;
                        if (!this.Ft0MoGh8pT)
                        {
                            stream3 = (this.SMIX6AgBFA != HTMLExportFormat.HTML) ? this.WVLXBWVMaO : base.Stream;
                        }
                        else
                        {
                            stream3 = new MemoryStream();
                            this.RIrnKWKiGa(this.BE5XQTGyrs, stream3);
                        }
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream3, string.Format(this.qDWXLGVFYK.PageTemplateTitle, this.cuyXUh7C31));
                        if (this.WspXzxIR0f)
                        {
                            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream3, "<script language=\"javascript\" type=\"text/javascript\"> parent.focus(); parent.print();</script>");
                        }
                        w263TxfTVOCeGs55XTA.U70IEEOthpL(stream3, "</head>\r\n<body bgcolor=\"#FFFFFF\" text=\"#000000\">");
                    }
                    else
                    {
                        this.BE5XQTGyrs = this.jPCXs0OfcM + this.EdkXt1feK4 + ".main.html";
                        if (this.Ft0MoGh8pT)
                        {
                            MemoryStream stream = new MemoryStream();
                            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, string.Format(this.qDWXLGVFYK.PageTemplateTitle, this.cuyXUh7C31));
                            if (this.WspXzxIR0f)
                            {
                                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<script language=\"javascript\" type=\"text/javascript\"> parent.focus(); parent.print();</script>");
                            }
                            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</head>\r\n<body bgcolor=\"#FFFFFF\" text=\"#000000\">");
                            this.RIrnKWKiGa(this.BE5XQTGyrs, stream);
                        }
                        else
                        {
                            using (Stream stream2 = new FileStream(this.BE5XQTGyrs, FileMode.Create))
                            {
                                using (StreamWriter writer = new StreamWriter(stream2))
                                {
                                    writer.Write(string.Format(this.qDWXLGVFYK.PageTemplateTitle, this.cuyXUh7C31));
                                    if (this.WspXzxIR0f)
                                    {
                                        writer.WriteLine("<script language=\"javascript\" type=\"text/javascript\"> parent.focus(); parent.print();</script>");
                                    }
                                    writer.WriteLine("</head>\r\n<body bgcolor=\"#FFFFFF\" text=\"#000000\">");
                                }
                            }
                        }
                    }
                }
            }
            if (!this.KG8XeQ7AK0 && this.UWtX0N0jyP)
            {
                this.qrXXGjFibK = new ManualResetEvent(false);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string TEFnrLrBQS(BorderLine  )
        {
            switch ( .Style)
            {
                case LineStyle.Dash:
                case LineStyle.DashDot:
                case LineStyle.DashDotDot:
                    return "dashed";

                case LineStyle.Dot:
                    return "dotted";

                case LineStyle.Double:
                    return "double";
            }
            return "solid";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tEwnBvv3tD(Stream  , string  )
        {
            StringBuilder builder = new StringBuilder(0x100);
            string str = "=?utf-8?B?" + Convert.ToBase64String(Encoding.UTF8.GetBytes( )) + "?=";
            builder.Append("From: ").AppendLine(str);
            builder.Append("Subject: ").AppendLine(str);
            builder.Append("Date: ").AppendLine(w263TxfTVOCeGs55XTA.KFAIEaa2Hyx(DateTime.Now));
            builder.AppendLine("MIME-Version: 1.0");
            builder.Append("Content-Type: multipart/related; type=\"text/html\"; boundary=\"").Append(this.KcMXyKpnr4).AppendLine("\"");
            builder.AppendLine();
            builder.AppendLine("This is a multi-part message in MIME format.");
            builder.AppendLine();
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , builder.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TTtX8cEhqZ(StringBuilder  , IMwb4VdPQMPdd1XvOR1  )
        {
             .Append("<tr style=\"height: 1px\">");
            for (int i = 0; i < ( .Width - 1); i++)
            {
                 .Append("<td style=\"boder-collapse:separate;border:none;padding:0;\" width=\"").Append(this.V1Qndu68xh(Math.Round((double) ( .I5FCJIribH(i + 1) -  .I5FCJIribH(i))), (double)  .MaxWidth, this.dUuXxT8eGk)).Append("\"/>");
            }
            if ( .Width < 2)
            {
                 .Append("<td/>");
            }
             .AppendLine("</tr>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uKQXALV4If(StringBuilder  , IMwb4VdPQMPdd1XvOR1  , int  )
        {
            if (( .fT4EYtH1cq() - this.AEsXco0ycm) > 0)
            {
                 .Append(this.AmMX2h5Inb( ));
                int num = this.AEsXco0ycm;
                while (true)
                {
                    if (num >=  .fT4EYtH1cq())
                    {
                         .AppendLine(this.apwXVnxd2f());
                        break;
                    }
                    C418fcGle5B61VhHYFl fl =  .fkECuOZTD5(num);
                     .Append(this.pCdXI7FGCq((long) num, (long)  ));
                    this.ABHXgf3Jjf( , fl.Font, fl.TextColor, fl.FillColor, fl.PQBg2HKPXQ5(), fl.sGPg2mRUEF0(), fl.Border, fl.Padding, fl.yffg2FL3MOw(), fl.WordWrap);
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string V1Qndu68xh(double  , double  , HtmlSizeUnits  )
        {
            StringBuilder builder = new StringBuilder(6);
            if (  == HtmlSizeUnits.Pixel)
            {
                builder.Append(this.JXKnQBusgm( ));
            }
            else if (  == HtmlSizeUnits.Percent)
            {
                builder.Append(((int) Math.Round((double) ((  * 100.0) /  ))).ToString()).Append("%");
            }
            else
            {
                builder.Append( .ToString());
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void v2bnEPVKYv(StringBuilder  , int  )
        {
            if (this.AEsXco0ycm < this.QMbM2TWEwD.Count)
            {
                 .Append(this.AmMX2h5Inb( ));
                int num = this.AEsXco0ycm;
                while (true)
                {
                    if (num >= this.QMbM2TWEwD.Count)
                    {
                         .AppendLine(this.apwXVnxd2f());
                        break;
                    }
                     .Append(this.pCdXI7FGCq((long) num, (long)  )).Append(this.QMbM2TWEwD[num]).AppendLine("}");
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void v50nyxooQq(StringBuilder  , Font  )
        {
             .Append(((( .Style & FontStyle.Bold) > FontStyle.Regular) ? "font-weight:bold;" : string.Empty) + ((( .Style & FontStyle.Italic) > FontStyle.Regular) ? "font-style:italic;" : "font-style:normal;"));
            if ((( .Style & FontStyle.Underline) > FontStyle.Regular) && (( .Style & FontStyle.Strikeout) > FontStyle.Regular))
            {
                 .Append("text-decoration:underline|line-through;");
            }
            else if (( .Style & FontStyle.Underline) > FontStyle.Regular)
            {
                 .Append("text-decoration:underline;");
            }
            else if (( .Style & FontStyle.Strikeout) > FontStyle.Regular)
            {
                 .Append("text-decoration:line-through;");
            }
             .Append("font-family:").Append( .Name).Append(";");
             .Append("font-size:").Append(this.JXKnQBusgm(Math.Round((double) (( .Size * 96f) / 72f))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void V84XMOXnZ7(wDMHc0xW08SYJi68VdY  )
        {
            int num = 0;
            using (ReportPage page = base.GetPage( .nmtMpnhMHP))
            {
                IMwb4VdPQMPdd1XvOR1 vor = new IMwb4VdPQMPdd1XvOR1();
                this.NqvXktHjEb(vor);
                vor.OyQjntXh2l(page);
                vor.LAJjiqjpD5();
                StringBuilder builder = new StringBuilder(0x1000);
                this.uKQXALV4If(builder, vor,  .nmtMpnhMHP);
                if (this.KG8XeQ7AK0)
                {
                    this.AEsXco0ycm = vor.fT4EYtH1cq();
                    this.dAtXrqhEvT = vor.Styles;
                }
                this.yDinaVgBBq(builder,  .vAaMYs69QQ,  .oVjMASOEc4);
                builder.Append(this.qDhXopYA5B( .vAaMYs69QQ.ToString()));
                num = this.OIcX5tSgNf(builder, vor,  .vAaMYs69QQ,  .oVjMASOEc4, num);
                this.TTtX8cEhqZ(builder, vor);
                num = this.C6SXnm19Uh(builder, vor,  .nmtMpnhMHP,  .oVjMASOEc4, num);
                this.mjRXXWOOHq(builder);
                this.gXynmdv49W(null, builder,  , vor.MaxWidth, vor.MaxHeight);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool vsXnFaKE7R(ReportComponentBase  ) => 
            (  is TextObject) && (((  as TextObject).Angle == 0) && ((  as TextObject).FontWidthRatio == 1f));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string wDFnGGQPoW(string  , string  , float  , float  , Padding  )
        {
            StringBuilder builder = new StringBuilder(0x30);
            StringBuilder builder2 = new StringBuilder(0x20);
            builder2.Append("display:block;border:0;width:").Append(this.JXKnQBusgm((double) (  * base.Zoom)));
            if ( .Left != 0)
            {
                builder2.Append("padding-left:").Append(this.JXKnQBusgm((double)  .Left));
            }
            if ( .Right != 0)
            {
                builder2.Append("padding-right:").Append(this.JXKnQBusgm((double)  .Right));
            }
            if (  != 0f)
            {
                builder2.Append("margin-top:").Append(this.JXKnQBusgm((double) (  * base.Zoom)));
            }
            builder.Append("<div ").Append(this.iC8nU5dh37(this.xpGnjVlXWo(builder2.ToString()))).Append(">");
            if (!string.IsNullOrEmpty( ))
            {
                builder.Append("<a href=\"" +   + "\">");
            }
            builder.Append( );
            if (!string.IsNullOrEmpty( ))
            {
                builder.Append("</a>");
            }
            builder.Append("</div>");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string WnjnRD1IRu(Font  , Color  , Color  , bool  , HorzAlign  , Border  , bool  )
        {
            StringBuilder builder = new StringBuilder(0x200);
            if (  != null)
            {
                if (base.Zoom != 1f)
                {
                    this.v50nyxooQq(builder, new Font( .FontFamily,  .Size * base.Zoom,  .Style,  .Unit,  .GdiCharSet,  .GdiVerticalFont));
                }
                else
                {
                    this.v50nyxooQq(builder,  );
                }
            }
            builder.Append("text-align:");
            if (  == HorzAlign.Left)
            {
                builder.Append(  ? "right" : "left");
            }
            else if (  == HorzAlign.Right)
            {
                builder.Append(  ? "left" : "right");
            }
            else if (  == HorzAlign.Center)
            {
                builder.Append("center");
            }
            else
            {
                builder.Append("justify");
            }
            builder.Append(";");
            if ( )
            {
                builder.Append("word-wrap:break-word;");
            }
            string[] strArray = new string[] { "position:absolute;overflow:hidden;color:", w263TxfTVOCeGs55XTA.iaXIE1yRMo4( ), ";background-color:" };
            strArray[3] = (  == Color.Transparent) ? "transparent" : w263TxfTVOCeGs55XTA.iaXIE1yRMo4( );
            strArray[4] = ";";
            strArray[5] =   ? "direction:rtl;" : string.Empty;
            builder.Append(string.Join(string.Empty, strArray));
            Border border =  ;
            BorderLine leftLine = border.LeftLine;
            leftLine.Width *= base.Zoom;
            if ((border.LeftLine.Width > 0f) && (border.LeftLine.Width < 1f))
            {
                border.LeftLine.Width = 1f;
            }
            BorderLine rightLine = border.RightLine;
            rightLine.Width *= base.Zoom;
            if ((border.RightLine.Width > 0f) && (border.RightLine.Width < 1f))
            {
                border.RightLine.Width = 1f;
            }
            BorderLine topLine = border.TopLine;
            topLine.Width *= base.Zoom;
            if ((border.TopLine.Width > 0f) && (border.TopLine.Width < 1f))
            {
                border.TopLine.Width = 1f;
            }
            BorderLine bottomLine = border.BottomLine;
            bottomLine.Width *= base.Zoom;
            if ((border.BottomLine.Width > 0f) && (border.BottomLine.Width < 1f))
            {
                border.BottomLine.Width = 1f;
            }
            this.K63nJWyOd5(builder, border);
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string x23nWG6s6o(ReportComponentBase  , out float  , out float  )
        {
            string str = string.Empty;
              = 0f;
              = 0f;
            if ((  != null) && this.jxRXb1ssVI)
            {
                MemoryStream stream = new MemoryStream();
                System.Drawing.Imaging.ImageFormat bmp = System.Drawing.Imaging.ImageFormat.Bmp;
                if (this.NG9X9vdw6C == FastReport.Export.Html.ImageFormat.Png)
                {
                    bmp = System.Drawing.Imaging.ImageFormat.Png;
                }
                else if (this.NG9X9vdw6C == FastReport.Export.Html.ImageFormat.Jpeg)
                {
                    bmp = System.Drawing.Imaging.ImageFormat.Jpeg;
                }
                else if (this.NG9X9vdw6C == FastReport.Export.Html.ImageFormat.Gif)
                {
                    bmp = System.Drawing.Imaging.ImageFormat.Gif;
                }
                  = ( .Width == 0f) ?  .Border.LeftLine.Width :  .Width;
                  = ( .Height == 0f) ?  .Border.TopLine.Width :  .Height;
                if (((Math.Abs( ) * base.Zoom) < 1f) && (base.Zoom > 0f))
                {
                      = 1f / base.Zoom;
                }
                if (((Math.Abs( ) * base.Zoom) < 1f) && (base.Zoom > 0f))
                {
                      = 1f / base.Zoom;
                }
                using (Image image = new Bitmap((int) Math.Abs((float) (  * base.Zoom)), (int) Math.Abs((float) (  * base.Zoom))))
                {
                    using (Graphics graphics = Graphics.FromImage(image))
                    {
                        if (  is TextObjectBase)
                        {
                            graphics.Clear(Color.White);
                        }
                        float num = (  > 0f) ?  .AbsLeft : ( .AbsLeft +  );
                        float num2 = (  > 0f) ?  .AbsTop : ( .AbsTop +  );
                        float num3 = 0f;
                        float num4 = 0f;
                        graphics.TranslateTransform((-num - num3) * base.Zoom, (-num2 - num4) * base.Zoom);
                        BorderLines lines =  .Border.Lines;
                         .Border.Lines = BorderLines.None;
                         .Draw(new FRPaintEventArgs(graphics, base.Zoom, base.Zoom, base.Report.GraphicCache));
                         .Border.Lines = lines;
                    }
                    if (ReferenceEquals(bmp, System.Drawing.Imaging.ImageFormat.Jpeg))
                    {
                        w263TxfTVOCeGs55XTA.TD4IE01O0rT(image, stream, 0x5f);
                    }
                    else
                    {
                        image.Save(stream, bmp);
                    }
                }
                stream.Position = 0L;
                str = this.R9DXYVRIP3(0, 0, 0, Crypter.ComputeHash(stream), true, null, stream);
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int xpGnjVlXWo(string  )
        {
            int index = this.QMbM2TWEwD.IndexOf( );
            if (index == -1)
            {
                index = this.QMbM2TWEwD.Count;
                this.QMbM2TWEwD.Add( );
            }
            return index;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yDinaVgBBq(StringBuilder  , int  , int  )
        {
            if (this.hsVXhvQLaq)
            {
                this.J1jXFc1oTd[ ].CSSText =  .ToString();
                this.J1jXFc1oTd[ ].PageNumber =  ;
                  = new StringBuilder(0x1000);
            }
            if (!this.hsVXhvQLaq && !this.KG8XeQ7AK0)
            {
                 .AppendLine("</head>\r\n<body bgcolor=\"#FFFFFF\" text=\"#000000\">");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void yS0XSGE2uM(bool value)
        {
            this.hsVXhvQLaq = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zknneiocJe(StringBuilder  , ReportComponentBase  , string  )
        {
            if (this.jxRXb1ssVI)
            {
                float num2;
                float num3;
                int num = this.fK8nCTZ5U7( );
                string str = this.iC8nU5dh37(num);
                string text = string.Empty;
                if (this.vsXnFaKE7R( ))
                {
                    text = (  as TextObject).Text;
                    (  as TextObject).Text = string.Empty;
                }
                string str3 = this.x23nWG6s6o( , out num2, out num3);
                if (this.vsXnFaKE7R( ))
                {
                    (  as TextObject).Text = text;
                }
                string[] strArray = new string[] { " background: url('", str3, "') no-repeat;" };
                string str4 = string.Join(string.Empty, strArray);
                if (string.IsNullOrEmpty( ))
                {
                      = "&nbsp;";
                }
                float num4 = (num2 > 0f) ?  .AbsLeft : ( .AbsLeft + ((float) Math.Truncate((double) num2)));
                this.KZan92p474( , num4, (num3 > 0f) ? (this.HGpMIq8qmr +  .AbsTop) : ((this.HGpMIq8qmr +  .AbsTop) + ((float) Math.Truncate((double) num3))), (float) Math.Abs(Math.Truncate((double) num2)), (float) Math.Abs(Math.Truncate((double) num3)),  , str, str4);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zwxnP2o6tI(Stream  )
        {
            bool hsVXhvQLaq = this.hsVXhvQLaq;
        }

        public bool Layers
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VbIXOI9AB7;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VbIXOI9AB7 = value;
        }

        public string StylePrefix
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.n0MXmvw16C;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.n0MXmvw16C = value;
        }

        public string WebImagePrefix
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JAkXKN9Gt6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JAkXKN9Gt6 = value;
        }

        public string WebImageSuffix
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.oCWXa03tRM;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.oCWXa03tRM = value;
        }

        public int Count =>
            this.SviXqyoIJN;

        public List<HTMLPageData> PreparedPages =>
            this.J1jXFc1oTd;

        public bool Print
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WspXzxIR0f;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WspXzxIR0f = value;
        }

        public bool Preview
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.celMZ4gxxA;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.celMZ4gxxA = value;
        }

        public bool PageBreaks
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Mw3XJTbc1A;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Mw3XJTbc1A = value;
        }

        public HTMLExportFormat Format
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.SMIX6AgBFA;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.SMIX6AgBFA = value;
        }

        public HtmlSizeUnits WidthUnits
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dUuXxT8eGk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dUuXxT8eGk = value;
        }

        public HtmlSizeUnits HeightUnits
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rrTXfdTm5Z;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.rrTXfdTm5Z = value;
        }

        public bool Pictures
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jxRXb1ssVI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jxRXb1ssVI = value;
        }

        public bool EmbedPictures
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.n7sXw5K7Ys;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.n7sXw5K7Ys = value;
        }

        public bool SinglePage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KG8XeQ7AK0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KG8XeQ7AK0 = value;
        }

        public bool Navigator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.oeZXWw67JD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.oeZXWw67JD = value;
        }

        public bool SubFolder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.W11X3RrKHj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.W11X3RrKHj = value;
        }

        public bool Wysiwyg
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ffhXvBW24K;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ffhXvBW24K = value;
        }

        public FastReport.Export.Html.ImageFormat ImageFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NG9X9vdw6C;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NG9X9vdw6C = value;
        }

        public HTMLPageData PrintPageData =>
            this.yjkXDU5TnM;

        public List<Stream> GeneratedStreams =>
            this.id8MV7XSPD;

        public bool SaveStreams
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Ft0MoGh8pT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Ft0MoGh8pT = value;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct wDMHc0xW08SYJi68VdY
        {
            public int nmtMpnhMHP;
            public int vAaMYs69QQ;
            public int oVjMASOEc4;
            public Stream GZYMlunQaY;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct YmtXCQxGJCUq4b5KZil
        {
            public string BU3MkeEChj;
            public MemoryStream YUmM8VTkTJ;
        }
    }
}

