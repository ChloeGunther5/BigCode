namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    internal class ButtonItemPainterHelper
    {
        public static Color GetTextColor(ButtonItem button, ItemPaintArgs pa)
        {
            Color controlText = SystemColors.ControlText;
            return (ButtonItemPainter.IsItemEnabled(button, pa) ? ((!button.IsMouseDown || pa.Colors.ItemPressedText.IsEmpty) ? (!button.IsMouseOver ? ((!button.Expanded || pa.Colors.ItemExpandedText.IsEmpty) ? ((!button.Checked || pa.Colors.ItemCheckedText.IsEmpty) ? (button.ForeColor.IsEmpty ? ((!button.IsThemed || (!button.IsOnMenuBar || !(pa.Colors.ItemText == SystemColors.ControlText))) ? pa.Colors.ItemText : SystemColors.MenuText) : button.ForeColor) : pa.Colors.ItemCheckedText) : pa.Colors.ItemExpandedText) : (button.HotForeColor.IsEmpty ? pa.Colors.ItemHotText : button.HotForeColor)) : pa.Colors.ItemPressedText) : (pa.Colors.ItemDisabledText.IsEmpty ? SystemColors.ControlDark : pa.Colors.ItemDisabledText));
        }
    }
}

