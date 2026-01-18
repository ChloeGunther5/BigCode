namespace thwSg8Hqa3dFj0eO6Ju
{
    using FastReport.Controls;
    using FastReport.Data;
    using FastReport.Data.ConnectionEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class aLQnR5HAOMgf4SEbuMA : ConnectionEditorBase
    {
        private IContainer upt043yo6P;
        private GroupBox uPg01TVNa0;
        private TextBoxButton vgR0OmBXCY;
        private TextBoxButton EKh0vXDS5t;
        private Label SFv0N5n9iT;
        private Label H3y0LCjYse;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public aLQnR5HAOMgf4SEbuMA()
        {
            this.Dk007L8h4s();
            this.dr40MHpThG();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cKy0Sv2xqy(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,XmlFile");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.vgR0OmBXCY.Text = dialog.FileName;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.upt043yo6P != null))
            {
                this.upt043yo6P.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Dk007L8h4s()
        {
            this.uPg01TVNa0 = new GroupBox();
            this.vgR0OmBXCY = new TextBoxButton();
            this.EKh0vXDS5t = new TextBoxButton();
            this.SFv0N5n9iT = new Label();
            this.H3y0LCjYse = new Label();
            this.uPg01TVNa0.SuspendLayout();
            base.SuspendLayout();
            this.uPg01TVNa0.Controls.Add(this.vgR0OmBXCY);
            this.uPg01TVNa0.Controls.Add(this.EKh0vXDS5t);
            this.uPg01TVNa0.Controls.Add(this.SFv0N5n9iT);
            this.uPg01TVNa0.Controls.Add(this.H3y0LCjYse);
            this.uPg01TVNa0.Location = new Point(8, 4);
            this.uPg01TVNa0.Name = "gbSelect";
            this.uPg01TVNa0.Size = new Size(320, 0x80);
            this.uPg01TVNa0.TabIndex = 1;
            this.uPg01TVNa0.TabStop = false;
            this.uPg01TVNa0.Text = "Select database file";
            this.vgR0OmBXCY.Image = null;
            this.vgR0OmBXCY.Location = new Point(12, 0x5c);
            this.vgR0OmBXCY.Name = "tbXml";
            this.vgR0OmBXCY.Size = new Size(0x128, 0x15);
            this.vgR0OmBXCY.TabIndex = 3;
            this.vgR0OmBXCY.ButtonClick += new EventHandler(this.cKy0Sv2xqy);
            this.EKh0vXDS5t.Image = null;
            this.EKh0vXDS5t.Location = new Point(12, 40);
            this.EKh0vXDS5t.Name = "tbXsd";
            this.EKh0vXDS5t.Size = new Size(0x128, 0x15);
            this.EKh0vXDS5t.TabIndex = 2;
            this.EKh0vXDS5t.ButtonClick += new EventHandler(this.Wdm0igWcVX);
            this.SFv0N5n9iT.AutoSize = true;
            this.SFv0N5n9iT.Location = new Point(12, 0x48);
            this.SFv0N5n9iT.Name = "lblSelectXml";
            this.SFv0N5n9iT.Size = new Size(80, 13);
            this.SFv0N5n9iT.TabIndex = 1;
            this.SFv0N5n9iT.Text = "Select .xml file:";
            this.H3y0LCjYse.AutoSize = true;
            this.H3y0LCjYse.Location = new Point(12, 20);
            this.H3y0LCjYse.Name = "lblSelectXsd";
            this.H3y0LCjYse.Size = new Size(0x51, 13);
            this.H3y0LCjYse.TabIndex = 0;
            this.H3y0LCjYse.Text = "Select .xsd file:";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.Controls.Add(this.uPg01TVNa0);
            base.Name = "XmlConnectionEditor";
            base.Size = new Size(0x150, 140);
            this.uPg01TVNa0.ResumeLayout(false);
            this.uPg01TVNa0.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dr40MHpThG()
        {
            MyRes res = new MyRes("ConnectionEditors,Xml");
            this.uPg01TVNa0.Text = Res.Get("ConnectionEditors,Common,Database");
            this.H3y0LCjYse.Text = res.Get("Xsd");
            this.SFv0N5n9iT.Text = res.Get("Xml");
            this.EKh0vXDS5t.Image = Res.GetImage(1);
            this.vgR0OmBXCY.Image = Res.GetImage(1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetConnectionString()
        {
            XmlConnectionStringBuilder builder = new XmlConnectionStringBuilder {
                XsdFile = this.EKh0vXDS5t.Text,
                XmlFile = this.vgR0OmBXCY.Text
            };
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void SetConnectionString(string  )
        {
            XmlConnectionStringBuilder builder = new XmlConnectionStringBuilder( );
            this.EKh0vXDS5t.Text = builder.XsdFile;
            this.vgR0OmBXCY.Text = builder.XmlFile;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Wdm0igWcVX(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,XsdFile");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.EKh0vXDS5t.Text = dialog.FileName;
                }
            }
        }
    }
}

