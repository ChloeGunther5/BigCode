namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public interface IKeyTipsControl
    {
        bool ProcessMnemonicEx(char charCode);

        bool ShowKeyTips { get; set; }

        string KeyTipsKeysStack { get; set; }
    }
}

