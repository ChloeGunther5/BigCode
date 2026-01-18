namespace FastReport
{
    using DLtwthTsM9QK4vdpYJ8;
    using FastReport.Code;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using mR4gFoqEDJu9gGjwChl;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;
    using w5LlwT6vrMJX1l7aqQu;

    public class RichObject : TextObjectBase, IHasEditor
    {
        private string a6SILppvTfZ = "";
        private int UjBILYAmy5u;
        private int DKAILAsuGpj;
        private string qQdILlxRJl6;
        private string AnWILkfKXm0;
        private Metafile k6VIL8FdMll;
        private bool MM2IL51qtUe;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RichObject()
        {
            base.SetFlags(Flags.HasSmartTag, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            RichObject obj2 = source as RichObject;
            this.DataColumn = obj2.DataColumn;
            this.ActualTextStart = obj2.ActualTextStart;
            this.ActualTextLength = obj2.ActualTextLength;
            this.OldBreakStyle = obj2.OldBreakStyle;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Break(BreakableComponent breakTo)
        {
            bool flag;
            using (hyxOHXqZBjv4M8giCsW sw = this.SVIILZKETbg())
            {
                using (Graphics graphics = sw.CreateGraphics())
                {
                    Graphics graphics2;
                    RectangleF ef = new RectangleF(0f, 0f, this.Width - base.Padding.Horizontal, (this.Height - base.Padding.Vertical) - 20f);
                    if (((base.Report == null) ? graphics : base.Report.PrintSettings.UnnI7YRswl7()) == null)
                    {
                        graphics2 = graphics;
                    }
                    if (ef.Height <= 0f)
                    {
                        flag = false;
                    }
                    else
                    {
                        int actualTextStart = this.ActualTextStart;
                        int num3 = sw.XLX2m6fbor4(graphics, graphics2, ef, actualTextStart, actualTextStart + ((this.ActualTextLength != 0) ? this.ActualTextLength : (sw.TextLength - actualTextStart)), true) - actualTextStart;
                        if (num3 <= 0)
                        {
                            flag = false;
                        }
                        else
                        {
                            if (breakTo != null)
                            {
                                RichObject obj2 = breakTo as RichObject;
                                if (!this.OldBreakStyle)
                                {
                                    obj2.Text = this.Text;
                                    obj2.ActualTextStart = actualTextStart + num3;
                                    this.ActualTextLength = num3;
                                }
                                else
                                {
                                    sw.SelectionStart = num3;
                                    sw.SelectionLength = sw.TextLength - num3;
                                    obj2.Text = sw.SelectedRtf;
                                    sw.SelectedText = "";
                                    this.Text = sw.Rtf;
                                }
                            }
                            flag = true;
                        }
                    }
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override float CalcHeight()
        {
            using (hyxOHXqZBjv4M8giCsW sw = this.SVIILZKETbg())
            {
                int actualTextStart = this.ActualTextStart;
                return this.NHVILocdyWA(sw, actualTextStart, (this.ActualTextLength != 0) ? this.ActualTextLength : (sw.TextLength - actualTextStart));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.ny7ILIeRqPp();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            try
            {
                if (base.IsPrinting)
                {
                    this.yitILVij8hn(e);
                }
                else
                {
                    this.rfDILgOAhSW(e);
                }
            }
            catch (Exception exception)
            {
                e.Graphics.DrawString(exception.ToString(), FNF0rwJJ4ldsuMELpeu.Xn2ISWyvYbI(), Brushes.Red, new RectangleF(this.AbsLeft * e.ScaleX, this.AbsTop * e.ScaleY, this.Width * e.ScaleX, this.Height * e.ScaleY));
            }
            base.DrawMarkers(e);
            this.Border.Draw(e, new RectangleF(this.AbsLeft, this.AbsTop, this.Width, this.Height));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new TextObjectBaseMenu(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                object columnValue = base.Report.GetColumnValue(this.DataColumn);
                if (!(columnValue is byte[]))
                {
                    this.Text = (columnValue == null) ? "" : columnValue.ToString();
                }
                else
                {
                    using (MemoryStream stream = new MemoryStream((byte[]) columnValue))
                    {
                        using (hyxOHXqZBjv4M8giCsW sw = new hyxOHXqZBjv4M8giCsW())
                        {
                            sw.LoadFile(stream, RichTextBoxStreamType.RichText);
                            this.Text = sw.Rtf;
                        }
                    }
                }
            }
            else if (base.AllowExpressions && !string.IsNullOrEmpty(base.Brackets))
            {
                using (hyxOHXqZBjv4M8giCsW sw2 = this.SVIILZKETbg())
                {
                    string[] strArray = base.Brackets.Split(new char[] { ',' });
                    FindTextArgs args = new FindTextArgs {
                        Text = new StringBuilder(sw2.Text),
                        OpenBracket = strArray[0],
                        CloseBracket = strArray[1],
                        StartIndex = this.ActualTextStart
                    };
                    int num = 0;
                    while (true)
                    {
                        if (args.StartIndex < args.Text.Length)
                        {
                            string expression = CodeUtils.GetExpression(args, false);
                            if (expression != "")
                            {
                                string str2 = base.WB2R7aKXtE(expression, num).Replace("\r", "");
                                args.Text = args.Text.Remove(args.StartIndex, args.EndIndex - args.StartIndex);
                                args.Text = args.Text.Insert(args.StartIndex, str2);
                                sw2.SelectionStart = args.StartIndex;
                                sw2.SelectionLength = args.EndIndex - args.StartIndex;
                                sw2.SelectedText = str2;
                                args.StartIndex += str2.Length;
                                num++;
                                continue;
                            }
                        }
                        this.Text = sw2.Rtf;
                        break;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            list.AddRange(base.GetExpressions());
            if (!string.IsNullOrEmpty(base.Brackets))
            {
                string[] strArray = base.Brackets.Split(new char[] { ',' });
                using (hyxOHXqZBjv4M8giCsW sw = this.SVIILZKETbg())
                {
                    list.AddRange(CodeUtils.GetExpressions(sw.Text, strArray[0], strArray[1]));
                }
            }
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                list.Add(this.DataColumn);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SmartTagBase GetSmartTag() => 
            new TZDZqYyzAPU8Pd6NZdj(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Metafile gRuIL2rRNgl(FRPaintEventArgs  )
        {
            Graphics graphics = (base.Report == null) ?  .Graphics : base.Report.PrintSettings.UnnI7YRswl7();
            graphics ??=  .Graphics;
            float num = graphics.DpiX / 96f;
            float num2 = graphics.DpiY / 96f;
            IntPtr hdc = graphics.GetHdc();
            Metafile image = new Metafile(hdc, new RectangleF(0f, 0f, (this.Width - base.Padding.Horizontal) * num, (this.Height - base.Padding.Vertical) * num2), MetafileFrameUnit.Pixel);
            graphics.ReleaseHdc(hdc);
            using (Graphics graphics2 = Graphics.FromImage(image))
            {
                using (hyxOHXqZBjv4M8giCsW sw = this.SVIILZKETbg())
                {
                    int actualTextStart = this.ActualTextStart;
                    sw.XLX2m6fbor4(graphics2, graphics, new RectangleF(0f, 0f, this.Width - base.Padding.Horizontal, this.Height - base.Padding.Vertical), actualTextStart, actualTextStart + ((this.ActualTextLength != 0) ? this.ActualTextLength : (sw.TextLength - actualTextStart)), false);
                }
            }
            return image;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (LW61af67CopGSLOWVKA pgslowvka = new LW61af67CopGSLOWVKA(this))
            {
                if (pgslowvka.ShowDialog() == DialogResult.OK)
                {
                    this.UjBILYAmy5u = 0;
                    this.DKAILAsuGpj = 0;
                    return true;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int NHVILocdyWA(hyxOHXqZBjv4M8giCsW  , int  , int  )
        {
            using (Graphics graphics =  .CreateGraphics())
            {
                Graphics graphics2;
                int num = 0;
                int num2 = 0x186a0;
                if (((base.Report == null) ? graphics : base.Report.PrintSettings.UnnI7YRswl7()) == null)
                {
                    graphics2 = graphics;
                }
                for (int i = 0; i < 20; i++)
                {
                    int num4 = (num + num2) / 2;
                    Padding padding = base.Padding;
                    RectangleF ef = new RectangleF(0f, 0f, this.Width - padding.Horizontal, (float) num4);
                    int num5 =  .XLX2m6fbor4(graphics, graphics2, ef,  ,   +  , true) -  ;
                    if (num5 >=  )
                    {
                        num2 = num4;
                    }
                    else
                    {
                        num = num4;
                    }
                    if (Math.Abs((int) (num - num2)) < 2)
                    {
                        break;
                    }
                }
                int num6 = Math.Max(num, num2);
                if (( .TextLength > 0) && (num6 <= 2))
                {
                    RectangleF ef2 = new RectangleF(0f, 0f, this.Width - base.Padding.Horizontal, 1000000f);
                     .Ruq2mBBUmlO(graphics, graphics2, ef2,  ,   +  , true, out num6);
                }
                return (num6 + base.Padding.Vertical);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ny7ILIeRqPp()
        {
            if (this.k6VIL8FdMll != null)
            {
                this.k6VIL8FdMll.Dispose();
                this.k6VIL8FdMll = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            base.RestoreState();
            this.Text = this.qQdILlxRJl6;
            this.a6SILppvTfZ = this.AnWILkfKXm0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rfDILgOAhSW(FRPaintEventArgs  )
        {
            if ((this.Width >= (base.Padding.Horizontal + 1)) && (this.Height >= (base.Padding.Vertical + 1)))
            {
                this.k6VIL8FdMll ??= this.gRuIL2rRNgl( );
                 .Graphics.DrawImage(this.k6VIL8FdMll, new RectangleF((this.AbsLeft + base.Padding.Left) *  .ScaleX, (this.AbsTop + base.Padding.Top) *  .ScaleY, (this.Width - base.Padding.Horizontal) *  .ScaleX, (this.Height - base.Padding.Vertical) *  .ScaleY));
                if (base.IsDesigning)
                {
                    this.ny7ILIeRqPp();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            base.SaveState();
            this.qQdILlxRJl6 = this.Text;
            this.AnWILkfKXm0 = this.DataColumn;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            RichObject diffObject = writer.DiffObject as RichObject;
            base.Serialize(writer);
            if (this.ActualTextStart != diffObject.ActualTextStart)
            {
                writer.WriteInt("ActualTextStart", this.ActualTextStart);
            }
            if (this.ActualTextLength != diffObject.ActualTextLength)
            {
                writer.WriteInt("ActualTextLength", this.ActualTextLength);
            }
            if ((writer.SerializeTo != SerializeTo.Preview) && (this.DataColumn != diffObject.DataColumn))
            {
                writer.WriteStr("DataColumn", this.DataColumn);
            }
            if (this.OldBreakStyle != diffObject.OldBreakStyle)
            {
                writer.WriteBool("OldBreakStyle", this.OldBreakStyle);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private hyxOHXqZBjv4M8giCsW SVIILZKETbg()
        {
            hyxOHXqZBjv4M8giCsW sw = new hyxOHXqZBjv4M8giCsW();
            if ((this.Text != null) && this.Text.StartsWith(@"{\rtf"))
            {
                sw.Rtf = this.Text;
            }
            else
            {
                sw.Text = this.Text;
            }
            Color white = Color.White;
            if (this.Fill is SolidFill)
            {
                white = (this.Fill as SolidFill).Color;
            }
            if (white == Color.Transparent)
            {
                white = Color.White;
            }
            sw.BackColor = white;
            sw.DetectUrls = false;
            return sw;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yitILVij8hn(FRPaintEventArgs  )
        {
            Graphics graphics;
            RectangleF ef = new RectangleF((this.AbsLeft + base.Padding.Left) + ( .Graphics.Transform.OffsetX /  .ScaleX), (this.AbsTop + base.Padding.Top) + ( .Graphics.Transform.OffsetY /  .ScaleY), this.Width - base.Padding.Horizontal, this.Height - base.Padding.Vertical);
            if (((base.Report == null) ?  .Graphics : base.Report.PrintSettings.UnnI7YRswl7()) == null)
            {
                graphics =  .Graphics;
            }
            using (hyxOHXqZBjv4M8giCsW sw = this.SVIILZKETbg())
            {
                int actualTextStart = this.ActualTextStart;
                sw.XLX2m6fbor4( .Graphics, graphics, ef, actualTextStart, actualTextStart + ((this.ActualTextLength != 0) ? this.ActualTextLength : (sw.TextLength - actualTextStart)), false);
            }
        }

        [Category("Data")]
        public override string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Text = value;
                this.a6SILppvTfZ = "";
                this.ny7ILIeRqPp();
            }
        }

        [Category("Data"), Editor(typeof(DataColumnEditor), typeof(UITypeEditor))]
        public string DataColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a6SILppvTfZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(base.Brackets))
                {
                    string[] strArray = base.Brackets.Split(new char[] { ',' });
                    this.Text = strArray[0] + value + strArray[1];
                }
                this.a6SILppvTfZ = value;
            }
        }

        [Browsable(false)]
        public int ActualTextStart
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UjBILYAmy5u;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.UjBILYAmy5u = value;
        }

        [Browsable(false)]
        public int ActualTextLength
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DKAILAsuGpj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DKAILAsuGpj = value;
        }

        public bool OldBreakStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MM2IL51qtUe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MM2IL51qtUe = value;
        }
    }
}

