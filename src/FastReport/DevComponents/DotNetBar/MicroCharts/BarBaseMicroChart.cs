namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.Drawing;

    internal abstract class BarBaseMicroChart : MicroChartBase
    {
        internal static readonly int HotPointOffset = 4;
        private BarMicroChartStyle _Style;

        protected BarBaseMicroChart()
        {
        }

        protected virtual Rectangle GetHotPointBounds(Rectangle barBounds, bool isPositiveValue)
        {
            Rectangle empty = Rectangle.Empty;
            if (isPositiveValue)
            {
                empty = new Rectangle(barBounds.X + ((barBounds.Width - (HotPointOffset * 2)) / 2), barBounds.Y - HotPointOffset, HotPointOffset * 2, HotPointOffset * 2);
            }
            else
            {
                empty = new Rectangle(barBounds.X + ((barBounds.Width - (HotPointOffset * 2)) / 2), barBounds.Bottom - HotPointOffset, HotPointOffset * 2, HotPointOffset * 2);
            }
            return empty;
        }

        public virtual BarMicroChartStyle Style
        {
            get => 
                this._Style;
            set => 
                this._Style = value;
        }
    }
}

