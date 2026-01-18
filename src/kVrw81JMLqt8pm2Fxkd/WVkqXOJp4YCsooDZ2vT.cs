namespace kVrw81JMLqt8pm2Fxkd
{
    using FastReport;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    internal class WVkqXOJp4YCsooDZ2vT
    {
        private List<dtkchDJUM11tCf3B7rl> SMMIvAnGWHf = new List<dtkchDJUM11tCf3B7rl>();
        private string FY6IvlB56Yu;
        private Graphics WgIIvkqtOay;
        private System.Drawing.Font cwRIv8YqxRV;
        private Brush uPMIv5jgqLC;
        private Pen PiNIvnDsmY2;
        private RectangleF WXFIvXaPvdp;
        private StringFormat hd4IvMx9fEL;
        private FastReport.HorzAlign ubxIvi2pspH;
        private FastReport.VertAlign ctLIvSo5nJH;
        private float JPEIv76I51b;
        private float gn1Iv4AZegr;
        private int cnyIv1m2029;
        private float MJ6IvOglJJV;
        private bool uliIvvExiUh;
        private bool DZFIvN6KKfg;
        private bool lFpIvLTUEU3;
        private bool VMaIvTeEnjq;
        private float lA0IvsjVLuD;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe WVkqXOJp4YCsooDZ2vT(string  , Graphics  , System.Drawing.Font  , Brush  , Pen  , RectangleF  , StringFormat  , FastReport.HorzAlign  , FastReport.VertAlign  , float  , int  , float  , bool  , bool  , bool  , bool  )
        {
            this.FY6IvlB56Yu =  ;
            this.WgIIvkqtOay =  ;
            this.cwRIv8YqxRV =  ;
            this.uPMIv5jgqLC =  ;
            this.PiNIvnDsmY2 =  ;
            this.WXFIvXaPvdp =  ;
            this.hd4IvMx9fEL =  ;
            this.ubxIvi2pspH =  ;
            this.ctLIvSo5nJH =  ;
            this.JPEIv76I51b =  ;
            this.gn1Iv4AZegr =  .GetHeight( );
            if (this.JPEIv76I51b == 0f)
            {
                this.JPEIv76I51b = this.gn1Iv4AZegr;
            }
            this.cnyIv1m2029 =   % 360;
            this.MJ6IvOglJJV =  ;
            this.uliIvvExiUh =  ;
            this.DZFIvN6KKfg =  ;
            this.lFpIvLTUEU3 =  ;
            this.VMaIvTeEnjq =  ;
            this.lA0IvsjVLuD =  .MeasureString(" ",  ).Width;
            StringFormatFlags formatFlags = this.Format.FormatFlags;
            StringTrimming trimming = this.Format.Trimming;
            if (this.WordWrap)
            {
                this.Format.Trimming = StringTrimming.Word;
            }
            if (this.Angle != 0)
            {
                this.WXFIvXaPvdp.X = -this.WlVIO0YGQp3().Width / 2f;
                this.WXFIvXaPvdp.Y = -this.WlVIO0YGQp3().Height / 2f;
                if (((this.Angle >= 90) && (this.Angle < 180)) || ((this.Angle >= 270) && (this.Angle < 360)))
                {
                    this.WXFIvXaPvdp = new RectangleF(this.WlVIO0YGQp3().Y, this.WlVIO0YGQp3().X, this.WlVIO0YGQp3().Height, this.WlVIO0YGQp3().Width);
                }
            }
            RectangleF* efPtr1 = &this.WXFIvXaPvdp;
            efPtr1.X /= this.AM8IOypM8a8();
            RectangleF* efPtr2 = &this.WXFIvXaPvdp;
            efPtr2.Width /= this.AM8IOypM8a8();
            this.ISMIOCctvki( );
            this.MMEIOj73sFS();
            this.WXFIvXaPvdp =  ;
            this.Format.FormatFlags = formatFlags;
            this.Format.Trimming = trimming;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Color a5dIOa1l0GX() => 
            (this.uPMIv5jgqLC is SolidBrush) ? (this.uPMIv5jgqLC as SolidBrush).Color : Color.Black;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool afGIvVD7Anm() => 
            this.VMaIvTeEnjq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Pen aFYIOqB3E1B() => 
            this.PiNIvnDsmY2;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float AM8IOypM8a8() => 
            this.MJ6IvOglJJV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float cv2IvpRpHbF() => 
            this.lA0IvsjVLuD;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Brush D8BIOFvINp7() => 
            this.uPMIv5jgqLC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Graphics DvlIObv273Z() => 
            this.WgIIvkqtOay;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ge0IOEJmBS7()
        {
            GraphicsState gstate = this.DvlIObv273Z().Save();
            this.DvlIObv273Z().SetClip(this.WlVIO0YGQp3(), CombineMode.Intersect);
            StringAlignment alignment = this.Format.Alignment;
            StringAlignment lineAlignment = this.Format.LineAlignment;
            this.Format.Alignment = StringAlignment.Near;
            this.Format.LineAlignment = StringAlignment.Near;
            if (this.Angle != 0)
            {
                this.DvlIObv273Z().TranslateTransform(this.WlVIO0YGQp3().Left + (this.WlVIO0YGQp3().Width / 2f), this.WlVIO0YGQp3().Top + (this.WlVIO0YGQp3().Height / 2f));
                this.DvlIObv273Z().RotateTransform((float) this.Angle);
            }
            this.DvlIObv273Z().ScaleTransform(this.AM8IOypM8a8(), 1f);
            foreach (dtkchDJUM11tCf3B7rl cfbrl in this.t1UIOWMdg0m())
            {
                cfbrl.ilIIvEKU1kb();
            }
            this.Format.Alignment = alignment;
            this.Format.LineAlignment = lineAlignment;
            this.DvlIObv273Z().Restore(gstate);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ISMIOCctvki(string  )
        {
            Yb3DR4JZguShJYGBcQy qy = new Yb3DR4JZguShJYGBcQy(this.Font.Style, this.a5dIOa1l0GX(), (EFukLSJNFTcFVNXFmIs) 0);
            int num = 0;
            foreach (string str in  .Split(new char[] { '\n' }))
            {
                string str2 = str;
                if ((str2.Length > 0) && (str2[str2.Length - 1] == '\r'))
                {
                    str2 = str2.Remove(str2.Length - 1);
                }
                dtkchDJUM11tCf3B7rl item = new dtkchDJUM11tCf3B7rl(str2, this, num);
                this.SMMIvAnGWHf.Add(item);
                if (this.HtmlTags)
                {
                    qy = item.yV6IvCsLTM8(qy);
                }
                else
                {
                    item.uo1IvRRp8da();
                }
                num += str.Length + 1;
            }
            for (int i = this.SMMIvAnGWHf.Count - 1; (i >= 0) && this.SMMIvAnGWHf[i].hF2Iveh6JCW(); i--)
            {
                this.SMMIvAnGWHf.RemoveAt(i);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float iXoIO92AZGU(out int  , out Yb3DR4JZguShJYGBcQy  )
        {
              = 0;
              = null;
            float num = 0f;
            float height = this.WlVIO0YGQp3().Height;
            if (this.LineHeight > height)
            {
                return 0f;
            }
            foreach (dtkchDJUM11tCf3B7rl cfbrl in this.t1UIOWMdg0m())
            {
                foreach (KNkMvwJimxeAYxX9FAE xxfae in cfbrl.CGoIvUVYxv1())
                {
                    num += this.LineHeight;
                    if ((  == 0) && (num > height))
                    {
                          = xxfae.FBYIvu7rwJ6();
                        if (this.HtmlTags)
                        {
                              = xxfae.Style;
                        }
                    }
                }
            }
              ??= this.FY6IvlB56Yu.Length;
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float J4bIOGML55F()
        {
            float width = 0f;
            foreach (dtkchDJUM11tCf3B7rl cfbrl in this.t1UIOWMdg0m())
            {
                foreach (KNkMvwJimxeAYxX9FAE xxfae in cfbrl.CGoIvUVYxv1())
                {
                    if (width < xxfae.Width)
                    {
                        width = xxfae.Width;
                    }
                }
            }
            return (width + this.lA0IvsjVLuD);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MMEIOj73sFS()
        {
            float num = 0f;
            foreach (dtkchDJUM11tCf3B7rl cfbrl in this.t1UIOWMdg0m())
            {
                num += cfbrl.CGoIvUVYxv1().Count * this.LineHeight;
            }
            float top = this.WlVIO0YGQp3().Top;
            if (this.VertAlign == FastReport.VertAlign.Center)
            {
                top += (this.WlVIO0YGQp3().Height - num) / 2f;
            }
            else if (this.VertAlign == FastReport.VertAlign.Bottom)
            {
                top += (this.WlVIO0YGQp3().Height - num) - 1f;
            }
            for (int i = 0; i < this.t1UIOWMdg0m().Count; i++)
            {
                dtkchDJUM11tCf3B7rl cfbrl2 = this.t1UIOWMdg0m()[i];
                cfbrl2.NFxIvjyfoyr((i == (this.t1UIOWMdg0m().Count - 1)) && this.ForceJustify);
                foreach (KNkMvwJimxeAYxX9FAE xxfae in cfbrl2.CGoIvUVYxv1())
                {
                    xxfae.Top = top;
                    xxfae.jFHIvmvemQ3();
                    top += this.LineHeight;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float OthIOdu90rg() => 
            this.gn1Iv4AZegr;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float PEsIvZC6WIp()
        {
            float firstTabOffset = 0f;
            float[] tabStops = this.Format.GetTabStops(out firstTabOffset);
            return ((tabStops.Length <= 0) ? 0f : tabStops[0]);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public List<dtkchDJUM11tCf3B7rl> t1UIOWMdg0m() => 
            this.SMMIvAnGWHf;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float W5SIO3AHAGU(float  )
        {
            float num = this.PEsIvZC6WIp();
            float tabSize = this.TabSize;
            int num3 = (int) ((  - num) / tabSize);
            return ((  >= num) ? (((num3 + 1) * tabSize) + num) : num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RectangleF WlVIO0YGQp3() => 
            this.WXFIvXaPvdp;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float XX5IOUUN6l7()
        {
            int num = 0;
            Yb3DR4JZguShJYGBcQy qy = null;
            return this.iXoIO92AZGU(out num, out qy);
        }

        public System.Drawing.Font Font =>
            this.cwRIv8YqxRV;

        public StringFormat Format =>
            this.hd4IvMx9fEL;

        public FastReport.HorzAlign HorzAlign =>
            this.ubxIvi2pspH;

        public FastReport.VertAlign VertAlign =>
            this.ctLIvSo5nJH;

        public float LineHeight =>
            this.JPEIv76I51b;

        public int Angle =>
            this.cnyIv1m2029;

        public bool ForceJustify =>
            this.uliIvvExiUh;

        public bool Wysiwyg =>
            this.DZFIvN6KKfg;

        public bool HtmlTags =>
            this.lFpIvLTUEU3;

        public float TabSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                float firstTabOffset = 0f;
                float[] tabStops = this.Format.GetTabStops(out firstTabOffset);
                return ((tabStops.Length <= 1) ? 0f : tabStops[1]);
            }
        }

        public bool WordWrap =>
            (this.Format.FormatFlags & StringFormatFlags.NoWrap) == 0;

        public bool RightToLeft =>
            (this.Format.FormatFlags & StringFormatFlags.DirectionRightToLeft) != 0;

        internal class dtkchDJUM11tCf3B7rl
        {
            private List<WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE> fZSIvhW4sjH = new List<WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE>();
            private WVkqXOJp4YCsooDZ2vT fKpIvFl2dGW;
            private string WXGIvDtEgtV;
            private int tevIvqDPpvl;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public dtkchDJUM11tCf3B7rl(string  , WVkqXOJp4YCsooDZ2vT  , int  )
            {
                this.WXGIvDtEgtV =  ;
                this.fKpIvFl2dGW =  ;
                this.tevIvqDPpvl =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private int ayaIvtdtIW8(string  )
            {
                int charactersFitted = 0;
                int linesFilled = 0;
                this.I8tIvGswlgI().DvlIObv273Z().MeasureString( , this.I8tIvGswlgI().Font, new SizeF(this.I8tIvGswlgI().WlVIO0YGQp3().Width, this.I8tIvGswlgI().OthIOdu90rg() + 1f), this.I8tIvGswlgI().Format, out charactersFitted, out linesFilled);
                return charactersFitted;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public List<WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE> CGoIvUVYxv1() => 
                this.fZSIvhW4sjH;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public bool hF2Iveh6JCW() => 
                string.IsNullOrEmpty(this.WXGIvDtEgtV);

            [MethodImpl(MethodImplOptions.NoInlining)]
            public WVkqXOJp4YCsooDZ2vT I8tIvGswlgI() => 
                this.fKpIvFl2dGW;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void ilIIvEKU1kb()
            {
                foreach (WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE xxfae in this.CGoIvUVYxv1())
                {
                    xxfae.lAYIv0xYiLR();
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void NFxIvjyfoyr(bool  )
            {
                for (int i = 0; i < this.CGoIvUVYxv1().Count; i++)
                {
                    HorzAlign horzAlign = this.I8tIvGswlgI().HorzAlign;
                    if ((horzAlign == HorzAlign.Justify) && ((i == (this.CGoIvUVYxv1().Count - 1)) && ! ))
                    {
                        horzAlign = HorzAlign.Left;
                    }
                    this.CGoIvUVYxv1()[i].q4eIvaA5Hfj(horzAlign);
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void uo1IvRRp8da()
            {
                string wXGIvDtEgtV = this.WXGIvDtEgtV;
                int length = 0;
                if (string.IsNullOrEmpty(wXGIvDtEgtV))
                {
                    this.fZSIvhW4sjH.Add(new WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE("", this, this.tevIvqDPpvl));
                }
                else if (this.I8tIvGswlgI().WordWrap)
                {
                    for (int i = this.tevIvqDPpvl; wXGIvDtEgtV.Length > 0; i += length)
                    {
                        length = this.ayaIvtdtIW8(wXGIvDtEgtV);
                        char[] trimChars = new char[] { ' ' };
                        string str2 = wXGIvDtEgtV.Substring(0, length).TrimEnd(trimChars);
                        this.fZSIvhW4sjH.Add(new WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE(str2, this, i));
                        wXGIvDtEgtV = wXGIvDtEgtV.Substring(length);
                    }
                }
                else
                {
                    string str3 = "…";
                    StringTrimming trimming = this.I8tIvGswlgI().Format.Trimming;
                    if (trimming == StringTrimming.EllipsisPath)
                    {
                        this.I8tIvGswlgI().Format.Trimming = StringTrimming.Character;
                    }
                    length = this.ayaIvtdtIW8(wXGIvDtEgtV);
                    switch (trimming)
                    {
                        case StringTrimming.Character:
                        case StringTrimming.Word:
                            wXGIvDtEgtV = wXGIvDtEgtV.Substring(0, length);
                            break;

                        case StringTrimming.EllipsisCharacter:
                        case StringTrimming.EllipsisWord:
                            if (length < wXGIvDtEgtV.Length)
                            {
                                wXGIvDtEgtV = wXGIvDtEgtV.Substring(0, length);
                                if (wXGIvDtEgtV.EndsWith(" "))
                                {
                                    wXGIvDtEgtV = wXGIvDtEgtV.Substring(0, wXGIvDtEgtV.Length - 1);
                                }
                                wXGIvDtEgtV = wXGIvDtEgtV + str3;
                            }
                            break;

                        case StringTrimming.EllipsisPath:
                            if (length < wXGIvDtEgtV.Length)
                            {
                                while (wXGIvDtEgtV.Length > 3)
                                {
                                    int num3 = wXGIvDtEgtV.Length / 2;
                                    string str4 = wXGIvDtEgtV.Substring(0, num3) + str3 + wXGIvDtEgtV.Substring(num3 + 1);
                                    if (this.ayaIvtdtIW8(str4) == str4.Length)
                                    {
                                        wXGIvDtEgtV = str4;
                                        break;
                                    }
                                    wXGIvDtEgtV = wXGIvDtEgtV.Remove(num3, 1);
                                }
                            }
                            break;

                        default:
                            break;
                    }
                    this.fZSIvhW4sjH.Add(new WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE(wXGIvDtEgtV, this, this.tevIvqDPpvl));
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public WVkqXOJp4YCsooDZ2vT.Yb3DR4JZguShJYGBcQy yV6IvCsLTM8(WVkqXOJp4YCsooDZ2vT.Yb3DR4JZguShJYGBcQy  )
            {
                WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE item = new WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE("", this, this.tevIvqDPpvl);
                this.fZSIvhW4sjH.Add(item);
                WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd njd = new WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd("", item);
                item.Fo8IvPBmYi0().Add(njd);
                string wXGIvDtEgtV = this.WXGIvDtEgtV;
                string str2 = "";
                float num = 0f;
                bool flag = true;
                int tevIvqDPpvl = this.tevIvqDPpvl;
                int startIndex = 0;
                while (true)
                {
                    while (true)
                    {
                        if (startIndex >= wXGIvDtEgtV.Length)
                        {
                            return  ;
                        }
                        if (wXGIvDtEgtV[startIndex] == '<')
                        {
                            WVkqXOJp4YCsooDZ2vT.Yb3DR4JZguShJYGBcQy qy = new WVkqXOJp4YCsooDZ2vT.Yb3DR4JZguShJYGBcQy( .FontStyle,  .Color,  .uNTINGLwKy9());
                            string str3 = "";
                            bool flag2 = false;
                            if ((startIndex + 3) <= wXGIvDtEgtV.Length)
                            {
                                flag2 = true;
                                str3 = wXGIvDtEgtV.Substring(startIndex, 3).ToLower();
                                if (str3 == "<b>")
                                {
                                    qy.FontStyle |= FontStyle.Bold;
                                }
                                else if (str3 == "<i>")
                                {
                                    qy.FontStyle |= FontStyle.Italic;
                                }
                                else if (str3 == "<u>")
                                {
                                    qy.FontStyle |= FontStyle.Underline;
                                }
                                else
                                {
                                    flag2 = false;
                                }
                                if (flag2)
                                {
                                    startIndex += 3;
                                }
                            }
                            if (!flag2 && (((startIndex + 4) <= wXGIvDtEgtV.Length) && (wXGIvDtEgtV[startIndex + 1] == '/')))
                            {
                                flag2 = true;
                                str3 = wXGIvDtEgtV.Substring(startIndex, 4).ToLower();
                                if (str3 == "</b>")
                                {
                                    qy.FontStyle &= ~FontStyle.Bold;
                                }
                                else if (str3 == "</i>")
                                {
                                    qy.FontStyle &= ~FontStyle.Italic;
                                }
                                else if (str3 == "</u>")
                                {
                                    qy.FontStyle &= ~FontStyle.Underline;
                                }
                                else
                                {
                                    flag2 = false;
                                }
                                if (flag2)
                                {
                                    startIndex += 4;
                                }
                            }
                            if (!flag2 && ((startIndex + 5) <= wXGIvDtEgtV.Length))
                            {
                                flag2 = true;
                                str3 = wXGIvDtEgtV.Substring(startIndex, 5).ToLower();
                                if (str3 == "<sub>")
                                {
                                    qy.meKIN38hsH2((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 1);
                                }
                                else if (str3 == "<sup>")
                                {
                                    qy.meKIN38hsH2((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 2);
                                }
                                else
                                {
                                    flag2 = false;
                                }
                                if (flag2)
                                {
                                    startIndex += 5;
                                }
                            }
                            if (!flag2 && (((startIndex + 6) <= wXGIvDtEgtV.Length) && (wXGIvDtEgtV[startIndex + 1] == '/')))
                            {
                                flag2 = true;
                                str3 = wXGIvDtEgtV.Substring(startIndex, 6).ToLower();
                                if (str3 == "</sub>")
                                {
                                    qy.meKIN38hsH2((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 0);
                                }
                                else if (str3 == "</sup>")
                                {
                                    qy.meKIN38hsH2((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 0);
                                }
                                else
                                {
                                    flag2 = false;
                                }
                                if (flag2)
                                {
                                    startIndex += 6;
                                }
                            }
                            if (!flag2 && (((startIndex + 8) <= wXGIvDtEgtV.Length) && (wXGIvDtEgtV.Substring(startIndex, 8).ToLower() == "<strike>")))
                            {
                                qy.FontStyle |= FontStyle.Strikeout;
                                flag2 = true;
                                startIndex += 8;
                            }
                            if (!flag2 && (((startIndex + 9) <= wXGIvDtEgtV.Length) && (wXGIvDtEgtV.Substring(startIndex, 9).ToLower() == "</strike>")))
                            {
                                qy.FontStyle &= ~FontStyle.Strikeout;
                                flag2 = true;
                                startIndex += 9;
                            }
                            if (!flag2 && (((startIndex + 12) < wXGIvDtEgtV.Length) && (wXGIvDtEgtV.Substring(startIndex, 12).ToLower() == "<font color=")))
                            {
                                int num4 = startIndex + 12;
                                int num5 = num4;
                                while (true)
                                {
                                    if ((num5 >= wXGIvDtEgtV.Length) || (wXGIvDtEgtV[num5] == '>'))
                                    {
                                        if (num5 < wXGIvDtEgtV.Length)
                                        {
                                            string name = wXGIvDtEgtV.Substring(num4, num5 - num4);
                                            if (name.StartsWith("\"") && name.EndsWith("\""))
                                            {
                                                name = name.Substring(1, name.Length - 2);
                                            }
                                            qy.Color = !name.StartsWith("#") ? Color.FromName(name) : Color.FromArgb(-16777216 + ((int) uint.Parse(name.Substring(1), NumberStyles.HexNumber)));
                                            startIndex = num5 + 1;
                                            flag2 = true;
                                        }
                                        break;
                                    }
                                    num5++;
                                }
                            }
                            if (!flag2 && (((startIndex + 7) <= wXGIvDtEgtV.Length) && (wXGIvDtEgtV.Substring(startIndex, 7).ToLower() == "</font>")))
                            {
                                qy.Color = this.I8tIvGswlgI().a5dIOa1l0GX();
                                flag2 = true;
                                startIndex += 7;
                            }
                            if (flag2)
                            {
                                if (str2 != "")
                                {
                                    njd.KcPINNNQDNd().Add(new WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4(str2,  , njd));
                                }
                                str2 = "";
                                  = qy;
                                startIndex--;
                                if ((startIndex >= (wXGIvDtEgtV.Length - 1)) && (((num + (njd.Width + this.I8tIvGswlgI().cv2IvpRpHbF())) > this.I8tIvGswlgI().WlVIO0YGQp3().Width) && (item.Fo8IvPBmYi0().Count > 1)))
                                {
                                    item.Fo8IvPBmYi0().RemoveAt(item.Fo8IvPBmYi0().Count - 1);
                                    item = new WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE("", this, tevIvqDPpvl);
                                    item.Fo8IvPBmYi0().Add(njd);
                                    njd.WvTINXbAtTN(item);
                                    this.fZSIvhW4sjH.Add(item);
                                }
                                break;
                            }
                        }
                        if ((wXGIvDtEgtV[startIndex] != ' ') && ((wXGIvDtEgtV[startIndex] != '\t') && (startIndex != (wXGIvDtEgtV.Length - 1))))
                        {
                            str2 = str2 + wXGIvDtEgtV[startIndex];
                            flag = false;
                        }
                        else
                        {
                            bool flag3 = startIndex == (wXGIvDtEgtV.Length - 1);
                            if (flag3)
                            {
                                str2 = str2 + wXGIvDtEgtV[startIndex];
                                flag = false;
                            }
                            if (wXGIvDtEgtV[startIndex] == '\t')
                            {
                                flag = false;
                            }
                            if (flag)
                            {
                                str2 = str2 + wXGIvDtEgtV[startIndex];
                            }
                            else
                            {
                                if (str2 != "")
                                {
                                    njd.KcPINNNQDNd().Add(new WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4(str2,  , njd));
                                }
                                if ((num + (njd.Width + this.I8tIvGswlgI().cv2IvpRpHbF())) > this.I8tIvGswlgI().WlVIO0YGQp3().Width)
                                {
                                    num = 0f;
                                    if (item.Fo8IvPBmYi0().Count <= 1)
                                    {
                                        item = new WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE("", this, startIndex + 1);
                                    }
                                    else
                                    {
                                        item.Fo8IvPBmYi0().RemoveAt(item.Fo8IvPBmYi0().Count - 1);
                                        item = new WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE("", this, tevIvqDPpvl);
                                        item.Fo8IvPBmYi0().Add(njd);
                                        njd.WvTINXbAtTN(item);
                                        num += njd.Width + this.I8tIvGswlgI().cv2IvpRpHbF();
                                    }
                                    this.fZSIvhW4sjH.Add(item);
                                }
                                if (wXGIvDtEgtV[startIndex] == '\t')
                                {
                                    if (str2 == "")
                                    {
                                        item.Fo8IvPBmYi0().RemoveAt(item.Fo8IvPBmYi0().Count - 1);
                                    }
                                    njd = new WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd("\t", item);
                                    item.Fo8IvPBmYi0().Add(njd);
                                    num = this.I8tIvGswlgI().W5SIO3AHAGU(num);
                                }
                                if (!flag3)
                                {
                                    njd = new WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd("", item);
                                    item.Fo8IvPBmYi0().Add(njd);
                                    str2 = "";
                                    tevIvqDPpvl = (this.tevIvqDPpvl + startIndex) + 1;
                                    flag = true;
                                }
                            }
                        }
                        break;
                    }
                    startIndex++;
                }
            }

            public bool Last =>
                this.fKpIvFl2dGW.t1UIOWMdg0m()[this.fKpIvFl2dGW.t1UIOWMdg0m().Count - 1] == this;

            public string Text =>
                this.WXGIvDtEgtV;
        }

        internal enum EFukLSJNFTcFVNXFmIs
        {
        }

        internal class HaRnGyJXiC35KvvhNjd
        {
            private List<WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4> RZHINT51FMt;
            private string gwGINsvQorM;
            private float aZeINtfal7K;
            private float wMpINRroDf2;
            private WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE pP3INCnVT0a;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public HaRnGyJXiC35KvvhNjd(string  , WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE  )
            {
                this.gwGINsvQorM =  ;
                this.RZHINT51FMt = new List<WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4>();
                this.pP3INCnVT0a =  ;
                this.wMpINRroDf2 = -1f;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void DvVINnAmLmL()
            {
                float left = this.Left;
                foreach (WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4 fwu in this.KcPINNNQDNd())
                {
                    fwu.Left = left;
                    if (!this.u1lINOM26gQ().RightToLeft)
                    {
                        left += fwu.Width;
                        continue;
                    }
                    left -= fwu.Width;
                    if (this.u1lINOM26gQ().afGIvVD7Anm())
                    {
                        fwu.Left -= fwu.Width;
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public List<WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4> KcPINNNQDNd() => 
                this.RZHINT51FMt;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public WVkqXOJp4YCsooDZ2vT u1lINOM26gQ() => 
                this.pP3INCnVT0a.aSFIvcauWWZ();

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void VeaINMVoaTW()
            {
                if (this.u1lINOM26gQ().HtmlTags)
                {
                    foreach (WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4 fwu in this.KcPINNNQDNd())
                    {
                        fwu.FZ8INqKDL7M();
                    }
                }
                else
                {
                    Font font = this.u1lINOM26gQ().Font;
                    bool flag = false;
                    if (((this.u1lINOM26gQ().Font.Style & FontStyle.Underline) > FontStyle.Regular) || ((this.u1lINOM26gQ().Font.Style & FontStyle.Strikeout) > FontStyle.Regular))
                    {
                        font = new Font(this.u1lINOM26gQ().Font, (this.u1lINOM26gQ().Font.Style & ~FontStyle.Underline) & ~FontStyle.Strikeout);
                        flag = true;
                    }
                    if (this.u1lINOM26gQ().aFYIOqB3E1B() == null)
                    {
                        this.u1lINOM26gQ().DvlIObv273Z().DrawString(this.Text, font, this.u1lINOM26gQ().D8BIOFvINp7(), this.Left, this.Top, this.u1lINOM26gQ().Format);
                    }
                    else
                    {
                        GraphicsPath path = new GraphicsPath();
                        path.AddString(this.Text, font.FontFamily, Convert.ToInt32(font.Style), (this.u1lINOM26gQ().DvlIObv273Z().DpiY * font.Size) / 72f, new PointF(this.Left - 1f, this.Top - 1f), this.u1lINOM26gQ().Format);
                        this.u1lINOM26gQ().DvlIObv273Z().FillPath(this.u1lINOM26gQ().D8BIOFvINp7(), path);
                        this.u1lINOM26gQ().DvlIObv273Z().DrawPath(this.u1lINOM26gQ().aFYIOqB3E1B(), path);
                    }
                    if (flag)
                    {
                        font.Dispose();
                        font = null;
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void WvTINXbAtTN(WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE  )
            {
                this.pP3INCnVT0a =  ;
            }

            public string Text =>
                this.gwGINsvQorM;

            public float Left
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get => 
                    this.aZeINtfal7K;
                [MethodImpl(MethodImplOptions.NoInlining)]
                set => 
                    this.aZeINtfal7K = value;
            }

            public float Width
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get
                {
                    if (this.wMpINRroDf2 == -1f)
                    {
                        if (!this.u1lINOM26gQ().HtmlTags)
                        {
                            this.wMpINRroDf2 = this.u1lINOM26gQ().DvlIObv273Z().MeasureString(this.gwGINsvQorM, this.u1lINOM26gQ().Font, 0x2710, StringFormat.GenericTypographic).Width;
                        }
                        else
                        {
                            this.wMpINRroDf2 = 0f;
                            foreach (WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4 fwu in this.KcPINNNQDNd())
                            {
                                this.wMpINRroDf2 += fwu.Width;
                            }
                        }
                    }
                    return this.wMpINRroDf2;
                }
            }

            public float Top =>
                this.pP3INCnVT0a.Top;
        }

        internal class KNkMvwJimxeAYxX9FAE
        {
            private List<WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd> FDuINVMZF55 = new List<WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd>();
            private string DASINoX9xVK;
            private bool p9xINp3CipR;
            private WVkqXOJp4YCsooDZ2vT.dtkchDJUM11tCf3B7rl aGdINYU1sfc;
            private float N35INAgosls;
            private float l2gINl38UqS;
            private int te7INkIOZpO;
            private List<RectangleF> Y3BIN83X5pe;
            private List<RectangleF> pPEIN5miZvO;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public KNkMvwJimxeAYxX9FAE(string  , WVkqXOJp4YCsooDZ2vT.dtkchDJUM11tCf3B7rl  , int  )
            {
                this.DASINoX9xVK =  ;
                this.aGdINYU1sfc =  ;
                this.te7INkIOZpO =  ;
                this.Y3BIN83X5pe = new List<RectangleF>();
                this.pPEIN5miZvO = new List<RectangleF>();
                this.p9xINp3CipR =  .Contains("\t");
                string str = "";
                foreach (string str2 in  .Split(new char[] { ' ' }))
                {
                    if (str2 == "")
                    {
                        str = str + " ";
                    }
                    else
                    {
                        string[] strArray4 = (str + str2).Split(new char[] { '\t' });
                        int index = 0;
                        while (true)
                        {
                            if (index >= strArray4.Length)
                            {
                                this.FDuINVMZF55.RemoveAt(this.FDuINVMZF55.Count - 1);
                                str = "";
                                break;
                            }
                            string str3 = strArray4[index];
                            if (str3 == "")
                            {
                                this.FDuINVMZF55.Add(new WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd("\t", this));
                            }
                            else
                            {
                                this.FDuINVMZF55.Add(new WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd(str3, this));
                                this.FDuINVMZF55.Add(new WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd("\t", this));
                            }
                            index++;
                        }
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public WVkqXOJp4YCsooDZ2vT aSFIvcauWWZ() => 
                this.aGdINYU1sfc.I8tIvGswlgI();

            [MethodImpl(MethodImplOptions.NoInlining)]
            public List<RectangleF> dPYINIWebEA() => 
                this.pPEIN5miZvO;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public int FBYIvu7rwJ6() => 
                this.te7INkIOZpO;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public List<WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd> Fo8IvPBmYi0() => 
                this.FDuINVMZF55;

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void hYxIvK3HPvg(List<RectangleF> a2DR48JroZAQdU6Gx4F, FontStyle  )
            {
                a2DR48JroZAQdU6Gx4F.Clear();
                if (this.Fo8IvPBmYi0().Count != 0)
                {
                    if (!this.aSFIvcauWWZ().HtmlTags)
                    {
                        if ((this.aSFIvcauWWZ().Font.Style &  ) > FontStyle.Regular)
                        {
                            float width = this.Width;
                            if ((this.aSFIvcauWWZ().HorzAlign == HorzAlign.Justify) && (!this.Last || (this.aGdINYU1sfc.Last && this.aSFIvcauWWZ().ForceJustify)))
                            {
                                width = this.aSFIvcauWWZ().WlVIO0YGQp3().Width - this.aSFIvcauWWZ().cv2IvpRpHbF();
                            }
                            a2DR48JroZAQdU6Gx4F.Add(new RectangleF(this.Left, this.Top, width, 1f));
                        }
                    }
                    else
                    {
                        float x = 0f;
                        float num2 = 0f;
                        bool flag = false;
                        foreach (WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd njd in this.Fo8IvPBmYi0())
                        {
                            foreach (WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4 fwu in njd.KcPINNNQDNd())
                            {
                                using (Font font = fwu.HQmINFYrFeM())
                                {
                                    if ((font.Style &  ) > FontStyle.Regular)
                                    {
                                        if (!flag)
                                        {
                                            flag = true;
                                            x = fwu.Left;
                                        }
                                        num2 = fwu.Left + fwu.Width;
                                    }
                                    if (((font.Style &  ) == FontStyle.Regular) && flag)
                                    {
                                        flag = false;
                                        a2DR48JroZAQdU6Gx4F.Add(new RectangleF(x, this.Top, num2 - x, 1f));
                                    }
                                }
                            }
                        }
                        if (flag)
                        {
                            a2DR48JroZAQdU6Gx4F.Add(new RectangleF(x, this.Top, num2 - x, 1f));
                        }
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void jFHIvmvemQ3()
            {
                this.hYxIvK3HPvg(this.Y3BIN83X5pe, FontStyle.Underline);
                this.hYxIvK3HPvg(this.pPEIN5miZvO, FontStyle.Strikeout);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void lAYIv0xYiLR()
            {
                foreach (WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd njd in this.Fo8IvPBmYi0())
                {
                    njd.VeaINMVoaTW();
                }
                if ((this.Underlines.Count > 0) || (this.dPYINIWebEA().Count > 0))
                {
                    using (Pen pen = new Pen(this.aSFIvcauWWZ().D8BIOFvINp7(), this.aSFIvcauWWZ().Font.Size * 0.1f))
                    {
                        float num = this.aSFIvcauWWZ().OthIOdu90rg();
                        float num2 = num * 0.1f;
                        if (this.aSFIvcauWWZ().RightToLeft)
                        {
                            num2 = -num2;
                        }
                        foreach (RectangleF ef in this.Underlines)
                        {
                            this.aSFIvcauWWZ().DvlIObv273Z().DrawLine(pen, (float) (ef.Left + num2), (float) ((ef.Top + num) - num2), (float) (ef.Right + num2), (float) ((ef.Top + num) - num2));
                        }
                        num /= 2f;
                        foreach (RectangleF ef2 in this.dPYINIWebEA())
                        {
                            this.aSFIvcauWWZ().DvlIObv273Z().DrawLine(pen, (float) (ef2.Left + num2), (float) (ef2.Top + num), (float) (ef2.Right + num2), (float) (ef2.Top + num));
                        }
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void q4eIvaA5Hfj(HorzAlign  )
            {
                this.l2gINl38UqS = 0f;
                if ((  != HorzAlign.Justify) && (!this.uA9Ivfwttlb() && (!this.aSFIvcauWWZ().Wysiwyg && !this.aSFIvcauWWZ().HtmlTags)))
                {
                    this.Fo8IvPBmYi0().Clear();
                    this.Fo8IvPBmYi0().Add(new WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd(this.DASINoX9xVK, this));
                    this.l2gINl38UqS = this.Fo8IvPBmYi0()[0].Width;
                }
                else
                {
                    float num = 0f;
                    int index = 0;
                    while (true)
                    {
                        if (index >= this.Fo8IvPBmYi0().Count)
                        {
                            this.l2gINl38UqS = num - this.aSFIvcauWWZ().cv2IvpRpHbF();
                            break;
                        }
                        WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd njd = this.Fo8IvPBmYi0()[index];
                        njd.Left = num;
                        if (njd.Text != "\t")
                        {
                            num += njd.Width + this.aSFIvcauWWZ().cv2IvpRpHbF();
                        }
                        else
                        {
                            num = this.aSFIvcauWWZ().W5SIO3AHAGU(num);
                            this.Fo8IvPBmYi0().RemoveAt(index);
                            index--;
                        }
                        index++;
                    }
                }
                float width = this.aSFIvcauWWZ().WlVIO0YGQp3().Width;
                if (  == HorzAlign.Justify)
                {
                    float num4 = ((width - this.l2gINl38UqS) - this.aSFIvcauWWZ().cv2IvpRpHbF()) / ((float) (this.Fo8IvPBmYi0().Count - 1));
                    float num5 = num4;
                    for (int i = 1; i < this.Fo8IvPBmYi0().Count; i++)
                    {
                        WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd local2 = this.FDuINVMZF55[i];
                        local2.Left += num5;
                        num5 += num4;
                    }
                }
                else
                {
                    float num7 = 0f;
                    if (  == HorzAlign.Center)
                    {
                        num7 = (width - this.l2gINl38UqS) / 2f;
                    }
                    else if (  == HorzAlign.Right)
                    {
                        num7 = (width - this.l2gINl38UqS) - this.aSFIvcauWWZ().cv2IvpRpHbF();
                    }
                    for (int i = 0; i < this.Fo8IvPBmYi0().Count; i++)
                    {
                        WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd local3 = this.FDuINVMZF55[i];
                        local3.Left += num7;
                    }
                }
                foreach (WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd njd2 in this.Fo8IvPBmYi0())
                {
                    njd2.Left = !this.aSFIvcauWWZ().RightToLeft ? (njd2.Left + this.aSFIvcauWWZ().WlVIO0YGQp3().Left) : (this.aSFIvcauWWZ().WlVIO0YGQp3().Right - njd2.Left);
                    njd2.DvVINnAmLmL();
                    if (this.aSFIvcauWWZ().RightToLeft && this.aSFIvcauWWZ().afGIvVD7Anm())
                    {
                        njd2.Left -= njd2.Width;
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public bool uA9Ivfwttlb() => 
                this.p9xINp3CipR;

            public string Text =>
                this.DASINoX9xVK;

            public float Left =>
                (this.Fo8IvPBmYi0().Count > 0) ? this.Fo8IvPBmYi0()[0].Left : 0f;

            public float Top
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get => 
                    this.N35INAgosls;
                [MethodImpl(MethodImplOptions.NoInlining)]
                set => 
                    this.N35INAgosls = value;
            }

            public float Width =>
                this.l2gINl38UqS;

            public WVkqXOJp4YCsooDZ2vT.Yb3DR4JZguShJYGBcQy Style =>
                ((this.Fo8IvPBmYi0().Count <= 0) || (this.Fo8IvPBmYi0()[0].KcPINNNQDNd().Count <= 0)) ? null : this.Fo8IvPBmYi0()[0].KcPINNNQDNd()[0].Style;

            public bool Last =>
                this.aGdINYU1sfc.CGoIvUVYxv1()[this.aGdINYU1sfc.CGoIvUVYxv1().Count - 1] == this;

            public List<RectangleF> Underlines =>
                this.Y3BIN83X5pe;
        }

        internal class Yb3DR4JZguShJYGBcQy
        {
            private System.Drawing.FontStyle kGNINeJ87f4;
            private System.Drawing.Color vldINb7GTgf;
            private WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs uEVINwG2Z4V;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public Yb3DR4JZguShJYGBcQy(System.Drawing.FontStyle  , System.Drawing.Color  , WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs  )
            {
                this.kGNINeJ87f4 =  ;
                this.vldINb7GTgf =  ;
                this.uEVINwG2Z4V =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void meKIN38hsH2(WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs  )
            {
                this.uEVINwG2Z4V =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override string ToString()
            {
                string str = "";
                if ((this.FontStyle & System.Drawing.FontStyle.Bold) != System.Drawing.FontStyle.Regular)
                {
                    str = str + "<b>";
                }
                if ((this.FontStyle & System.Drawing.FontStyle.Italic) != System.Drawing.FontStyle.Regular)
                {
                    str = str + "<i>";
                }
                if ((this.FontStyle & System.Drawing.FontStyle.Underline) != System.Drawing.FontStyle.Regular)
                {
                    str = str + "<u>";
                }
                if ((this.FontStyle & System.Drawing.FontStyle.Strikeout) != System.Drawing.FontStyle.Regular)
                {
                    str = str + "<strike>";
                }
                if (this.uNTINGLwKy9() == ((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 1))
                {
                    str = str + "<sub>";
                }
                if (this.uNTINGLwKy9() == ((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 2))
                {
                    str = str + "<sup>";
                }
                str = str + "<font color=\"";
                str = !this.Color.IsKnownColor ? (str + "#" + this.Color.ToArgb().ToString("x")) : (str + this.Color.Name);
                return (str + "\">");
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs uNTINGLwKy9() => 
                this.uEVINwG2Z4V;

            public System.Drawing.FontStyle FontStyle
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get => 
                    this.kGNINeJ87f4;
                [MethodImpl(MethodImplOptions.NoInlining)]
                set => 
                    this.kGNINeJ87f4 = value;
            }

            public System.Drawing.Color Color
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get => 
                    this.vldINb7GTgf;
                [MethodImpl(MethodImplOptions.NoInlining)]
                set => 
                    this.vldINb7GTgf = value;
            }
        }

        internal class zlXyTUJE5d6ThKkfWU4
        {
            private string DbRINQKxhKa;
            private WVkqXOJp4YCsooDZ2vT.Yb3DR4JZguShJYGBcQy DQRINdE0eeX;
            private WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd LwGIN6nIFqk;
            private float gU3INBmO3j0;
            private float cDDINyQqfJq;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public zlXyTUJE5d6ThKkfWU4(string  , WVkqXOJp4YCsooDZ2vT.Yb3DR4JZguShJYGBcQy  , WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd  )
            {
                this.DbRINQKxhKa =  ;
                this.DQRINdE0eeX = new WVkqXOJp4YCsooDZ2vT.Yb3DR4JZguShJYGBcQy( .FontStyle,  .Color,  .uNTINGLwKy9());
                this.LwGIN6nIFqk =  ;
                using (Font font = this.HQmINFYrFeM())
                {
                    this.cDDINyQqfJq = this.C0kINmJqQru().DvlIObv273Z().MeasureString( , font, 0x2710, StringFormat.GenericTypographic).Width;
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public WVkqXOJp4YCsooDZ2vT C0kINmJqQru() => 
                this.LwGIN6nIFqk.u1lINOM26gQ();

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void FZ8INqKDL7M()
            {
                using (Font font = this.Xs7INh5ePHa(true))
                {
                    using (Brush brush = this.lOeINDfsaKi())
                    {
                        this.C0kINmJqQru().DvlIObv273Z().DrawString(this.DbRINQKxhKa, font, brush, this.Left, this.Top, this.C0kINmJqQru().Format);
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public Font HQmINFYrFeM() => 
                this.Xs7INh5ePHa(false);

            [MethodImpl(MethodImplOptions.NoInlining)]
            public Brush lOeINDfsaKi() => 
                new SolidBrush(this.Style.Color);

            [MethodImpl(MethodImplOptions.NoInlining)]
            private Font Xs7INh5ePHa(bool  )
            {
                float size = this.C0kINmJqQru().Font.Size;
                if (this.Style.uNTINGLwKy9() != ((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 0))
                {
                    size *= 0.6f;
                }
                FontStyle fontStyle = this.Style.FontStyle;
                if ( )
                {
                    fontStyle = (fontStyle & ~FontStyle.Underline) & ~FontStyle.Strikeout;
                }
                return new Font(this.C0kINmJqQru().Font.Name, size, fontStyle);
            }

            public string Text =>
                this.DbRINQKxhKa;

            public WVkqXOJp4YCsooDZ2vT.Yb3DR4JZguShJYGBcQy Style =>
                this.DQRINdE0eeX;

            public float Left
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get => 
                    this.gU3INBmO3j0;
                [MethodImpl(MethodImplOptions.NoInlining)]
                set => 
                    this.gU3INBmO3j0 = value;
            }

            public float Top
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get
                {
                    float num = 0f;
                    if (this.Style.uNTINGLwKy9() == ((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 1))
                    {
                        num += this.C0kINmJqQru().OthIOdu90rg() * 0.45f;
                    }
                    else if (this.Style.uNTINGLwKy9() == ((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 2))
                    {
                        num -= this.C0kINmJqQru().OthIOdu90rg() * 0.15f;
                    }
                    return (this.LwGIN6nIFqk.Top + num);
                }
            }

            public float Width =>
                this.cDDINyQqfJq;
        }
    }
}

