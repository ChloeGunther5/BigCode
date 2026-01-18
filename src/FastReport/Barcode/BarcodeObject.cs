namespace FastReport.Barcode
{
    using FastReport;
    using FastReport.Code;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Forms;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using jk9JCEWEYuQTqAPlfXM;
    using KQKapn6p4miSaqA6D9M;
    using mwln0sAE2iNBppVNVoJ;
    using OPY2nPJf5U9Ht5vxIXu;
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
    using XsaVgWABBwBs3gb2YXd;

    public class BarcodeObject : ReportComponentBase, IHasEditor
    {
        private int wSnIdzPlMCy;
        private bool uTKI6ZFSWQ8;
        private BarcodeBase skjI62yMHES;
        private string qaII6IXLpqC;
        private string GlGI6gBWhQN;
        private string BidI6VAciKv;
        private bool mm9I6oNF8cr;
        private System.Windows.Forms.Padding D37I6pQkK22;
        private float aMVI6YQH5Hd;
        private bool AgII6AmxJxp;
        private string ml5I6lQX4KV;
        private string sXCI6kgEHuP;
        private bool MtRI680kNGC;
        private string yHMI659DI2o;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeObject()
        {
            this.Barcode = new Barcode39();
            this.AutoSize = true;
            this.DataColumn = "";
            this.Expression = "";
            this.Text = "12345678";
            this.ShowText = true;
            System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding();
            this.Padding = padding;
            this.Zoom = 1f;
            this.HideIfNoData = true;
            this.NoDataText = "";
            this.AllowExpressions = false;
            this.Brackets = "[,]";
            base.SetFlags(Flags.HasSmartTag, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            BarcodeObject obj2 = source as BarcodeObject;
            this.Barcode = obj2.Barcode.Clone();
            this.Angle = obj2.Angle;
            this.AutoSize = obj2.AutoSize;
            this.DataColumn = obj2.DataColumn;
            this.Expression = obj2.Expression;
            this.Text = obj2.Text;
            this.ShowText = obj2.ShowText;
            this.Padding = obj2.Padding;
            this.Zoom = obj2.Zoom;
            this.HideIfNoData = obj2.HideIfNoData;
            this.NoDataText = obj2.NoDataText;
            this.Brackets = obj2.Brackets;
            this.AllowExpressions = obj2.AllowExpressions;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            bool flag = false;
            string s = "";
            if (string.IsNullOrEmpty(this.Text))
            {
                flag = true;
                s = this.NoDataText;
            }
            else
            {
                try
                {
                    this.JlnIdJDnYHb();
                }
                catch (Exception exception1)
                {
                    flag = true;
                    s = exception1.Message;
                }
            }
            base.Draw(e);
            if (!flag)
            {
                this.KddIdcr2lSj(e);
            }
            else
            {
                e.Graphics.DrawString(s, FNF0rwJJ4ldsuMELpeu.Xn2ISWyvYbI(), Brushes.Red, new RectangleF(this.AbsLeft * e.ScaleX, this.AbsTop * e.ScaleY, this.Width * e.ScaleX, this.Height * e.ScaleY));
            }
            base.DrawMarkers(e);
            this.Border.Draw(e, new RectangleF(this.AbsLeft, this.AbsTop, this.Width, this.Height));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new NNJiLD69bqcxq3VfAsS(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                object columnValue = base.Report.GetColumnValue(this.DataColumn);
                this.Text = (columnValue == null) ? "" : columnValue.ToString();
            }
            else if (!string.IsNullOrEmpty(this.Expression))
            {
                object obj3 = base.Report.Calc(this.Expression);
                this.Text = (obj3 == null) ? "" : obj3.ToString();
            }
            else if (this.AllowExpressions && !string.IsNullOrEmpty(this.sXCI6kgEHuP))
            {
                string[] strArray = this.sXCI6kgEHuP.Split(new char[] { ',' });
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
                            string str2 = base.Report.Calc(expression).ToString();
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
            if (this.Visible)
            {
                this.Visible = !string.IsNullOrEmpty(this.Text) || !this.HideIfNoData;
            }
            if (this.Visible)
            {
                try
                {
                    this.JlnIdJDnYHb();
                }
                catch
                {
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            list.AddRange(base.GetExpressions());
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                list.Add(this.DataColumn);
            }
            if (!string.IsNullOrEmpty(this.Expression))
            {
                list.Add(this.Expression);
            }
            else if (this.AllowExpressions && !string.IsNullOrEmpty(this.Brackets))
            {
                string[] strArray = this.Brackets.Split(new char[] { ',' });
                list.AddRange(CodeUtils.GetExpressions(this.Text, strArray[0], strArray[1]));
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SizeF GetPreferredSize() => 
            !(base.Page as ReportPage).IsImperialUnitsUsed ? new SizeF(Units.Centimeters * 2.5f, Units.Centimeters * 2.5f) : new SizeF(Units.Inches * 1f, Units.Inches * 1f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SmartTagBase GetSmartTag() => 
            new OOQNjbAZy0R5DAyZq4O(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private TextRenderingHint HCxIdrcibCp(TextQuality  )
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
        public bool InvokeEditor()
        {
            bool flag = false;
            bool isRichBarcode = false;
            if ((this.Barcode is BarcodeQR) || (this.Barcode is BarcodeAztec))
            {
                isRichBarcode = true;
            }
            using (BarcodeEditorForm form = new BarcodeEditorForm(this.Text, base.Report, this.Brackets, isRichBarcode))
            {
                if (!form.IsDisposed && (form.ShowDialog() == DialogResult.OK))
                {
                    this.AllowExpressions = true;
                    this.Text = form.Result;
                    flag = true;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe void JlnIdJDnYHb()
        {
            this.y04IdupXZfA();
            SizeF ef = this.Barcode.N5Pjwc06Otd();
            SizeF* efPtr1 = &ef;
            efPtr1.Width *= this.Zoom;
            SizeF* efPtr2 = &ef;
            efPtr2.Height *= this.Zoom;
            if (this.AutoSize)
            {
                if ((this.Angle == 0) || (this.Angle == 180))
                {
                    this.Width = ef.Width + this.Padding.Horizontal;
                    if (ef.Height > 0f)
                    {
                        this.Height = ef.Height + this.Padding.Vertical;
                    }
                }
                else if ((this.Angle == 90) || (this.Angle == 270))
                {
                    this.Height = ef.Width + this.Padding.Vertical;
                    if (ef.Height > 0f)
                    {
                        this.Width = ef.Height + this.Padding.Horizontal;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KddIdcr2lSj(FRPaintEventArgs  )
        {
            RectangleF displayRect = new RectangleF((this.AbsLeft + this.Padding.Left) *  .ScaleX, (this.AbsTop + this.Padding.Top) *  .ScaleY, (this.Width - this.Padding.Horizontal) *  .ScaleX, (this.Height - this.Padding.Vertical) *  .ScaleY);
            Graphics g =  .Graphics;
            GraphicsState gstate = g.Save();
            try
            {
                Report report = base.Report;
                if (report != null)
                {
                    if (report.SmoothGraphics)
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                    }
                    g.TextRenderingHint = this.HCxIdrcibCp(report.TextQuality);
                }
                this.skjI62yMHES.Buejwnoa50m(g, displayRect);
            }
            finally
            {
                g.Restore(gstate);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int flags)
        {
            this.Barcode = (BarcodeBase) Activator.CreateInstance(fX3jFhWZvaZoFmgpUtb.JnLI6SNth41[flags].zwKI67nAAIP);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            base.RestoreState();
            this.Text = this.yHMI659DI2o;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            base.SaveState();
            this.yHMI659DI2o = this.Text;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            BarcodeObject diffObject = writer.DiffObject as BarcodeObject;
            base.Serialize(writer);
            if (this.Angle != diffObject.Angle)
            {
                writer.WriteInt("Angle", this.Angle);
            }
            if (this.AutoSize != diffObject.AutoSize)
            {
                writer.WriteBool("AutoSize", this.AutoSize);
            }
            if (this.DataColumn != diffObject.DataColumn)
            {
                writer.WriteStr("DataColumn", this.DataColumn);
            }
            if (this.Expression != diffObject.Expression)
            {
                writer.WriteStr("Expression", this.Expression);
            }
            if (this.Text != diffObject.Text)
            {
                writer.WriteStr("Text", this.Text);
            }
            if (this.ShowText != diffObject.ShowText)
            {
                writer.WriteBool("ShowText", this.ShowText);
            }
            if (this.Padding != diffObject.Padding)
            {
                writer.WriteValue("Padding", this.Padding);
            }
            if (this.Zoom != diffObject.Zoom)
            {
                writer.WriteFloat("Zoom", this.Zoom);
            }
            if (this.HideIfNoData != diffObject.HideIfNoData)
            {
                writer.WriteBool("HideIfNoData", this.HideIfNoData);
            }
            if (this.NoDataText != diffObject.NoDataText)
            {
                writer.WriteStr("NoDataText", this.NoDataText);
            }
            if (this.AllowExpressions != diffObject.AllowExpressions)
            {
                writer.WriteBool("AllowExpressions", this.AllowExpressions);
            }
            if (this.Brackets != diffObject.Brackets)
            {
                writer.WriteStr("Brackets", this.Brackets);
            }
            this.Barcode.Serialize(writer, "Barcode.", diffObject.Barcode);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool w8dIdyi4lgw()
        {
            System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding();
            return (this.Padding != padding);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void y04IdupXZfA()
        {
            this.skjI62yMHES.rOZjwa6v2Am(this.Text, this.ShowText, this.Angle, this.Zoom);
        }

        [Category("Appearance"), Editor(typeof(adGE8kAeS62nH77VUTv), typeof(UITypeEditor))]
        public BarcodeBase Barcode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.skjI62yMHES;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                value ??= new Barcode39();
                this.skjI62yMHES = value;
            }
        }

        [Browsable(false)]
        public string SymbologyName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Barcode.Name;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.SymbologyName != value)
                {
                    Type type = fX3jFhWZvaZoFmgpUtb.LZJI6XLOV22(value);
                    this.Barcode = Activator.CreateInstance(type) as BarcodeBase;
                }
            }
        }

        [DefaultValue(0), Category("Appearance")]
        public int Angle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wSnIdzPlMCy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.wSnIdzPlMCy = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool AutoSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uTKI6ZFSWQ8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uTKI6ZFSWQ8 = value;
        }

        [Editor(typeof(DataColumnEditor), typeof(UITypeEditor)), Category("Data")]
        public string DataColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.qaII6IXLpqC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.qaII6IXLpqC = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GlGI6gBWhQN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.GlGI6gBWhQN = value;
        }

        [Category("Data"), DefaultValue(false)]
        public bool AllowExpressions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MtRI680kNGC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MtRI680kNGC = value;
        }

        [Category("Data")]
        public string Brackets
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sXCI6kgEHuP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sXCI6kgEHuP = value;
        }

        [DefaultValue(true), Category("Behavior")]
        public bool ShowText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mm9I6oNF8cr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mm9I6oNF8cr = value;
        }

        [Category("Data")]
        public string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BidI6VAciKv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.BidI6VAciKv = value;
        }

        [Category("Layout")]
        public System.Windows.Forms.Padding Padding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.D37I6pQkK22;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.D37I6pQkK22 = value;
        }

        [DefaultValue((float) 1f), Category("Appearance")]
        public float Zoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aMVI6YQH5Hd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aMVI6YQH5Hd = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool HideIfNoData
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.AgII6AmxJxp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.AgII6AmxJxp = value;
        }

        [Category("Data")]
        public string NoDataText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ml5I6lQX4KV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ml5I6lQX4KV = value;
        }
    }
}

