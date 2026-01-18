namespace oHtgRGQoxBfcqLiOKQ
{
    using enu8tGHgMB2vXu6c7dH;
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Preview;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class GiLXt0B7dOfUboQ3Lt : UserControl
    {
        private FastReport.DevComponents.AdvTree.AdvTree MMBVhmUqI2;
        private NodeConnector hcYVFQTKey = new NodeConnector();
        private ElementStyle qvAVDf0ncc;
        private PreviewControl kalVqeRyCX;
        private PreparedPages jDSVKLebFx;
        private UIStyle XdjVaul7w6;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GiLXt0B7dOfUboQ3Lt()
        {
            this.hcYVFQTKey.set_LineColor(SystemColors.ControlText);
            this.qvAVDf0ncc = new ElementStyle();
            this.qvAVDf0ncc.set_TextColor(SystemColors.ControlText);
            this.MMBVhmUqI2 = new FastReport.DevComponents.AdvTree.AdvTree();
            this.MMBVhmUqI2.set_LicenseKey("F962CEC7-CD8F-4911-A9E9-CAB39962FC1F");
            this.MMBVhmUqI2.set_AntiAlias(false);
            this.MMBVhmUqI2.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.MMBVhmUqI2.BackColor = SystemColors.Window;
            this.MMBVhmUqI2.Dock = DockStyle.Fill;
            this.MMBVhmUqI2.set_HideSelection(false);
            this.MMBVhmUqI2.set_HotTracking(true);
            this.MMBVhmUqI2.set_NodesConnector(this.hcYVFQTKey);
            this.MMBVhmUqI2.set_NodeStyle(this.qvAVDf0ncc);
            this.MMBVhmUqI2.get_Styles().Add(this.qvAVDf0ncc);
            this.MMBVhmUqI2.add_AfterNodeSelect(new AdvTreeNodeEventHandler(this, this.immV9JACNh));
            base.Controls.Add(this.MMBVhmUqI2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void immV9JACNh(object  , AdvTreeNodeEventArgs  )
        {
            if (base.Visible && ( .Node != null))
            {
                XmlItem item =  .Node.get_Tag() as XmlItem;
                string prop = item.GetProp("Page");
                if (prop != "")
                {
                    int num = int.Parse(prop);
                    prop = item.GetProp("Offset");
                    if (prop != "")
                    {
                        float y = (float) Converter.FromString(typeof(float), prop);
                        this.kalVqeRyCX.PositionTo(num + 1, new PointF(0f, y));
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NGLVUEtjZY()
        {
            this.MMBVhmUqI2.get_Nodes().Clear();
            if (this.QGwV3eahh4() != null)
            {
                STnK3mH1fm9VMlEWwCs outline = this.QGwV3eahh4().Outline;
                this.MMBVhmUqI2.BeginUpdate();
                this.oidVEogYJ0(outline.Xml, this.MMBVhmUqI2.get_Nodes());
                if (this.MMBVhmUqI2.get_Nodes().Count == 1)
                {
                    this.MMBVhmUqI2.get_Nodes().get_Item(0).Expand();
                }
                this.MMBVhmUqI2.EndUpdate();
                this.Style = this.Style;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oidVEogYJ0(XmlItem  , NodeCollection  )
        {
            if ( .Parent != null)
            {
                Node node = new Node();
                node.set_Text(Converter.FromXml( .GetProp("Text")));
                node.set_Tag( );
                 .Add(node);
                  = node.get_Nodes();
            }
            for (int i = 0; i <  .Count; i++)
            {
                this.oidVEogYJ0( [i],  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PreparedPages QGwV3eahh4() => 
            this.jDSVKLebFx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void qvsVWJ72o5(PreparedPages  )
        {
            this.jDSVKLebFx =  ;
            this.NGLVUEtjZY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void yWjVGtHfGy(PreviewControl  )
        {
            this.kalVqeRyCX =  ;
        }

        internal UIStyle Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.XdjVaul7w6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.XdjVaul7w6 = value;
                eScrollBarAppearance appearance = 0;
                if (this.MMBVhmUqI2.get_ColorSchemeStyle() == 2)
                {
                    appearance = 1;
                }
                if (this.MMBVhmUqI2.get_HScrollBar() != null)
                {
                    this.MMBVhmUqI2.get_HScrollBar().set_Appearance(appearance);
                }
                if (this.MMBVhmUqI2.get_VScrollBar() != null)
                {
                    this.MMBVhmUqI2.get_VScrollBar().set_Appearance(appearance);
                }
                this.MMBVhmUqI2.Refresh();
            }
        }
    }
}

