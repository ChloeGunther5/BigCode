namespace FastReport
{
    using FastReport.Design;
    using QOImPG2qJOUuAZbmB0;
    using rkuhiI0EPKMCFW416FR;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using U2Us3faFSM1Q21s8Ouf;

    public class SelectedReportComponents
    {
        private List<ReportComponentBase> Ve6w3xCpyn;
        private Designer qe5wWYfRiD;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SelectedReportComponents(Designer designer)
        {
            this.qe5wWYfRiD = designer;
            this.Ve6w3xCpyn = new List<ReportComponentBase>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void GhDwUwGI5N()
        {
            this.Ve6w3xCpyn.Clear();
            if (this.qe5wWYfRiD.SelectedObjects != null)
            {
                foreach (Base base2 in this.qe5wWYfRiD.SelectedObjects)
                {
                    if (base2 is ReportComponentBase)
                    {
                        this.Ve6w3xCpyn.Add(base2 as ReportComponentBase);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeBorderEditor()
        {
            using (DqhDBLftZcAcrBtYfp yfp = new DqhDBLftZcAcrBtYfp())
            {
                yfp.Border = this.First.Border.Clone();
                if (yfp.ShowDialog() == DialogResult.OK)
                {
                    this.SetBorder(yfp.Border);
                    return true;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeFillEditor()
        {
            using (z7A8E2aao4X1kZcjLSv sv = new z7A8E2aao4X1kZcjLSv())
            {
                sv.Fill = this.First.Fill.Clone();
                if (sv.ShowDialog() == DialogResult.OK)
                {
                    this.SetFill(sv.Fill);
                    return true;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeHyperlinkEditor()
        {
            using (eBQQGC0ZG0kPvFkl40W fklw = new eBQQGC0ZG0kPvFkl40W())
            {
                fklw.anU26vAY5Zm(this.First);
                if (fklw.ShowDialog() == DialogResult.OK)
                {
                    this.SetHyperlink(fklw.uEh26L9KMbf(), fklw.ModifyAppearance, true);
                    return true;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool OwCwEIhH5A(ReportComponentBase  ) => 
            ! .HasRestriction(Restrictions.DontModify);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<ReportComponentBase> PQ3w99vboS() => 
            this.Ve6w3xCpyn.FindAll(new Predicate<ReportComponentBase>(this.OwCwEIhH5A));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetBorder(Border border)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.Border = border.Clone();
            }
            this.qe5wWYfRiD.Agl277TEhOC().UffIiYEtj4d = border.Clone();
            this.qe5wWYfRiD.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetCanGrow(bool value)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.CanGrow = value;
            }
            this.qe5wWYfRiD.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetCanShrink(bool value)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.CanShrink = value;
            }
            this.qe5wWYfRiD.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetColor(Color color)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.Fill = new SolidFill(color);
            }
            this.qe5wWYfRiD.Agl277TEhOC().TYEIiAdjAtC = new SolidFill(color);
            this.qe5wWYfRiD.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetFill(FillBase fill)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.Fill = fill.Clone();
            }
            this.qe5wWYfRiD.Agl277TEhOC().TYEIiAdjAtC = fill.Clone();
            this.qe5wWYfRiD.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetGrowToBottom(bool value)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.GrowToBottom = value;
            }
            this.qe5wWYfRiD.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetHyperlink(Hyperlink hyperlink, bool modifyAppearance, bool setModified)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.Hyperlink.Assign(hyperlink);
                if (modifyAppearance)
                {
                    base2.Cursor = Cursors.Hand;
                    if (base2 is TextObject)
                    {
                        (base2 as TextObject).TextFill = new SolidFill(Color.Blue);
                        (base2 as TextObject).Font = new Font((base2 as TextObject).Font, (base2 as TextObject).Font.Style | FontStyle.Underline);
                    }
                }
            }
            if (setModified)
            {
                this.qe5wWYfRiD.SetModified();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetLineColor(Color color)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.Border.Color = color;
            }
            this.qe5wWYfRiD.Agl277TEhOC().UffIiYEtj4d.Color = color;
            this.qe5wWYfRiD.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetLineStyle(LineStyle style)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.Border.Style = style;
            }
            this.qe5wWYfRiD.Agl277TEhOC().UffIiYEtj4d.Style = style;
            this.qe5wWYfRiD.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetStyle(string style)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.Style = style;
            }
            this.qe5wWYfRiD.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetWidth(float width)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                base2.Border.Width = width;
            }
            this.qe5wWYfRiD.Agl277TEhOC().UffIiYEtj4d.Width = width;
            this.qe5wWYfRiD.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ToggleLine(BorderLines line, bool toggle)
        {
            foreach (ReportComponentBase base2 in this.PQ3w99vboS())
            {
                if (toggle)
                {
                    Border border1 = base2.Border;
                    border1.Lines |= line;
                    continue;
                }
                Border border = base2.Border;
                border.Lines &= ~line;
            }
            this.qe5wWYfRiD.Agl277TEhOC().UffIiYEtj4d.Lines = this.First.Border.Lines;
            this.qe5wWYfRiD.SetModified();
        }

        public ReportComponentBase First =>
            (this.Ve6w3xCpyn.Count > 0) ? this.Ve6w3xCpyn[0] : null;

        public int Count =>
            this.Ve6w3xCpyn.Count;

        public bool Enabled =>
            (this.Count > 1) || ((this.Count == 1) && !this.First.HasRestriction(Restrictions.DontModify));

        public bool SimpleBorder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                bool flag;
                using (List<ReportComponentBase>.Enumerator enumerator = this.Ve6w3xCpyn.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            ReportComponentBase current = enumerator.Current;
                            if (current.FlagSimpleBorder)
                            {
                                continue;
                            }
                            flag = false;
                        }
                        else
                        {
                            return true;
                        }
                        break;
                    }
                }
                return flag;
            }
        }

        public bool BorderEnabled
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                bool flag;
                using (List<ReportComponentBase>.Enumerator enumerator = this.Ve6w3xCpyn.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            ReportComponentBase current = enumerator.Current;
                            if (!current.FlagUseBorder)
                            {
                                continue;
                            }
                            flag = true;
                        }
                        else
                        {
                            return false;
                        }
                        break;
                    }
                }
                return flag;
            }
        }

        public bool FillEnabled
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                bool flag;
                using (List<ReportComponentBase>.Enumerator enumerator = this.Ve6w3xCpyn.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            ReportComponentBase current = enumerator.Current;
                            if (!current.FlagUseFill)
                            {
                                continue;
                            }
                            flag = true;
                        }
                        else
                        {
                            return false;
                        }
                        break;
                    }
                }
                return flag;
            }
        }
    }
}

