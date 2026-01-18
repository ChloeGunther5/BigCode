namespace FastReport.Wizards
{
    using aeOBxu0Nqhxt3DpWDJy;
    using FastReport.Design;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class LabelWizard : WizardBase
    {
        private string RF0IQm0NqAs = "";
        private string gITIQ0mn0GZ = "";
        private XmlItem k6AIQPytOOe;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Run(Designer designer)
        {
            if (!designer.CreateEmptyReport())
            {
                return false;
            }
            using (XlDnu10XVxM0hk1Wbam wbam = new XlDnu10XVxM0hk1Wbam())
            {
                wbam.LZp2dDme3L1(designer.ActiveReport);
                bool flag = wbam.ShowDialog() == DialogResult.OK;
                if (flag)
                {
                    this.RF0IQm0NqAs = wbam.i7N2dKlV4Oo();
                    this.gITIQ0mn0GZ = wbam.hXT2dmEGx6C();
                    this.k6AIQPytOOe = wbam.a5F2dP8Sy34();
                }
                return flag;
            }
        }

        public string SelectedManufacturer =>
            this.RF0IQm0NqAs;

        public string SelectedLabelName =>
            this.gITIQ0mn0GZ;

        public XmlItem SelectedLabelParameters =>
            this.k6AIQPytOOe;
    }
}

