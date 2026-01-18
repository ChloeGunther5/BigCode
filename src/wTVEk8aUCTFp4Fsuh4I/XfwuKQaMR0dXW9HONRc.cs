namespace wTVEk8aUCTFp4Fsuh4I
{
    using FastReport;
    using KA3HbXykSNmW3hfLLLx;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.Design;

    internal class XfwuKQaMR0dXW9HONRc : UITypeEditor
    {
        private IWindowsFormsEditorService AAOIgVqyYaH;
        private static Size d7iIgoTAGmg = new Size();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object EditValue(ITypeDescriptorContext  , IServiceProvider  , object  )
        {
            Hyperlink hyperlink = ( .Instance is Hyperlink) ? ( .Instance as Hyperlink) : (((object[])  .Instance)[0] as Hyperlink);
            if (hyperlink == null)
            {
                return  ;
            }
            this.AAOIgVqyYaH = (IWindowsFormsEditorService)  .GetService(typeof(IWindowsFormsEditorService));
            LE8sJCy4oETbS1xhfnf control = new LE8sJCy4oETbS1xhfnf();
            control.JHlgSSrOOwu(hyperlink.Report, typeof(ReportPage), hyperlink.Parent.Page);
            if (  != null)
            {
                control.SelectedIndex = control.Items.IndexOf( );
            }
            control.Click += new EventHandler(this.yJGIggUO8OF);
            if (d7iIgoTAGmg.Width > 0)
            {
                control.Size = d7iIgoTAGmg;
            }
            this.AAOIgVqyYaH.DropDownControl(control);
            d7iIgoTAGmg = control.Size;
            ReportPage page = control.YPugS7aGjkr() as ReportPage;
            if (page != null)
            {
                page.Visible = false;
            }
            return ((page == null) ? "" : page.Name);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext  ) => 
            UITypeEditorEditStyle.DropDown;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yJGIggUO8OF(object  , EventArgs  )
        {
            this.AAOIgVqyYaH.CloseDropDown();
        }

        public override bool IsDropDownResizable =>
            true;
    }
}

