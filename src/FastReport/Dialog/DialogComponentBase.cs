namespace FastReport.Dialog
{
    using FastReport;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public abstract class DialogComponentBase : ComponentBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public DialogComponentBase()
        {
            if (base.BaseName.EndsWith("Component"))
            {
                base.BaseName = base.ClassName.Remove(base.ClassName.IndexOf("Component"));
            }
            if (base.BaseName.EndsWith("Control"))
            {
                base.BaseName = base.ClassName.Remove(base.ClassName.IndexOf("Control"));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.BaseAssign(source);
        }

        [Category("Layout")]
        public Point Location
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                new Point((int) this.Left, (int) this.Top);
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Left = value.X;
                this.Top = value.Y;
            }
        }

        [Category("Layout")]
        public System.Drawing.Size Size
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                new System.Drawing.Size((int) this.Width, (int) this.Height);
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Width = value.Width;
                this.Height = value.Height;
            }
        }

        [Browsable(false)]
        public override float Left
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Left;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Left = value;
        }

        [Browsable(false)]
        public override float Top
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Top;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Top = value;
        }

        [Browsable(false)]
        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Width = value;
        }

        [Browsable(false)]
        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Height = value;
        }
    }
}

