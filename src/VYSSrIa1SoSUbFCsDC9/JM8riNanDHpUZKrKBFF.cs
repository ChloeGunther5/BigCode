namespace VYSSrIa1SoSUbFCsDC9
{
    using BXDpPndJhtlcMj9HSW8;
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Map;
    using FastReport.Utils;
    using fCYKM66rK8TFqvVEZNh;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using XaBNLt0gsRPdFXfyKuQ;

    internal class JM8riNanDHpUZKrKBFF : BaseDialogForm
    {
        private MapObject io8IV94Lil5;
        private MapObject E5iIVGVyER8;
        private JM6xf001qkt52oaATna StdIV33GSrf;
        private gBiI27dFNy3PRtQb9xI xRWIVWZpHUK;
        private IContainer lw4IVes4vHQ;
        private PageControl zphIVbb6kvp;
        private PageControlPage qLKIVwuJOod;
        private Label aInIVh9LXGh;
        private TreeView SReIVF5asZj;
        private Button JdAIVDI7jVx;
        private Button HdGIVqEn1SA;
        private Button fD6IVK6iiyS;
        private Button ALOIVapn0so;
        private Panel VhvIVmPFcMB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public JM8riNanDHpUZKrKBFF()
        {
            this.YQgIVChoHYF();
            this.Pp3IViQWAey();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Bq2IVtG4Dvh(object  , TreeViewEventArgs  )
        {
            object tag = this.SReIVF5asZj.SelectedNode.Tag;
            this.fD6IVK6iiyS.Enabled = tag is MapLayer;
            this.JdAIVDI7jVx.Enabled = (tag is MapLayer) && (this.SReIVF5asZj.SelectedNode.Index > 0);
            this.HdGIVqEn1SA.Enabled = (tag is MapLayer) && (this.SReIVF5asZj.SelectedNode.Index < (this.io8IV94Lil5.Layers.Count - 1));
            this.mH0IV7ZmaVM(tag);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.lw4IVes4vHQ != null))
            {
                this.lw4IVes4vHQ.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void G0EIVSTRHyN(object  )
        {
            this.SReIVF5asZj.Nodes.Clear();
            TreeNode node = this.SReIVF5asZj.Nodes.Add(Res.Get("Forms,MapEditor,Map"));
            node.Tag = this.io8IV94Lil5;
            node.ImageIndex = 0x99;
            node.SelectedImageIndex = node.ImageIndex;
            for (int i = 0; i < this.io8IV94Lil5.Layers.Count; i++)
            {
                MapLayer layer = this.io8IV94Lil5.Layers[i];
                int num2 = i + 1;
                TreeNode node2 = node.Nodes.Add(Res.Get("Forms,MapEditor,Layer") + " " + num2.ToString());
                node2.Tag = layer;
                node2.ImageIndex = 0xa9;
                node2.SelectedImageIndex = node2.ImageIndex;
                if (  == layer)
                {
                    this.SReIVF5asZj.SelectedNode = node2;
                }
            }
            node.Expand();
            if (  == this.io8IV94Lil5)
            {
                this.SReIVF5asZj.SelectedNode = node;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MapObject Jd7IVjg8bXu() => 
            this.io8IV94Lil5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jgAIVvLUGgS(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.E5iIVGVyER8.RBoiEnv4r(this.Jd7IVjg8bXu(), true);
                foreach (MapLayer layer in this.E5iIVGVyER8.Layers)
                {
                    if (!layer.iIa2TP0u2Y5())
                    {
                        layer.LoadShapefile(layer.Shapefile);
                    }
                }
                this.E5iIVGVyER8.CreateUniqueNames();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jOaIVNBHRJK(object  , EventArgs  )
        {
            using (fV50bA6i74IYwe9S2oi ywesoi = new fV50bA6i74IYwe9S2oi())
            {
                ywesoi.XIa2iLN8n4G(this.io8IV94Lil5);
                if (ywesoi.ShowDialog() == DialogResult.OK)
                {
                    this.G0EIVSTRHyN(this.io8IV94Lil5.Layers[this.io8IV94Lil5.Layers.Count - 1]);
                    this.lUZIV4YOEbB();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,MapEditor");
            this.Text = res.Get("");
            this.ALOIVapn0so.Text = res.Get("Add");
            this.fD6IVK6iiyS.Text = res.Get("Delete");
            this.aInIVh9LXGh.Text = res.Get("Hint");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lUZIV4YOEbB()
        {
            this.VhvIVmPFcMB.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mH0IV7ZmaVM(object  )
        {
            if (  is MapObject)
            {
                if (this.StdIV33GSrf == null)
                {
                    this.StdIV33GSrf = new JM6xf001qkt52oaATna();
                    this.StdIV33GSrf.Location = new Point(this.zphIVbb6kvp.Right + this.zphIVbb6kvp.Left, this.zphIVbb6kvp.Top);
                    this.StdIV33GSrf.Parent = this;
                    this.StdIV33GSrf.TaN2u5kCglS(this.io8IV94Lil5);
                    this.StdIV33GSrf.RrG2uXkMbii(new EventHandler(this.QLmIV1K2b0P));
                }
                if (this.xRWIVWZpHUK != null)
                {
                    this.xRWIVWZpHUK.Hide();
                }
                this.StdIV33GSrf.Show();
            }
            else if (  is MapLayer)
            {
                if (this.xRWIVWZpHUK == null)
                {
                    this.xRWIVWZpHUK = new gBiI27dFNy3PRtQb9xI();
                    this.xRWIVWZpHUK.Location = new Point(this.zphIVbb6kvp.Right + this.zphIVbb6kvp.Left, this.zphIVbb6kvp.Top);
                    this.xRWIVWZpHUK.Parent = this;
                    this.xRWIVWZpHUK.Ux6G5xDa9X(new EventHandler(this.QLmIV1K2b0P));
                }
                if (this.StdIV33GSrf != null)
                {
                    this.StdIV33GSrf.Hide();
                }
                this.xRWIVWZpHUK.Layer =   as MapLayer;
                this.xRWIVWZpHUK.Show();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mT9IVTeTZlZ(object  , EventArgs  )
        {
            MapLayer tag = this.SReIVF5asZj.SelectedNode.Tag as MapLayer;
            int index = this.io8IV94Lil5.Layers.IndexOf(tag);
            this.io8IV94Lil5.Layers.RemoveAt(index);
            this.io8IV94Lil5.Layers.Insert(index - 1, tag);
            this.G0EIVSTRHyN(tag);
            this.lUZIV4YOEbB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oT7IVLZiYy6(object  , EventArgs  )
        {
            MapLayer tag = this.SReIVF5asZj.SelectedNode.Tag as MapLayer;
            this.io8IV94Lil5.Layers.Remove(tag);
            this.G0EIVSTRHyN(this.io8IV94Lil5);
            this.lUZIV4YOEbB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void p9bIVsidvHw(object  , EventArgs  )
        {
            MapLayer tag = this.SReIVF5asZj.SelectedNode.Tag as MapLayer;
            int index = this.io8IV94Lil5.Layers.IndexOf(tag);
            this.io8IV94Lil5.Layers.RemoveAt(index);
            this.io8IV94Lil5.Layers.Insert(index + 1, tag);
            this.G0EIVSTRHyN(tag);
            this.lUZIV4YOEbB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Pp3IViQWAey()
        {
            this.JdAIVDI7jVx.Image = Res.GetImage(0xd0);
            this.HdGIVqEn1SA.Image = Res.GetImage(0xd1);
            this.SReIVF5asZj.ImageList = Res.GetImages();
            object[] parameters = new object[] { ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true };
            this.VhvIVmPFcMB.GetType().GetMethod("SetStyle", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(this.VhvIVmPFcMB, parameters);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QLmIV1K2b0P(object  , EventArgs  )
        {
            this.lUZIV4YOEbB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qYtIVOq9DsH(object  , EventArgs  )
        {
            this.SReIVF5asZj.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rpNIVRyPqiL(object  , PaintEventArgs  )
        {
            RectangleF bounds = this.io8IV94Lil5.Bounds;
            try
            {
                if (this.io8IV94Lil5.Layers.Count > 0)
                {
                    this.io8IV94Lil5.Bounds = new RectangleF(1f, 1f, (float) (this.VhvIVmPFcMB.Width - 2), (float) (this.VhvIVmPFcMB.Height - 2));
                    this.io8IV94Lil5.Draw(new FRPaintEventArgs( .Graphics, 1f, 1f, this.io8IV94Lil5.Report.GraphicCache));
                }
            }
            catch (Exception exception)
            {
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                     .Graphics.DrawString(exception.Message, this.Font, Brushes.Red, this.VhvIVmPFcMB.DisplayRectangle, format);
                }
            }
            this.io8IV94Lil5.Bounds = bounds;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void tCqIVEnAleL(MapObject  )
        {
            this.E5iIVGVyER8 =  ;
            this.io8IV94Lil5 = new MapObject();
            this.io8IV94Lil5.RBoiEnv4r(this.E5iIVGVyER8, true);
            this.io8IV94Lil5.SetReport(this.E5iIVGVyER8.Report);
            this.io8IV94Lil5.DM5nZXCln(true);
            foreach (MapLayer layer in this.io8IV94Lil5.Layers)
            {
                if (!layer.iIa2TP0u2Y5())
                {
                    layer.LoadShapefile(layer.Shapefile);
                }
            }
            this.G0EIVSTRHyN(this.io8IV94Lil5);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YQgIVChoHYF()
        {
            this.VhvIVmPFcMB = new Panel();
            this.aInIVh9LXGh = new Label();
            this.SReIVF5asZj = new TreeView();
            this.JdAIVDI7jVx = new Button();
            this.HdGIVqEn1SA = new Button();
            this.fD6IVK6iiyS = new Button();
            this.ALOIVapn0so = new Button();
            this.zphIVbb6kvp = new PageControl();
            this.qLKIVwuJOod = new PageControlPage();
            this.zphIVbb6kvp.SuspendLayout();
            this.qLKIVwuJOod.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x273, 0x210);
            base.btnCancel.Location = new Point(0x2c4, 0x210);
            this.VhvIVmPFcMB.Cursor = Cursors.Default;
            this.VhvIVmPFcMB.Location = new Point(0x10, 0xfc);
            this.VhvIVmPFcMB.Name = "pnSample";
            this.VhvIVmPFcMB.Size = new Size(0x120, 0xe8);
            this.VhvIVmPFcMB.TabIndex = 15;
            this.VhvIVmPFcMB.Paint += new PaintEventHandler(this.rpNIVRyPqiL);
            this.aInIVh9LXGh.AutoSize = true;
            this.aInIVh9LXGh.Location = new Point(0x10, 12);
            this.aInIVh9LXGh.Name = "lblHint";
            this.aInIVh9LXGh.Size = new Size(0xb6, 13);
            this.aInIVh9LXGh.TabIndex = 14;
            this.aInIVh9LXGh.Text = "Click an item to set up its properties.";
            this.SReIVF5asZj.HideSelection = false;
            this.SReIVF5asZj.Location = new Point(0x10, 0x24);
            this.SReIVF5asZj.Name = "tvMap";
            this.SReIVF5asZj.ShowRootLines = false;
            this.SReIVF5asZj.Size = new Size(0x120, 0xa8);
            this.SReIVF5asZj.TabIndex = 12;
            this.SReIVF5asZj.AfterSelect += new TreeViewEventHandler(this.Bq2IVtG4Dvh);
            this.JdAIVDI7jVx.Location = new Point(250, 0xd8);
            this.JdAIVDI7jVx.Name = "btnUp";
            this.JdAIVDI7jVx.Size = new Size(0x18, 0x17);
            this.JdAIVDI7jVx.TabIndex = 10;
            this.JdAIVDI7jVx.Text = " ";
            this.JdAIVDI7jVx.UseVisualStyleBackColor = true;
            this.JdAIVDI7jVx.Click += new EventHandler(this.mT9IVTeTZlZ);
            this.HdGIVqEn1SA.Location = new Point(280, 0xd8);
            this.HdGIVqEn1SA.Name = "btnDown";
            this.HdGIVqEn1SA.Size = new Size(0x18, 0x17);
            this.HdGIVqEn1SA.TabIndex = 11;
            this.HdGIVqEn1SA.Text = " ";
            this.HdGIVqEn1SA.UseVisualStyleBackColor = true;
            this.HdGIVqEn1SA.Click += new EventHandler(this.p9bIVsidvHw);
            this.fD6IVK6iiyS.Location = new Point(0x61, 0xd8);
            this.fD6IVK6iiyS.Name = "btnDelete";
            this.fD6IVK6iiyS.Size = new Size(0x4b, 0x17);
            this.fD6IVK6iiyS.TabIndex = 9;
            this.fD6IVK6iiyS.Text = "Delete";
            this.fD6IVK6iiyS.UseVisualStyleBackColor = true;
            this.fD6IVK6iiyS.Click += new EventHandler(this.oT7IVLZiYy6);
            this.ALOIVapn0so.Location = new Point(0x10, 0xd8);
            this.ALOIVapn0so.Name = "btnAdd";
            this.ALOIVapn0so.Size = new Size(0x4b, 0x17);
            this.ALOIVapn0so.TabIndex = 8;
            this.ALOIVapn0so.Text = "Add...";
            this.ALOIVapn0so.UseVisualStyleBackColor = true;
            this.ALOIVapn0so.Click += new EventHandler(this.jOaIVNBHRJK);
            this.zphIVbb6kvp.Controls.Add(this.qLKIVwuJOod);
            this.zphIVbb6kvp.HighlightPageIndex = -1;
            this.zphIVbb6kvp.Location = new Point(12, 12);
            this.zphIVbb6kvp.Name = "pcSeries";
            this.zphIVbb6kvp.SelectorWidth = 1;
            this.zphIVbb6kvp.Size = new Size(0x144, 0x1f8);
            this.zphIVbb6kvp.TabIndex = 14;
            this.zphIVbb6kvp.Text = "pageControl1";
            this.qLKIVwuJOod.BackColor = SystemColors.Window;
            this.qLKIVwuJOod.Controls.Add(this.aInIVh9LXGh);
            this.qLKIVwuJOod.Controls.Add(this.SReIVF5asZj);
            this.qLKIVwuJOod.Controls.Add(this.VhvIVmPFcMB);
            this.qLKIVwuJOod.Controls.Add(this.JdAIVDI7jVx);
            this.qLKIVwuJOod.Controls.Add(this.HdGIVqEn1SA);
            this.qLKIVwuJOod.Controls.Add(this.fD6IVK6iiyS);
            this.qLKIVwuJOod.Controls.Add(this.ALOIVapn0so);
            this.qLKIVwuJOod.Dock = DockStyle.Fill;
            this.qLKIVwuJOod.Location = new Point(1, 1);
            this.qLKIVwuJOod.Name = "pageControlPage1";
            this.qLKIVwuJOod.Size = new Size(0x142, 0x1f6);
            this.qLKIVwuJOod.TabIndex = 0;
            this.qLKIVwuJOod.Text = "Page1";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x31a, 0x232);
            base.Controls.Add(this.zphIVbb6kvp);
            base.Name = "MapEditorForm";
            this.Text = "Edit Map";
            base.Shown += new EventHandler(this.qYtIVOq9DsH);
            base.FormClosed += new FormClosedEventHandler(this.jgAIVvLUGgS);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.zphIVbb6kvp, 0);
            this.zphIVbb6kvp.ResumeLayout(false);
            this.qLKIVwuJOod.ResumeLayout(false);
            this.qLKIVwuJOod.PerformLayout();
            base.ResumeLayout(false);
        }
    }
}

