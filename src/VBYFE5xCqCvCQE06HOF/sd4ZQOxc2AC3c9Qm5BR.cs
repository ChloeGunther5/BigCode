namespace VBYFE5xCqCvCQE06HOF
{
    using CKM4QjaEgevI8H0plMT;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using TN3ctr3mcnV0YvVAEF;
    using zHcr4NGXbW9JAw9GWby;

    internal interface sd4ZQOxc2AC3c9Qm5BR
    {
        event WxOSOYaZNyUFcKHEKS7 OnAddTable;

        event EventHandler OnCancel;

        event EventHandler OnGenerateSQL;

        event EventHandler OnGetTableList;

        event EventHandler OnOk;

        event EventHandler OnRunSQL;

        void Close();
        void DesignQuery();
        WOokqCIeD8pLYsMyuq DoAddTable(XTWjO8GrnwrfoY6Xr3j  , Point  );
        void DoFillTableList(List<XTWjO8GrnwrfoY6Xr3j> cEPqTLxtia2lHFrLspl);
        void DoRefreshLinks();

        List<Link> Links { get; set; }

        List<Field> Fields { get; set; }

        List<Field> Groups { get; set; }

        string SQLText { get; set; }

        object DataSource { get; set; }
    }
}

