namespace FastReport.Data
{
    using FastReport;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;

    public class Parameter : Base, IParent
    {
        private Type yT72N0PsEaL;
        private object XHO2NPcX7Ro;
        private string wli2NHfvUSl;
        private string U202NxgkGrM;
        private ParameterCollection aRI2NfilBdg;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Parameter() : this("")
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Parameter(string name)
        {
            this.Name = name;
            this.DataType = typeof(string);
            this.wli2NHfvUSl = "";
            this.U202NxgkGrM = "";
            this.aRI2NfilBdg = new ParameterCollection(this);
            base.SetFlags(Flags.CanCopy | Flags.CanEdit, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base child)
        {
            this.Parameters.Add(child as Parameter);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.BaseAssign(source);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool CanContain(Base child) => 
            child is Parameter;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Parameter EEK2NmHqV9t(string  )
        {
            if (this.Parameters.FindByName( ) != null)
            {
                throw new Exception("Parameter " +   + " already exists.");
            }
            Parameter parameter = new Parameter( );
            this.Parameters.Add(parameter);
            return parameter;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GetChildObjects(ObjectCollection list)
        {
            foreach (Parameter parameter in this.Parameters)
            {
                list.Add(parameter);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child) => 
            this.Parameters.IndexOf(child as Parameter);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions() => 
            new string[] { this.Expression };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base child)
        {
            this.Parameters.Remove(child as Parameter);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteValue("DataType", this.DataType);
            if (!string.IsNullOrEmpty(this.Expression))
            {
                writer.WriteStr("Expression", this.Expression);
            }
            if (!string.IsNullOrEmpty(this.Description))
            {
                writer.WriteStr("Description", this.Description);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order)
        {
            int zOrder = child.ZOrder;
            if ((zOrder != -1) && ((order != -1) && (zOrder != order)))
            {
                if (order > this.Parameters.Count)
                {
                    order = this.Parameters.Count;
                }
                if (zOrder <= order)
                {
                    order--;
                }
                this.Parameters.Remove(child as Parameter);
                this.Parameters.Insert(order, child as Parameter);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLayout(float dx, float dy)
        {
        }

        [Category("Data"), TypeConverter(typeof(DataTypeConverter)), Editor(typeof(DataTypeEditor), typeof(UITypeEditor))]
        public Type DataType
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.yT72N0PsEaL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.yT72N0PsEaL = value;
        }

        [Browsable(false)]
        public virtual object Value
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (!string.IsNullOrEmpty(this.Expression) && ((base.Report != null) && base.Report.IsRunning))
                {
                    this.XHO2NPcX7Ro = base.Report.Calc(this.Expression);
                }
                return this.XHO2NPcX7Ro;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.XHO2NPcX7Ro = value;
                if (value != null)
                {
                    this.yT72N0PsEaL = value.GetType();
                }
            }
        }

        [Browsable(false)]
        public string AsString
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                object obj2 = this.Value;
                return ((obj2 == null) ? "" : obj2.ToString());
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Expression = "";
                this.XHO2NPcX7Ro = Convert.ChangeType(value, this.DataType);
            }
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wli2NHfvUSl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.wli2NHfvUSl = value;
        }

        public string Description
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.U202NxgkGrM;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.U202NxgkGrM = value;
        }

        [Browsable(false)]
        public ParameterCollection Parameters =>
            this.aRI2NfilBdg;

        [Browsable(false)]
        public string FullName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                string name = this.Name;
                for (Parameter parameter = base.Parent as Parameter; parameter != null; parameter = parameter.Parent as Parameter)
                {
                    name = parameter.Name + "." + name;
                }
                return name;
            }
        }

        [Browsable(false)]
        public FastReport.Restrictions Restrictions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Restrictions;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Restrictions = value;
        }
    }
}

