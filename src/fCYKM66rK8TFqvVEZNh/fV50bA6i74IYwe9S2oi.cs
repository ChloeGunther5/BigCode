namespace fCYKM66rK8TFqvVEZNh
{
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Map;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class fV50bA6i74IYwe9S2oi : BaseDialogForm
    {
        private MapObject cbe2isymOHq;
        private IContainer JJo2it23VbS;
        private RadioButton rlW2iRkiPUK;
        private CheckBox FjU2iCxpu0b;
        private RadioButton Jth2ijXwxNY;
        private Label nLy2iEOnops;
        private TextBoxButton AUV2iUrZBgU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public fV50bA6i74IYwe9S2oi()
        {
            this.VqX2ivkQh1n();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.JJo2it23VbS != null))
            {
                this.JJo2it23VbS.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MapObject eBX2iNAEHPy() => 
            this.cbe2isymOHq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eTm2i1ENISm(object  , FormClosingEventArgs  )
        {
            if ((base.DialogResult == DialogResult.OK) && (this.rlW2iRkiPUK.Checked && string.IsNullOrEmpty(this.AUV2iUrZBgU.Text)))
            {
                Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Messages,FileNameEmpty"));
                 .Cancel = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fxF2i7pqFso(object  , EventArgs  )
        {
            this.AUV2iUrZBgU.Enabled = this.rlW2iRkiPUK.Checked;
            this.FjU2iCxpu0b.Enabled = this.rlW2iRkiPUK.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,AddLayer");
            this.Text = res.Get("");
            this.nLy2iEOnops.Text = res.Get("Source");
            this.rlW2iRkiPUK.Text = res.Get("Shapefile");
            this.FjU2iCxpu0b.Text = res.Get("Embed");
            this.Jth2ijXwxNY.Text = res.Get("Empty");
            this.AUV2iUrZBgU.Image = Res.GetImage(1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ohf2i4eQtL1(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,ShpFile");
                if (!string.IsNullOrEmpty(MapObject.ShapefileFolder))
                {
                    dialog.InitialDirectory = MapObject.ShapefileFolder;
                }
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.AUV2iUrZBgU.Text = dialog.FileName;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OHn2iO0blL4(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                if (this.rlW2iRkiPUK.Checked)
                {
                    this.cbe2isymOHq.Load(this.AUV2iUrZBgU.Text);
                    if (!this.FjU2iCxpu0b.Checked)
                    {
                        this.cbe2isymOHq.Layers[this.cbe2isymOHq.Layers.Count - 1].Shapefile = this.AUV2iUrZBgU.Text;
                    }
                }
                else if (this.Jth2ijXwxNY.Checked)
                {
                    MapLayer layer = new MapLayer();
                    this.eBX2iNAEHPy().Layers.Add(layer);
                    layer.SpatialSource = SpatialSource.ApplicationData;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VqX2ivkQh1n()
        {
            this.rlW2iRkiPUK = new RadioButton();
            this.FjU2iCxpu0b = new CheckBox();
            this.Jth2ijXwxNY = new RadioButton();
            this.nLy2iEOnops = new Label();
            this.AUV2iUrZBgU = new TextBoxButton();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x13d, 0xb8);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x18d, 0xb8);
            this.rlW2iRkiPUK.AutoSize = true;
            this.rlW2iRkiPUK.Checked = true;
            this.rlW2iRkiPUK.Font = new Font("Tahoma", 8f, FontStyle.Bold);
            this.rlW2iRkiPUK.Location = new Point(0x1c, 0x34);
            this.rlW2iRkiPUK.Name = "rbShapefile";
            this.rlW2iRkiPUK.Size = new Size(0x69, 0x11);
            this.rlW2iRkiPUK.TabIndex = 1;
            this.rlW2iRkiPUK.TabStop = true;
            this.rlW2iRkiPUK.Text = "ESRI shapefile";
            this.rlW2iRkiPUK.UseVisualStyleBackColor = true;
            this.rlW2iRkiPUK.CheckedChanged += new EventHandler(this.fxF2i7pqFso);
            this.FjU2iCxpu0b.AutoSize = true;
            this.FjU2iCxpu0b.Checked = true;
            this.FjU2iCxpu0b.CheckState = CheckState.Checked;
            this.FjU2iCxpu0b.Location = new Point(0x30, 0x6c);
            this.FjU2iCxpu0b.Name = "cbEmbed";
            this.FjU2iCxpu0b.Size = new Size(0xba, 0x11);
            this.FjU2iCxpu0b.TabIndex = 2;
            this.FjU2iCxpu0b.Text = "Embed the shapefile in the report";
            this.FjU2iCxpu0b.UseVisualStyleBackColor = true;
            this.Jth2ijXwxNY.AutoSize = true;
            this.Jth2ijXwxNY.Font = new Font("Tahoma", 8f, FontStyle.Bold);
            this.Jth2ijXwxNY.Location = new Point(0x1c, 0x90);
            this.Jth2ijXwxNY.Name = "rbEmptyLayer";
            this.Jth2ijXwxNY.Size = new Size(0x142, 0x11);
            this.Jth2ijXwxNY.TabIndex = 1;
            this.Jth2ijXwxNY.Text = "Empty layer with geodata provided by an application";
            this.Jth2ijXwxNY.UseVisualStyleBackColor = true;
            this.Jth2ijXwxNY.CheckedChanged += new EventHandler(this.fxF2i7pqFso);
            this.nLy2iEOnops.AutoSize = true;
            this.nLy2iEOnops.Location = new Point(12, 20);
            this.nLy2iEOnops.Name = "lblSource";
            this.nLy2iEOnops.Size = new Size(0x5e, 13);
            this.nLy2iEOnops.TabIndex = 4;
            this.nLy2iEOnops.Text = "Select the source:";
            this.AUV2iUrZBgU.Image = null;
            this.AUV2iUrZBgU.Location = new Point(0x30, 0x4c);
            this.AUV2iUrZBgU.Name = "tbShapefile";
            this.AUV2iUrZBgU.Size = new Size(0x1a8, 0x15);
            this.AUV2iUrZBgU.TabIndex = 6;
            this.AUV2iUrZBgU.ButtonClick += new EventHandler(this.Ohf2i4eQtL1);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1e3, 220);
            base.Controls.Add(this.rlW2iRkiPUK);
            base.Controls.Add(this.nLy2iEOnops);
            base.Controls.Add(this.FjU2iCxpu0b);
            base.Controls.Add(this.AUV2iUrZBgU);
            base.Controls.Add(this.Jth2ijXwxNY);
            base.Name = "AddLayerForm";
            this.Text = "Add layer";
            base.FormClosed += new FormClosedEventHandler(this.OHn2iO0blL4);
            base.FormClosing += new FormClosingEventHandler(this.eTm2i1ENISm);
            base.Controls.SetChildIndex(this.Jth2ijXwxNY, 0);
            base.Controls.SetChildIndex(this.AUV2iUrZBgU, 0);
            base.Controls.SetChildIndex(this.FjU2iCxpu0b, 0);
            base.Controls.SetChildIndex(this.nLy2iEOnops, 0);
            base.Controls.SetChildIndex(this.rlW2iRkiPUK, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void XIa2iLN8n4G(MapObject  )
        {
            this.cbe2isymOHq =  ;
        }
    }
}

