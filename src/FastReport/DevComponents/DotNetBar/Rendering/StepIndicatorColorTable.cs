namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Drawing;

    public class StepIndicatorColorTable
    {
        public Color BackgroundColor;
        public Color IndicatorColor;

        public StepIndicatorColorTable()
        {
            this.BackgroundColor = Color.Empty;
            this.IndicatorColor = Color.Empty;
        }

        public StepIndicatorColorTable(Color backgroundColor, Color indicatorColor)
        {
            this.BackgroundColor = Color.Empty;
            this.IndicatorColor = Color.Empty;
            this.BackgroundColor = backgroundColor;
            this.IndicatorColor = indicatorColor;
        }
    }
}

