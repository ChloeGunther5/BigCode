namespace FastReport
{
    using FastReport.Format;
    using FastReport.Utils;
    using huTdSGGqEXXJfaZmocs;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class TextObjectBase : BreakableComponent, ISearchable
    {
        private string Vl7R4kEDQ6 = "";
        private object VcfR1XiomD;
        private bool q0RRO7bVmA = true;
        private string MthRvJyd6F = "[,]";
        private System.Windows.Forms.Padding BodRNDFK8k = new System.Windows.Forms.Padding(2, 0, 2, 0);
        private bool EDURLbq4hO;
        private string DNJRTgQqAD = "";
        private string EU1Rs0h5vf = "";
        private FormatCollection dQrRtrewUK = new FormatCollection();
        private FastReport.ProcessAt R4tRRlEq0k;
        private FastReport.Duplicates scTRCGxWuB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TextObjectBase()
        {
            this.dQrRtrewUK.Add(new GeneralFormat());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            TextObjectBase base2 = source as TextObjectBase;
            this.Text = base2.Text;
            this.Padding = base2.Padding;
            this.AllowExpressions = base2.AllowExpressions;
            this.Brackets = base2.Brackets;
            this.HideZeros = base2.HideZeros;
            this.HideValue = base2.HideValue;
            this.NullValue = base2.NullValue;
            this.ProcessAt = base2.ProcessAt;
            this.Formats.Assign(base2.Formats);
            this.Duplicates = base2.Duplicates;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void AssignFormat(ReportComponentBase source)
        {
            base.AssignFormat(source);
            TextObjectBase base2 = source as TextObjectBase;
            if (base2 != null)
            {
                this.Formats.Assign(base2.Formats);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool C79R5x4IhW() => 
            ((this.dQrRtrewUK.Count != 1) || (this.dQrRtrewUK[0] is GeneralFormat)) ? (this.dQrRtrewUK.Count > 1) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DeserializeSubItems(FRReader reader)
        {
            if (string.Compare(reader.ItemName, "Formats", true) == 0)
            {
                reader.Read(this.Formats);
            }
            else
            {
                base.DeserializeSubItems(reader);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void DrawSearchHighlight(FRPaintEventArgs e, CharacterRange range)
        {
            RectangleF rect = new RectangleF(this.AbsLeft * e.ScaleX, this.AbsTop * e.ScaleY, this.Width * e.ScaleX, this.Height * e.ScaleY);
            using (Brush brush = new SolidBrush(Color.FromArgb(0x80, SystemColors.Highlight)))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string E5ARXkOoSF(string  )
        {
            string[] strArray = this.Brackets.Split(new char[] { ',' });
            return (strArray[0] +   + strArray[1]);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void ExtractMacros()
        {
            this.Text = base.ExtractDefaultMacros(this.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string jEcRS8My9N(object  , int  )
        {
            this.VcfR1XiomD =  ;
            string nullValue = "";
            if ((  == null) || (  is DBNull))
            {
                nullValue = this.NullValue;
            }
            else
            {
                nullValue = (  >= this.Formats.Count) ? this.Format.FormatValue( ) : this.Formats[ ].FormatValue( );
                if (!string.IsNullOrEmpty(this.HideValue) && ( .ToString() == this.HideValue))
                {
                    nullValue = "";
                }
                if (this.HideZeros)
                {
                    Variant variant = new Variant( );
                    if ((variant.IsNumeric && (variant == 0)) || (variant.IsDate && (variant.ToDateTime() == DateTime.MinValue)))
                    {
                        nullValue = "";
                    }
                }
            }
            return nullValue;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string rPgRi7eTMd(object  ) => 
            this.jEcRS8My9N( , 0);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CharacterRange[] SearchText(string text, bool matchCase, bool wholeWord)
        {
            List<CharacterRange> list = new List<CharacterRange>();
            string str = " `-=[];',./~!@#$%^&*()+{}:\"<>?\\|\r\n\t";
            int startIndex = 0;
            while (true)
            {
                if (startIndex < this.Text.Length)
                {
                    int first = this.Text.IndexOf(text, startIndex, matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
                    if (first >= 0)
                    {
                        bool flag = false;
                        if (wholeWord)
                        {
                            if ((first > 0) && (str.IndexOf(this.Text[first - 1]) == -1))
                            {
                                flag = true;
                            }
                            if (((first + text.Length) < this.Text.Length) && (str.IndexOf(this.Text[first + text.Length]) == -1))
                            {
                                flag = true;
                            }
                        }
                        if (!flag)
                        {
                            list.Add(new CharacterRange(first, text.Length));
                        }
                        startIndex = first + text.Length;
                        continue;
                    }
                }
                if (list.Count <= 0)
                {
                    return null;
                }
                return new CharacterRange[] { list[0] };
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            TextObjectBase diffObject = writer.DiffObject as TextObjectBase;
            base.Serialize(writer);
            if (this.Text != diffObject.Text)
            {
                writer.WriteStr("Text", this.Text);
            }
            if (this.Padding != diffObject.Padding)
            {
                writer.WriteValue("Padding", this.Padding);
            }
            if (writer.SerializeTo != SerializeTo.Preview)
            {
                if (this.AllowExpressions != diffObject.AllowExpressions)
                {
                    writer.WriteBool("AllowExpressions", this.AllowExpressions);
                }
                if (this.Brackets != diffObject.Brackets)
                {
                    writer.WriteStr("Brackets", this.Brackets);
                }
                if (this.HideZeros != diffObject.HideZeros)
                {
                    writer.WriteBool("HideZeros", this.HideZeros);
                }
                if (this.HideValue != diffObject.HideValue)
                {
                    writer.WriteStr("HideValue", this.HideValue);
                }
                if (this.NullValue != diffObject.NullValue)
                {
                    writer.WriteStr("NullValue", this.NullValue);
                }
                if (this.ProcessAt != diffObject.ProcessAt)
                {
                    writer.WriteValue("ProcessAt", this.ProcessAt);
                }
                if (this.Duplicates != diffObject.Duplicates)
                {
                    writer.WriteValue("Duplicates", this.Duplicates);
                }
            }
            if (this.Formats.Count > 1)
            {
                writer.Write(this.Formats);
            }
            else
            {
                this.Format.Serialize(writer, "Format.", diffObject.Format);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string sW3RMPHF2A(string  )
        {
            string[] strArray = this.Brackets.Split(new char[] { ',' });
            if ( .StartsWith(strArray[0]))
            {
                  =  .Remove(0, strArray[0].Length);
            }
            if ( .EndsWith(strArray[1]))
            {
                  =  .Remove( .Length - strArray[1].Length);
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool U3HRkTAGOn() => 
            this.Brackets != "[,]";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void uAfRnyFrXo(object  )
        {
            this.VcfR1XiomD =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool vQ9R8o9yC1() => 
            this.Padding != new System.Windows.Forms.Padding(2, 0, 2, 0);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string WB2R7aKXtE(string  , int  )
        {
            string str;
            try
            {
                str = this.jEcRS8My9N(base.Report.Calc( ),  );
            }
            catch (Exception exception)
            {
                string[] strArray = new string[] { this.Name, ": ", Res.Get("Messages,ErrorInExpression"), ": ",   };
                throw new Exception(string.Concat(strArray), exception.InnerException);
            }
            return str;
        }

        [Category("Data"), DefaultValue(true)]
        public bool AllowExpressions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q0RRO7bVmA;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q0RRO7bVmA = value;
        }

        [Category("Data")]
        public string Brackets
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MthRvJyd6F;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MthRvJyd6F = value;
        }

        [Category("Data")]
        public virtual string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                !this.Vl7R4kEDQ6.ToUpperInvariant().Equals("DEMO VERSION") ? this.Vl7R4kEDQ6 : "";
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Vl7R4kEDQ6 = value;
        }

        [Category("Layout")]
        public System.Windows.Forms.Padding Padding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BodRNDFK8k;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.BodRNDFK8k = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool HideZeros
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EDURLbq4hO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EDURLbq4hO = value;
        }

        [Category("Behavior")]
        public string HideValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DNJRTgQqAD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DNJRTgQqAD = value;
        }

        [Category("Behavior")]
        public string NullValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EU1Rs0h5vf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EU1Rs0h5vf = value;
        }

        [Editor(typeof(u0lyGGGANkOORwOeXmC), typeof(UITypeEditor)), Category("Data")]
        public FormatBase Format
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.dQrRtrewUK.Count == 0) ? new GeneralFormat() : this.dQrRtrewUK[0];
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                value ??= new GeneralFormat();
                if (this.dQrRtrewUK.Count == 0)
                {
                    this.dQrRtrewUK.Add(value);
                }
                else
                {
                    this.dQrRtrewUK[0] = value;
                }
            }
        }

        [DefaultValue(0), Category("Behavior")]
        public FastReport.ProcessAt ProcessAt
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.R4tRRlEq0k;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.R4tRRlEq0k = value;
        }

        [Browsable(false)]
        public FormatCollection Formats =>
            this.dQrRtrewUK;

        [Category("Behavior"), DefaultValue(0)]
        public FastReport.Duplicates Duplicates
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.scTRCGxWuB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.scTRCGxWuB = value;
        }

        [Browsable(false)]
        public object Value =>
            this.VcfR1XiomD;
    }
}

