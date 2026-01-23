namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.NavigationPanePanelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class NavigationPanePanel : PanelEx
    {
        private const string INFO_TEXT = "Drop controls on this panel to associate them with current selection";
        private BaseItem m_ParentItem;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (base.DesignMode && ((base.Controls.Count == 0) && (this.Text == "")))
            {
                Rectangle clientRectangle = base.ClientRectangle;
                clientRectangle.Inflate(-2, -2);
                Font font = new Font(this.Font, FontStyle.Bold);
                TextDrawing.DrawString(e.Graphics, "Drop controls on this panel to associate them with current selection", font, ControlPaint.Dark(base.Style.BackColor1.Color), clientRectangle, eTextFormat.EndEllipsis | eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter);
                font.Dispose();
            }
        }

        [DevCoBrowsable(false), Browsable(false)]
        public BaseItem ParentItem
        {
            get => 
                this.m_ParentItem;
            set
            {
                this.m_ParentItem = value;
                if ((this.m_ParentItem != null) && ((base.Parent is NavigationPane) && ((this.m_ParentItem is ButtonItem) && ((ButtonItem) this.m_ParentItem).Checked)))
                {
                    base.Visible = true;
                    base.BringToFront();
                }
            }
        }
    }
}

