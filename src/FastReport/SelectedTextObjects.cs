namespace FastReport
{
    using e0WvVRGGPtMAV0yb3CW;
    using FastReport.Design;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class SelectedTextObjects
    {
        private List<TextObject> Gwx2JpVyFml;
        private Designer LEp2JYecQit;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SelectedTextObjects(Designer designer)
        {
            this.LEp2JYecQit = designer;
            this.Gwx2JpVyFml = new List<TextObject>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ClearText()
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                obj2.Text = "";
            }
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeHighlightEditor()
        {
            using (T5tNsOGWfUPWTEXBBG8 fupwtexbbg = new T5tNsOGWfUPWTEXBBG8(this.LEp2JYecQit.ActiveReport))
            {
                fupwtexbbg.Conditions = this.First.Highlight;
                if (fupwtexbbg.ShowDialog() == DialogResult.OK)
                {
                    this.SetConditions(fupwtexbbg.Conditions);
                    return true;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetAngle(int angle)
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                obj2.Angle = angle;
            }
            this.LEp2JYecQit.Agl277TEhOC().a8GIinUuK4a = angle;
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetAutoWidth(bool value)
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                obj2.AutoWidth = value;
            }
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetConditions(ConditionCollection value)
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                obj2.Highlight.Assign(value);
            }
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetFontName(string name)
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                obj2.Font = new Font(name, obj2.Font.Size, obj2.Font.Style);
            }
            this.LEp2JYecQit.Agl277TEhOC().YctIilU9mJB = this.First.Font;
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetFontSize(float size)
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                obj2.Font = new Font(obj2.Font.Name, size, obj2.Font.Style);
            }
            this.LEp2JYecQit.Agl277TEhOC().YctIilU9mJB = this.First.Font;
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetHAlign(HorzAlign align)
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                obj2.HorzAlign = align;
            }
            this.LEp2JYecQit.Agl277TEhOC().LvuIikoQFX5 = align;
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetTextColor(Color color)
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                obj2.TextFill = new SolidFill(color);
            }
            this.LEp2JYecQit.Agl277TEhOC().xv8Ii5XQDVx = new SolidFill(color);
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetVAlign(VertAlign align)
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                obj2.VertAlign = align;
            }
            this.LEp2JYecQit.Agl277TEhOC().ErsIi8lCs1Z = align;
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetWordWrap(bool value)
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                obj2.WordWrap = value;
            }
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ToggleFontStyle(FontStyle style, bool toggle)
        {
            foreach (TextObject obj2 in this.u8N2JVjX8mP())
            {
                FontStyle newStyle = obj2.Font.Style;
                newStyle = !toggle ? (newStyle & ~style) : (newStyle | style);
                try
                {
                    obj2.Font = new Font(obj2.Font, newStyle);
                }
                catch
                {
                }
            }
            this.LEp2JYecQit.Agl277TEhOC().YctIilU9mJB = this.First.Font;
            this.LEp2JYecQit.SetModified();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<TextObject> u8N2JVjX8mP() => 
            this.Gwx2JpVyFml.FindAll(new Predicate<TextObject>(this.UUk2JIhUUJc));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool UUk2JIhUUJc(TextObject  ) => 
            ! .HasRestriction(Restrictions.DontModify);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void wEr2JgjSEe5()
        {
            this.Gwx2JpVyFml.Clear();
            if (this.LEp2JYecQit.SelectedObjects != null)
            {
                foreach (Base base2 in this.LEp2JYecQit.SelectedObjects)
                {
                    if (base2 is TextObject)
                    {
                        this.Gwx2JpVyFml.Add(base2 as TextObject);
                    }
                }
            }
        }

        public TextObject First =>
            (this.Gwx2JpVyFml.Count > 0) ? this.Gwx2JpVyFml[0] : null;

        public int Count =>
            this.Gwx2JpVyFml.Count;

        public bool Enabled =>
            (this.Count > 1) || ((this.Count == 1) && this.UUk2JIhUUJc(this.First));
    }
}

