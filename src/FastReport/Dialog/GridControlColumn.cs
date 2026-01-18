namespace FastReport.Dialog
{
    using FastReport;
    using FastReport.Data;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using m9xXa7P79g5nUncPwEZ;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class GridControlColumn : Base
    {
        private DataGridViewTextBoxColumn pbA2LVWL1EZ = new DataGridViewTextBoxColumn();
        private string DT82Loke71b;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.BaseAssign(source);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ix42LI5NjNv()
        {
            if (base.Report != null)
            {
                FastReport.Data.Column column = waqwZJPTj7IgHv4T2gk.sVP2NdAJ9rL(base.Report.Dictionary, this.DataColumn);
                if (column != null)
                {
                    this.pbA2LVWL1EZ.DataPropertyName = column.Name;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            GridControlColumn diffObject = writer.DiffObject as GridControlColumn;
            writer.ItemName = "Column";
            if (this.AutoSizeMode != diffObject.AutoSizeMode)
            {
                writer.WriteValue("AutoSizeMode", this.AutoSizeMode);
            }
            if (this.DataColumn != diffObject.DataColumn)
            {
                writer.WriteStr("DataColumn", this.DataColumn);
            }
            if (this.HeaderText != diffObject.HeaderText)
            {
                writer.WriteStr("HeaderText", this.HeaderText);
            }
            GridControl.vakgVjKNm1f(writer, "DefaultCellStyle", this.DefaultCellStyle, diffObject.DefaultCellStyle);
            if (this.FillWeight != diffObject.FillWeight)
            {
                writer.WriteFloat("FillWeight", this.FillWeight);
            }
            if (this.Width != diffObject.Width)
            {
                writer.WriteInt("Width", this.Width);
            }
            if (this.Visible != diffObject.Visible)
            {
                writer.WriteBool("Visible", this.Visible);
            }
        }

        [DefaultValue(0), Category("Behavior")]
        public DataGridViewAutoSizeColumnMode AutoSizeMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pbA2LVWL1EZ.AutoSizeMode;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pbA2LVWL1EZ.AutoSizeMode = value;
        }

        [Editor(typeof(DataColumnEditor), typeof(UITypeEditor)), Category("Data")]
        public string DataColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DT82Loke71b;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DT82Loke71b = value;
        }

        [Category("Appearance")]
        public string HeaderText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pbA2LVWL1EZ.HeaderText;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pbA2LVWL1EZ.HeaderText = value;
        }

        [Category("Appearance")]
        public DataGridViewCellStyle DefaultCellStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pbA2LVWL1EZ.DefaultCellStyle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pbA2LVWL1EZ.DefaultCellStyle = value;
        }

        [Category("Layout"), DefaultValue((float) 100f)]
        public float FillWeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pbA2LVWL1EZ.FillWeight;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pbA2LVWL1EZ.FillWeight = value;
        }

        [DefaultValue(100), Category("Layout")]
        public int Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pbA2LVWL1EZ.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pbA2LVWL1EZ.Width = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool Visible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pbA2LVWL1EZ.Visible;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pbA2LVWL1EZ.Visible = value;
        }

        [Browsable(false)]
        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Name;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Name = value;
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

        internal DataGridViewTextBoxColumn Column =>
            this.pbA2LVWL1EZ;
    }
}

