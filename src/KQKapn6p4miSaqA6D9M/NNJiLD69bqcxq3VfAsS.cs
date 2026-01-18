namespace KQKapn6p4miSaqA6D9M
{
    using FastReport;
    using FastReport.Barcode;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using jk9JCEWEYuQTqAPlfXM;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class NNJiLD69bqcxq3VfAsS : ReportComponentBaseMenu
    {
        private Report HCJ2MqA2OKU;
        private SelectedObjectCollection Sk02MKT0yoN;
        public ButtonItem ocB2Ma8PSJi;
        public ButtonItem KhA2MmdWifh;
        public ButtonItem YN62M0FbG4p;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public NNJiLD69bqcxq3VfAsS(Designer  ) : base( )
        {
            this.HCJ2MqA2OKU =  .Report;
            this.Sk02MKT0yoN = base.Designer.SelectedObjects;
            MyRes res = new MyRes("ComponentMenu,Barcode");
            this.ocB2Ma8PSJi = base.CreateMenuItem(res.Get("BarcodeType"));
            this.ocB2Ma8PSJi.set_BeginGroup(true);
            this.KhA2MmdWifh = base.CreateMenuItem(res.Get("AutoSize"), new EventHandler(this.aJF2MwbZbXr));
            this.KhA2MmdWifh.set_BeginGroup(true);
            this.KhA2MmdWifh.set_AutoCheckOnClick(true);
            this.YN62M0FbG4p = base.CreateMenuItem(res.Get("ShowText"), new EventHandler(this.SE42MhnpCDm));
            this.YN62M0FbG4p.set_AutoCheckOnClick(true);
            int index = base.Items.IndexOf(base.miCut);
            base.Items.Insert(index, this.ocB2Ma8PSJi);
            base.Items.Insert(index + 1, this.KhA2MmdWifh);
            base.Items.Insert(index + 2, this.YN62M0FbG4p);
            BarcodeObject obj2 = this.Sk02MKT0yoN[0] as BarcodeObject;
            this.quv2Me7o8rI(obj2.Barcode);
            bool flag = !obj2.HasRestriction(Restrictions.DontModify);
            this.ocB2Ma8PSJi.set_Enabled(flag);
            this.KhA2MmdWifh.set_Enabled(flag);
            this.YN62M0FbG4p.set_Enabled(flag);
            if (flag)
            {
                this.KhA2MmdWifh.set_Checked(obj2.AutoSize);
                this.YN62M0FbG4p.set_Checked(obj2.ShowText);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aJF2MwbZbXr(object  , EventArgs  )
        {
            foreach (BarcodeObject obj2 in this.o8j2MFUjORv())
            {
                obj2.AutoSize = this.KhA2MmdWifh.get_Checked();
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nEW2Mb5xrtD(object  , EventArgs  )
        {
            foreach (BarcodeObject obj2 in this.o8j2MFUjORv())
            {
                obj2.SymbologyName = (string) (  as ButtonItem).get_Tag();
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<BarcodeObject> o8j2MFUjORv()
        {
            List<BarcodeObject> list = new List<BarcodeObject>();
            foreach (Base base2 in this.Sk02MKT0yoN)
            {
                if ((base2 is BarcodeObject) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    list.Add(base2 as BarcodeObject);
                }
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void quv2Me7o8rI(BarcodeBase  )
        {
            string[] strArray = fX3jFhWZvaZoFmgpUtb.yHxI6ikul9Z();
            string[] strArray2 = fX3jFhWZvaZoFmgpUtb.xV6I6MDbacf();
            for (int i = 0; i < strArray.Length; i++)
            {
                ButtonItem item = base.CreateMenuItem(strArray2[i], new EventHandler(this.nEW2Mb5xrtD));
                item.set_Tag(strArray[i]);
                item.set_Checked(strArray[i] ==  .Name);
                this.ocB2Ma8PSJi.get_SubItems().Add(item);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SE42MhnpCDm(object  , EventArgs  )
        {
            foreach (BarcodeObject obj2 in this.o8j2MFUjORv())
            {
                obj2.ShowText = this.YN62M0FbG4p.get_Checked();
            }
            base.Change();
        }
    }
}

