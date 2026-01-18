namespace FastReport.Utils
{
    using fYbSSRWWU8i5kddnrfJ;
    using ml27g4WJoxAZ25PusbB;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;

    public class XmlDocument : IDisposable
    {
        private bool yX7IftFtEuB;
        private XmlItem nAgIfRGgIgI = new XmlItem();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Clear()
        {
            this.nAgIfRGgIgI.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.nAgIfRGgIgI.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(Stream stream)
        {
            Pkd9g4WFCQ97BjR0nJa ja = new Pkd9g4WFCQ97BjR0nJa(stream);
            this.nAgIfRGgIgI.Clear();
            ja.x1iIfGcj6qK(this.nAgIfRGgIgI);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(string fileName)
        {
            FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
            this.Load(stream);
            stream.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(Stream stream)
        {
            Nib7C4WRde7cnkTGhFR hfr = new Nib7C4WRde7cnkTGhFR(stream);
            hfr.eAhIfmUIvbh(this.yX7IftFtEuB);
            hfr.rhmIfKheDHs(this.nAgIfRGgIgI);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(string fileName)
        {
            FileStream stream = new FileStream(fileName, FileMode.Create);
            this.Save(stream);
            stream.Close();
        }

        public bool AutoIndent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.yX7IftFtEuB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.yX7IftFtEuB = value;
        }

        public XmlItem Root =>
            this.nAgIfRGgIgI;
    }
}

