namespace cOj7afFqJww3RfaNUMT
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class TNYH35FAZUMN752mb1U
    {
        private Designer nINIALDFkbY;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static TNYH35FAZUMN752mb1U()
        {
            RegisteredObjects.Add(typeof(NWSeOSF0PNwHqfaTqve), "", 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TNYH35FAZUMN752mb1U(Designer  )
        {
            this.nINIALDFkbY =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void cUIIA4Pd1oA()
        {
            this.LO0IA1n4i2w();
            this.nINIALDFkbY.cmdDelete.Invoke();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void iPQIAOEHu7K()
        {
            if (this.m2fIAvelRPs())
            {
                using (NWSeOSF0PNwHqfaTqve tqve = new NWSeOSF0PNwHqfaTqve())
                {
                    using (MemoryStream stream = Clipboard.GetData("FastReport") as MemoryStream)
                    {
                        using (FRReader reader = new FRReader(null))
                        {
                            reader.Load(stream);
                            reader.Read(tqve);
                            PageBase base2 = this.nINIALDFkbY.hAp27oTompN().zvj2o2lR4KP();
                            if (base2.GetType() == tqve.PageType)
                            {
                                ObjectCollection objects = base2.Report.Y1wgM6VIkH9();
                                Hashtable hashtable = new Hashtable();
                                foreach (Base base3 in objects)
                                {
                                    hashtable[base3.Name] = 0;
                                }
                                foreach (Base base4 in tqve.slFIAC9Yaem())
                                {
                                    objects.Add(base4);
                                    if (hashtable.ContainsKey(base4.Name))
                                    {
                                        base4.Name = "";
                                    }
                                }
                                FastNameCreator creator = new FastNameCreator(objects);
                                this.nINIALDFkbY.SelectedObjects.Clear();
                                foreach (Base base5 in tqve.Ns6IAtFC6v2())
                                {
                                    base5.Parent = this.nINIALDFkbY.hAp27oTompN().JoW2oV4eio0().GetParentForPastedObjects();
                                    if (base5.Name == "")
                                    {
                                        creator.CreateUniqueName(base5);
                                    }
                                    if (base5 is ComponentBase)
                                    {
                                        (base5 as ComponentBase).GroupIndex = 0;
                                    }
                                    this.nINIALDFkbY.Objects.Add(base5);
                                    if (base5 is IParent)
                                    {
                                        foreach (Base base6 in base5.AllObjects)
                                        {
                                            if (base6.Name == "")
                                            {
                                                creator.CreateUniqueName(base6);
                                            }
                                            this.nINIALDFkbY.Objects.Add(base6);
                                        }
                                    }
                                    this.nINIALDFkbY.SelectedObjects.Add(base5);
                                }
                                this.nINIALDFkbY.hAp27oTompN().JoW2oV4eio0().Paste(tqve.Ns6IAtFC6v2(), InsertFrom.Clipboard);
                            }
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LO0IA1n4i2w()
        {
            if (this.nINIALDFkbY.SelectedObjects != null)
            {
                using (NWSeOSF0PNwHqfaTqve tqve = new NWSeOSF0PNwHqfaTqve())
                {
                    Hashtable hashtable = new Hashtable();
                    tqve.PageType = this.nINIALDFkbY.SelectedObjects[0].Page.GetType();
                    foreach (Base base2 in this.nINIALDFkbY.Objects)
                    {
                        if (base2.IsSelected && (base2.HasFlag(Flags.CanCopy) && !tqve.U6pIAsdvs82(base2)))
                        {
                            if (base2 is ComponentBase)
                            {
                                ComponentBase base3 = base2 as ComponentBase;
                                hashtable[base3] = base3.Bounds;
                                base3.DM5nZXCln(false);
                                base3.Left = base3.AbsLeft;
                                base3.Top = base3.AbsTop;
                            }
                            tqve.Ns6IAtFC6v2().Add(base2);
                        }
                    }
                    using (MemoryStream stream = new MemoryStream())
                    {
                        using (FRWriter writer = new FRWriter())
                        {
                            writer.SerializeTo = SerializeTo.Clipboard;
                            writer.Write(tqve);
                            writer.Save(stream);
                            Clipboard.SetData("FastReport", stream);
                        }
                    }
                    foreach (Base base4 in tqve.Ns6IAtFC6v2())
                    {
                        if (base4 is ComponentBase)
                        {
                            ComponentBase base5 = base4 as ComponentBase;
                            if (hashtable[base5] != null)
                            {
                                base5.Bounds = (RectangleF) hashtable[base5];
                            }
                            base5.DM5nZXCln(true);
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool m2fIAvelRPs()
        {
            try
            {
                return Clipboard.ContainsData("FastReport");
            }
            catch
            {
                return false;
            }
        }

        private class NWSeOSF0PNwHqfaTqve : Base
        {
            private ObjectCollection K6NIA9NhHuE = new ObjectCollection();
            private Type jsPIAGGpCsV;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public NWSeOSF0PNwHqfaTqve()
            {
                this.Name = "ClipboardParent";
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void aksIATFn2Lk(Base  , ObjectCollection  )
            {
                if (!ReferenceEquals( , this))
                {
                     .Add( );
                }
                foreach (Base base2 in  .ChildObjects)
                {
                    this.aksIATFn2Lk(base2,  );
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override void Assign(Base  )
            {
                base.BaseAssign( );
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override void Deserialize(FRReader  )
            {
                this.jsPIAGGpCsV = RegisteredObjects.kiKIAXOoZfS( .ReadStr("PageType"));
                while ( .NextItem())
                {
                    Base base2 =  .Read() as Base;
                    if (base2 != null)
                    {
                        this.K6NIA9NhHuE.Add(base2);
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public ObjectCollection Ns6IAtFC6v2() => 
                this.K6NIA9NhHuE;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override void Serialize(FRWriter  )
            {
                 .ItemName = this.Name;
                 .WriteStr("PageType", this.jsPIAGGpCsV.Name);
                foreach (Base base2 in this.K6NIA9NhHuE)
                {
                     .Write(base2);
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public ObjectCollection slFIAC9Yaem()
            {
                ObjectCollection objects = new ObjectCollection();
                foreach (Base base2 in this.Ns6IAtFC6v2())
                {
                    this.aksIATFn2Lk(base2, objects);
                }
                return objects;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public bool U6pIAsdvs82(Base  ) => 
                this.slFIAC9Yaem().Contains( );

            public Type PageType
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get => 
                    this.jsPIAGGpCsV;
                [MethodImpl(MethodImplOptions.NoInlining)]
                set => 
                    this.jsPIAGGpCsV = value;
            }
        }
    }
}

