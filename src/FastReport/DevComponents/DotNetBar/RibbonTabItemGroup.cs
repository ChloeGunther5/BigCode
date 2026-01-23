namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false), TypeConverter("FastReport.DevComponents.DotNetBar.Design.RibbonTabItemGroupConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DesignTimeVisible(false)]
    public class RibbonTabItemGroup : Component
    {
        private ElementStyle m_Style = new ElementStyle();
        private string m_GroupTitle = "";
        private RibbonStrip m_ParentRibbonStrip;
        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ArrayList DisplayPositions = new ArrayList();
        private eRibbonTabGroupColor m_Color;
        private string m_Name = "";
        private string m_CustomColorName = "";

        public RibbonTabItemGroup()
        {
            this.m_Style.StyleChanged += new EventHandler(this.StyleChanged);
        }

        public void SelectFirstTab()
        {
            if (this.m_ParentRibbonStrip != null)
            {
                foreach (BaseItem item in this.m_ParentRibbonStrip.Items)
                {
                    if (item is RibbonTabItem)
                    {
                        RibbonTabItem item2 = item as RibbonTabItem;
                        if (ReferenceEquals(item2.Group, this) && item2.Visible)
                        {
                            item2.Checked = true;
                            break;
                        }
                    }
                }
            }
        }

        private void StyleChanged(object sender, EventArgs e)
        {
            if (this.m_ParentRibbonStrip != null)
            {
                this.m_ParentRibbonStrip.Refresh();
            }
        }

        public override string ToString() => 
            (this.m_GroupTitle.Length <= 0) ? base.ToString() : this.m_GroupTitle;

        [DefaultValue(0), Description("Indicates predefined color of the group when Office 12 style is used."), Category("Appearance"), Browsable(true)]
        public eRibbonTabGroupColor Color
        {
            get => 
                this.m_Color;
            set
            {
                if (this.m_Color != value)
                {
                    this.m_Color = value;
                    if (this.ParentRibbonStrip != null)
                    {
                        this.ParentRibbonStrip.Invalidate();
                    }
                }
            }
        }

        [Category("Appearance"), Description("Indicates custom color table name for the button when Office 2007 style is used."), DefaultValue(""), Browsable(true), DevCoBrowsable(false)]
        public string CustomColorName
        {
            get => 
                this.m_CustomColorName;
            set
            {
                this.m_CustomColorName = value;
                if (this.ParentRibbonStrip != null)
                {
                    this.ParentRibbonStrip.Invalidate();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Background"), Browsable(false), Description("Gets the style for tab group.")]
        public ElementStyle Style =>
            this.m_Style;

        [Localizable(true), DevCoBrowsable(true), DefaultValue(""), Browsable(true)]
        public string GroupTitle
        {
            get => 
                this.m_GroupTitle;
            set
            {
                this.m_GroupTitle = value;
                if (base.DesignMode && (this.m_ParentRibbonStrip != null))
                {
                    this.m_ParentRibbonStrip.RecalcLayout();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        internal RibbonStrip ParentRibbonStrip
        {
            get => 
                this.m_ParentRibbonStrip;
            set
            {
                this.m_ParentRibbonStrip = value;
                if (this.m_ParentRibbonStrip != null)
                {
                    this.m_Style.SetColorScheme(this.m_ParentRibbonStrip.ColorScheme);
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool Visible
        {
            get
            {
                if (this.m_ParentRibbonStrip == null)
                {
                    return true;
                }
                bool flag = false;
                foreach (BaseItem item in this.m_ParentRibbonStrip.Items)
                {
                    if (item is RibbonTabItem)
                    {
                        RibbonTabItem item2 = item as RibbonTabItem;
                        if (ReferenceEquals(item2.Group, this) && item2.Visible)
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                return flag;
            }
            set
            {
                if (this.m_ParentRibbonStrip != null)
                {
                    foreach (BaseItem item in this.m_ParentRibbonStrip.Items)
                    {
                        if (item is RibbonTabItem)
                        {
                            RibbonTabItem item2 = item as RibbonTabItem;
                            if (ReferenceEquals(item2.Group, this))
                            {
                                item2.Visible = value;
                            }
                        }
                    }
                    this.m_ParentRibbonStrip.RecalcLayout();
                }
            }
        }

        [Browsable(false)]
        public bool IsTabFromGroupSelected
        {
            get
            {
                bool flag;
                if (this.m_ParentRibbonStrip == null)
                {
                    return false;
                }
                using (IEnumerator enumerator = this.m_ParentRibbonStrip.Items.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            BaseItem current = (BaseItem) enumerator.Current;
                            if (!(current is RibbonTabItem))
                            {
                                continue;
                            }
                            RibbonTabItem item2 = current as RibbonTabItem;
                            if (!ReferenceEquals(item2.Group, this) || !item2.Checked)
                            {
                                continue;
                            }
                            flag = true;
                        }
                        else
                        {
                            return false;
                        }
                        break;
                    }
                }
                return flag;
            }
        }

        [Category("Design"), Description("Indicates the name used to identify the group."), Browsable(false)]
        public string Name
        {
            get
            {
                if (this.Site != null)
                {
                    this.m_Name = this.Site.Name;
                }
                return this.m_Name;
            }
            set
            {
                if (this.Site != null)
                {
                    this.Site.Name = value;
                }
                if (value == null)
                {
                    this.m_Name = "";
                }
                else
                {
                    this.m_Name = value;
                }
            }
        }

        [Browsable(false)]
        public Rectangle[] TitleBounds =>
            (Rectangle[]) this.DisplayPositions.ToArray(typeof(Rectangle));
    }
}

