namespace e61OV7dY1iJfGSrc2m7
{
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class UZGvhudOfUVEfIPZA4F : BaseDialogForm
    {
        private IContainer a8sK6S1kIt;
        private ListBox ombKB6ywO4;
        private TextBoxButton mRsKyGM9m0;
        private Label d1cKu4nRgC;
        private Label vnSKrkhdII;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public UZGvhudOfUVEfIPZA4F()
        {
            this.SdsKaUOEdH();
            this.Localize();
            this.SAnKmklcJT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void agKK0hrrVT()
        {
            string strB = ((this.ombKB6ywO4.SelectedIndex <= 0) ? "" : ((string) this.ombKB6ywO4.SelectedItem)).ToUpper();
            if (strB != "")
            {
                foreach (CultureInfo info in CultureInfo.GetCultures(CultureTypes.AllCultures))
                {
                    if (string.Compare(info.NativeName.ToUpper(), strB, true) == 0)
                    {
                        strB = info.EnglishName;
                        break;
                    }
                }
            }
            Res.i8g21f9jwxy(strB);
            Res.LocaleFolder = this.mRsKyGM9m0.Text;
            Res.jcx21mjgp2q();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.a8sK6S1kIt != null))
            {
                this.a8sK6S1kIt.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i04KdK9x9b(object  , EventArgs  )
        {
            this.ombKB6ywO4.Height = (this.d1cKu4nRgC.Top - this.ombKB6ywO4.Top) - 12;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JKEKHFGkg1(string  )
        {
            this.ombKB6ywO4.Items.Clear();
            this.ombKB6ywO4.Items.Add(Res.Get("Forms,SelectLanguage,Auto"));
            this.ombKB6ywO4.SelectedIndex = 0;
            List<string> list = new List<string>();
            if (Directory.Exists( ))
            {
                foreach (string str in Directory.GetFiles( , "*.frl"))
                {
                    list.Add(Path.GetFileNameWithoutExtension(str));
                }
            }
            list.Add("English");
            list.Sort();
            CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.AllCultures);
            List<string> list2 = new List<string>();
            string str2 = "";
            foreach (string str3 in list)
            {
                string item = str3;
                CultureInfo[] infoArray2 = cultures;
                int index = 0;
                while (true)
                {
                    if (index < infoArray2.Length)
                    {
                        CultureInfo info = infoArray2[index];
                        if (string.Compare(info.EnglishName, str3, true) != 0)
                        {
                            index++;
                            continue;
                        }
                        item = this.XtpKPFFA1v(info.NativeName);
                    }
                    list2.Add(item);
                    if (string.Compare(str3, Res.gD921xBJ7SF(), true) == 0)
                    {
                        str2 = item;
                    }
                    break;
                }
            }
            list2.Sort();
            foreach (string str5 in list2)
            {
                this.ombKB6ywO4.Items.Add(str5);
            }
            if (str2 != "")
            {
                this.ombKB6ywO4.SelectedItem = str2;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,SelectLanguage");
            this.Text = res.Get("");
            this.vnSKrkhdII.Text = res.Get("SelectLanguage");
            this.d1cKu4nRgC.Text = res.Get("Folder");
            this.mRsKyGM9m0.Image = Res.GetImage(1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lXqKf4kWMm(object  , EventArgs  )
        {
            base.DialogResult = DialogResult.OK;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void M27KxxGDXc(object  , EventArgs  )
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.SelectedPath = this.mRsKyGM9m0.Text;
                dialog.ShowNewFolderButton = false;
                dialog.Description = Res.Get("Forms,SelectLanguage,SelectFolder");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.mRsKyGM9m0.Text = dialog.SelectedPath;
                    this.JKEKHFGkg1(this.mRsKyGM9m0.Text);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rYcKQNAIbG(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.agKK0hrrVT();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SAnKmklcJT()
        {
            this.mRsKyGM9m0.Text = Res.LocaleFolder;
            this.JKEKHFGkg1(this.mRsKyGM9m0.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SdsKaUOEdH()
        {
            this.ombKB6ywO4 = new ListBox();
            this.mRsKyGM9m0 = new TextBoxButton();
            this.d1cKu4nRgC = new Label();
            this.vnSKrkhdII = new Label();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x5c, 0x14c);
            base.btnCancel.Location = new Point(0xac, 0x14c);
            this.ombKB6ywO4.FormattingEnabled = true;
            this.ombKB6ywO4.IntegralHeight = false;
            this.ombKB6ywO4.Location = new Point(12, 0x20);
            this.ombKB6ywO4.Name = "lbxLanguages";
            this.ombKB6ywO4.Size = new Size(0xec, 0xe4);
            this.ombKB6ywO4.TabIndex = 1;
            this.ombKB6ywO4.DoubleClick += new EventHandler(this.lXqKf4kWMm);
            this.mRsKyGM9m0.Image = null;
            this.mRsKyGM9m0.Location = new Point(12, 0x120);
            this.mRsKyGM9m0.Name = "tbFolder";
            this.mRsKyGM9m0.Size = new Size(0xec, 0x15);
            this.mRsKyGM9m0.TabIndex = 2;
            this.mRsKyGM9m0.ButtonClick += new EventHandler(this.M27KxxGDXc);
            this.d1cKu4nRgC.AutoSize = true;
            this.d1cKu4nRgC.Location = new Point(12, 0x10c);
            this.d1cKu4nRgC.Name = "lblFolder";
            this.d1cKu4nRgC.Size = new Size(0x85, 13);
            this.d1cKu4nRgC.TabIndex = 3;
            this.d1cKu4nRgC.Text = "Folder with language files:";
            this.vnSKrkhdII.AutoSize = true;
            this.vnSKrkhdII.Location = new Point(12, 12);
            this.vnSKrkhdII.Name = "lblSelect";
            this.vnSKrkhdII.Size = new Size(0xb2, 13);
            this.vnSKrkhdII.TabIndex = 4;
            this.vnSKrkhdII.Text = "Select language from the list below:";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x103, 0x171);
            base.Controls.Add(this.vnSKrkhdII);
            base.Controls.Add(this.d1cKu4nRgC);
            base.Controls.Add(this.mRsKyGM9m0);
            base.Controls.Add(this.ombKB6ywO4);
            base.Name = "SelectLanguageForm";
            this.Text = "Select Language";
            base.Shown += new EventHandler(this.i04KdK9x9b);
            base.FormClosed += new FormClosedEventHandler(this.rYcKQNAIbG);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.ombKB6ywO4, 0);
            base.Controls.SetChildIndex(this.mRsKyGM9m0, 0);
            base.Controls.SetChildIndex(this.d1cKu4nRgC, 0);
            base.Controls.SetChildIndex(this.vnSKrkhdII, 0);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string XtpKPFFA1v(string  )
        {
            if (string.IsNullOrEmpty( ))
            {
                return string.Empty;
            }
            char[] chArray =  .ToCharArray();
            chArray[0] = char.ToUpper(chArray[0]);
            return new string(chArray);
        }
    }
}

