namespace o2oN466l9Ic7Wqv3Zes
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class lZBYf36bUiH0CDaTYXg : ComboBoxItem
    {
        private float UJU21Zftvv7;
        private bool rCa212EVx0Q;
        private EventHandler oyy21ImP5ln;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public lZBYf36bUiH0CDaTYXg()
        {
            base.get_ComboBoxEx().DropDownStyle = ComboBoxStyle.DropDown;
            base.get_ComboBoxEx().KeyDown += new KeyEventHandler(this.G5I24QlT8re);
            base.get_ComboBoxEx().SelectedIndexChanged += new EventHandler(this.U2t24dLYtXi);
            base.get_ComboBoxEx().EnabledChanged += new EventHandler(this.jqe246ZjHMB);
            base.get_ComboBoxEx().DrawMode = DrawMode.OwnerDrawVariable;
            base.set_ItemHeight(14);
            base.set_ComboWidth(40);
            string[] items = new string[] { "5", "6", "7", "8", "9", "10", "11", "12", "14" };
            items[9] = "16";
            items[10] = "18";
            items[11] = "20";
            items[12] = "22";
            items[13] = "24";
            items[14] = "26";
            items[15] = "28";
            items[0x10] = "36";
            items[0x11] = "48";
            items[0x12] = "72";
            this.zvI24redT7t.AddRange(items);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aGT24fXuWeM()
        {
            if (!this.rCa212EVx0Q && (this.oyy21ImP5ln != null))
            {
                this.oyy21ImP5ln(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void FVK24JE0ska(EventHandler  )
        {
            EventHandler objA = this.oyy21ImP5ln;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.oyy21ImP5ln, handler3, comparand);
                if (object.ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void G5I24QlT8re(object  , KeyEventArgs  )
        {
            if ( .KeyCode == Keys.Enter)
            {
                this.aGT24fXuWeM();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jqe246ZjHMB(object  , EventArgs  )
        {
            if (base.get_ComboBoxEx().Enabled)
            {
                base.get_ComboBoxEx().DropDownStyle = ComboBoxStyle.DropDown;
            }
            else
            {
                base.get_ComboBoxEx().DropDownStyle = ComboBoxStyle.DropDownList;
                base.get_ComboBoxEx().SelectedIndex = -1;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q3q24x0GUMw()
        {
            this.rCa212EVx0Q = true;
            this.set_Text(Converter.DecreasePrecision(this.UJU21Zftvv7, 2).ToString());
            this.rCa212EVx0Q = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void U2t24dLYtXi(object  , EventArgs  )
        {
            if (this.get_Enabled())
            {
                this.aGT24fXuWeM();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void wfR24c7Ico5(EventHandler  )
        {
            EventHandler objA = this.oyy21ImP5ln;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.oyy21ImP5ln, handler3, comparand);
                if (object.ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float FontSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                this.UJU21Zftvv7 = Converter.StringToFloat(this.get_Text(), true);
                this.q3q24x0GUMw();
                return this.UJU21Zftvv7;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.UJU21Zftvv7 = value;
                this.q3q24x0GUMw();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ComboBox.ObjectCollection zvI24redT7t =>
            base.get_Items();
    }
}

