namespace heTk2u65rjIm4n4REtR
{
    using FastReport;
    using FastReport.Data;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Editor.Syntax.Parsers;
    using System;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class XA1aFc6m8GysbpRiq0q : Panel
    {
        private LabelX ymm21otP4Dn = new LabelX();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XA1aFc6m8GysbpRiq0q()
        {
            this.ymm21otP4Dn.set_AntiAlias(false);
            this.ymm21otP4Dn.BackColor = SystemColors.Window;
            this.ymm21otP4Dn.set_PaddingLeft(2);
            this.ymm21otP4Dn.set_PaddingRight(2);
            this.ymm21otP4Dn.set_PaddingTop(2);
            this.ymm21otP4Dn.set_TextLineAlignment(StringAlignment.Near);
            this.ymm21otP4Dn.set_UseMnemonic(false);
            this.ymm21otP4Dn.set_WordWrap(true);
            base.Controls.Add(this.ymm21otP4Dn);
            this.AutoScroll = true;
            this.BackColor = SystemColors.Window;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnSizeChanged(EventArgs  )
        {
            base.OnSizeChanged( );
            this.pYq21gF036v();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pYq21gF036v()
        {
            this.ymm21otP4Dn.set_UseMnemonic(false);
            int width = (base.Width - SystemInformation.VerticalScrollBarWidth) - 8;
            Size preferredSize = this.ymm21otP4Dn.GetPreferredSize(new Size(width, 0));
            this.ymm21otP4Dn.Size = preferredSize;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void zNq21VmuxV5(Report  , object  )
        {
            string str = "";
            if (  is SystemVariable)
            {
                str = ("<b>" + (  as SystemVariable).Name + "</b>") + "<br/><br/>" + ReflectionRepository.DescriptionHelper.GetDescription( .GetType());
            }
            else if (  is MethodInfo)
            {
                str =  .RdWgMqf6b8O().dB4jFjORm9F(  as MethodInfo, true) + "<br/><br/>" + ReflectionRepository.DescriptionHelper.GetDescription(  as MethodInfo);
                foreach (ParameterInfo info in (  as MethodInfo).GetParameters())
                {
                    if (info.Name != "thisReport")
                    {
                        string str2 = ReflectionRepository.DescriptionHelper.GetDescription(info).Replace("<b>", "{i}").Replace("</b>:", "{/i}").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("{i}", "<i>").Replace("{/i}", "</i>");
                        str = str + "<br/><br/>" + str2;
                    }
                }
            }
            this.ymm21otP4Dn.Text = str.Replace("\t", "<br/>");
            this.pYq21gF036v();
        }
    }
}

