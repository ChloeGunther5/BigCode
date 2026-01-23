namespace FastReport.DevComponents.Editors
{
    using System;
    using System.Drawing;

    public class LockUpdateCheckBox : VisualCheckBox
    {
        public LockUpdateCheckBox()
        {
            this.Checked = true;
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            if (base.Parent != null)
            {
                VisualGroup parent = base.Parent;
                for (int i = 0; i < parent.Items.Count; i++)
                {
                    VisualItem objA = parent.Items[i];
                    if (!ReferenceEquals(objA, this))
                    {
                        objA.Enabled = this.Checked;
                    }
                }
            }
            base.OnCheckedChanged(e);
        }

        public override void PerformLayout(PaintInfo pi)
        {
            base.PerformLayout(pi);
            base.Size = new Size(base.Size.Width + 4, base.Size.Height);
        }
    }
}

