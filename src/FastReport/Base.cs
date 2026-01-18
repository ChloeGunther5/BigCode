namespace FastReport
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.CodeDom.Compiler;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;

    [ToolboxItem(false)]
    public abstract class Base : Component, IFRSerializable
    {
        private string XyF4bX8PN = "";
        private FastReport.Restrictions G7G1bQ09R;
        private FastReport.Flags lJLOedQKk;
        private Base ifZvnmAb6;
        private string sD2N9fbG0;
        private bool hNILswxBo;
        private bool sALTUqhLA;
        private bool ETQscr2V5;
        private bool smoti11i5;
        private Base k8NRvvYa8;
        private string sBbCqk7nF = "";
        private FastReport.Report Wt3jSNCvo;
        private int D3eEU44su;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Base()
        {
            this.sD2N9fbG0 = this.ClassName;
            this.G7G1bQ09R = FastReport.Restrictions.None;
            this.SetFlags(FastReport.Flags.CanShowChildrenInReportTree | FastReport.Flags.CanDraw | FastReport.Flags.CanCopy | FastReport.Flags.CanChangeParent | FastReport.Flags.CanChangeOrder | FastReport.Flags.CanEdit | FastReport.Flags.CanDelete | FastReport.Flags.CanResize | FastReport.Flags.CanMove, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Assign(Base source)
        {
            this.Restrictions = source.Restrictions;
            this.Alias = source.Alias;
            this.OriginalComponent = source.OriginalComponent;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AssignAll(Base source)
        {
            this.RBoiEnv4r(source, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void BaseAssign(Base source)
        {
            bool isAncestor = source.IsAncestor;
            source.tMK5T3xfv(false);
            using (XmlItem item = new XmlItem())
            {
                using (FRWriter writer = new FRWriter(item))
                {
                    using (FRReader reader = new FRReader(this.Report, item))
                    {
                        writer.SaveChildren = false;
                        writer.Write(source, this);
                        reader.Read(this);
                    }
                }
            }
            this.Alias = source.Alias;
            this.OriginalComponent = source.OriginalComponent;
            source.tMK5T3xfv(isAncestor);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Clear()
        {
            foreach (Base base2 in this.ChildObjects)
            {
                base2.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CreateUniqueName()
        {
            FastReport.Report report = this.Report;
            if (report != null)
            {
                int num = 1;
                while (true)
                {
                    string name = this.sD2N9fbG0 + num.ToString();
                    num++;
                    if (report.FindObject(name) == null)
                    {
                        this.SetName(name);
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Delete()
        {
            base.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Deserialize(FRReader reader)
        {
            reader.ReadProperties(this);
            while (reader.NextItem())
            {
                this.DeserializeSubItems(reader);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void DeserializeSubItems(FRReader reader)
        {
            if (reader.ReadChildren)
            {
                Base base2 = reader.Read() as Base;
                if (base2 != null)
                {
                    base2.Parent = this;
                    if (this.IsAncestor && !base2.IsAncestor)
                    {
                        base2.ZOrder = base2.D3eEU44su;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.Parent = null;
                this.Clear();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void DM5nZXCln(bool  )
        {
            this.sALTUqhLA =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected string ExtractDefaultMacros(string text)
        {
            Dictionary<string, object> dictionary = this.Report.PreparedPages.hQ5I20iTltQ();
            string[] copyNames = this.Report.PrintSettings.CopyNames;
            string newValue = "";
            if (copyNames.Length > 0)
            {
                int index = 0;
                if (dictionary.ContainsKey("Copy#"))
                {
                    index = (int) dictionary["Copy#"];
                }
                if (index >= copyNames.Length)
                {
                    index = copyNames.Length - 1;
                }
                newValue = copyNames[index];
            }
            text = text.Replace("[TOTALPAGES#]", dictionary["TotalPages#"].ToString());
            text = text.Replace("[PAGE#]", dictionary["Page#"].ToString());
            text = text.Replace("[COPYNAME#]", newValue);
            return text;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void ExtractMacros()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual Base FindObject(string name)
        {
            Base base3;
            using (IEnumerator enumerator = this.AllObjects.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Base current = (Base) enumerator.Current;
                        if (name != current.Name)
                        {
                            continue;
                        }
                        base3 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return base3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected bool FloatDiff(float f1, float f2) => 
            Math.Abs((float) (f1 - f2)) > 0.001;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual ContextMenuBar GetContextMenu() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual string GetCustomScript() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual string[] GetExpressions() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool HasFlag(FastReport.Flags flag) => 
            (this.Flags & flag) > FastReport.Flags.None;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool HasParent(Base obj)
        {
            for (Base base2 = this.Parent; base2 != null; base2 = base2.Parent)
            {
                if (ReferenceEquals(base2, obj))
                {
                    return true;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool HasRestriction(FastReport.Restrictions restriction) => 
            (this.Restrictions & restriction) > FastReport.Restrictions.None;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void InvokeEvent(string name, object param)
        {
            if (!string.IsNullOrEmpty(name))
            {
                FastReport.Report report = this.Report;
                if (report != null)
                {
                    object[] parms = new object[] { this, param };
                    report.InvokeEvent(name, parms);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Iv3XF2xKH(bool  )
        {
            this.ETQscr2V5 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KLQkGVrg1(string  )
        {
            if (!CodeGenerator.IsValidLanguageIndependentIdentifier( ))
            {
                throw new NotValidIdentifierException( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void M4BMDHRdt(bool  )
        {
            this.smoti11i5 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnAfterInsert(InsertFrom source)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnAfterLoad()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnBeforeInsert(int flags)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void RBoiEnv4r(Base  , bool  )
        {
            this.Clear();
            this.Assign( );
            if ( )
            {
                this.Name =  .Name;
            }
            foreach (Base base2 in  .ChildObjects)
            {
                Base base3 = Activator.CreateInstance(base2.GetType()) as Base;
                base3.SetReport(this.Report);
                base3.RBoiEnv4r(base2,  );
                base3.SetReport(null);
                base3.Parent = this;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SelectionChanged()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Serialize(FRWriter writer)
        {
            Base diffObject = writer.DiffObject as Base;
            if (writer.SerializeTo != SerializeTo.Preview)
            {
                writer.ItemName = (!this.hNILswxBo || ((writer.SerializeTo != SerializeTo.Report) && (writer.SerializeTo != SerializeTo.Undo))) ? this.ClassName : "inherited";
                if (this.Name != "")
                {
                    writer.WriteStr("Name", this.Name);
                }
                if (this.Restrictions != diffObject.Restrictions)
                {
                    writer.WriteValue("Restrictions", this.Restrictions);
                }
                if ((((writer.SerializeTo == SerializeTo.Report) || (writer.SerializeTo == SerializeTo.Undo)) && !this.IsAncestor) && ((this.Parent != null) && this.Parent.IsAncestor))
                {
                    writer.WriteInt("ZOrder", this.ZOrder);
                }
            }
            if (writer.SaveChildren)
            {
                foreach (Base base3 in this.ChildObjects)
                {
                    writer.Write(base3);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetFlags(FastReport.Flags flags, bool value)
        {
            if (value)
            {
                this.lJLOedQKk |= flags;
            }
            else
            {
                this.lJLOedQKk &= ~flags;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SetName(string value)
        {
            this.XyF4bX8PN = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SetParent(Base value)
        {
            if ((value != null) && (!(value is IParent) || !(value as IParent).CanContain(this)))
            {
                throw new ParentException(value, this);
            }
            this.SetParentCore(value);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetParentCore(Base value)
        {
            this.ifZvnmAb6 = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void SetProp(Base prop, Base value)
        {
            if (!ReferenceEquals(prop, value))
            {
                if (prop != null)
                {
                    prop.SetParent(null);
                }
                if (value != null)
                {
                    value.Parent = null;
                    value.SetParent(this);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetReport(FastReport.Report value)
        {
            this.Wt3jSNCvo = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void tMK5T3xfv(bool  )
        {
            this.hNILswxBo =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vPQ8DcU7i(Base  , ObjectCollection  )
        {
            if (!ReferenceEquals( , this))
            {
                 .Add( );
            }
            foreach (Base base2 in  .ChildObjects)
            {
                this.vPQ8DcU7i(base2,  );
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DisplayName("(Name)"), MergableProperty(false), Category("Design")]
        public virtual string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.XyF4bX8PN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (string.Compare(this.XyF4bX8PN, value, true) != 0)
                {
                    if ((value != "") && ((this.Report != null) && this.HasFlag(FastReport.Flags.HasGlobalName)))
                    {
                        Base objA = this.Report.FindObject(value);
                        if ((objA != null) && !ReferenceEquals(objA, this))
                        {
                            throw new DuplicateNameException(value);
                        }
                        if (this.IsAncestor)
                        {
                            throw new AncestorException(this.XyF4bX8PN);
                        }
                        if (this.IsDesigning)
                        {
                            this.KLQkGVrg1(value);
                        }
                    }
                    this.SetName(value);
                }
            }
        }

        [Category("Design"), DefaultValue(0), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Editor(typeof(FlagsEditor), typeof(UITypeEditor))]
        public FastReport.Restrictions Restrictions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.G7G1bQ09R;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.G7G1bQ09R = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.Flags Flags =>
            this.lJLOedQKk;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Base Parent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ifZvnmAb6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!ReferenceEquals(value, this.ifZvnmAb6))
                {
                    if (value == null)
                    {
                        (this.ifZvnmAb6 as IParent).RemoveChild(this);
                    }
                    else if (value is IParent)
                    {
                        (value as IParent).AddChild(this);
                    }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string BaseName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sD2N9fbG0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sD2N9fbG0 = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ClassName =>
            base.GetType().Name;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.Report Report =>
            !(this is FastReport.Report) ? ((this.Wt3jSNCvo == null) ? this.Parent?.Report : this.Wt3jSNCvo) : (this as FastReport.Report);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public PageBase Page
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this is PageBase)
                {
                    return (PageBase) this;
                }
                for (Base base2 = this.Parent; base2 != null; base2 = base2.Parent)
                {
                    if (base2 is PageBase)
                    {
                        return (PageBase) base2;
                    }
                }
                return null;
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ObjectCollection ChildObjects
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                ObjectCollection list = new ObjectCollection();
                if (this is IParent)
                {
                    (this as IParent).GetChildObjects(list);
                }
                return list;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ObjectCollection AllObjects
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                ObjectCollection objects = new ObjectCollection();
                this.vPQ8DcU7i(this, objects);
                return objects;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int ZOrder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.ifZvnmAb6 == null) ? this.D3eEU44su : (this.ifZvnmAb6 as IParent).GetChildOrder(this);
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.ifZvnmAb6 != null)
                {
                    (this.ifZvnmAb6 as IParent).SetChildOrder(this, value);
                }
                else
                {
                    this.D3eEU44su = value;
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsAncestor =>
            this.hNILswxBo;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsDesigning =>
            this.sALTUqhLA;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsPrinting =>
            this.ETQscr2V5;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsRunning =>
            this.smoti11i5;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool IsSelected =>
            (this.Report != null) && ((this.Report.Designer != null) && (this.Report.Designer.SelectedObjects.IndexOf(this) != -1));

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsParentSelected
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this.Report.Designer != null)
                {
                    for (Base base2 = this.Parent; base2 != null; base2 = base2.Parent)
                    {
                        if (this.Report.Designer.SelectedObjects.IndexOf(base2) != -1)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Base OriginalComponent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.k8NRvvYa8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.k8NRvvYa8 = value;
        }

        internal string Alias
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sBbCqk7nF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sBbCqk7nF = value;
        }
    }
}

