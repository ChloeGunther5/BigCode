namespace FastReport
{
    using ErTmBFqUaSCO3JysQX0;
    using FastReport.Code;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using kVrw81JMLqt8pm2Fxkd;
    using NMtTwFP2bAHXolIhD5b;
    using NsBvDvq9yqqmlar8hD0;
    using OPY2nPJf5U9Ht5vxIXu;
    using sJiuhZJIGNcRoooFEuP;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;
    using vTHKI5d3RbC2JAY2jeI;

    public class TextObject : TextObjectBase, IHasEditor
    {
        private bool VSE22IifivR;
        private FastReport.HorzAlign cDy22g6Iv2J;
        private FastReport.VertAlign pMq22VMVUa7;
        private int iYr22oOZck8;
        private bool aim22pMr1XR;
        private bool zGW22Yxg7cR = true;
        private bool VQt22AGW0tN;
        private System.Drawing.Font UE422l8tWHD = new System.Drawing.Font("Arial", 10f);
        private FillBase av122kI5bx2 = new SolidFill(Color.Black);
        private FastReport.TextOutline o202284k4H6 = new FastReport.TextOutline();
        private StringTrimming dib225cBvjQ = StringTrimming.None;
        private float U6a22nuo2La = 1f;
        private float YI622XPy7OQ;
        private float lJS22M47Tlb = 58f;
        private bool gRn22iJc0em = true;
        private ConditionCollection lix22SxuEmh = new ConditionCollection();
        private bool xEy227f1bMX;
        private float jXL224xQLQJ;
        private bool sKC221rlii3;
        private bool HZP22O5POrW;
        private AutoShrinkMode Nm322v2NGSg;
        private float X4F22NVbUGs;
        private float eA022LB8iEy;
        private TextBox uQj22Tvgo9Z;
        private FillBase vP222sE6wtR;
        private System.Drawing.Font Ylh22tlMf3j;
        private bool g8922RLigxv;
        private string Iup22ClKtjr;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TextObject()
        {
            base.FlagSerializeStyle = false;
            base.SetFlags(Flags.HasSmartTag, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal StringFormat AaB2ZuNyGyK(GraphicCache  , StringFormatFlags  ) => 
            this.LAp2ZrRvmrA( ,  , 1f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private TextRenderingHint aF22Zx85aN5(TextQuality  )
        {
            switch ( )
            {
                case TextQuality.Regular:
                    return TextRenderingHint.AntiAliasGridFit;

                case TextQuality.ClearType:
                    return TextRenderingHint.ClearTypeGridFit;

                case TextQuality.AntiAlias:
                    return TextRenderingHint.AntiAlias;
            }
            return TextRenderingHint.SystemDefault;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void ApplyStyle(Style style)
        {
            if (style.ApplyTextFill)
            {
                this.TextFill = style.TextFill.Clone();
            }
            if (style.ApplyFont)
            {
                this.Font = style.Font;
            }
            base.ApplyStyle(style);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            TextObject obj2 = source as TextObject;
            this.AutoWidth = obj2.AutoWidth;
            this.HorzAlign = obj2.HorzAlign;
            this.VertAlign = obj2.VertAlign;
            this.Angle = obj2.Angle;
            this.RightToLeft = obj2.RightToLeft;
            this.WordWrap = obj2.WordWrap;
            this.Underlines = obj2.Underlines;
            this.Font = obj2.Font;
            this.TextFill = obj2.TextFill.Clone();
            this.TextOutline.Assign(obj2.TextOutline);
            this.Trimming = obj2.Trimming;
            this.FontWidthRatio = obj2.FontWidthRatio;
            this.FirstTabOffset = obj2.FirstTabOffset;
            this.TabWidth = obj2.TabWidth;
            this.Clip = obj2.Clip;
            this.Highlight.Assign(obj2.Highlight);
            this.Wysiwyg = obj2.Wysiwyg;
            this.LineHeight = obj2.LineHeight;
            this.HtmlTags = obj2.HtmlTags;
            this.AutoShrink = obj2.AutoShrink;
            this.AutoShrinkMinSize = obj2.AutoShrinkMinSize;
            this.ParagraphOffset = obj2.ParagraphOffset;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void AssignFormat(ReportComponentBase source)
        {
            base.AssignFormat(source);
            TextObject obj2 = source as TextObject;
            if (obj2 != null)
            {
                this.HorzAlign = obj2.HorzAlign;
                this.VertAlign = obj2.VertAlign;
                this.Angle = obj2.Angle;
                this.Underlines = obj2.Underlines;
                this.Font = obj2.Font;
                this.TextFill = obj2.TextFill.Clone();
                this.TextOutline.Assign(obj2.TextOutline);
                this.Trimming = obj2.Trimming;
                this.FontWidthRatio = obj2.FontWidthRatio;
                this.FirstTabOffset = obj2.FirstTabOffset;
                this.TabWidth = obj2.TabWidth;
                this.Clip = obj2.Clip;
                this.Wysiwyg = obj2.Wysiwyg;
                this.LineHeight = obj2.LineHeight;
                this.HtmlTags = obj2.HtmlTags;
                this.ParagraphOffset = obj2.ParagraphOffset;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Break(BreakableComponent breakTo)
        {
            string objA = this.x8M2Z6UEpmJ();
            if ((objA != null) && (breakTo != null))
            {
                (breakTo as TextObject).Text = objA;
            }
            return !ReferenceEquals(objA, null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override float CalcHeight() => 
            ((this.Angle == 90) || (this.Angle == 270)) ? this.rHX2ZQGY5h8() : this.NPb2ZdiKe8Q();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float CalcWidth() => 
            ((this.Angle == 90) || (this.Angle == 270)) ? this.NPb2ZdiKe8Q() : this.rHX2ZQGY5h8();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool CiN2ZJqO4G9() => 
            (this.HorzAlign == FastReport.HorzAlign.Justify) || (this.Wysiwyg || ((this.LineHeight != 0f) || this.HtmlTags));

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DeserializeSubItems(FRReader reader)
        {
            if (string.Compare(reader.ItemName, "Highlight", true) == 0)
            {
                reader.Read(this.Highlight);
            }
            else
            {
                base.DeserializeSubItems(reader);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            this.DrawText(e);
            base.DrawMarkers(e);
            this.Border.Draw(e, new RectangleF(this.AbsLeft, this.AbsTop, this.Width, this.Height));
            if (this.g8922RLigxv)
            {
                this.DrawDragAcceptFrame(e, Color.Silver);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void DrawSearchHighlight(FRPaintEventArgs e, CharacterRange range)
        {
            if ((this.Angle != 0) || ((this.FontWidthRatio != 1f) || (this.HorzAlign == FastReport.HorzAlign.Justify)))
            {
                base.DrawSearchHighlight(e, range);
            }
            else
            {
                RectangleF bounds;
                Graphics g = e.Graphics;
                System.Drawing.Font font = e.Cache.GetFont(this.Font.Name, ((this.Font.Size * e.ScaleX) * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X()), this.Font.Style);
                StringFormat stringFormat = this.AaB2ZuNyGyK(e.Cache, 0);
                RectangleF layoutRect = new RectangleF((this.AbsLeft + base.Padding.Left) * e.ScaleX, (this.AbsTop + base.Padding.Top) * e.ScaleY, (this.Width - base.Padding.Horizontal) * e.ScaleX, (this.Height - base.Padding.Vertical) * e.ScaleY);
                if ((this.Angle != 0) || ((this.FontWidthRatio != 1f) || (this.HorzAlign == FastReport.HorzAlign.Justify)))
                {
                    bounds = new RectangleF(this.AbsLeft * e.ScaleX, this.AbsTop * e.ScaleY, this.Width * e.ScaleX, this.Height * e.ScaleY);
                }
                else
                {
                    CharacterRange[] ranges = new CharacterRange[] { range };
                    stringFormat.SetMeasurableCharacterRanges(ranges);
                    Region[] regionArray = g.MeasureCharacterRanges(this.Text, font, layoutRect, stringFormat);
                    bounds = regionArray[0].GetBounds(g);
                    regionArray[0].Dispose();
                }
                using (Brush brush = new SolidBrush(Color.FromArgb(0x80, SystemColors.Highlight)))
                {
                    g.FillRectangle(brush, bounds);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DrawText(FRPaintEventArgs e)
        {
            string text = this.Text;
            if (!string.IsNullOrEmpty(text))
            {
                Graphics graphics = e.Graphics;
                RectangleF rect = new RectangleF((this.AbsLeft + base.Padding.Left) * e.ScaleX, (this.AbsTop + base.Padding.Top) * e.ScaleY, (this.Width - base.Padding.Horizontal) * e.ScaleX, (this.Height - base.Padding.Vertical) * e.ScaleY);
                if ((this.ParagraphOffset != 0f) && base.IsDesigning)
                {
                    text = this.e0i2ZyWqVeY(text);
                }
                StringFormat format = this.LAp2ZrRvmrA(e.Cache, 0, e.ScaleX);
                System.Drawing.Font font = e.Cache.GetFont(this.Font.Name, base.IsPrinting ? this.Font.Size : (((this.Font.Size * e.ScaleX) * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())), this.Font.Style);
                Brush brush = null;
                brush = !(this.TextFill is SolidFill) ? this.TextFill.CreateBrush(rect) : e.Cache.GetBrush((this.TextFill as SolidFill).Color);
                Pen pen = null;
                if (this.o202284k4H6.Enabled)
                {
                    pen = e.Cache.GetPen(this.o202284k4H6.Color, this.o202284k4H6.Width * e.ScaleX, this.o202284k4H6.Style);
                }
                Report report = base.Report;
                if ((report != null) && (report.TextQuality != TextQuality.Default))
                {
                    graphics.TextRenderingHint = this.aF22Zx85aN5(report.TextQuality);
                }
                if ((rect.Width > 0f) && (rect.Height > 0f))
                {
                    if (this.CiN2ZJqO4G9())
                    {
                        new WVkqXOJp4YCsooDZ2vT(text, graphics, font, brush, pen, rect, format, this.HorzAlign, this.VertAlign, this.LineHeight * e.ScaleY, this.Angle, this.FontWidthRatio, this.ForceJustify, this.Wysiwyg, this.HtmlTags, false).ge0IOEJmBS7();
                    }
                    else if ((this.Angle != 0) || (this.FontWidthRatio != 1f))
                    {
                        ypNZjjJKZqZf4VDCoqG.y4oINuaG7wB(text, graphics, font, brush, pen, rect, format, this.Angle, this.FontWidthRatio);
                    }
                    else if (pen == null)
                    {
                        graphics.DrawString(text, font, brush, rect, format);
                    }
                    else
                    {
                        GraphicsPath path = new GraphicsPath();
                        path.AddString(text, font.FontFamily, Convert.ToInt32(font.Style), (graphics.DpiY * font.Size) / 72f, rect, format);
                        GraphicsState gstate = graphics.Save();
                        graphics.SetClip(rect);
                        if (this.TextOutline.DrawBehind)
                        {
                            graphics.DrawPath(pen, path);
                            graphics.FillPath(brush, path);
                        }
                        else
                        {
                            graphics.FillPath(brush, path);
                            graphics.DrawPath(pen, path);
                        }
                        graphics.Restore(gstate);
                    }
                }
                if (!(this.TextFill is SolidFill))
                {
                    brush.Dispose();
                }
                if ((report != null) && (report.TextQuality != TextQuality.Default))
                {
                    graphics.TextRenderingHint = TextRenderingHint.SystemDefault;
                }
            }
            this.vZw2Z0KC5nM(e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string e0i2ZyWqVeY(string  )
        {
            this.FirstTabOffset = this.ParagraphOffset;
            string[] strArray =  .Split(new char[] { '\n' });
            for (int i = 0; i < strArray.Length; i++)
            {
                if (!strArray[i].StartsWith("\t"))
                {
                    strArray[i] = "\t" + strArray[i];
                }
            }
            return string.Join("\n", strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool f4g22Z9bOa5() => 
            base.IsDesigning && !ReferenceEquals(this.uQj22Tvgo9Z, null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void FKu2ZcPXZBS(HighlightCondition  )
        {
            if ( .ApplyBorder)
            {
                this.Border =  .Border.Clone();
            }
            if ( .ApplyFill)
            {
                this.Fill =  .Fill.Clone();
            }
            if ( .ApplyTextFill)
            {
                this.TextFill =  .TextFill.Clone();
            }
            if ( .ApplyFont)
            {
                this.Font =  .Font;
            }
            if (! .Visible)
            {
                this.Visible = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new TextObjectMenu(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if (base.AllowExpressions && !string.IsNullOrEmpty(base.Brackets))
            {
                string[] strArray = base.Brackets.Split(new char[] { ',' });
                FindTextArgs args = new FindTextArgs {
                    Text = new StringBuilder(this.Text),
                    OpenBracket = strArray[0],
                    CloseBracket = strArray[1]
                };
                int num = 0;
                while (true)
                {
                    if (args.StartIndex < args.Text.Length)
                    {
                        string expression = CodeUtils.GetExpression(args, false);
                        if (expression != "")
                        {
                            string str2 = base.WB2R7aKXtE(expression, num);
                            args.Text = args.Text.Remove(args.StartIndex, args.EndIndex - args.StartIndex);
                            args.Text = args.Text.Insert(args.StartIndex, str2);
                            args.StartIndex += str2.Length;
                            num++;
                            continue;
                        }
                    }
                    this.Text = args.Text.ToString();
                    break;
                }
            }
            Variant variant = new Variant(base.Value);
            foreach (HighlightCondition condition in this.Highlight)
            {
                try
                {
                    if (!((bool) base.Report.Calc(condition.Expression, variant)))
                    {
                        continue;
                    }
                    this.FKu2ZcPXZBS(condition);
                }
                catch (Exception exception)
                {
                    string[] strArray2 = new string[] { this.Name, ": ", Res.Get("Messages,ErrorInHighlightCondition"), ": ", condition.Expression };
                    throw new Exception(string.Concat(strArray2), exception.InnerException);
                }
                break;
            }
            if (this.ParagraphOffset != 0f)
            {
                this.Text = this.e0i2ZyWqVeY(this.Text);
            }
            this.Gmf2ZB1rgCV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            list.AddRange(base.GetExpressions());
            if (base.AllowExpressions && !string.IsNullOrEmpty(base.Brackets))
            {
                string[] strArray = base.Brackets.Split(new char[] { ',' });
                list.AddRange(CodeUtils.GetExpressions(this.Text, strArray[0], strArray[1]));
            }
            foreach (HighlightCondition condition in this.Highlight)
            {
                list.Add(condition.Expression);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SmartTagBase GetSmartTag() => 
            new kvKLytdI5jB0LHNhPeY(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Gmf2ZB1rgCV()
        {
            if (!string.IsNullOrEmpty(this.Text))
            {
                if (this.AutoShrink == AutoShrinkMode.FontSize)
                {
                    while (this.CalcWidth() > (this.Width - 1f))
                    {
                        if (this.Font.Size <= this.AutoShrinkMinSize)
                        {
                            return;
                        }
                        this.Font = new System.Drawing.Font(this.Font.Name, this.Font.Size - 1f, this.Font.Style);
                    }
                }
                else if (this.AutoShrink == AutoShrinkMode.FontWidth)
                {
                    this.FontWidthRatio = 1f;
                    float num = Converter.DecreasePrecision((this.Width - 1f) / this.CalcWidth(), 2) - 0.01f;
                    if (num < 1f)
                    {
                        this.FontWidthRatio = Math.Max(num, this.AutoShrinkMinSize);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDragDrop(FRMouseEventArgs e)
        {
            this.Text = (e.DragSource as TextObject).Text;
            this.g8922RLigxv = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDragOver(FRMouseEventArgs e)
        {
            if (this.PointInObject(new PointF(e.X, e.Y)) && (e.DragSource is TextObject))
            {
                e.Handled = true;
            }
            this.g8922RLigxv = e.Handled;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleKeyDown(Control sender, KeyEventArgs e)
        {
            if (this.IsSelected && ((e.KeyCode == Keys.Enter) && (base.HasFlag(Flags.CanEdit) && !base.HasRestriction(Restrictions.DontEdit))))
            {
                this.uQj22Tvgo9Z = new TextBox();
                this.uQj22Tvgo9Z.Font = new System.Drawing.Font(this.Font.Name, this.Font.Size * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx, this.Font.Style);
                this.uQj22Tvgo9Z.BorderStyle = BorderStyle.None;
                this.uQj22Tvgo9Z.Multiline = true;
                this.uQj22Tvgo9Z.AcceptsTab = true;
                if (this.Fill is SolidFill)
                {
                    this.uQj22Tvgo9Z.BackColor = Color.FromArgb(0xff, (this.Fill as SolidFill).Color);
                }
                if (this.TextFill is SolidFill)
                {
                    this.uQj22Tvgo9Z.ForeColor = Color.FromArgb(0xff, (this.TextFill as SolidFill).Color);
                }
                this.uQj22Tvgo9Z.Text = this.Text;
                this.uQj22Tvgo9Z.KeyDown += new KeyEventHandler(this.S7N2ZHqSc5G);
                this.PEl2ZPsnZVX();
                sender.Controls.Add(this.uQj22Tvgo9Z);
                this.uQj22Tvgo9Z.SelectAll();
                this.uQj22Tvgo9Z.Focus();
                e.Handled = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool InvokeEditor()
        {
            using (wE48PkPf9vh5HNQj7nb qjnb = new wE48PkPf9vh5HNQj7nb(base.Report))
            {
                qjnb.HZ42N8OtEIA(this.Text);
                qjnb.Brackets = base.Brackets;
                if (qjnb.ShowDialog() == DialogResult.OK)
                {
                    this.Text = qjnb.SOe2NkhVkKA();
                    return true;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool Kd42ZmBfPkd() => 
            !(this.TextFill is SolidFill) || ((this.TextFill as SolidFill).Color != Color.Black);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal StringFormat LAp2ZrRvmrA(GraphicCache  , StringFormatFlags  , float  )
        {
            StringAlignment near = StringAlignment.Near;
            if (this.HorzAlign == FastReport.HorzAlign.Center)
            {
                near = StringAlignment.Center;
            }
            else if (this.HorzAlign == FastReport.HorzAlign.Right)
            {
                near = StringAlignment.Far;
            }
            StringAlignment lineAlign = StringAlignment.Near;
            if (this.VertAlign == FastReport.VertAlign.Center)
            {
                lineAlign = StringAlignment.Center;
            }
            else if (this.VertAlign == FastReport.VertAlign.Bottom)
            {
                lineAlign = StringAlignment.Far;
            }
            if (this.RightToLeft)
            {
                  |= StringFormatFlags.DirectionRightToLeft;
            }
            if (!this.WordWrap)
            {
                  |= StringFormatFlags.NoWrap;
            }
            if (!this.Clip)
            {
                  |= StringFormatFlags.NoClip;
            }
            return  .GetStringFormat(near, lineAlign, this.Trimming,  , this.YI622XPy7OQ *  , this.lJS22M47Tlb *  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float NPb2ZdiKe8Q() => 
            this.O2C2Zf3uj9Y().Height;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool NTl2ZaXPBGZ() => 
            (this.Font.Name != "Arial") || ((this.Font.Size != 10f) || (this.Font.Style != FontStyle.Regular));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe SizeF O2C2Zf3uj9Y()
        {
            SizeF ef2;
            Report report = base.Report;
            if (string.IsNullOrEmpty(this.Text) || (report == null))
            {
                return new SizeF(0f, 0f);
            }
            System.Drawing.Font font = report.GraphicCache.GetFont(this.Font.Name, (this.Font.Size * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X()), this.Font.Style);
            float width = 0f;
            if (this.WordWrap)
            {
                width = ((this.Angle == 90) || (this.Angle == 270)) ? (this.Height - base.Padding.Vertical) : (this.Width - base.Padding.Horizontal);
            }
            Graphics graphics = report.frkgMaKMwE1();
            GraphicsState gstate = graphics.Save();
            try
            {
                if (report.TextQuality != TextQuality.Default)
                {
                    graphics.TextRenderingHint = this.aF22Zx85aN5(report.TextQuality);
                }
                if (!this.CiN2ZJqO4G9())
                {
                    if (this.FontWidthRatio != 1f)
                    {
                        width /= this.FontWidthRatio;
                    }
                    SizeF ef = graphics.MeasureString(this.Text, font, new SizeF(width, 100000f));
                    SizeF* efPtr1 = &ef;
                    efPtr1.Width += base.Padding.Horizontal + 1;
                    SizeF* efPtr2 = &ef;
                    efPtr2.Height += base.Padding.Vertical + 1;
                    ef2 = ef;
                }
                else
                {
                    if (width == 0f)
                    {
                        width = 100000f;
                    }
                    WVkqXOJp4YCsooDZ2vT vt = new WVkqXOJp4YCsooDZ2vT(this.Text, graphics, font, Brushes.Black, Pens.Black, new RectangleF(0f, 0f, width, 100000f), this.AaB2ZuNyGyK(report.GraphicCache, 0), this.HorzAlign, this.VertAlign, this.LineHeight, this.Angle, this.FontWidthRatio, false, this.Wysiwyg, this.HtmlTags, false);
                    float height = vt.XX5IOUUN6l7();
                    width = vt.J4bIOGML55F() + (base.Padding.Horizontal + 1);
                    if (this.LineHeight == 0f)
                    {
                        height += base.Padding.Vertical + 1;
                    }
                    ef2 = new SizeF(width, height);
                }
            }
            finally
            {
                graphics.Restore(gstate);
            }
            return ef2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PEl2ZPsnZVX()
        {
            this.uQj22Tvgo9Z.Location = new Point(((int) Math.Round((double) (this.AbsLeft * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx))) + 1, ((int) Math.Round((double) (this.AbsTop * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx))) + 1);
            this.uQj22Tvgo9Z.Size = new Size(((int) Math.Round((double) (this.Width * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx))) - 1, ((int) Math.Round((double) (this.Height * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx))) - 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            base.RestoreState();
            this.Text = this.Iup22ClKtjr;
            this.TextFill = this.vP222sE6wtR;
            this.Font = this.Ylh22tlMf3j;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreStyle()
        {
            base.RestoreStyle();
            this.TextFill = this.vP222sE6wtR;
            this.Font = this.Ylh22tlMf3j;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float rHX2ZQGY5h8()
        {
            bool wordWrap = this.WordWrap;
            this.WordWrap = false;
            SizeF ef = this.O2C2Zf3uj9Y();
            this.WordWrap = wordWrap;
            return ef.Width;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void S7N2ZHqSc5G(object  , KeyEventArgs  )
        {
            if ( .KeyCode == Keys.Escape)
            {
                this.Xepj0sXh5di(false);
            }
            if ( .Control && ( .KeyCode == Keys.Enter))
            {
                this.Xepj0sXh5di(true);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            base.SaveState();
            this.Iup22ClKtjr = this.Text;
            this.vP222sE6wtR = this.TextFill;
            this.Ylh22tlMf3j = this.Font;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveStyle()
        {
            base.SaveStyle();
            this.vP222sE6wtR = this.TextFill;
            this.Ylh22tlMf3j = this.Font;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SelectionChanged()
        {
            this.Xepj0sXh5di(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            if ((writer.SerializeTo == SerializeTo.Preview) && this.AutoWidth)
            {
                this.WordWrap = false;
                float width = this.O2C2Zf3uj9Y().Width;
                if ((this.Anchor & AnchorStyles.Right) != AnchorStyles.None)
                {
                    this.Left = base.Right - width;
                }
                this.Width = width;
            }
            TextObject diffObject = writer.DiffObject as TextObject;
            base.Serialize(writer);
            if (this.AutoWidth != diffObject.AutoWidth)
            {
                writer.WriteBool("AutoWidth", this.AutoWidth);
            }
            if (this.AutoShrink != diffObject.AutoShrink)
            {
                writer.WriteValue("AutoShrink", this.AutoShrink);
            }
            if (base.FloatDiff(this.AutoShrinkMinSize, diffObject.AutoShrinkMinSize))
            {
                writer.WriteFloat("AutoShrinkMinSize", this.AutoShrinkMinSize);
            }
            if (this.HorzAlign != diffObject.HorzAlign)
            {
                writer.WriteValue("HorzAlign", this.HorzAlign);
            }
            if (this.VertAlign != diffObject.VertAlign)
            {
                writer.WriteValue("VertAlign", this.VertAlign);
            }
            if (this.Angle != diffObject.Angle)
            {
                writer.WriteInt("Angle", this.Angle);
            }
            if (this.RightToLeft != diffObject.RightToLeft)
            {
                writer.WriteBool("RightToLeft", this.RightToLeft);
            }
            if (this.WordWrap != diffObject.WordWrap)
            {
                writer.WriteBool("WordWrap", this.WordWrap);
            }
            if (this.Underlines != diffObject.Underlines)
            {
                writer.WriteBool("Underlines", this.Underlines);
            }
            if (!this.Font.Equals(diffObject.Font))
            {
                writer.WriteValue("Font", this.Font);
            }
            this.TextFill.Serialize(writer, "TextFill", diffObject.TextFill);
            this.TextOutline.Serialize(writer, "TextOutline", diffObject.TextOutline);
            if (this.Trimming != diffObject.Trimming)
            {
                writer.WriteValue("Trimming", this.Trimming);
            }
            if (this.FontWidthRatio != diffObject.FontWidthRatio)
            {
                writer.WriteFloat("FontWidthRatio", this.FontWidthRatio);
            }
            if (this.FirstTabOffset != diffObject.FirstTabOffset)
            {
                writer.WriteFloat("FirstTabOffset", this.FirstTabOffset);
            }
            if (this.TabWidth != diffObject.TabWidth)
            {
                writer.WriteFloat("TabWidth", this.TabWidth);
            }
            if (this.Clip != diffObject.Clip)
            {
                writer.WriteBool("Clip", this.Clip);
            }
            if (this.Wysiwyg != diffObject.Wysiwyg)
            {
                writer.WriteBool("Wysiwyg", this.Wysiwyg);
            }
            if (this.LineHeight != diffObject.LineHeight)
            {
                writer.WriteFloat("LineHeight", this.LineHeight);
            }
            if (this.HtmlTags != diffObject.HtmlTags)
            {
                writer.WriteBool("HtmlTags", this.HtmlTags);
            }
            if (this.ParagraphOffset != diffObject.ParagraphOffset)
            {
                writer.WriteFloat("ParagraphOffset", this.ParagraphOffset);
            }
            if (this.ForceJustify != diffObject.ForceJustify)
            {
                writer.WriteBool("ForceJustify", this.ForceJustify);
            }
            if (writer.SerializeTo != SerializeTo.Preview)
            {
                if (base.Style != diffObject.Style)
                {
                    writer.WriteStr("Style", base.Style);
                }
                if (this.Highlight.Count > 0)
                {
                    writer.Write(this.Highlight);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vZw2Z0KC5nM(FRPaintEventArgs  )
        {
            if (this.Underlines && (this.Angle == 0))
            {
                Graphics graphics =  .Graphics;
                float num = ((this.LineHeight == 0f) ? this.Font.GetHeight() : this.LineHeight) *  .ScaleY;
                float num2 = ((this.AbsTop *  .ScaleY) + num) + 1f;
                Pen pen =  .Cache.GetPen(this.Border.Color, this.Border.Width *  .ScaleY, DashStyle.Solid);
                while (num2 < (base.AbsBottom *  .ScaleY))
                {
                    graphics.DrawLine(pen, this.AbsLeft *  .ScaleX, num2, base.AbsRight *  .ScaleY, num2);
                    num2 += num;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string x8M2Z6UEpmJ()
        {
            string str2;
            this.ForceJustify = false;
            if (string.IsNullOrEmpty(this.Text))
            {
                return "";
            }
            string str = null;
            Report report = base.Report;
            if (report == null)
            {
                return "";
            }
            System.Drawing.Font font = report.GraphicCache.GetFont(this.Font.Name, (this.Font.Size * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X()), this.Font.Style);
            StringFormat stringFormat = this.AaB2ZuNyGyK(report.GraphicCache, StringFormatFlags.LineLimit);
            RectangleF ef = new RectangleF(0f, 0f, this.Width - base.Padding.Horizontal, this.Height - base.Padding.Vertical);
            Graphics graphics = report.frkgMaKMwE1();
            GraphicsState gstate = graphics.Save();
            try
            {
                int num;
                int num2;
                if (report.TextQuality != TextQuality.Default)
                {
                    graphics.TextRenderingHint = this.aF22Zx85aN5(report.TextQuality);
                }
                WVkqXOJp4YCsooDZ2vT.Yb3DR4JZguShJYGBcQy qy = null;
                if (!this.CiN2ZJqO4G9())
                {
                    graphics.MeasureString(this.Text, font, ef.Size, stringFormat, out num, out num2);
                }
                else
                {
                    new WVkqXOJp4YCsooDZ2vT(this.Text, graphics, font, Brushes.Black, Pens.Black, ef, stringFormat, this.HorzAlign, this.VertAlign, this.LineHeight, this.Angle, this.FontWidthRatio, false, this.Wysiwyg, this.HtmlTags, false).iXoIO92AZGU(out num, out qy);
                    num2 = (num != 0) ? 2 : 0;
                }
                if (num2 != 0)
                {
                    if (num2 == 1)
                    {
                        float height = graphics.MeasureString("Wg", font).Height;
                        if (ef.Height < height)
                        {
                            return null;
                        }
                    }
                    str = (num >= this.Text.Length) ? "" : this.Text.Substring(num);
                    this.Text = this.Text.Substring(0, num);
                    if ((this.HorzAlign == FastReport.HorzAlign.Justify) && (!this.Text.EndsWith("\n") && (str != "")))
                    {
                        if (this.Text.EndsWith(" "))
                        {
                            this.Text = this.Text.Substring(0, this.Text.Length - 1);
                        }
                        this.ForceJustify = true;
                    }
                    if ((this.HtmlTags && (qy != null)) && (str != ""))
                    {
                        str = qy.ToString() + str;
                    }
                    return str;
                }
                else
                {
                    str2 = null;
                }
            }
            finally
            {
                graphics.Restore(gstate);
            }
            return str2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void Xepj0sXh5di(bool accept)
        {
            if (this.uQj22Tvgo9Z != null)
            {
                if (this.uQj22Tvgo9Z.Modified && accept)
                {
                    this.Text = this.uQj22Tvgo9Z.Text;
                    if (base.Report != null)
                    {
                        base.Report.Designer.SetModified(null, "Change", this.Name);
                    }
                }
                this.uQj22Tvgo9Z.Dispose();
                this.uQj22Tvgo9Z = null;
            }
        }

        [DefaultValue(false), Category("Behavior")]
        public bool AutoWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VSE22IifivR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VSE22IifivR = value;
        }

        [Category("Behavior"), DefaultValue(0)]
        public AutoShrinkMode AutoShrink
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Nm322v2NGSg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Nm322v2NGSg = value;
        }

        [Category("Behavior"), DefaultValue((float) 0f)]
        public float AutoShrinkMinSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.X4F22NVbUGs;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.X4F22NVbUGs = value;
        }

        [Category("Appearance"), DefaultValue(0)]
        public FastReport.HorzAlign HorzAlign
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cDy22g6Iv2J;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.cDy22g6Iv2J = value;
        }

        [Category("Appearance"), DefaultValue(0)]
        public FastReport.VertAlign VertAlign
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pMq22VMVUa7;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pMq22VMVUa7 = value;
        }

        [Editor(typeof(AngleEditor), typeof(UITypeEditor)), DefaultValue(0), Category("Appearance")]
        public int Angle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iYr22oOZck8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.iYr22oOZck8 = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool RightToLeft
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aim22pMr1XR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aim22pMr1XR = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool WordWrap
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zGW22Yxg7cR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zGW22Yxg7cR = value;
        }

        [DefaultValue(false), Category("Appearance")]
        public bool Underlines
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VQt22AGW0tN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VQt22AGW0tN = value;
        }

        [Category("Appearance")]
        public System.Drawing.Font Font
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UE422l8tWHD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.UE422l8tWHD = value;
                if (!string.IsNullOrEmpty(base.Style))
                {
                    base.Style = "";
                }
            }
        }

        [Editor(typeof(FillEditor), typeof(UITypeEditor)), Category("Appearance")]
        public FillBase TextFill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.av122kI5bx2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("TextFill");
                }
                this.av122kI5bx2 = value;
                if (!string.IsNullOrEmpty(base.Style))
                {
                    base.Style = "";
                }
            }
        }

        [Category("Appearance")]
        public FastReport.TextOutline TextOutline
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.o202284k4H6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.o202284k4H6 = value;
        }

        [Browsable(false)]
        public Color TextColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.TextFill is SolidFill) ? (this.TextFill as SolidFill).Color : Color.Black;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TextFill = new SolidFill(value);
        }

        [Category("Behavior"), DefaultValue(0)]
        public StringTrimming Trimming
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dib225cBvjQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dib225cBvjQ = value;
        }

        [DefaultValue((float) 1f), Category("Appearance")]
        public float FontWidthRatio
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.U6a22nuo2La;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.U6a22nuo2La = value;
        }

        [TypeConverter(typeof(UnitsConverter)), DefaultValue((float) 0f), Category("Appearance")]
        public float LineHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jXL224xQLQJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jXL224xQLQJ = value;
        }

        [Category("Appearance"), DefaultValue((float) 0f)]
        public float FirstTabOffset
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.YI622XPy7OQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.YI622XPy7OQ = value;
        }

        [Category("Appearance"), DefaultValue((float) 58f)]
        public float TabWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lJS22M47Tlb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lJS22M47Tlb = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool Clip
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gRn22iJc0em;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gRn22iJc0em = value;
        }

        [Category("Data"), Editor(typeof(e27iKAqMuhXD4iZGoWq), typeof(UITypeEditor))]
        public ConditionCollection Highlight =>
            this.lix22SxuEmh;

        [Category("Behavior"), DefaultValue(false)]
        public bool Wysiwyg
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xEy227f1bMX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xEy227f1bMX = value;
        }

        [Browsable(false)]
        public bool ForceJustify
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sKC221rlii3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sKC221rlii3 = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool HtmlTags
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HZP22O5POrW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HZP22O5POrW = value;
        }

        [DefaultValue((float) 0f), Category("Appearance"), TypeConverter(typeof(UnitsConverter))]
        public float ParagraphOffset
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.eA022LB8iEy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.eA022LB8iEy = value;
        }

        public override float Left
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Left;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Left = value;
                if (this.f4g22Z9bOa5())
                {
                    this.PEl2ZPsnZVX();
                }
            }
        }

        public override float Top
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Top;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Top = value;
                if (this.f4g22Z9bOa5())
                {
                    this.PEl2ZPsnZVX();
                }
            }
        }

        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Width = value;
                if (this.f4g22Z9bOa5())
                {
                    this.PEl2ZPsnZVX();
                }
            }
        }

        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Height = value;
                if (this.f4g22Z9bOa5())
                {
                    this.PEl2ZPsnZVX();
                }
            }
        }
    }
}

