namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Reflection;

    public class WizardPageCollection : CollectionBase
    {
        private Wizard m_Parent;
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IgnoreEvents;

        public int Add(WizardPage WizardPage);
        public void AddRange(WizardPage[] WizardPages);
        public bool Contains(WizardPage value);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void CopyTo(WizardPage[] array);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void CopyTo(WizardPageCollection col);
        public void CopyTo(WizardPage[] array, int index);
        public int IndexOf(WizardPage value);
        public void Insert(int index, WizardPage value);
        protected override void OnClear();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemove(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        public void Remove(WizardPage value);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Wizard Parent { get; }

        internal Wizard ParentWizard { get; set; }

        public WizardPage this[int index] { get; set; }

        public WizardPage this[string name] { get; }
    }
}

