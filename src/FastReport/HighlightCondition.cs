namespace FastReport
{
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;

    public class HighlightCondition : StyleBase
    {
        private string rxe2GOerDyO;
        private bool zFt2GvULbVe;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HighlightCondition()
        {
            this.Expression = "";
            base.TextFill = new SolidFill(Color.Red);
            this.Visible = true;
            base.ApplyBorder = false;
            base.ApplyFill = false;
            base.ApplyTextFill = true;
            base.ApplyFont = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(StyleBase source)
        {
            base.Assign(source);
            this.Expression = (source as HighlightCondition).Expression;
            this.Visible = (source as HighlightCondition).Visible;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HighlightCondition Clone()
        {
            HighlightCondition condition = new HighlightCondition();
            condition.Assign(this);
            return condition;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            HighlightCondition condition = obj as HighlightCondition;
            return ((condition != null) && ((this.Expression == condition.Expression) && (base.Border.Equals(condition.Border) && (base.Fill.Equals(condition.Fill) && (base.TextFill.Equals(condition.TextFill) && (base.Font.Equals(condition.Font) && ((this.Visible == condition.Visible) && ((base.ApplyBorder == condition.ApplyBorder) && ((base.ApplyFill == condition.ApplyFill) && ((base.ApplyTextFill == condition.ApplyTextFill) && (base.ApplyFont == condition.ApplyFont)))))))))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            base.GetHashCode();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            HighlightCondition diffObject = writer.DiffObject as HighlightCondition;
            writer.ItemName = "Condition";
            if (this.Expression != diffObject.Expression)
            {
                writer.WriteStr("Expression", this.Expression);
            }
            if (this.Visible != diffObject.Visible)
            {
                writer.WriteBool("Visible", this.Visible);
            }
            base.Serialize(writer);
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rxe2GOerDyO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.rxe2GOerDyO = value;
        }

        public bool Visible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zFt2GvULbVe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zFt2GvULbVe = value;
        }
    }
}

