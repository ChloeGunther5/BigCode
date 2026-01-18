namespace FastReport.Dialog
{
    using FastReport;
    using FastReport.Data;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using VqyODe0pvj9dvgalicY;

    public class GridControl : DialogControl, IParent
    {
        private System.Windows.Forms.DataGridView cXZgVE187w1;
        private GridControlColumnCollection L1OgVUbPY36;
        private DataSourceBase rkdgV9IGegj;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GridControl();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base child);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CanContain(Base child);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Clear();
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DeserializeSubItems(FRReader reader);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void FinalizeControl();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GetChildObjects(ObjectCollection list);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool i7QgVRpPiO3();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeControl();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool oFJgVtDkgRF();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pZWgVCwIMrX(object  , EventArgs  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base child);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLayout(float dx, float dy);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void vakgVjKNm1f(FRWriter  , string  , DataGridViewCellStyle  , DataGridViewCellStyle  );

        [Browsable(false)]
        public System.Windows.Forms.DataGridView DataGridView { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [Category("Data")]
        public DataSourceBase DataSource { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(false), Category("Behavior")]
        public bool AllowUserToAddRows { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(false), Category("Behavior")]
        public bool AllowUserToDeleteRows { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Appearance")]
        public DataGridViewCellStyle AlternatingRowsDefaultCellStyle { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(1), Category("Layout")]
        public DataGridViewAutoSizeColumnsMode AutoSizeColumnsMode { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Layout"), DefaultValue(0)]
        public DataGridViewAutoSizeRowsMode AutoSizeRowsMode { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor)), Category("Appearance")]
        public Color BackgroundColor { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(1), Category("Appearance")]
        public System.Windows.Forms.BorderStyle BorderStyle { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Appearance"), DefaultValue(1)]
        public DataGridViewCellBorderStyle CellBorderStyle { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Appearance"), DefaultValue(2)]
        public DataGridViewHeaderBorderStyle ColumnHeadersBorderStyle { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Appearance")]
        public DataGridViewCellStyle ColumnHeadersDefaultCellStyle { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(0x12), Category("Layout")]
        public int ColumnHeadersHeight { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Behavior"), DefaultValue(0)]
        public DataGridViewColumnHeadersHeightSizeMode ColumnHeadersHeightSizeMode { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(true), Category("Appearance")]
        public bool ColumnHeadersVisible { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Editor(typeof(SUB0g809ijOhrms8vfg), typeof(UITypeEditor)), Category("Data")]
        public GridControlColumnCollection Columns { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [Category("Appearance")]
        public DataGridViewCellStyle DefaultCellStyle { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor)), Category("Appearance")]
        public Color GridColor { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(true), Category("Behavior")]
        public bool MultiSelect { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Behavior"), DefaultValue(true)]
        public bool ReadOnly { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Appearance"), DefaultValue(2)]
        public DataGridViewHeaderBorderStyle RowHeadersBorderStyle { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Appearance")]
        public DataGridViewCellStyle RowHeadersDefaultCellStyle { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(true), Category("Appearance")]
        public bool RowHeadersVisible { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Layout"), DefaultValue(0x29)]
        public int RowHeadersWidth { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(0), Category("Behavior")]
        public DataGridViewRowHeadersWidthSizeMode RowHeadersWidthSizeMode { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Appearance")]
        public DataGridViewCellStyle RowsDefaultCellStyle { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(3), Category("Layout")]
        public System.Windows.Forms.ScrollBars ScrollBars { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(3), Category("Behavior")]
        public DataGridViewSelectionMode SelectionMode { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false)]
        public override Color BackColor { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false)]
        public override Color ForeColor { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false)]
        public override string Text { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }
    }
}

