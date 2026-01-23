namespace FastReport.DevComponents.WinForms.Drawing
{
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Reflection;

    public class ColorBlendCollection : CollectionBase
    {
        public int Add(ColorStop item) => 
            base.List.Add(item);

        public void AddRange(ColorStop[] items)
        {
            foreach (ColorStop stop in items)
            {
                this.Add(stop);
            }
        }

        public bool Contains(ColorStop value) => 
            base.List.Contains(value);

        public void CopyFrom(ColorBlendCollection col)
        {
            foreach (ColorStop stop in col)
            {
                this.Add(stop);
            }
        }

        internal void CopyTo(ColorStop[] array)
        {
            base.List.CopyTo(array, 0);
        }

        public void CopyTo(ColorStop[] array, int index)
        {
            base.List.CopyTo(array, index);
        }

        internal eColorStopType GetBlendType()
        {
            ColorBlendCollection blends = this;
            if (blends.Count <= 1)
            {
                return eColorStopType.Invalid;
            }
            eColorStopType invalid = eColorStopType.Invalid;
            foreach (ColorStop stop in blends)
            {
                if ((stop.Position != 0f) && (stop.Position != 1f))
                {
                    if (stop.Position <= 1f)
                    {
                        if (invalid == eColorStopType.Invalid)
                        {
                            invalid = eColorStopType.Relative;
                            continue;
                        }
                        if (invalid != eColorStopType.Absolute)
                        {
                            continue;
                        }
                        invalid = eColorStopType.Invalid;
                    }
                    else
                    {
                        if (invalid == eColorStopType.Invalid)
                        {
                            invalid = eColorStopType.Absolute;
                            continue;
                        }
                        if (invalid != eColorStopType.Relative)
                        {
                            continue;
                        }
                        invalid = eColorStopType.Invalid;
                    }
                    break;
                }
            }
            return (((blends.Count != 2) || ((blends[0].Position != 0f) || (blends[1].Position != 1f))) ? ((invalid != eColorStopType.Invalid) ? (((invalid != eColorStopType.Relative) || ((blends[0].Position == 0f) || (blends[blends.Count - 1].Position == 1f))) ? (((invalid != eColorStopType.Absolute) || (((blends.Count / 2) * 2) == blends.Count)) ? invalid : eColorStopType.Invalid) : eColorStopType.Invalid) : invalid) : eColorStopType.Relative);
        }

        public ColorBlend GetColorBlend()
        {
            ColorBlend blend = new ColorBlend();
            Color[] colorArray = new Color[base.Count];
            float[] numArray = new float[base.Count];
            for (int i = 0; i < base.Count; i++)
            {
                ColorStop stop = this[i];
                colorArray[i] = stop.Color;
                numArray[i] = stop.Position;
            }
            blend.Colors = colorArray;
            blend.Positions = numArray;
            return blend;
        }

        public int IndexOf(ColorStop value) => 
            base.List.IndexOf(value);

        public static void InitializeCollection(ColorBlendCollection collection, Color backColor1, Color backColor2)
        {
            collection.Clear();
            collection.Add(new ColorStop(backColor1, 0f));
            collection.Add(new ColorStop(backColor2, 1f));
        }

        public void Insert(int index, ColorStop value)
        {
            base.List.Insert(index, value);
        }

        public void Remove(ColorStop value)
        {
            base.List.Remove(value);
        }

        public ColorStop this[int index]
        {
            get => 
                (ColorStop) base.List[index];
            set => 
                base.List[index] = value;
        }
    }
}

