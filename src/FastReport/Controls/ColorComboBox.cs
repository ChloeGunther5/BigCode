namespace FastReport.Controls
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class ColorComboBox : UserControl
    {
        private ComboBox OZAItUbkjLY = new ComboBox();
        private ColorDropDown EawIt9bVvXB = new ColorDropDown();
        private bool mQ0ItGL19Rn;
        private EventHandler uHBIt34OLEc;

        public event EventHandler ColorSelected
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.uHBIt34OLEc;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.uHBIt34OLEc, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.uHBIt34OLEc;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.uHBIt34OLEc, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ColorComboBox()
        {
            this.EawIt9bVvXB.ColorSelected += new EventHandler(this.nJEItE8dJ6Q);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nJEItE8dJ6Q(object  , EventArgs  )
        {
            this.Refresh();
            if (this.uHBIt34OLEc != null)
            {
                this.uHBIt34OLEc(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseUp(MouseEventArgs e)
        {
            this.EawIt9bVvXB.Show(this, new Point(0, base.Height));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics dc = e.Graphics;
            using (Bitmap bitmap = new Bitmap(base.Width, base.Height))
            {
                using (Graphics graphics2 = Graphics.FromImage(bitmap))
                {
                    graphics2.FillRectangle(SystemBrushes.Control, 0, 0, base.Width, base.Height);
                }
                this.OZAItUbkjLY.Enabled = base.Enabled;
                this.OZAItUbkjLY.DrawToBitmap(bitmap, new Rectangle(0, 0, base.Width, base.Height));
                dc.DrawImage(bitmap, 0, 0);
                using (Brush brush = new SolidBrush(this.Color))
                {
                    Rectangle rect = new Rectangle(4, 4, 0x18, base.Height - 9);
                    if (base.Enabled)
                    {
                        dc.FillRectangle(brush, rect);
                    }
                    dc.DrawRectangle(SystemPens.ControlDark, rect);
                    if (this.ShowColorName)
                    {
                        TextRenderer.DrawText(dc, Converter.ToString(this.Color), this.Font, new Point(rect.Right + 8, rect.Top), SystemColors.ControlText);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            height = this.OZAItUbkjLY.Height;
            base.SetBoundsCore(x, y, width, height, specified);
            this.OZAItUbkjLY.Width = base.Width;
        }

        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EawIt9bVvXB.Color;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.EawIt9bVvXB.Color = value;
                this.Refresh();
            }
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool ShowColorName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mQ0ItGL19Rn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.mQ0ItGL19Rn = value;
                this.Refresh();
            }
        }
    }
}

