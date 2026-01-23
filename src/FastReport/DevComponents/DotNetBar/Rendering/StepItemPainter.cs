namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal class StepItemPainter : IOffice2007Painter
    {
        private Office2007ColorTable _ColorTable;

        public virtual void Paint(StepItemRendererEventArgs e)
        {
        }

        public Office2007ColorTable ColorTable
        {
            get => 
                this._ColorTable;
            set => 
                this._ColorTable = value;
        }
    }
}

