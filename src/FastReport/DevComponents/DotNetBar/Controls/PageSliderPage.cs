namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    [ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.PageSliderPageDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class PageSliderPage : Panel
    {
        private int _PageNumber = 1;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                PageSlider parent = base.Parent as PageSlider;
                if (parent != null)
                {
                    parent.StartPageDrag();
                }
            }
            base.OnMouseDown(e);
        }

        protected virtual void OnPageNumberChanged(int oldValue, int newValue)
        {
        }

        [DefaultValue(1), Category("Behavior"), Description("Indicates page number. Page number determines the order in which pages are displayed inside of the PageSlider control.")]
        public int PageNumber
        {
            get => 
                this._PageNumber;
            set
            {
                if (value != this._PageNumber)
                {
                    int oldValue = this._PageNumber;
                    this._PageNumber = value;
                    this.OnPageNumberChanged(oldValue, value);
                }
            }
        }
    }
}

