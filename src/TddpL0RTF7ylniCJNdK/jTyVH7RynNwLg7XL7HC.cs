namespace TddpL0RTF7ylniCJNdK
{
    using Aa8TfKTiflBXHN0JwkP;
    using FastReport;
    using FastReport.Design;
    using FastReport.Design.StandardDesigner;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using fpbfOG0YnPguwOn1VMI;
    using HnPHPTFBk6M5FDeE0yb;
    using o2oN466l9Ic7Wqv3Zes;
    using QXmWgeFp0JGphHnfeiP;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class jTyVH7RynNwLg7XL7HC : ToolbarBase
    {
        public rgHfWTTUdTNgREpEYyy KEJIDPssr5I;
        public lZBYf36bUiH0CDaTYXg Y7ZIDHVXVPU;
        public ButtonItem nAyIDxjlsUU;
        public ButtonItem VYJIDfiawfJ;
        public ButtonItem L61IDQVhZkt;
        public ButtonItem HtvIDdGtLSu;
        public ButtonItem YSNID6eFTHc;
        public ButtonItem CcEIDBrYa1l;
        public ButtonItem SeSIDyQfqFI;
        public ButtonItem UiCIDudoj6D;
        public ButtonItem a6hIDr0v5Qx;
        public ButtonItem o7yIDcnGWCu;
        public cMsQKX0OK0N6oYjEQtr mZQIDJU7guZ;
        public ButtonItem HvsIDzofqDf;
        public ButtonItem UHsIqZkqlI9;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public jTyVH7RynNwLg7XL7HC(Designer  ) : base( )
        {
            base.set_Name("TextToolbar");
            this.KEJIDPssr5I = new rgHfWTTUdTNgREpEYyy();
            this.KEJIDPssr5I.set_Name("cbxTextName");
            this.KEJIDPssr5I.set_ComboWidth(120);
            this.KEJIDPssr5I.a3kgvHCjPSP(new EventHandler(this.MF6IDUvbAwk));
            this.Y7ZIDHVXVPU = new lZBYf36bUiH0CDaTYXg();
            this.Y7ZIDHVXVPU.set_Name("cbxTextSize");
            this.Y7ZIDHVXVPU.set_ComboWidth(50);
            this.Y7ZIDHVXVPU.set_DropDownHeight(300);
            this.Y7ZIDHVXVPU.wfR24c7Ico5(new EventHandler(this.KaCID9hhgM3));
            this.nAyIDxjlsUU = base.CreateButton("btnTextBold", Res.GetImage(20), new EventHandler(this.aJaIDGnZ0g7));
            this.VYJIDfiawfJ = base.CreateButton("btnTextItalic", Res.GetImage(0x15), new EventHandler(this.Vx1ID3oJRTQ));
            this.L61IDQVhZkt = base.CreateButton("btnTextUnderline", Res.GetImage(0x16), new EventHandler(this.EUNIDWbUIEA));
            this.HtvIDdGtLSu = base.CreateButton("btnTextLeft", Res.GetImage(0x19), new EventHandler(this.ec0IDeMVuVP));
            this.HtvIDdGtLSu.set_BeginGroup(true);
            this.YSNID6eFTHc = base.CreateButton("btnTextCenter", Res.GetImage(0x1a), new EventHandler(this.iuOIDbkfsFD));
            this.CcEIDBrYa1l = base.CreateButton("btnTextRight", Res.GetImage(0x1b), new EventHandler(this.IP0IDwh9erb));
            this.SeSIDyQfqFI = base.CreateButton("btnTextJustify", Res.GetImage(0x1c), new EventHandler(this.aVhIDhNML91));
            this.UiCIDudoj6D = base.CreateButton("btnTextTop", Res.GetImage(0x1d), new EventHandler(this.LsQIDFDRSKL));
            this.UiCIDudoj6D.set_BeginGroup(true);
            this.a6hIDr0v5Qx = base.CreateButton("btnTextMiddle", Res.GetImage(30), new EventHandler(this.o37IDDKA9sa));
            this.o7yIDcnGWCu = base.CreateButton("btnTextBottom", Res.GetImage(0x1f), new EventHandler(this.Rl1IDqdYXg8));
            this.mZQIDJU7guZ = new cMsQKX0OK0N6oYjEQtr(0x17, Color.Black);
            this.mZQIDJU7guZ.set_BeginGroup(true);
            this.mZQIDJU7guZ.set_Name("btnTextColor");
            this.mZQIDJU7guZ.add_Click(new EventHandler(this.qG2IDKr1JfS));
            this.HvsIDzofqDf = base.CreateButton("btnTextHighlight", Res.GetImage(0x18), new EventHandler(this.odvIDaaplDR));
            this.UHsIqZkqlI9 = base.CreateButton("btnTextAngle", Res.GetImage(0x40), new EventHandler(this.kKdIDmSBMqm));
            BaseItem[] itemArray = new BaseItem[] { this.KEJIDPssr5I, this.Y7ZIDHVXVPU, this.nAyIDxjlsUU, this.VYJIDfiawfJ, this.L61IDQVhZkt, this.HtvIDdGtLSu, this.YSNID6eFTHc, this.CcEIDBrYa1l, this.SeSIDyQfqFI };
            itemArray[9] = this.UiCIDudoj6D;
            itemArray[10] = this.a6hIDr0v5Qx;
            itemArray[11] = this.o7yIDcnGWCu;
            itemArray[12] = this.mZQIDJU7guZ;
            itemArray[13] = this.HvsIDzofqDf;
            itemArray[14] = this.UHsIqZkqlI9;
            itemArray[15] = base.jE92gWJ4BjK();
            base.get_Items().AddRange(itemArray);
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aJaIDGnZ0g7(object  , EventArgs  )
        {
            this.nAyIDxjlsUU.set_Checked(!this.nAyIDxjlsUU.get_Checked());
            base.Designer.SelectedTextObjects.ToggleFontStyle(FontStyle.Bold, this.nAyIDxjlsUU.get_Checked());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aVhIDhNML91(object  , EventArgs  )
        {
            base.Designer.SelectedTextObjects.SetHAlign(HorzAlign.Justify);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void E1uID0pIb1p(object  , EventArgs  )
        {
            base.Designer.SelectedTextObjects.SetAngle((  as PRTVLMF9jX1efuFNKDb).Angle);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ec0IDeMVuVP(object  , EventArgs  )
        {
            base.Designer.SelectedTextObjects.SetHAlign(HorzAlign.Left);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EUNIDWbUIEA(object  , EventArgs  )
        {
            this.L61IDQVhZkt.set_Checked(!this.L61IDQVhZkt.get_Checked());
            base.Designer.SelectedTextObjects.ToggleFontStyle(FontStyle.Underline, this.L61IDQVhZkt.get_Checked());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IP0IDwh9erb(object  , EventArgs  )
        {
            base.Designer.SelectedTextObjects.SetHAlign(HorzAlign.Right);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iuOIDbkfsFD(object  , EventArgs  )
        {
            base.Designer.SelectedTextObjects.SetHAlign(HorzAlign.Center);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KaCID9hhgM3(object  , EventArgs  )
        {
            (base.Designer.hAp27oTompN().JoW2oV4eio0() as k90lmsFeeEX6VpLmpu7).YRsIlePsjST().Focus();
            base.Designer.SelectedTextObjects.SetFontSize(this.Y7ZIDHVXVPU.FontSize);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kKdIDmSBMqm(object  , EventArgs  )
        {
            PRTVLMF9jX1efuFNKDb db = new PRTVLMF9jX1efuFNKDb(base.Designer.FindForm()) {
                Angle = base.Designer.SelectedTextObjects.First.Angle
            };
            db.tPkI8OlywS6(new EventHandler(this.E1uID0pIb1p));
            db.Show(this, this.UHsIqZkqlI9.get_Bounds().Left, this.UHsIqZkqlI9.get_Bounds().Bottom);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Designer,Toolbar,Text");
            this.Text = res.Get("");
            base.QPX2g3iipkG(this.KEJIDPssr5I, res.Get("Name"));
            base.QPX2g3iipkG(this.Y7ZIDHVXVPU, res.Get("Size"));
            base.QPX2g3iipkG(this.nAyIDxjlsUU, res.Get("Bold"));
            base.QPX2g3iipkG(this.VYJIDfiawfJ, res.Get("Italic"));
            base.QPX2g3iipkG(this.L61IDQVhZkt, res.Get("Underline"));
            base.QPX2g3iipkG(this.HtvIDdGtLSu, res.Get("Left"));
            base.QPX2g3iipkG(this.YSNID6eFTHc, res.Get("Center"));
            base.QPX2g3iipkG(this.CcEIDBrYa1l, res.Get("Right"));
            base.QPX2g3iipkG(this.SeSIDyQfqFI, res.Get("Justify"));
            base.QPX2g3iipkG(this.UiCIDudoj6D, res.Get("Top"));
            base.QPX2g3iipkG(this.a6hIDr0v5Qx, res.Get("Middle"));
            base.QPX2g3iipkG(this.o7yIDcnGWCu, res.Get("Bottom"));
            base.QPX2g3iipkG(this.mZQIDJU7guZ, res.Get("Color"));
            base.QPX2g3iipkG(this.HvsIDzofqDf, res.Get("Highlight"));
            base.QPX2g3iipkG(this.UHsIqZkqlI9, res.Get("Angle"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LsQIDFDRSKL(object  , EventArgs  )
        {
            base.Designer.SelectedTextObjects.SetVAlign(VertAlign.Top);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MF6IDUvbAwk(object  , EventArgs  )
        {
            (base.Designer.hAp27oTompN().JoW2oV4eio0() as k90lmsFeeEX6VpLmpu7).YRsIlePsjST().Focus();
            base.Designer.SelectedTextObjects.SetFontName(this.KEJIDPssr5I.UqdgvK5LtWw);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MxBIDEYvCqo()
        {
            bool enabled = base.Designer.SelectedTextObjects.Enabled;
            this.KEJIDPssr5I.set_Enabled(enabled);
            this.Y7ZIDHVXVPU.set_Enabled(enabled);
            this.nAyIDxjlsUU.set_Enabled(enabled);
            this.VYJIDfiawfJ.set_Enabled(enabled);
            this.L61IDQVhZkt.set_Enabled(enabled);
            this.HtvIDdGtLSu.set_Enabled(enabled);
            this.YSNID6eFTHc.set_Enabled(enabled);
            this.CcEIDBrYa1l.set_Enabled(enabled);
            this.SeSIDyQfqFI.set_Enabled(enabled);
            this.UiCIDudoj6D.set_Enabled(enabled);
            this.a6hIDr0v5Qx.set_Enabled(enabled);
            this.o7yIDcnGWCu.set_Enabled(enabled);
            this.mZQIDJU7guZ.set_Enabled(enabled);
            this.HvsIDzofqDf.set_Enabled(enabled);
            this.UHsIqZkqlI9.set_Enabled(enabled);
            if (!enabled)
            {
                this.nAyIDxjlsUU.set_Checked(false);
                this.VYJIDfiawfJ.set_Checked(false);
                this.L61IDQVhZkt.set_Checked(false);
                this.HtvIDdGtLSu.set_Checked(false);
                this.YSNID6eFTHc.set_Checked(false);
                this.CcEIDBrYa1l.set_Checked(false);
                this.SeSIDyQfqFI.set_Checked(false);
                this.UiCIDudoj6D.set_Checked(false);
                this.a6hIDr0v5Qx.set_Checked(false);
                this.o7yIDcnGWCu.set_Checked(false);
            }
            else
            {
                TextObject first = base.Designer.SelectedTextObjects.First;
                this.KEJIDPssr5I.UqdgvK5LtWw = first.Font.Name;
                this.Y7ZIDHVXVPU.FontSize = first.Font.Size;
                this.nAyIDxjlsUU.set_Checked(first.Font.Bold);
                this.VYJIDfiawfJ.set_Checked(first.Font.Italic);
                this.L61IDQVhZkt.set_Checked(first.Font.Underline);
                this.HtvIDdGtLSu.set_Checked(first.HorzAlign == HorzAlign.Left);
                this.YSNID6eFTHc.set_Checked(first.HorzAlign == HorzAlign.Center);
                this.CcEIDBrYa1l.set_Checked(first.HorzAlign == HorzAlign.Right);
                this.SeSIDyQfqFI.set_Checked(first.HorzAlign == HorzAlign.Justify);
                this.UiCIDudoj6D.set_Checked(first.VertAlign == VertAlign.Top);
                this.a6hIDr0v5Qx.set_Checked(first.VertAlign == VertAlign.Center);
                this.o7yIDcnGWCu.set_Checked(first.VertAlign == VertAlign.Bottom);
                if (first.TextFill is SolidFill)
                {
                    this.mZQIDJU7guZ.Color = (first.TextFill as SolidFill).Color;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void o37IDDKA9sa(object  , EventArgs  )
        {
            base.Designer.SelectedTextObjects.SetVAlign(VertAlign.Center);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void odvIDaaplDR(object  , EventArgs  )
        {
            base.Designer.SelectedTextObjects.InvokeHighlightEditor();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qG2IDKr1JfS(object  , EventArgs  )
        {
            base.Designer.SelectedTextObjects.SetTextColor(this.mZQIDJU7guZ.C5O2rxMSIOM());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            this.KEJIDPssr5I.MruFonts = Config.Root.FindItem("Designer").FindItem(base.get_Name()).GetProp("MruFonts");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Rl1IDqdYXg8(object  , EventArgs  )
        {
            base.Designer.SelectedTextObjects.SetVAlign(VertAlign.Bottom);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            Config.Root.FindItem("Designer").FindItem(base.get_Name()).SetProp("MruFonts", this.KEJIDPssr5I.MruFonts);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SelectionChanged()
        {
            base.SelectionChanged();
            this.MxBIDEYvCqo();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateContent()
        {
            base.UpdateContent();
            this.MxBIDEYvCqo();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateUIStyle()
        {
            base.UpdateUIStyle();
            this.mZQIDJU7guZ.FNf2rmfTvgj(base.Designer.UIStyle);
            Color controlColor = UIStyleUtils.GetControlColor(base.Designer.UIStyle);
            this.KEJIDPssr5I.get_ComboBoxEx().set_DisabledBackColor(controlColor);
            this.Y7ZIDHVXVPU.get_ComboBoxEx().set_DisabledBackColor(controlColor);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Vx1ID3oJRTQ(object  , EventArgs  )
        {
            this.VYJIDfiawfJ.set_Checked(!this.VYJIDfiawfJ.get_Checked());
            base.Designer.SelectedTextObjects.ToggleFontStyle(FontStyle.Italic, this.VYJIDfiawfJ.get_Checked());
        }
    }
}

