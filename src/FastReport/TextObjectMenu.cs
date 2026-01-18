namespace FastReport
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class TextObjectMenu : TextObjectBaseMenu
    {
        public ButtonItem miClear;
        public ButtonItem miAutoWidth;
        public ButtonItem miWordWrap;
        private SelectedTextObjects tLm4dMnF7H;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TextObjectMenu(Designer designer) : base(designer)
        {
            this.tLm4dMnF7H = new SelectedTextObjects(designer);
            this.tLm4dMnF7H.wEr2JgjSEe5();
            MyRes res = new MyRes("ComponentMenu,TextObject");
            this.miClear = base.CreateMenuItem(res.Get("Clear"), new EventHandler(this.Id84xnjhww));
            this.miAutoWidth = base.CreateMenuItem(res.Get("AutoWidth"), new EventHandler(this.i4I4fiYMTV));
            this.miAutoWidth.set_BeginGroup(true);
            this.miAutoWidth.set_AutoCheckOnClick(true);
            this.miWordWrap = base.CreateMenuItem(res.Get("WordWrap"), new EventHandler(this.Kd64Q1pMjV));
            this.miWordWrap.set_AutoCheckOnClick(true);
            base.miAllowExpressions.set_BeginGroup(false);
            int index = base.Items.IndexOf(base.miFormat) + 1;
            base.Items.Insert(index, this.miClear);
            index = base.Items.IndexOf(base.miAllowExpressions);
            base.Items.Insert(index, this.miAutoWidth);
            base.Items.Insert(index + 1, this.miWordWrap);
            bool enabled = this.tLm4dMnF7H.Enabled;
            this.miAutoWidth.set_Enabled(enabled);
            this.miWordWrap.set_Enabled(enabled);
            TextObject first = this.tLm4dMnF7H.First;
            this.miAutoWidth.set_Checked(first.AutoWidth);
            this.miWordWrap.set_Checked(first.WordWrap);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i4I4fiYMTV(object  , EventArgs  )
        {
            this.tLm4dMnF7H.SetAutoWidth(this.miAutoWidth.get_Checked());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Id84xnjhww(object  , EventArgs  )
        {
            this.tLm4dMnF7H.ClearText();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Kd64Q1pMjV(object  , EventArgs  )
        {
            this.tLm4dMnF7H.SetWordWrap(this.miWordWrap.get_Checked());
        }
    }
}

