namespace FastReport
{
    using FastReport.Design;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class SelectedComponents
    {
        private List<ComponentBase> miy1SQgJkY;
        private Designer Wc117PEAXT;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SelectedComponents(Designer designer)
        {
            this.Wc117PEAXT = designer;
            this.miy1SQgJkY = new List<ComponentBase>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AlignBottom()
        {
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                base2.Top = this.First.Bottom - base2.Height;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AlignCenter()
        {
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                base2.Left = this.First.Left + ((this.First.Width - base2.Width) / 2f);
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AlignLeft()
        {
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                base2.Left = this.First.Left;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AlignMiddle()
        {
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                base2.Top = this.First.Top + ((this.First.Height - base2.Height) / 2f);
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AlignRight()
        {
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                base2.Left = this.First.Right - base2.Width;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AlignToGrid()
        {
            SizeF snapSize = this.First.Page.SnapSize;
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                base2.Left = ((int) Math.Round((double) (base2.Left / snapSize.Width))) * snapSize.Width;
                base2.Top = ((int) Math.Round((double) (base2.Top / snapSize.Height))) * snapSize.Height;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AlignTop()
        {
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                base2.Top = this.First.Top;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CenterHorizontally()
        {
            if (this.First.Parent is ComponentBase)
            {
                float left = 100000f;
                float right = -100000f;
                foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
                {
                    if (base2.Left < left)
                    {
                        left = base2.Left;
                    }
                    if (base2.Right > right)
                    {
                        right = base2.Right;
                    }
                }
                float num4 = ((this.First.Parent as ComponentBase).ClientSize.Width - (right - left)) / 2f;
                foreach (ComponentBase base3 in this.Qfq1n6c0Bt())
                {
                    base3.Left += num4 - left;
                }
                this.Wc117PEAXT.SetModified();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CenterVertically()
        {
            if (this.First.Parent is ComponentBase)
            {
                float top = 100000f;
                float bottom = -100000f;
                foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
                {
                    if (base2.Top < top)
                    {
                        top = base2.Top;
                    }
                    if (base2.Bottom > bottom)
                    {
                        bottom = base2.Bottom;
                    }
                }
                float num4 = ((this.First.Parent as ComponentBase).ClientSize.Height - (bottom - top)) / 2f;
                foreach (ComponentBase base3 in this.Qfq1n6c0Bt())
                {
                    base3.Top += num4 - top;
                }
                this.Wc117PEAXT.SetModified();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<ComponentBase> cot1MbH8K2() => 
            this.miy1SQgJkY.FindAll(new Predicate<ComponentBase>(this.z5P18eq598));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DecreaseHorizontalSpacing()
        {
            List<nribYWxMigAaRC1hclc> list = new List<nribYWxMigAaRC1hclc>();
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                list.Add(new nribYWxMigAaRC1hclc(base2.Left, base2));
            }
            list.Sort();
            SizeF snapSize = this.First.Page.SnapSize;
            for (int i = 1; i < list.Count; i++)
            {
                list[i].WF41138Tq9.Left -= snapSize.Width * i;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DecreaseVerticalSpacing()
        {
            List<nribYWxMigAaRC1hclc> list = new List<nribYWxMigAaRC1hclc>();
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                list.Add(new nribYWxMigAaRC1hclc(base2.Top, base2));
            }
            list.Sort();
            SizeF snapSize = this.First.Page.SnapSize;
            for (int i = 1; i < list.Count; i++)
            {
                list[i].WF41138Tq9.Top -= snapSize.Height * i;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool EuN1kAwOj3(ComponentBase  ) => 
             .HasFlag(Flags.CanMove) && ! .HasRestriction(Restrictions.DontMove);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void IncreaseHorizontalSpacing()
        {
            List<nribYWxMigAaRC1hclc> list = new List<nribYWxMigAaRC1hclc>();
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                list.Add(new nribYWxMigAaRC1hclc(base2.Left, base2));
            }
            list.Sort();
            SizeF snapSize = this.First.Page.SnapSize;
            for (int i = 1; i < list.Count; i++)
            {
                list[i].WF41138Tq9.Left += snapSize.Width * i;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void IncreaseVerticalSpacing()
        {
            List<nribYWxMigAaRC1hclc> list = new List<nribYWxMigAaRC1hclc>();
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                list.Add(new nribYWxMigAaRC1hclc(base2.Top, base2));
            }
            list.Sort();
            SizeF snapSize = this.First.Page.SnapSize;
            for (int i = 1; i < list.Count; i++)
            {
                list[i].WF41138Tq9.Top += snapSize.Height * i;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<ComponentBase> Qfq1n6c0Bt() => 
            this.miy1SQgJkY.FindAll(new Predicate<ComponentBase>(this.EuN1kAwOj3));

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void qmx1527MFA()
        {
            this.miy1SQgJkY.Clear();
            if (this.Wc117PEAXT.SelectedObjects != null)
            {
                foreach (Base base2 in this.Wc117PEAXT.SelectedObjects)
                {
                    if (base2 is ComponentBase)
                    {
                        this.miy1SQgJkY.Add(base2 as ComponentBase);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveHorizontalSpacing()
        {
            List<nribYWxMigAaRC1hclc> list = new List<nribYWxMigAaRC1hclc>();
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                list.Add(new nribYWxMigAaRC1hclc(base2.Left, base2));
            }
            list.Sort();
            for (int i = 1; i < list.Count; i++)
            {
                list[i].WF41138Tq9.Left = list[i - 1].WF41138Tq9.Right;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveVerticalSpacing()
        {
            List<nribYWxMigAaRC1hclc> list = new List<nribYWxMigAaRC1hclc>();
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                list.Add(new nribYWxMigAaRC1hclc(base2.Left, base2));
            }
            list.Sort();
            for (int i = 1; i < list.Count; i++)
            {
                list[i].WF41138Tq9.Top = list[i - 1].WF41138Tq9.Bottom;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SameHeight()
        {
            foreach (ComponentBase base2 in this.cot1MbH8K2())
            {
                base2.Height = this.First.Height;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SameSize()
        {
            foreach (ComponentBase base2 in this.cot1MbH8K2())
            {
                base2.Width = this.First.Width;
                base2.Height = this.First.Height;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SameWidth()
        {
            foreach (ComponentBase base2 in this.cot1MbH8K2())
            {
                base2.Width = this.First.Width;
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SizeToGrid()
        {
            SizeF snapSize = this.First.Page.SnapSize;
            foreach (ComponentBase base2 in this.miy1SQgJkY)
            {
                if (base2.HasFlag(Flags.CanMove) && !base2.HasRestriction(Restrictions.DontMove))
                {
                    base2.Left = ((int) Math.Round((double) (base2.Left / snapSize.Width))) * snapSize.Width;
                    base2.Top = ((int) Math.Round((double) (base2.Top / snapSize.Height))) * snapSize.Height;
                }
                if (base2.HasFlag(Flags.CanResize) && !base2.HasRestriction(Restrictions.DontResize))
                {
                    base2.Width = ((int) Math.Round((double) (base2.Width / snapSize.Width))) * snapSize.Width;
                    base2.Height = ((int) Math.Round((double) (base2.Height / snapSize.Height))) * snapSize.Height;
                }
            }
            this.Wc117PEAXT.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SpaceHorizontally()
        {
            List<nribYWxMigAaRC1hclc> list = new List<nribYWxMigAaRC1hclc>();
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                list.Add(new nribYWxMigAaRC1hclc(base2.Left, base2));
            }
            list.Sort();
            if (list.Count >= 3)
            {
                float num = list[list.Count - 1].WF41138Tq9.Left - list[0].WF41138Tq9.Right;
                float num2 = 0f;
                for (int i = 1; i < (list.Count - 1); i++)
                {
                    num2 += list[i].WF41138Tq9.Width;
                }
                float num4 = (num2 < num) ? ((num - num2) / ((float) (list.Count - 1))) : 0f;
                float num5 = (num4 > 0f) ? ((float) (list.Count - 1)) : ((float) list.Count);
                for (int j = 1; j < num5; j++)
                {
                    list[j].WF41138Tq9.Left = list[j - 1].WF41138Tq9.Right + num4;
                }
                this.Wc117PEAXT.SetModified();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SpaceVertically()
        {
            List<nribYWxMigAaRC1hclc> list = new List<nribYWxMigAaRC1hclc>();
            foreach (ComponentBase base2 in this.Qfq1n6c0Bt())
            {
                list.Add(new nribYWxMigAaRC1hclc(base2.Top, base2));
            }
            list.Sort();
            if (list.Count >= 3)
            {
                float num = list[list.Count - 1].WF41138Tq9.Top - list[0].WF41138Tq9.Bottom;
                float num2 = 0f;
                for (int i = 1; i < (list.Count - 1); i++)
                {
                    num2 += list[i].WF41138Tq9.Height;
                }
                float num4 = (num2 < num) ? ((num - num2) / ((float) (list.Count - 1))) : 0f;
                float num5 = (num4 > 0f) ? ((float) (list.Count - 1)) : ((float) list.Count);
                for (int j = 1; j < num5; j++)
                {
                    list[j].WF41138Tq9.Top = list[j - 1].WF41138Tq9.Bottom + num4;
                }
                this.Wc117PEAXT.SetModified();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool z5P18eq598(ComponentBase  ) => 
             .HasFlag(Flags.CanResize) && ! .HasRestriction(Restrictions.DontResize);

        public ComponentBase First =>
            (this.miy1SQgJkY.Count > 0) ? this.miy1SQgJkY[0] : null;

        public int Count =>
            this.miy1SQgJkY.Count;

        private class nribYWxMigAaRC1hclc : IComparable
        {
            public float JvR14hvlXh;
            public ComponentBase WF41138Tq9;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public nribYWxMigAaRC1hclc(float  , ComponentBase  )
            {
                this.JvR14hvlXh =  ;
                this.WF41138Tq9 =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public int CompareTo(object  ) => 
                (this.JvR14hvlXh >= (  as SelectedComponents.nribYWxMigAaRC1hclc).JvR14hvlXh) ? ((this.JvR14hvlXh <= (  as SelectedComponents.nribYWxMigAaRC1hclc).JvR14hvlXh) ? 0 : 1) : -1;
        }
    }
}

