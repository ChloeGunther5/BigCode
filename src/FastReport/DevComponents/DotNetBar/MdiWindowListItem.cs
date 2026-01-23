namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;
    using System.Xml;

    [ToolboxItem(false), DesignTimeVisible(false)]
    public class MdiWindowListItem : ImageItem
    {
        private bool m_Initialized;
        private ArrayList m_MdiItems;
        private int m_MaxCaptionLength;
        private bool m_ShowWindowIcons;
        private bool m_MdiNoFormActivateFlicker;
        private bool m_CreateMdiChildAccessKeys;

        public MdiWindowListItem() : this("", "")
        {
        }

        public MdiWindowListItem(string sName) : this(sName, "")
        {
        }

        public MdiWindowListItem(string sName, string ItemText) : base(sName, ItemText)
        {
            this.m_MdiItems = new ArrayList();
            this.m_MaxCaptionLength = 0x16;
            this.m_ShowWindowIcons = true;
            this.m_MdiNoFormActivateFlicker = true;
            base.m_SystemItem = true;
            base.m_Visible = false;
            this.IsAccessible = false;
        }

        public override BaseItem Copy()
        {
            MdiWindowListItem objCopy = new MdiWindowListItem(this.Name);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            base.CopyToItem(copy);
        }

        public override void Deserialize(ItemSerializationContext context)
        {
            base.Deserialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            if (itemXmlElement.HasAttribute("showicons"))
            {
                this.m_ShowWindowIcons = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("showicons"));
            }
            if (itemXmlElement.HasAttribute("mdiaccesskey"))
            {
                this.m_CreateMdiChildAccessKeys = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("mdiaccesskey"));
            }
            if (!this.m_Initialized)
            {
                this.Initialize();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if ((this.m_MdiItems != null) && (this.m_MdiItems.Count > 0))
            {
                foreach (BaseItem item in this.m_MdiItems)
                {
                    item.Tag = null;
                    if (this.Parent != null)
                    {
                        this.Parent.SubItems.Remove(item);
                    }
                }
                this.m_MdiItems.Clear();
            }
            base.Dispose(disposing);
        }

        private void FormTextChanged(object sender, EventArgs e)
        {
            Form form = sender as Form;
            if (form != null)
            {
                for (int i = 0; i < this.m_MdiItems.Count; i++)
                {
                    BaseItem item = this.m_MdiItems[i] as BaseItem;
                    if (item.Tag == form)
                    {
                        item.Text = this.GetFormText(form.Text, i + 1);
                        return;
                    }
                }
            }
        }

        private void FormVisibleChanged(object sender, EventArgs e)
        {
            Form form = sender as Form;
            if (form != null)
            {
                if (this.m_CreateMdiChildAccessKeys)
                {
                    this.RefreshMdiItemsText();
                }
                foreach (BaseItem item in this.m_MdiItems)
                {
                    if (item.Tag == form)
                    {
                        item.Visible = form.Visible;
                        if (this.BeginGroup)
                        {
                            bool flag = true;
                            foreach (BaseItem item2 in this.m_MdiItems)
                            {
                                if (!flag || !item2.Visible)
                                {
                                    item2.BeginGroup = false;
                                    continue;
                                }
                                item2.BeginGroup = true;
                                flag = false;
                            }
                        }
                        if ((this.ContainerControl is Bar) && item.Visible)
                        {
                            ((Bar) this.ContainerControl).RecalcLayout();
                        }
                        break;
                    }
                }
            }
        }

        private string GetFormText(string text, int index)
        {
            if (text.Length > this.m_MaxCaptionLength)
            {
                text = text.Substring(0, this.m_MaxCaptionLength) + "...";
            }
            if (this.m_CreateMdiChildAccessKeys && (index < 10))
            {
                text = "&" + index.ToString() + ". " + text;
            }
            return text;
        }

        public void Initialize()
        {
            IOwner owner = base.GetOwner() as IOwner;
            if (((owner != null) && ((owner.ParentForm != null) || ((owner is RibbonBar) && ((RibbonBar) owner).IsOverflowRibbon))) && !this.m_Initialized)
            {
                Form parentForm = owner.ParentForm;
                if (parentForm == null)
                {
                    if ((Form.ActiveForm != null) && Form.ActiveForm.IsMdiChild)
                    {
                        parentForm = Form.ActiveForm;
                    }
                    if (parentForm == null)
                    {
                        return;
                    }
                }
                this.Initialize(parentForm);
            }
        }

        public void Initialize(Form mdiForm)
        {
            IOwner owner = base.GetOwner() as IOwner;
            if (owner != null)
            {
                Form form = mdiForm;
                MdiClient mdiClient = owner.GetMdiClient(form);
                if (mdiClient == null)
                {
                    form.Load += new EventHandler(this.ParentFormLoaded);
                }
                else
                {
                    mdiClient.ControlAdded += new ControlEventHandler(this.MdiFormAdded);
                    mdiClient.ControlRemoved += new ControlEventHandler(this.MdiFormRemoved);
                    form.MdiChildActivate += new EventHandler(this.MdiFormActivated);
                    this.m_Initialized = true;
                    this.RefreshMdiList();
                }
            }
        }

        private void MdiFormActivated(object sender, EventArgs e)
        {
            IOwner owner = base.GetOwner() as IOwner;
            if (((owner != null) && ((owner.ParentForm != null) || ((owner is RibbonBar) && ((RibbonBar) owner).IsOverflowRibbon))) && this.m_Initialized)
            {
                Form activeMdiChild = (sender as Form).ActiveMdiChild;
                foreach (ButtonItem item in this.m_MdiItems)
                {
                    item.Checked = item.Tag == activeMdiChild;
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void MdiFormAdded(object sender, ControlEventArgs e)
        {
            IOwner owner = base.GetOwner() as IOwner;
            if (((owner != null) && ((owner.ParentForm != null) || ((owner is RibbonBar) && ((RibbonBar) owner).IsOverflowRibbon))) && this.m_Initialized)
            {
                Form parentForm = owner.ParentForm;
                parentForm ??= (((Control) sender).Parent as Form);
                Form control = e.Control as Form;
                if (control == null)
                {
                    this.RefreshMdiList();
                }
                else
                {
                    int position = this.Parent.SubItems.IndexOf(this) + 1;
                    if (this.m_MdiItems.Count > 0)
                    {
                        position = this.Parent.SubItems.IndexOf((BaseItem) this.m_MdiItems[this.m_MdiItems.Count - 1]) + 1;
                    }
                    string formText = this.GetFormText(control.Text, this.m_MdiItems.Count + 1);
                    ButtonItem item = new ButtonItem("mdi-" + control.GetHashCode(), formText) {
                        ShouldSerialize = false,
                        ButtonStyle = eButtonStyle.ImageAndText
                    };
                    if ((this.m_MdiItems.Count == 0) && this.BeginGroup)
                    {
                        item.BeginGroup = true;
                    }
                    item.Tag = control;
                    if (ReferenceEquals(parentForm.ActiveMdiChild, control))
                    {
                        item.Checked = true;
                    }
                    item.Click += new EventHandler(this.MdiWindowItemClick);
                    item.SetSystemItem(true);
                    if (this.m_ShowWindowIcons && ((control.Icon != null) && control.ControlBox))
                    {
                        item.Icon = control.Icon.Clone() as Icon;
                    }
                    this.m_MdiItems.Add(item);
                    this.Parent.SubItems.Add(item, position);
                    item.Visible = control.Visible;
                    if (this.m_CreateMdiChildAccessKeys)
                    {
                        this.RefreshMdiItemsText();
                    }
                    if (this.ContainerControl is Bar)
                    {
                        ((Bar) this.ContainerControl).RecalcLayout();
                    }
                    else if (this.ContainerControl is ItemControl)
                    {
                        ((ItemControl) this.ContainerControl).RecalcLayout();
                    }
                    control.TextChanged += new EventHandler(this.FormTextChanged);
                    control.VisibleChanged += new EventHandler(this.FormVisibleChanged);
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void MdiFormRemoved(object sender, ControlEventArgs e)
        {
            Form control = e.Control as Form;
            if (control == null)
            {
                this.RefreshMdiList();
            }
            else
            {
                control.TextChanged -= new EventHandler(this.FormTextChanged);
                control.VisibleChanged -= new EventHandler(this.FormVisibleChanged);
                foreach (BaseItem item in this.m_MdiItems)
                {
                    if (item.Tag == control)
                    {
                        this.Parent.SubItems.Remove(item);
                        item.Click -= new EventHandler(this.MdiWindowItemClick);
                        item.Dispose();
                        item.Tag = null;
                        this.m_MdiItems.Remove(item);
                        if (this.BeginGroup && (this.m_MdiItems.Count > 0))
                        {
                            ((BaseItem) this.m_MdiItems[0]).BeginGroup = true;
                        }
                        break;
                    }
                }
                if (this.m_MdiItems.Count != 0)
                {
                    if (this.m_CreateMdiChildAccessKeys)
                    {
                        this.RefreshMdiItemsText();
                    }
                }
                else if (this.ContainerControl is Bar)
                {
                    ((Bar) this.ContainerControl).RecalcLayout();
                }
            }
        }

        private void MdiWindowItemClick(object sender, EventArgs e)
        {
            ButtonItem item = sender as ButtonItem;
            if (!item.Checked)
            {
                Form tag = item.Tag as Form;
                IOwner owner = base.GetOwner() as IOwner;
                Form mdiParent = tag.MdiParent;
                if ((owner != null) && ((mdiParent != null) && this.m_Initialized))
                {
                    Form activeMdiChild = owner.ActiveMdiChild;
                    MdiClient mdiClient = owner.GetMdiClient(mdiParent);
                    bool flag = false;
                    if ((mdiClient != null) && (this.m_MdiNoFormActivateFlicker && ((tag.WindowState == FormWindowState.Maximized) || ((activeMdiChild != null) && (activeMdiChild.WindowState == FormWindowState.Maximized)))))
                    {
                        NativeFunctions.SendMessage(mdiClient.Handle, 11, 0, 0);
                        flag = true;
                    }
                    tag.Activate();
                    if (flag)
                    {
                        NativeFunctions.SendMessage(mdiClient.Handle, 11, 1, 0);
                        mdiClient.Refresh();
                    }
                    if ((activeMdiChild != null) && ((activeMdiChild.WindowState == FormWindowState.Normal) && (!(this.ContainerControl is Bar) && BarFunctions.ThemedOS)))
                    {
                        string text = activeMdiChild.Text;
                        activeMdiChild.Text = text + " ";
                        activeMdiChild.Text = text;
                    }
                }
            }
        }

        protected internal override void OnContainerChanged(object objOldContainer)
        {
            base.OnContainerChanged(objOldContainer);
            if ((this.ContainerControl != null) && !this.m_Initialized)
            {
                this.Initialize();
            }
        }

        protected override void OnSiteChanged()
        {
            if (this.Site != null)
            {
                base.m_SystemItem = false;
                base.m_Visible = true;
            }
            else
            {
                base.m_SystemItem = true;
                base.m_Visible = false;
            }
            base.OnSiteChanged();
        }

        public override void Paint(ItemPaintArgs pa)
        {
            if (this.DesignMode)
            {
                Graphics g = pa.Graphics;
                TextDrawing.DrawString(g, (this.Name.Length > 0) ? this.Name : "MdiWindowListItem", pa.Font, pa.Colors.ItemText, base.m_Rect, eTextFormat.EndEllipsis | eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter);
                if (this.Focused)
                {
                    Rectangle rect = base.m_Rect;
                    rect.Inflate(-1, -1);
                    DesignTime.DrawDesignTimeSelection(g, rect, pa.Colors.ItemDesignTimeBorder);
                }
                base.DrawInsertMarker(pa.Graphics);
            }
        }

        private void ParentExpandedChanged(object sender, EventArgs e)
        {
            if ((this.Parent != null) && this.Parent.Expanded)
            {
                this.RefreshButtonIcons();
            }
        }

        private void ParentFormLoaded(object sender, EventArgs e)
        {
            IOwner owner = base.GetOwner() as IOwner;
            if ((owner != null) && (owner.ParentForm != null))
            {
                owner.ParentForm.Load -= new EventHandler(this.ParentFormLoaded);
                if (!this.m_Initialized)
                {
                    this.Initialize();
                }
            }
        }

        public override void RecalcSize()
        {
            if (this.DesignMode)
            {
                this.WidthInternal = 0x40;
                this.HeightInternal = 0x18;
            }
            base.RecalcSize();
        }

        public void RefreshButtonIcons()
        {
            if (this.m_ShowWindowIcons && (this.m_MdiItems != null))
            {
                foreach (ButtonItem item in this.m_MdiItems)
                {
                    try
                    {
                        if ((item.Tag is Form) && ((Form) item.Tag).ControlBox)
                        {
                            item.Icon = ((Form) item.Tag).Icon.Clone() as Icon;
                        }
                    }
                    catch
                    {
                    }
                }
            }
        }

        private void RefreshMdiItemsText()
        {
            for (int i = 0; i < this.m_MdiItems.Count; i++)
            {
                BaseItem item = this.m_MdiItems[i] as BaseItem;
                item.Text = this.GetFormText(((Form) item.Tag).Text, i + 1);
            }
        }

        private void RefreshMdiList()
        {
            if ((this.Parent != null) && (this.m_MdiItems != null))
            {
                this.Parent.SuspendLayout = true;
                if (this.m_MdiItems.Count > 0)
                {
                    foreach (BaseItem item in this.m_MdiItems)
                    {
                        item.Tag = null;
                        this.Parent.SubItems.Remove(item);
                    }
                    this.m_MdiItems.Clear();
                }
                IOwner owner = base.GetOwner() as IOwner;
                if (((owner == null) || ((owner.ParentForm == null) && (!(owner is RibbonBar) || !((RibbonBar) owner).IsOverflowRibbon))) || !this.m_Initialized)
                {
                    this.Parent.SuspendLayout = false;
                }
                else
                {
                    Form parentForm = owner.ParentForm;
                    if ((owner is RibbonBar) && (((RibbonBar) owner).IsOverflowRibbon && (parentForm == null)))
                    {
                        if ((Form.ActiveForm != null) && Form.ActiveForm.IsMdiChild)
                        {
                            parentForm = Form.ActiveForm;
                        }
                        if (parentForm == null)
                        {
                            return;
                        }
                    }
                    MdiClient mdiClient = owner.GetMdiClient(parentForm);
                    if (mdiClient == null)
                    {
                        this.Parent.SuspendLayout = false;
                    }
                    else
                    {
                        int position = this.Parent.SubItems.IndexOf(this) + 1;
                        bool flag = true;
                        int index = 1;
                        foreach (Form form2 in mdiClient.MdiChildren)
                        {
                            string formText = this.GetFormText(form2.Text, index);
                            ButtonItem item2 = new ButtonItem("mdi-" + form2.Handle, formText) {
                                ShouldSerialize = false,
                                ButtonStyle = eButtonStyle.ImageAndText
                            };
                            if (flag && this.BeginGroup)
                            {
                                item2.BeginGroup = true;
                            }
                            flag = false;
                            item2.Tag = form2;
                            if (ReferenceEquals(parentForm.ActiveMdiChild, form2))
                            {
                                item2.Checked = true;
                            }
                            item2.Click += new EventHandler(this.MdiWindowItemClick);
                            item2.SetSystemItem(true);
                            if (this.m_ShowWindowIcons && ((form2.Icon != null) && form2.ControlBox))
                            {
                                item2.Icon = form2.Icon.Clone() as Icon;
                            }
                            this.m_MdiItems.Add(item2);
                            this.Parent.SubItems.Add(item2, position);
                            item2.Visible = form2.Visible;
                            position++;
                            form2.TextChanged += new EventHandler(this.FormTextChanged);
                            index++;
                        }
                        this.Parent.SuspendLayout = false;
                        if ((this.m_MdiItems.Count > 0) && (this.ContainerControl is Bar))
                        {
                            ((Bar) this.ContainerControl).RecalcLayout();
                        }
                    }
                }
            }
        }

        private void RemoveEvents()
        {
            IOwner owner = base.GetOwner() as IOwner;
            if ((owner != null) && ((owner.ParentForm != null) && this.m_Initialized))
            {
                MdiClient mdiClient = owner.GetMdiClient(owner.ParentForm);
                if (mdiClient != null)
                {
                    mdiClient.ControlAdded -= new ControlEventHandler(this.MdiFormAdded);
                    mdiClient.ControlRemoved -= new ControlEventHandler(this.MdiFormRemoved);
                    owner.ParentForm.MdiChildActivate -= new EventHandler(this.MdiFormActivated);
                    this.m_Initialized = false;
                }
            }
        }

        protected internal override void Serialize(ItemSerializationContext context)
        {
            base.Serialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            if (!this.m_ShowWindowIcons)
            {
                itemXmlElement.SetAttribute("showicons", XmlConvert.ToString(this.m_ShowWindowIcons));
            }
            if (this.m_CreateMdiChildAccessKeys)
            {
                itemXmlElement.SetAttribute("mdiaccesskey", XmlConvert.ToString(this.m_CreateMdiChildAccessKeys));
            }
        }

        public override void SetParent(BaseItem o)
        {
            if (this.Parent != null)
            {
                this.Parent.ExpandChange -= new EventHandler(this.ParentExpandedChanged);
            }
            base.SetParent(o);
            if (this.Parent != null)
            {
                this.Parent.ExpandChange += new EventHandler(this.ParentExpandedChanged);
            }
        }

        [DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override bool Visible
        {
            get => 
                this.DesignMode && !ReferenceEquals(this.Site, null);
            set
            {
            }
        }

        [DevCoBrowsable(true), Category("Appearance"), Browsable(true), Description("Specifies whether the MDI Child Window Icons are displayed on items.")]
        public bool ShowWindowIcons
        {
            get => 
                this.m_ShowWindowIcons;
            set => 
                this.m_ShowWindowIcons = value;
        }

        [Description("Indicates maximum form caption length that will be displayed on each item. If caption length exceeds given value ... characters are added."), DefaultValue(0x16), Browsable(true), DevCoBrowsable(true), Category("Behavior")]
        public int MaxCaptionLength
        {
            get => 
                this.m_MaxCaptionLength;
            set
            {
                if (this.m_MaxCaptionLength != value)
                {
                    this.m_MaxCaptionLength = value;
                    this.RefreshMdiList();
                }
            }
        }

        [Browsable(false)]
        public bool IsInitialized =>
            this.m_Initialized;

        [Category("Mdi Support"), Description("Indicates whether flicker associated with switching maximized Mdi child forms is attempted to eliminate."), DefaultValue(true), Browsable(true), DevCoBrowsable(true)]
        public bool MdiNoFormActivateFlicker
        {
            get => 
                this.m_MdiNoFormActivateFlicker;
            set
            {
                if (this.m_MdiNoFormActivateFlicker != value)
                {
                    this.m_MdiNoFormActivateFlicker = value;
                }
            }
        }

        [Category("Mdi Support"), DefaultValue(false), Browsable(true), DevCoBrowsable(true), Description("Indicates whether numbered access keys are created for MDI Child window menu items for first 9 items.")]
        public bool CreateMdiChildAccessKeys
        {
            get => 
                this.m_CreateMdiChildAccessKeys;
            set
            {
                if (this.m_CreateMdiChildAccessKeys != value)
                {
                    this.m_CreateMdiChildAccessKeys = value;
                    this.RefreshMdiList();
                }
            }
        }
    }
}

