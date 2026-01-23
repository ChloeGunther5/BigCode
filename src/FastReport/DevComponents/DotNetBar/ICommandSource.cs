namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public interface ICommandSource
    {
        ICommand Command { get; set; }

        object CommandParameter { get; set; }
    }
}

