namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public interface ICommand
    {
        event EventHandler Executed;

        event CancelEventHandler PreviewExecuted;

        void CommandSourceRegistered(ICommandSource source);
        void CommandSourceUnregistered(ICommandSource source);
        void Execute();
        void Execute(ICommandSource commandSource);
        void SetValue(string propertyName, object value);

        string Text { get; set; }

        bool Checked { get; set; }

        bool Visible { get; set; }

        System.Drawing.Image Image { get; set; }

        System.Drawing.Image ImageSmall { get; set; }

        bool Enabled { get; set; }
    }
}

