namespace z6il8UJDuUg5UuMFniN
{
    using AArxQqJQnH8NlhHfLTi;
    using FastReport;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class myZkrMJuwQDuJN1oD0q
    {
        private hcMVmmJBpyXeaqwvuhv Go6I1GQNx0r;
        private string YVLI1382ssl;
        private bool RmZI1WeMUEh;
        private bool pI7I1eLkNPy;
        public int Bg6I1bA9IhY;
        public int UIUI1wOTAVF;
        public int lGQI1hsK0Bo;
        public CharacterRange[] eL3I1FbRaoP;
        public bool GegI1DKdvDL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public myZkrMJuwQDuJN1oD0q(hcMVmmJBpyXeaqwvuhv  )
        {
            this.Go6I1GQNx0r =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool ByOI1EroqdG(string  , bool  , bool  )
        {
            this.YVLI1382ssl =  ;
            this.RmZI1WeMUEh =  ;
            this.pI7I1eLkNPy =  ;
            this.Bg6I1bA9IhY = this.Go6I1GQNx0r.LHxI1leobLy();
            this.lGQI1hsK0Bo = -1;
            return this.fsSI19iam2G();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool fsSI19iam2G()
        {
            this.GegI1DKdvDL = true;
            while (this.Bg6I1bA9IhY <= this.Go6I1GQNx0r.uKkI15hY6S6())
            {
                ReportPage page = this.Go6I1GQNx0r.tQDI1YSqcOq().GetPage(this.Bg6I1bA9IhY - 1);
                ObjectCollection allObjects = page.AllObjects;
                while (true)
                {
                    if (this.UIUI1wOTAVF >= allObjects.Count)
                    {
                        this.UIUI1wOTAVF = 0;
                        this.Bg6I1bA9IhY++;
                        break;
                    }
                    ISearchable searchable = allObjects[this.UIUI1wOTAVF] as ISearchable;
                    if (searchable != null)
                    {
                        this.eL3I1FbRaoP = searchable.SearchText(this.YVLI1382ssl, this.RmZI1WeMUEh, this.pI7I1eLkNPy);
                        if (this.eL3I1FbRaoP != null)
                        {
                            this.lGQI1hsK0Bo++;
                            if (this.lGQI1hsK0Bo < this.eL3I1FbRaoP.Length)
                            {
                                this.Go6I1GQNx0r.XbcI4CcFJ4e(this.Bg6I1bA9IhY, (searchable as ComponentBase).AbsBounds.Location);
                                this.Go6I1GQNx0r.Lv0I49XnZ0D();
                                return true;
                            }
                        }
                    }
                    this.lGQI1hsK0Bo = -1;
                    this.UIUI1wOTAVF++;
                }
            }
            this.Bg6I1bA9IhY = 1;
            this.GegI1DKdvDL = false;
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool NiAI1UqxvUC(string  , bool  , bool  )
        {
            this.YVLI1382ssl =  ;
            this.RmZI1WeMUEh =  ;
            this.pI7I1eLkNPy =  ;
            return this.fsSI19iam2G();
        }
    }
}

