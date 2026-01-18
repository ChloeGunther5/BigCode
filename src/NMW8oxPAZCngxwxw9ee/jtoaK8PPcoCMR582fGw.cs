namespace NMW8oxPAZCngxwxw9ee
{
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class jtoaK8PPcoCMR582fGw : ToolStripComboBox
    {
        private List<string> Imy2vse8M5B = new List<string>();
        private List<string> iP92vtOEIvU = new List<string>();
        private FontStyle[] nT82vRqynGU;
        private string FA32vCVPY4B;
        private EventHandler aet2vj9GQAJ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public jtoaK8PPcoCMR582fGw()
        {
            FontStyle[] styleArray = new FontStyle[5];
            styleArray[1] = FontStyle.Bold;
            styleArray[2] = FontStyle.Italic;
            styleArray[3] = FontStyle.Strikeout;
            styleArray[4] = FontStyle.Underline;
            this.nT82vRqynGU = styleArray;
            foreach (FontFamily family in FontFamily.Families)
            {
                this.iP92vtOEIvU.Add(family.Name);
            }
            base.AutoSize = false;
            base.ComboBox.DrawMode = DrawMode.OwnerDrawVariable;
            base.ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            base.ComboBox.ItemHeight = 13;
            base.ComboBox.DrawItem += new DrawItemEventHandler(this.T9S2v8DmyhS);
            base.ComboBox.MeasureItem += new MeasureItemEventHandler(this.PH22v5RtJPn);
            base.ComboBox.SelectionChangeCommitted += new EventHandler(this.rri2vnPhsrn);
            this.Size = new Size(0x83, 0x19);
            base.DropDownHeight = 0x12e;
            base.DropDownWidth = 270;
            this.M6u2vMoqkVA();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ivM2vXG0yCE()
        {
            if (this.aet2vj9GQAJ != null)
            {
                this.aet2vj9GQAJ(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void M6u2vMoqkVA()
        {
            this.LcV2vvdZODf.Clear();
            foreach (string str in this.Imy2vse8M5B)
            {
                if (this.iP92vtOEIvU.Contains(str))
                {
                    this.LcV2vvdZODf.Add(str);
                }
            }
            foreach (string str2 in this.iP92vtOEIvU)
            {
                this.LcV2vvdZODf.Add(str2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PH22v5RtJPn(object  , MeasureItemEventArgs  )
        {
             .ItemHeight = 20;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rri2vnPhsrn(object  , EventArgs  )
        {
            this.ivM2vXG0yCE();
            if (this.Imy2vse8M5B.Contains(this.vpB2v7g3gEs))
            {
                this.Imy2vse8M5B.Remove(this.vpB2v7g3gEs);
            }
            this.Imy2vse8M5B.Insert(0, this.vpB2v7g3gEs);
            while (this.Imy2vse8M5B.Count > 5)
            {
                this.Imy2vse8M5B.RemoveAt(5);
            }
            this.M6u2vMoqkVA();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void sPx2vNSxYho(EventHandler  )
        {
            EventHandler objA = this.aet2vj9GQAJ;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.aet2vj9GQAJ, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void T9S2v8DmyhS(object  , DrawItemEventArgs  )
        {
            if (( .State & DrawItemState.Disabled) <= DrawItemState.None)
            {
                Graphics dc =  .Graphics;
                 .DrawBackground();
                if (( .State & DrawItemState.ComboBoxEdit) > DrawItemState.None)
                {
                     .DrawBackground();
                    TextRenderer.DrawText(dc, this.FA32vCVPY4B,  .Font, new Point( .Bounds.X,  .Bounds.Y),  .ForeColor);
                }
                else if ( .Index >= 0)
                {
                    string item = (string) this.LcV2vvdZODf[ .Index];
                    if (this.iP92vtOEIvU.Contains(item))
                    {
                        using (FontFamily family = new FontFamily(item))
                        {
                            using (Font font = new Font(item, 14f, this.Y7s2vkYRI5l(family)))
                            {
                                SizeF ef;
                                dc.DrawImage(Res.GetImage(0x3b), (int) ( .Bounds.X + 2), (int) ( .Bounds.Y + 2));
                                dIMAfTPqkLhmnMPdHNZ logFont = new dIMAfTPqkLhmnMPdHNZ();
                                font.ToLogFont(logFont);
                                if (logFont.C0e2vwhBSc0 != 2)
                                {
                                    ef = dc.MeasureString(item, font);
                                    TextRenderer.DrawText(dc, item, font, new Point( .Bounds.X + 20,  .Bounds.Y + (( .Bounds.Height - ((int) ef.Height)) / 2)),  .ForeColor);
                                }
                                else
                                {
                                    ef = dc.MeasureString(item,  .Font);
                                    int width = (int) ef.Width;
                                    TextRenderer.DrawText(dc, item,  .Font, new Point( .Bounds.X + 20,  .Bounds.Y + (( .Bounds.Height - ((int) ef.Height)) / 2)),  .ForeColor);
                                    ef = dc.MeasureString(item, font);
                                    TextRenderer.DrawText(dc, item, font, new Point(( .Bounds.X + width) + 0x1c,  .Bounds.Y + (( .Bounds.Height - ((int) ef.Height)) / 2)),  .ForeColor);
                                }
                                if ( .Index == (this.Imy2vse8M5B.Count - 1))
                                {
                                    dc.DrawLine(Pens.Gray,  .Bounds.Left,  .Bounds.Bottom - 3,  .Bounds.Right,  .Bounds.Bottom - 3);
                                    dc.DrawLine(Pens.Gray,  .Bounds.Left,  .Bounds.Bottom - 1,  .Bounds.Right,  .Bounds.Bottom - 1);
                                }
                            }
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ugh2vLwSxnc(EventHandler  )
        {
            EventHandler objA = this.aet2vj9GQAJ;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.aet2vj9GQAJ, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private FontStyle Y7s2vkYRI5l(FontFamily  )
        {
            foreach (FontStyle style in this.nT82vRqynGU)
            {
                if ( .IsStyleAvailable(style))
                {
                    return style;
                }
            }
            return FontStyle.Regular;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string vpB2v7g3gEs
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (string) base.ComboBox.SelectedItem;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.FA32vCVPY4B = value;
                int index = base.ComboBox.Items.IndexOf(value);
                if (index != -1)
                {
                    base.ComboBox.SelectedIndex = index;
                }
                else
                {
                    base.ComboBox.SelectedItem = null;
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string MruFonts
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                string str = "";
                foreach (string str2 in this.Imy2vse8M5B)
                {
                    str = str + "," + str2;
                }
                if (str.StartsWith(","))
                {
                    str = str.Substring(1);
                }
                return str;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Imy2vse8M5B.Clear();
                if (!string.IsNullOrEmpty(value))
                {
                    foreach (string str in value.Split(new char[] { ',' }))
                    {
                        this.Imy2vse8M5B.Add(str);
                    }
                }
                this.M6u2vMoqkVA();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ComboBox.ObjectCollection LcV2vvdZODf =>
            base.Items;

        [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Auto)]
        private class dIMAfTPqkLhmnMPdHNZ
        {
            public int sW12vEh5BsP;
            public int MRy2vUwryoS;
            public int d0k2v9vmrwC;
            public int lJf2vGI06b0;
            public int zZQ2v36xj04;
            public byte ApN2vWCUajP;
            public byte AgO2vebsZ4n;
            public byte Cjn2vbwZemF;
            public byte C0e2vwhBSc0;
            public byte kY42vhOpRaL;
            public byte Ilh2vFsJvrX;
            public byte QCr2vDL06Gg;
            public byte HWt2vqBP3XU;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst=0x20)]
            public string pIw2vKRffro;
        }
    }
}

