namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Drawing;

    public interface ISearchable
    {
        void DrawSearchHighlight(FRPaintEventArgs e, CharacterRange range);
        CharacterRange[] SearchText(string text, bool matchCase, bool wholeWord);
    }
}

