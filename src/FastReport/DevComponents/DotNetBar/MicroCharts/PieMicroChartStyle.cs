namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    [DesignTimeVisible(false), TypeConverter(typeof(ExpandableObjectConverter)), ToolboxItem(false)]
    public class PieMicroChartStyle
    {
        private List<Color> _SliceColors = new List<Color>();
        private EventHandler StyleChanged;
        private Color _SliceOutlineColor = ColorScheme.GetColor(0xe2e4e7);

        public event EventHandler StyleChanged
        {
            add
            {
                EventHandler styleChanged = this.StyleChanged;
                while (true)
                {
                    EventHandler comparand = styleChanged;
                    EventHandler handler3 = comparand + value;
                    styleChanged = Interlocked.CompareExchange<EventHandler>(ref this.StyleChanged, handler3, comparand);
                    if (ReferenceEquals(styleChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler styleChanged = this.StyleChanged;
                while (true)
                {
                    EventHandler comparand = styleChanged;
                    EventHandler handler3 = comparand - value;
                    styleChanged = Interlocked.CompareExchange<EventHandler>(ref this.StyleChanged, handler3, comparand);
                    if (ReferenceEquals(styleChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public PieMicroChartStyle()
        {
            Color[] collection = new Color[0x34];
            collection[0] = ColorScheme.GetColor(0xc00000);
            collection[1] = ColorScheme.GetColor(0xff0000);
            collection[2] = ColorScheme.GetColor(0xffc000);
            collection[3] = ColorScheme.GetColor(0xffff00);
            collection[4] = ColorScheme.GetColor(0x92d050);
            collection[5] = ColorScheme.GetColor(0xb050);
            collection[6] = ColorScheme.GetColor(0xb0f0);
            collection[7] = ColorScheme.GetColor(0x70c0);
            collection[8] = ColorScheme.GetColor(0x2060);
            collection[9] = ColorScheme.GetColor(0x7030a0);
            collection[10] = ColorScheme.GetColor(0xeeece1);
            collection[11] = ColorScheme.GetColor(0x1f497d);
            collection[12] = ColorScheme.GetColor(0x4f81bd);
            collection[13] = ColorScheme.GetColor(0xc0504d);
            collection[14] = ColorScheme.GetColor(0x9bbb59);
            collection[15] = ColorScheme.GetColor(0x8064a2);
            collection[0x10] = ColorScheme.GetColor(0x4bacc6);
            collection[0x11] = ColorScheme.GetColor(0xf79646);
            collection[0x12] = ColorScheme.GetColor(0xf2f2f2);
            collection[0x13] = ColorScheme.GetColor(0xddd9c3);
            collection[20] = ColorScheme.GetColor(0xc6d9f0);
            collection[0x15] = ColorScheme.GetColor(0xf2dcdb);
            collection[0x16] = ColorScheme.GetColor(0xebf1dd);
            collection[0x17] = ColorScheme.GetColor(0xe5e0ec);
            collection[0x18] = ColorScheme.GetColor(0xdbeef3);
            collection[0x19] = ColorScheme.GetColor(0xfdeada);
            collection[0x1a] = ColorScheme.GetColor(0xd8d8d8);
            collection[0x1b] = ColorScheme.GetColor(0xc4bd97);
            collection[0x1c] = ColorScheme.GetColor(0x8db3e2);
            collection[0x1d] = ColorScheme.GetColor(0xe5b9b7);
            collection[30] = ColorScheme.GetColor(0xd7e3bc);
            collection[0x1f] = ColorScheme.GetColor(0xccc1d9);
            collection[0x20] = ColorScheme.GetColor(0xb7dde8);
            collection[0x21] = ColorScheme.GetColor(0xfbd5b5);
            collection[0x22] = ColorScheme.GetColor(0xbfbfbf);
            collection[0x23] = ColorScheme.GetColor(0x938953);
            collection[0x24] = ColorScheme.GetColor(0x548dd4);
            collection[0x25] = ColorScheme.GetColor(0x95b3d7);
            collection[0x26] = ColorScheme.GetColor(0xd99694);
            collection[0x27] = ColorScheme.GetColor(0xc3d69b);
            collection[40] = ColorScheme.GetColor(0xb2a1c7);
            collection[0x29] = ColorScheme.GetColor(0x92cddc);
            collection[0x2a] = ColorScheme.GetColor(0xfac08f);
            collection[0x2b] = ColorScheme.GetColor(0xa5a5a5);
            collection[0x2c] = ColorScheme.GetColor(0x494429);
            collection[0x2d] = ColorScheme.GetColor(0x17365d);
            collection[0x2e] = ColorScheme.GetColor(0x366092);
            collection[0x2f] = ColorScheme.GetColor(0x953734);
            collection[0x30] = ColorScheme.GetColor(0x76923c);
            collection[0x31] = ColorScheme.GetColor(0x5f497a);
            collection[50] = ColorScheme.GetColor(0x31859b);
            collection[0x33] = ColorScheme.GetColor(0xe36c09);
            this._SliceColors.AddRange(collection);
        }

        private void OnStyleChanged()
        {
            this.OnStyleChanged(EventArgs.Empty);
        }

        protected virtual void OnStyleChanged(EventArgs e)
        {
            EventHandler styleChanged = this.StyleChanged;
            if (styleChanged != null)
            {
                styleChanged(this, e);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSliceOutlineColor()
        {
            this.SliceOutlineColor = ColorScheme.GetColor(0xe2e4e7);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSliceOutlineColor() => 
            this._SliceOutlineColor != ColorScheme.GetColor(0xe2e4e7);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Color> SliceColors =>
            this._SliceColors;

        [Description("Indicates color of slice outline."), Category("Appearance")]
        public Color SliceOutlineColor
        {
            get => 
                this._SliceOutlineColor;
            set
            {
                this._SliceOutlineColor = value;
                this.OnStyleChanged();
            }
        }
    }
}

