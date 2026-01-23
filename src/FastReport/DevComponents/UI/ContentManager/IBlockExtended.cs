namespace FastReport.DevComponents.UI.ContentManager
{
    using System;

    public interface IBlockExtended : IBlock
    {
        bool IsBlockElement { get; }

        bool IsNewLineAfterElement { get; }

        bool CanStartNewLine { get; }

        bool IsBlockContainer { get; }
    }
}

