namespace ppCA47qJ92CWhPINVx
{
    using d6s1DrHbJD27dn2iZDF;
    using FastReport;
    using FastReport.Data;
    using FastReport.Design;
    using FastReport.Utils;
    using iIKuw8aQyPQUQw2v0tJ;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;

    internal class fMb0x0A2rKYtFkneI6 : IDisposable
    {
        private w33GJAHjonATNbX9poH OJ62aj2Ul9;
        private List<VW02bs0MhHSD5OMRsW> iay2meBUM6;
        private List<VW02bs0MhHSD5OMRsW> JDq209DwTq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public fMb0x0A2rKYtFkneI6(w33GJAHjonATNbX9poH  )
        {
            this.OJ62aj2Ul9 =  ;
            this.iay2meBUM6 = new List<VW02bs0MhHSD5OMRsW>();
            this.JDq209DwTq = new List<VW02bs0MhHSD5OMRsW>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aK12sIwjg6(Stream  )
        {
            ParameterCollection parameters = new ParameterCollection(null);
            parameters.Assign(this.Report.Parameters);
            this.Report.Clear();
            using (FRReader reader = new FRReader(this.Report))
            {
                 .Position = 0L;
                reader.st9SXc9m05(this.fCD23F0chS());
                reader.Load( );
                reader.Read(this.Report);
            }
            this.Report.Parameters.IaM23DBoiUP(parameters);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string[] aVH2qhLXi1()
        {
            string[] strArray = new string[this.Gb72whHGaq()];
            for (int i = 0; i < this.JDq209DwTq.Count; i++)
            {
                strArray[i] = this.JDq209DwTq[i].M642PfF9rW;
            }
            return strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int BKp2ejmCff() => 
            this.iay2meBUM6.Count;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void BOh2RNxaQI()
        {
            foreach (VW02bs0MhHSD5OMRsW sw in this.iay2meBUM6)
            {
                sw.Dispose();
            }
            this.iay2meBUM6.Clear();
            if (this.fCD23F0chS() != null)
            {
                this.fCD23F0chS().vNpI2g0gGAT();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.BOh2RNxaQI();
            this.pYp2CiC0xT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RP0G8DaBTa41UJ0lTb8 fCD23F0chS() => 
            this.OJ62aj2Ul9.tBI2VzutoTb();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Gb72whHGaq() => 
            this.JDq209DwTq.Count;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void kV72jnXZ6M(string  , string  )
        {
            VW02bs0MhHSD5OMRsW item = new VW02bs0MhHSD5OMRsW(this.PYM2tPOQ6I( ,  ));
            this.OEb2Txpjmk(item.hSq2Hvobdu);
            this.iay2meBUM6.Insert(0, item);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OEb2Txpjmk(Stream  )
        {
            using (FRWriter writer = new FRWriter())
            {
                writer.SerializeTo = SerializeTo.Undo;
                writer.slni64enf7(this.fCD23F0chS());
                writer.Write(this.Report);
                writer.Save( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void pxW2EKYnMt(int  )
        {
            if (  >= (this.iay2meBUM6.Count - 1))
            {
                  = this.iay2meBUM6.Count - 1;
            }
            VW02bs0MhHSD5OMRsW item = this.iay2meBUM6[ ];
            this.aK12sIwjg6(item.hSq2Hvobdu);
            for (int i = 0; i <  ; i++)
            {
                item = this.iay2meBUM6[0];
                this.JDq209DwTq.Insert(0, item);
                this.iay2meBUM6.Remove(item);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string PYM2tPOQ6I(string  , string  )
        {
            string name = "";
            if (!string.IsNullOrEmpty( ))
            {
                name =  ;
            }
            else if (this.Designer.SelectedObjects != null)
            {
                if (this.Designer.SelectedObjects.Count == 1)
                {
                    name = this.Designer.SelectedObjects[0].Name;
                }
                if (this.Designer.SelectedObjects.Count > 1)
                {
                    name = string.Format(Res.Get("Designer,UndoRedo,NObjects"), this.Designer.SelectedObjects.Count);
                }
            }
            return string.Format(Res.Get("Designer,UndoRedo," +  ), name);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void pYp2CiC0xT()
        {
            foreach (VW02bs0MhHSD5OMRsW sw in this.JDq209DwTq)
            {
                sw.Dispose();
            }
            this.JDq209DwTq.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string[] QYq2FfxXSH()
        {
            string[] strArray = new string[this.BKp2ejmCff()];
            for (int i = 0; i < this.iay2meBUM6.Count; i++)
            {
                strArray[i] = this.iay2meBUM6[i].M642PfF9rW;
            }
            return strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void WWb2UR6bsy(int  )
        {
            VW02bs0MhHSD5OMRsW item = this.JDq209DwTq[  - 1];
            this.aK12sIwjg6(item.hSq2Hvobdu);
            for (int i = 0; i <  ; i++)
            {
                item = this.JDq209DwTq[0];
                this.iay2meBUM6.Insert(0, item);
                this.JDq209DwTq.Remove(item);
            }
        }

        public FastReport.Design.Designer Designer =>
            this.OJ62aj2Ul9.Designer;

        public FastReport.Report Report =>
            this.OJ62aj2Ul9.Report;

        private class VW02bs0MhHSD5OMRsW : IDisposable
        {
            public string M642PfF9rW;
            public MemoryStream hSq2Hvobdu;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public VW02bs0MhHSD5OMRsW(string  )
            {
                this.M642PfF9rW =  ;
                this.hSq2Hvobdu = new MemoryStream();
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void Dispose()
            {
                this.hSq2Hvobdu.Dispose();
            }
        }
    }
}

