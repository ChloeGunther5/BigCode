namespace FastReport.Export.Text
{
    using CMdOsNAH0iithXYlDHs;
    using eDkmJ2AqoIBHL9kXQ1o;
    using FastReport;
    using FastReport.Export;
    using FastReport.Table;
    using FastReport.Utils;
    using jvXZJ5Wbtb2R7QsJ0kk;
    using OPY2nPJf5U9Ht5vxIXu;
    using OtXNUS6Bm2E8Gonbpyf;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;
    using SZWkQRAPI5ytg7sENgd;

    public class TextExport : ExportBase
    {
        private byte[] w5kInGu7TEt = new byte[] { 0xef, 0xbb, 0xbf };
        private string[] z90In358LKT = new string[] { "|-+++++++++", "│─┌┐┘└├┤┬┴┼" };
        private bool VUIInWmnLQn = true;
        private MyRes cyrIneCBDCZ;
        private bool xvxInbRmYFD = true;
        private bool tGoInw2vT2d = false;
        private bool uDoInhpVEM9 = false;
        private int VhIInFYlLil;
        private int l5UInDQtRqy;
        private StringBuilder tXJInqYwkwa;
        private float KRpInKPZvwd = 1f;
        private float W3rInaD4dds = 1f;
        private System.Text.Encoding gRBInm7pYhJ = System.Text.Encoding.UTF8;
        private bool AMWIn01ByTy = false;
        private bool emMInP221q7 = false;
        private int ljwInHhZOQ1;
        private int x2HInxYrIBE;
        private bool v3SInfaeXTB;
        private bool HGmInQhJUfG = false;
        private string frXInd7sgyu;
        private List<TextExportPrinterType> LGLIn6H599s = new List<TextExportPrinterType>();
        private int SuTInBCaVZo;
        private bool mB0InyUmPXK;
        private string xUPInuxqqSl;
        private int EFyInrE83Ic;
        private bool piSIncVJmW2 = true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TextExport()
        {
            TextExportPrinterType item = new TextExportPrinterType {
                Name = "Epson ESC/P2"
            };
            this.LGLIn6H599s.Add(item);
            TextExportPrinterCommand command = new TextExportPrinterCommand {
                Name = "Reset",
                SequenceOn = { 
                    0x1b,
                    0x40
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Normal",
                SequenceOn = { 
                    0x1b,
                    120,
                    0
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Pica",
                SequenceOn = { 
                    0x1b,
                    120,
                    1,
                    0x6b,
                    0
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Elite",
                SequenceOn = { 
                    0x1b,
                    120,
                    1,
                    0x6b
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Condenced",
                SequenceOn = { 15 },
                SequenceOff = { 0x12 }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Bold",
                SequenceOn = { 
                    0x1b,
                    0x47
                },
                SequenceOff = { 
                    0x1b,
                    0x48
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Italic",
                SequenceOn = { 
                    0x1b,
                    0x34
                },
                SequenceOff = { 
                    0x1b,
                    0x35
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Wide",
                SequenceOn = { 
                    0x1b,
                    0x57,
                    1
                },
                SequenceOff = { 
                    0x1b,
                    0x57,
                    0
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "12cpi",
                SequenceOn = { 
                    0x1b,
                    0x4d
                },
                SequenceOff = { 
                    0x1b,
                    80
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Linefeed 1/8\"",
                SequenceOn = { 
                    0x1b,
                    0x30
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Linefeed 7/72\"",
                SequenceOn = { 
                    0x1b,
                    0x31
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Linefeed 1/6\"",
                SequenceOn = { 
                    0x1b,
                    50
                }
            };
            item.Commands.Add(command);
            item = new TextExportPrinterType {
                Name = "HP PCL"
            };
            this.LGLIn6H599s.Add(item);
            command = new TextExportPrinterCommand {
                Name = "Reset",
                SequenceOn = { 
                    0x1b,
                    0x45
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Landscape",
                SequenceOn = { 
                    0x1b,
                    0x26,
                    0x6c,
                    0x31,
                    0x4f
                },
                SequenceOff = { 
                    0x1b,
                    0x26,
                    0x6c,
                    0x30,
                    0x4f
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Italic",
                SequenceOn = { 
                    0x1b,
                    40,
                    0x73,
                    0x31,
                    0x53
                },
                SequenceOff = { 
                    0x1b,
                    40,
                    0x73,
                    0x30,
                    0x53
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Bold",
                SequenceOn = { 
                    0x1b,
                    40,
                    0x73,
                    0x33,
                    0x42
                },
                SequenceOff = { 
                    0x1b,
                    40,
                    0x73,
                    0x30,
                    0x42
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Draft EconoMode",
                SequenceOn = { 
                    0x1b,
                    40,
                    0x73,
                    0x31,
                    0x51
                },
                SequenceOff = { 
                    0x1b,
                    40,
                    0x73,
                    50,
                    0x51
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Condenced",
                SequenceOn = { 
                    0x1b,
                    40,
                    0x73,
                    0x31,
                    50,
                    0x48,
                    0x26,
                    0x6c,
                    0x38,
                    0x44
                },
                SequenceOff = { 
                    0x1b,
                    40,
                    0x73,
                    0x31,
                    0x30,
                    0x48
                }
            };
            item.Commands.Add(command);
            item = new TextExportPrinterType {
                Name = "Canon/IBM"
            };
            this.LGLIn6H599s.Add(item);
            command = new TextExportPrinterCommand {
                Name = "Reset",
                SequenceOn = { 
                    0x1b,
                    0x40
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Normal",
                SequenceOn = { 
                    0x1b,
                    120,
                    0
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Pica",
                SequenceOn = { 
                    0x1b,
                    0x30,
                    0x49
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Elite",
                SequenceOn = { 
                    0x1b,
                    0x38,
                    0x49
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Condenced",
                SequenceOn = { 15 },
                SequenceOff = { 0x12 }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Bold",
                SequenceOn = { 
                    0x1b,
                    0x47
                },
                SequenceOff = { 
                    0x1b,
                    0x48
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "Italic",
                SequenceOn = { 
                    0x1b,
                    0x34
                },
                SequenceOff = { 
                    0x1b,
                    0x35
                }
            };
            item.Commands.Add(command);
            command = new TextExportPrinterCommand {
                Name = "12cpi",
                SequenceOn = { 
                    0x1b,
                    0x4d
                },
                SequenceOff = { 
                    0x1b,
                    80
                }
            };
            item.Commands.Add(command);
            this.SuTInBCaVZo = 0;
            this.EFyInrE83Ic = 1;
            base.OpenAfterExport = false;
            this.mB0InyUmPXK = false;
            this.cyrIneCBDCZ = new MyRes("Export,Misc");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder aArIni9ofNm(char  , string  , int  )
        {
              = (  > 0) ?   : 0;
            StringBuilder builder = new StringBuilder( );
            if ( .Length <  )
            {
                builder.Append(new string( ,   -  .Length)).Append( );
            }
            else
            {
                builder.Append( );
            }
            return builder;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder c5QIn8wsnW0(string  , HorzAlign  , int  ) => 
            (  != HorzAlign.Right) ? ((  != HorzAlign.Center) ? this.QEnIn5M5FXG( ,   - 1) : this.S24InXyDDp3( ,   - 1)) : this.uplInME8Ekp( ,   - 1);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder e3gInn7W9N9(char  , string  , int  )
        {
              = (  > 0) ?   : 0;
            StringBuilder builder = new StringBuilder( );
            return (( .Length >=  ) ? builder.Append( ) : builder.Append( ).Append(new string( ,   -  .Length)));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool EQSInkQesvD(char  ) => 
            (  != ' ') && (this.frXInd7sgyu.IndexOf( ) != -1);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EvdIn7UOmfQ()
        {
            this.tXJInqYwkwa = new StringBuilder(this.VhIInFYlLil * this.l5UInDQtRqy);
            this.tXJInqYwkwa.Append(' ', this.VhIInFYlLil * this.l5UInDQtRqy);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            using (ReportPage page = base.GetPage(pageNo))
            {
                this.MtyInvWOvf3(page);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            if ((this.SuTInBCaVZo >= 0) && (this.SuTInBCaVZo < this.LGLIn6H599s.Count))
            {
                foreach (TextExportPrinterCommand command in this.LGLIn6H599s[this.SuTInBCaVZo].Commands)
                {
                    if (command.Active)
                    {
                        foreach (byte num in command.SequenceOff)
                        {
                            base.Stream.WriteByte(num);
                        }
                    }
                }
            }
            if (this.mB0InyUmPXK)
            {
                TextExportPrint.PrintStream(this.PrinterName, (base.Report.ReportInfo.Name.Length == 0) ? "FastReport .NET Text export" : base.Report.ReportInfo.Name, this.Copies, base.Stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("TxtFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool gVyInLa8A8m() => 
            this.v3SInfaeXTB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ie3In4QiEU3(LineObject  )
        {
            if (( .Width == 0f) || ( .Height == 0f))
            {
                int num = this.xvxInbRmYFD ? 1 : 0;
                int num2 = ((int) Math.Round((double) (( .AbsLeft * this.KRpInKPZvwd) * 0.1015f))) + num;
                int num3 = ((int) Math.Round((double) (( .AbsTop * 0.06f) * this.W3rInaD4dds))) + num;
                int num6 = (((int) Math.Floor((double) ((( .AbsTop +  .Height) * this.W3rInaD4dds) * 0.06f))) + num) - num3;
                int num7 = (((int) Math.Floor((double) ((( .AbsLeft +  .Width) * this.KRpInKPZvwd) * 0.1015f))) + num) - num2;
                if ( .Width == 0f)
                {
                    for (int i = 0; i < num6; i++)
                    {
                        this.l8xInlHFkXE(num2, num3 + i, this.frXInd7sgyu[0]);
                    }
                }
                else if ( .Height == 0f)
                {
                    for (int i = 0; i < num7; i++)
                    {
                        this.l8xInlHFkXE(num2 + i, num3, this.frXInd7sgyu[1]);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private char krkInAqNppG(int  , int  ) => 
            ((  >= this.VhIInFYlLil) || ((  >= this.l5UInDQtRqy) || ((  < 0) || (  < 0)))) ? ' ' : this.tXJInqYwkwa[(this.VhIInFYlLil *  ) +  ];

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void l8xInlHFkXE(int  , int  , char  )
        {
            if ((  >= this.VhIInFYlLil) || ((  >= this.l5UInDQtRqy) || ((  < 0) || (  < 0))))
            {
                if (  != ' ')
                {
                    this.v3SInfaeXTB = false;
                }
            }
            else if (  != ' ')
            {
                char ch = this.tXJInqYwkwa[(this.VhIInFYlLil *  ) +  ];
                if ((ch != ' ') && (!this.xvxInbRmYFD || (!this.EQSInkQesvD(ch) || !this.EQSInkQesvD( ))))
                {
                    this.v3SInfaeXTB = false;
                }
                this.tXJInqYwkwa[(this.VhIInFYlLil *  ) +  ] =  ;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string MtyInvWOvf3(ReportPage  )
        {
            if (this.xvxInbRmYFD)
            {
                this.frXInd7sgyu = this.tGoInw2vT2d ? this.z90In358LKT[0] : this.z90In358LKT[1];
            }
            this.ljwInHhZOQ1 = this.x2HInxYrIBE = 0;
            this.v3SInfaeXTB = true;
            this.VhIInFYlLil = (int) Math.Floor((double) ((( .PaperWidth * 4.8f) * 0.1015f) * this.KRpInKPZvwd));
            this.l5UInDQtRqy = (int) Math.Floor((double) ((( .PaperHeight * 3.6f) * 0.06f) * this.W3rInaD4dds));
            this.EvdIn7UOmfQ();
            foreach (Base base2 in  .AllObjects)
            {
                if (!(base2 is ReportComponentBase))
                {
                    continue;
                }
                ReportComponentBase base3 = base2 as ReportComponentBase;
                if ((!this.AMWIn01ByTy || ((base3.Parent != null) && (base3.Parent is DataBand))) && !(base3 is TableCell))
                {
                    if (base3 is TableBase)
                    {
                        TableBase base4 = base3 as TableBase;
                        using (TextObject obj2 = new TextObject())
                        {
                            obj2.Border = base4.Border;
                            obj2.Fill = base4.Fill;
                            obj2.FillColor = base4.FillColor;
                            obj2.Left = base4.AbsLeft;
                            obj2.Top = base4.AbsTop;
                            float num = 0f;
                            int num2 = 0;
                            while (true)
                            {
                                if (num2 >= base4.ColumnCount)
                                {
                                    obj2.Width = (num < base4.Width) ? num : base4.Width;
                                    obj2.Height = base4.Height;
                                    this.qxGIn154EOn(obj2);
                                    break;
                                }
                                num += base4[num2, 0].Width;
                                num2++;
                            }
                        }
                        float num3 = 0f;
                        int num4 = 0;
                        while (num4 < base4.RowCount)
                        {
                            float num5 = 0f;
                            int num6 = 0;
                            while (true)
                            {
                                if (num6 >= base4.ColumnCount)
                                {
                                    num3 += base4.Rows[num4].Height;
                                    num4++;
                                    break;
                                }
                                if (!base4.N9128DmGeAF(base4[num6, num4]))
                                {
                                    TableCell cell = base4[num6, num4];
                                    cell.Left = num5;
                                    cell.Top = num3;
                                    this.qxGIn154EOn(cell);
                                }
                                num5 += base4.Columns[num6].Width;
                                num6++;
                            }
                        }
                    }
                    else if (base3 is TextObject)
                    {
                        this.qxGIn154EOn(base3 as TextObject);
                    }
                    else if ((base3 is LineObject) && this.xvxInbRmYFD)
                    {
                        this.ie3In4QiEU3(base3 as LineObject);
                    }
                    if (this.HGmInQhJUfG && !this.v3SInfaeXTB)
                    {
                        break;
                    }
                }
            }
            StringBuilder builder = new StringBuilder(this.l5UInDQtRqy * this.VhIInFYlLil);
            int num7 = 0;
            while (num7 < this.l5UInDQtRqy)
            {
                bool flag = true;
                StringBuilder builder2 = new StringBuilder(this.VhIInFYlLil);
                int num8 = 0;
                while (true)
                {
                    if (num8 >= this.VhIInFYlLil)
                    {
                        if (!flag || this.uDoInhpVEM9)
                        {
                            string str = builder2.ToString().TrimEnd(new char[] { ' ' });
                            builder.AppendLine(str);
                            if (str.Length > this.ljwInHhZOQ1)
                            {
                                this.ljwInHhZOQ1 = str.Length;
                            }
                            this.x2HInxYrIBE++;
                        }
                        num7++;
                        break;
                    }
                    char ch = this.krkInAqNppG(num8, num7);
                    if (this.xvxInbRmYFD && ((ch == ' ') || this.EQSInkQesvD(ch)))
                    {
                        bool flag2 = this.krkInAqNppG(num8, num7 - 1) == this.frXInd7sgyu[0];
                        bool flag3 = this.krkInAqNppG(num8, num7 + 1) == this.frXInd7sgyu[0];
                        bool flag4 = this.krkInAqNppG(num8 - 1, num7) == this.frXInd7sgyu[1];
                        bool flag5 = this.krkInAqNppG(num8 + 1, num7) == this.frXInd7sgyu[1];
                        if (flag3 && (flag5 && (!flag4 && !flag2)))
                        {
                            ch = this.frXInd7sgyu[2];
                        }
                        else if (flag3 && (!flag5 && (flag4 && !flag2)))
                        {
                            ch = this.frXInd7sgyu[3];
                        }
                        else if (!flag3 && (!flag5 && (flag4 && flag2)))
                        {
                            ch = this.frXInd7sgyu[4];
                        }
                        else if (!flag3 && (flag5 && (!flag4 && flag2)))
                        {
                            ch = this.frXInd7sgyu[5];
                        }
                        else if (flag3 && (flag5 && (!flag4 && flag2)))
                        {
                            ch = this.frXInd7sgyu[6];
                        }
                        else if (flag3 && (!flag5 && (flag4 && flag2)))
                        {
                            ch = this.frXInd7sgyu[7];
                        }
                        else if (flag3 && (flag5 && (flag4 && !flag2)))
                        {
                            ch = this.frXInd7sgyu[8];
                        }
                        else if (!flag3 && (flag5 && (flag4 && flag2)))
                        {
                            ch = this.frXInd7sgyu[9];
                        }
                        else if (flag2 && (flag3 && (flag4 && flag5)))
                        {
                            ch = this.frXInd7sgyu[10];
                        }
                        else if (flag2 && (flag3 && (!flag4 && !flag5)))
                        {
                            ch = this.frXInd7sgyu[0];
                        }
                        else if (!flag2 && (!flag3 && (flag4 && flag5)))
                        {
                            ch = this.frXInd7sgyu[1];
                        }
                    }
                    builder2.Append(ch);
                    if ((ch != ' ') && (!this.xvxInbRmYFD || (ch != this.frXInd7sgyu[0])))
                    {
                        flag = false;
                    }
                    num8++;
                }
            }
            if (this.VUIInWmnLQn)
            {
                builder.AppendLine("\f");
            }
            if (this.emMInP221q7)
            {
                return builder.ToString();
            }
            byte[] bytes = this.gRBInm7pYhJ.GetBytes(builder.ToString());
            base.Stream.Write(bytes, 0, bytes.Length);
            return string.Empty;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void NSFInNly00x(nqkyEh6e4R7g0DgGR3R  )
        {
            bool flag = this.emMInP221q7;
            this.HGmInQhJUfG = true;
            this.emMInP221q7 = true;
            float kRpInKPZvwd = 0.1f;
            float num2 = 0.1f;
            int index = 0;
            while (true)
            {
                if ((index >= base.Report.PreparedPages.Count) || ((  != null) &&  .apZ2XG3Ifyb()))
                {
                    break;
                }
                ReportPage page = base.Report.PreparedPages.GetPage(index);
                this.MtyInvWOvf3(page);
                int num4 = 10;
                while (true)
                {
                    if ((!this.v3SInfaeXTB && (--num4 > 0)) && ((  == null) || ! .apZ2XG3Ifyb()))
                    {
                        int num5 = 10;
                        float scaleX = this.ScaleX;
                        while (true)
                        {
                            if (this.v3SInfaeXTB || ((--num5 <= 0) || ((  != null) &&  .apZ2XG3Ifyb())))
                            {
                                num5 = 10;
                                while (true)
                                {
                                    if ((this.v3SInfaeXTB || (--num5 <= 0)) || ((  != null) &&  .apZ2XG3Ifyb()))
                                    {
                                        if (this.v3SInfaeXTB && (num5 < 10))
                                        {
                                            num5 = 10;
                                            this.KRpInKPZvwd = scaleX;
                                            this.MtyInvWOvf3(page);
                                            while ((!this.v3SInfaeXTB && (--num5 > 0)) && ((  == null) || ! .apZ2XG3Ifyb()))
                                            {
                                                this.KRpInKPZvwd += 0.1f;
                                                this.MtyInvWOvf3(page);
                                                Application.DoEvents();
                                            }
                                        }
                                        break;
                                    }
                                    this.W3rInaD4dds += 0.1f;
                                    this.MtyInvWOvf3(page);
                                    Application.DoEvents();
                                }
                                break;
                            }
                            this.KRpInKPZvwd += 0.1f;
                            this.MtyInvWOvf3(page);
                            Application.DoEvents();
                        }
                        continue;
                    }
                    if (this.v3SInfaeXTB && this.xvxInbRmYFD)
                    {
                        int num7 = 10;
                        float num8 = this.W3rInaD4dds;
                        while (true)
                        {
                            if (this.v3SInfaeXTB && ((--num7 > 0) && ((  == null) || ! .apZ2XG3Ifyb())))
                            {
                                num8 = this.W3rInaD4dds;
                                this.W3rInaD4dds -= 0.01f;
                                if (this.W3rInaD4dds >= num2)
                                {
                                    this.MtyInvWOvf3(page);
                                    Application.DoEvents();
                                    continue;
                                }
                            }
                            this.W3rInaD4dds = num8;
                            this.v3SInfaeXTB = true;
                            num7 = 10;
                            float kRpInKPZvwd = this.KRpInKPZvwd;
                            while (true)
                            {
                                if (this.v3SInfaeXTB && ((--num7 > 0) && ((  == null) || ! .apZ2XG3Ifyb())))
                                {
                                    kRpInKPZvwd = this.KRpInKPZvwd;
                                    this.KRpInKPZvwd -= 0.01f;
                                    if (this.KRpInKPZvwd >= kRpInKPZvwd)
                                    {
                                        this.MtyInvWOvf3(page);
                                        Application.DoEvents();
                                        continue;
                                    }
                                }
                                this.KRpInKPZvwd = kRpInKPZvwd;
                                this.v3SInfaeXTB = true;
                                break;
                            }
                            break;
                        }
                    }
                    kRpInKPZvwd = this.KRpInKPZvwd;
                    num2 = this.W3rInaD4dds;
                    if (num4 == 0)
                    {
                        break;
                    }
                    else
                    {
                        index++;
                    }
                    break;
                }
            }
            this.HGmInQhJUfG = false;
            this.emMInP221q7 = flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder QEnIn5M5FXG(string  , int  ) => 
            this.e3gInn7W9N9(' ',  ,  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qxGIn154EOn(TextObject  )
        {
            int num = 0;
            int num2 = this.xvxInbRmYFD ? 1 : 0;
            int num3 = ((int) (( .AbsLeft * this.KRpInKPZvwd) * 0.1015f)) + num2;
            int num4 = ((int) (( .AbsTop * 0.06f) * this.W3rInaD4dds)) + num2;
            int num7 = (((int) Math.Floor((double) ((( .AbsTop +  .Height) * this.W3rInaD4dds) * 0.06f))) + num2) - num4;
            int num8 = (((int) Math.Floor((double) ((( .AbsLeft +  .Width) * this.KRpInKPZvwd) * 0.1015f))) + num2) - num3;
            List<string> list = this.RkUInOYpZao( );
            if ( .VertAlign == VertAlign.Bottom)
            {
                num = num7 - list.Count;
            }
            else if ( .VertAlign == VertAlign.Center)
            {
                num = (num7 - list.Count) / 2;
            }
            for (int i = 0; i < list.Count; i++)
            {
                string str = this.c5QIn8wsnW0(list[i],  .HorzAlign, num8).ToString();
                this.RQAInSWqYQH(num3, (num4 + i) + num, str);
                if (this.HGmInQhJUfG && !this.v3SInfaeXTB)
                {
                    return;
                }
            }
            if (this.xvxInbRmYFD)
            {
                if (( .Border.Lines & BorderLines.Left) > BorderLines.None)
                {
                    for (int j = 0; j < num7; j++)
                    {
                        this.l8xInlHFkXE(num3 - 1, num4 + j, this.frXInd7sgyu[0]);
                    }
                }
                if (( .Border.Lines & BorderLines.Right) > BorderLines.None)
                {
                    for (int j = 0; j < num7; j++)
                    {
                        this.l8xInlHFkXE((num3 + num8) - 1, num4 + j, this.frXInd7sgyu[0]);
                    }
                }
                if (( .Border.Lines & BorderLines.Top) > BorderLines.None)
                {
                    for (int j = 0; j < num8; j++)
                    {
                        this.l8xInlHFkXE(num3 + j, num4 - 1, this.frXInd7sgyu[1]);
                    }
                }
                if (( .Border.Lines & BorderLines.Bottom) > BorderLines.None)
                {
                    for (int j = 0; j < num8; j++)
                    {
                        this.l8xInlHFkXE(num3 + j, (num4 + num7) - 1, this.frXInd7sgyu[1]);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<string> RkUInOYpZao(TextObject  )
        {
            float num = 96f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X());
            List<string> list = new List<string>();
            LbnWiWAdQpt6TdTApct apct = new LbnWiWAdQpt6TdTApct();
            using (Bitmap bitmap = new Bitmap(1, 1))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    using (Font font = new Font( .Font.Name,  .Font.Size * num,  .Font.Style))
                    {
                        int height = font.Height;
                        int num5 = font.Height / 4;
                        apct.lZo29RtDVMs( .Text, graphics, font,  .Width -  .Padding.Horizontal,  .Height -  .Padding.Vertical,  .HorzAlign,  .LineHeight,  .ForceJustify,  .RightToLeft,  .WordWrap,  .Trimming);
                        float num4 = 0f;
                        StringBuilder builder = new StringBuilder(0x100);
                        foreach (HQ1pYlA6f9tswgLsWVC swvc in apct.jhh29jIyF6I())
                        {
                            foreach (pY2SJNAAsjmeIPdQYqM qm in swvc.N7K29biPB52())
                            {
                                if (!qm.xJA290GjDmr)
                                {
                                    break;
                                }
                                float num3 = qm.L0o29KXAy72 + 1f;
                                if (num4 == 0f)
                                {
                                    num4 = num3;
                                }
                                if (num3 != num4)
                                {
                                    list.Add(builder.ToString());
                                    builder.Length = 0;
                                    num4 = num3;
                                }
                                builder.Append(qm.pli29DNN7Ye).Append(' ');
                            }
                        }
                        list.Add(builder.ToString());
                    }
                }
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RQAInSWqYQH(int  , int  , string  )
        {
            for (int i = 0; i <  .Length; i++)
            {
                this.l8xInlHFkXE(  + i,  ,  [i]);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder S24InXyDDp3(string  , int  )
        {
            if (  <  .Length)
            {
                  =  .Length;
            }
            StringBuilder builder = new StringBuilder( );
            if ( .Length >=  )
            {
                builder.Append( );
            }
            else
            {
                builder.Append(new string(' ', (  / 2) - ( .Length / 2))).Append( );
                builder.Append(new string(' ',   - builder.Length));
            }
            return builder;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (aTHsOiWjtphUl0sXfCq cq = new aTHsOiWjtphUl0sXfCq())
            {
                cq.Init(this);
                return (cq.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            if (this.piSIncVJmW2)
            {
                this.NSFInNly00x(null);
            }
            if ((this.SuTInBCaVZo >= 0) && (this.SuTInBCaVZo < this.LGLIn6H599s.Count))
            {
                foreach (TextExportPrinterCommand command in this.LGLIn6H599s[this.SuTInBCaVZo].Commands)
                {
                    if (command.Active)
                    {
                        foreach (byte num in command.SequenceOn)
                        {
                            base.Stream.WriteByte(num);
                        }
                    }
                }
            }
            if (ReferenceEquals(this.Encoding, System.Text.Encoding.UTF8))
            {
                base.Stream.Write(this.w5kInGu7TEt, 0, 3);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool UJMInsVSZ1c() => 
            this.HGmInQhJUfG;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder uplInME8Ekp(string  , int  ) => 
            this.aArIni9ofNm(' ',  ,  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void vAMIntPgwB0(bool value)
        {
            this.HGmInQhJUfG = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void W41InUWw7LS(bool value)
        {
            this.emMInP221q7 = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool YDxInE257pQ() => 
            this.emMInP221q7;

        public bool AvoidDataLoss
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.piSIncVJmW2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.piSIncVJmW2 = value;
        }

        public int Copies
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EFyInrE83Ic;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EFyInrE83Ic = value;
        }

        public string PrinterName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xUPInuxqqSl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xUPInuxqqSl = value;
        }

        public bool PrintAfterExport
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mB0InyUmPXK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mB0InyUmPXK = value;
        }

        public int PrinterType
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.SuTInBCaVZo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.SuTInBCaVZo = value;
        }

        public List<TextExportPrinterType> PrinterTypes
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.LGLIn6H599s;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.LGLIn6H599s = value;
        }

        public float ScaleX
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KRpInKPZvwd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KRpInKPZvwd = value;
        }

        public float ScaleY
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.W3rInaD4dds;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.W3rInaD4dds = value;
        }

        public System.Text.Encoding Encoding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gRBInm7pYhJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gRBInm7pYhJ = value;
        }

        public bool DataOnly
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.AMWIn01ByTy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.AMWIn01ByTy = value;
        }

        public bool PageBreaks
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VUIInWmnLQn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VUIInWmnLQn = value;
        }

        public bool Frames
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xvxInbRmYFD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xvxInbRmYFD = value;
        }

        public bool TextFrames
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tGoInw2vT2d;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tGoInw2vT2d = value;
        }

        public bool EmptyLines
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uDoInhpVEM9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uDoInhpVEM9 = value;
        }

        internal int PageHeight =>
            this.x2HInxYrIBE;

        internal int PageWidth =>
            this.ljwInHhZOQ1;
    }
}

