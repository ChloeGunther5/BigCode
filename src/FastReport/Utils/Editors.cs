namespace FastReport.Utils
{
    using FastReport;
    using fcAx2xAy01oXJtB8NEw;
    using QOImPG2qJOUuAZbmB0;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using U2Us3faFSM1Q21s8Ouf;

    public static class Editors
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Border EditBorder(Border border)
        {
            using (DqhDBLftZcAcrBtYfp yfp = new DqhDBLftZcAcrBtYfp())
            {
                yfp.Border = border.Clone();
                if (yfp.ShowDialog() == DialogResult.OK)
                {
                    return yfp.Border;
                }
            }
            return border;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string EditExpression(Report report, string expression)
        {
            using (ptu9wPAGbGpydxtnDOJ ndoj = new ptu9wPAGbGpydxtnDOJ(report))
            {
                ndoj.BCt23EPk9ak(expression);
                if (ndoj.ShowDialog() == DialogResult.OK)
                {
                    return ndoj.TAZ23jiYV3Z();
                }
            }
            return expression;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static FillBase EditFill(FillBase fill)
        {
            using (z7A8E2aao4X1kZcjLSv sv = new z7A8E2aao4X1kZcjLSv())
            {
                sv.Fill = fill.Clone();
                if (sv.ShowDialog() == DialogResult.OK)
                {
                    return sv.Fill;
                }
            }
            return fill;
        }
    }
}

