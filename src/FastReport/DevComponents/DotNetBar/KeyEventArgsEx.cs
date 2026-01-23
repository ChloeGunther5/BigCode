namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Windows.Forms;

    public class KeyEventArgsEx : KeyEventArgs
    {
        public char KeyChar;

        public KeyEventArgsEx(Keys keyData, char keyChar);
    }
}

