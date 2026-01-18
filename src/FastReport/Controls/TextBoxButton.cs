namespace FastReport.Controls
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class TextBoxButton : UserControl
    {
        private TextBox QPsIz8oeXBE = new TextBox();
        private Button KSPIz5V8mhh;
        private int UkBIznYweVY;
        private EventHandler LkJIzXabubg;
        private EventHandler UXuIzMWiMC7;

        public event EventHandler ButtonClick
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.UXuIzMWiMC7;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.UXuIzMWiMC7, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.UXuIzMWiMC7;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.UXuIzMWiMC7, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler TextBoxChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler lkJIzXabubg = this.LkJIzXabubg;
                while (true)
                {
                    EventHandler comparand = lkJIzXabubg;
                    EventHandler handler3 = comparand + value;
                    lkJIzXabubg = Interlocked.CompareExchange<EventHandler>(ref this.LkJIzXabubg, handler3, comparand);
                    if (ReferenceEquals(lkJIzXabubg, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler lkJIzXabubg = this.LkJIzXabubg;
                while (true)
                {
                    EventHandler comparand = lkJIzXabubg;
                    EventHandler handler3 = comparand - value;
                    lkJIzXabubg = Interlocked.CompareExchange<EventHandler>(ref this.LkJIzXabubg, handler3, comparand);
                    if (ReferenceEquals(lkJIzXabubg, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TextBoxButton()
        {
            this.QPsIz8oeXBE.BorderStyle = BorderStyle.None;
            this.UkBIznYweVY = this.QPsIz8oeXBE.Height;
            this.QPsIz8oeXBE.TextChanged += new EventHandler(this.AlaIzApEvfE);
            base.Controls.Add(this.QPsIz8oeXBE);
            this.KSPIz5V8mhh = new Button();
            this.KSPIz5V8mhh.FlatStyle = FlatStyle.Flat;
            this.KSPIz5V8mhh.FlatAppearance.BorderSize = 0;
            this.KSPIz5V8mhh.Click += new EventHandler(this.iNcIzlUZWRL);
            base.Controls.Add(this.KSPIz5V8mhh);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            this.OnResize(EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AlaIzApEvfE(object  , EventArgs  )
        {
            if (this.LkJIzXabubg != null)
            {
                this.LkJIzXabubg(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iNcIzlUZWRL(object  , EventArgs  )
        {
            if (this.UXuIzMWiMC7 != null)
            {
                this.UXuIzMWiMC7(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ncTIzk7I1UV()
        {
            if (this.QPsIz8oeXBE != null)
            {
                this.QPsIz8oeXBE.Location = new Point(3, 3);
                this.QPsIz8oeXBE.Width = (base.Width - base.Height) - 5;
            }
            if (this.KSPIz5V8mhh != null)
            {
                this.KSPIz5V8mhh.Location = new Point((base.Width - base.Height) + 1, 1);
                this.KSPIz5V8mhh.Size = new Size(base.Height - 2, base.Height - 2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            this.ncTIzk7I1UV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.FillRectangle(base.Enabled ? SystemBrushes.Window : SystemBrushes.Control, this.DisplayRectangle);
            if (base.Enabled)
            {
                ControlPaint.DrawVisualStyleBorder(graphics, new Rectangle(0, 0, base.Width - 1, base.Height - 1));
            }
            else
            {
                graphics.DrawRectangle(SystemPens.InactiveBorder, new Rectangle(0, 0, base.Width - 1, base.Height - 1));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            height = this.UkBIznYweVY + 1;
            base.SetBoundsCore(x, y, width, height, specified);
            this.ncTIzk7I1UV();
        }

        public override string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.QPsIz8oeXBE.Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.QPsIz8oeXBE.Text = value;
        }

        public System.Drawing.Image Image
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KSPIz5V8mhh.Image;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KSPIz5V8mhh.Image = value;
        }
    }
}

