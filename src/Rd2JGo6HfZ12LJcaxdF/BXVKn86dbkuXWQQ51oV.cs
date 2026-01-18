namespace Rd2JGo6HfZ12LJcaxdF
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class BXVKn86dbkuXWQQ51oV : ContextMenuBar
    {
        private FastReport.Design.Designer W0Q28T95EBe;
        private ButtonItem MND28sgEUmN;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BXVKn86dbkuXWQQ51oV(FastReport.Design.Designer  )
        {
            this.W0Q28T95EBe =  ;
            base.set_Style(UIStyleUtils.GetDotNetBarStyle( .UIStyle));
            this.MND28sgEUmN = new ButtonItem();
            base.get_Items().Add(this.MND28sgEUmN);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void Change()
        {
            this.W0Q28T95EBe.SetModified(null, "Change");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SubItemsCollection jA528NtORh5() => 
            this.MND28sgEUmN.get_SubItems();

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected ButtonItem Of728OLOuQA(Image  , string  , EventHandler  )
        {
            ButtonItem item = new ButtonItem();
            item.set_Image( );
            item.set_Text( );
            if (  != null)
            {
                item.add_Click( );
            }
            return item;
        }

        public FastReport.Design.Designer Designer =>
            this.W0Q28T95EBe;
    }
}

