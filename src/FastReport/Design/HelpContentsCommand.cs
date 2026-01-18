namespace FastReport.Design
{
    using FastReport.Utils;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class HelpContentsCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HelpContentsCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !string.IsNullOrEmpty(this.JWTIFjq8tbL());

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            Help.ShowHelp(base.Designer, this.JWTIFjq8tbL());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string JWTIFjq8tbL()
        {
            string path = "";
            try
            {
                string str2;
                path = Config.ApplicationFolder + "FRNetUserManual.chm";
                if (!File.Exists(path))
                {
                    path = Config.ApplicationFolder + @"..\FastReport.Net Documentation\FRNetUserManual.chm";
                    if (!File.Exists(path))
                    {
                        goto TR_0000;
                    }
                    else
                    {
                        str2 = path;
                    }
                }
                else
                {
                    str2 = path;
                }
                return str2;
            }
            catch
            {
            }
        TR_0000:
            return "";
        }
    }
}

