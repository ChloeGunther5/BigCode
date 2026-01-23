namespace FastReport.DevComponents.DotNetBar.Ribbon
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Text;
    using System.Windows.Forms;

    public class QatCustomizePanel : UserControl
    {
        public ItemPanel itemPanelCommands;
        public ItemPanel itemPanelQat;
        public ButtonX buttonAddToQat;
        public ButtonX buttonRemoveFromQat;
        public ComboBoxEx comboCategories;
        public Label labelCategories;
        public CheckBoxX checkQatBelowRibbon;
        private Hashtable m_Categories = new Hashtable();
        private bool m_DataChanged;
        private IContainer components;

        public QatCustomizePanel()
        {
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.InitializeComponent();
        }

        private void AddCheckedButtonToQat()
        {
            ButtonItem item = this.itemPanelCommands.GetChecked();
            if ((item != null) && !this.itemPanelQat.Items.Contains(item.Name))
            {
                ButtonItem item2 = item.Copy() as ButtonItem;
                item2.Checked = false;
                this.itemPanelQat.Items.Add(item2);
                item2.Checked = true;
                this.itemPanelQat.RecalcLayout();
                this.m_DataChanged = true;
                int num = this.itemPanelCommands.Items.IndexOf(item) + 1;
                if (num != this.itemPanelCommands.Items.Count)
                {
                    item = this.itemPanelCommands.Items[num] as ButtonItem;
                    if (item != null)
                    {
                        item.Checked = true;
                        this.itemPanelCommands.EnsureVisible(item);
                    }
                }
            }
        }

        private void buttonAddToQat_Click(object sender, EventArgs e)
        {
            this.AddCheckedButtonToQat();
        }

        private void buttonRemoveFromQat_Click(object sender, EventArgs e)
        {
            this.RemoveCheckedButtonFromQat();
        }

        private bool CanCustomizeItem(BaseItem item) => 
            (item != null) ? (item.CanCustomize && (!item.SystemItem && ((item.Name != "tempColorPickerItem") && (!(item is ItemContainer) && !(item is GenericItemContainer))))) : false;

        private void checkQatBelowRibbon_CheckedChanged(object sender, CheckBoxXChangeEventArgs e)
        {
            this.m_DataChanged = true;
        }

        private void comboCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.comboCategories.SelectedIndex < 0)
            {
                this.itemPanelCommands.Items.Clear();
                this.itemPanelCommands.RecalcLayout();
            }
            else
            {
                string str = this.comboCategories.Items[this.comboCategories.SelectedIndex].ToString();
                ArrayList list = this.m_Categories[str] as ArrayList;
                this.itemPanelCommands.Items.Clear();
                foreach (BaseItem item in list)
                {
                    this.itemPanelCommands.Items.Add(item);
                }
                this.itemPanelCommands.RecalcLayout();
            }
        }

        private string GetCategory(BaseItem item) => 
            (item.Category == "") ? "Unassigned" : item.Category;

        private ButtonItem GetCustomizeRepresentation(BaseItem item)
        {
            ButtonItem item2 = new ButtonItem(item.Name) {
                Text = item.Text,
                ButtonStyle = eButtonStyle.ImageAndText,
                ImagePaddingVertical = 4,
                OptionGroup = "sys",
                GlobalItem = false
            };
            if (item2.Text == "")
            {
                item2.Text = "Unassigned";
            }
            item2.Tag = item;
            if (item is ButtonItem)
            {
                ButtonItem item3 = item as ButtonItem;
                if (item3.ImageSmall != null)
                {
                    item2.Image = item3.ImageSmall;
                    if ((item3.ImageSmall.Width != 0x10) || (item3.ImageSmall.Height != 0x10))
                    {
                        item2.ImageFixedSize = new Size(0x10, 0x10);
                    }
                }
                else
                {
                    CompositeImage image = item3.GetImage(ImageState.Default, Color.Black);
                    if (image != null)
                    {
                        if (image.IsIcon)
                        {
                            item2.Icon = (Icon) image.Icon.Clone();
                        }
                        else
                        {
                            item2.Image = image.Image;
                        }
                        item2.ImageFixedSize = new Size(0x10, 0x10);
                    }
                }
            }
            else if ((item is ComboBoxItem) || ((item is TextBoxItem) || (item is ControlContainerItem)))
            {
                item2.ImagePosition = eImagePosition.Right;
                item2.Image = BarFunctions.LoadBitmap("SystemImages.QatCustomizeItemCombo.png");
            }
            return item2;
        }

        private string GetMetroToolbarCategory(string barText)
        {
            StringBuilder builder = new StringBuilder(barText.Length);
            for (int i = 0; i < barText.Length; i++)
            {
                if (barText[i] != '&')
                {
                    builder.Append(barText[i]);
                }
                else if (((i + 1) < barText.Length) && (barText[i + 1] == '&'))
                {
                    builder.Append(barText[i]);
                }
            }
            return builder.ToString();
        }

        private string GetRibbonBarCategory(string barText)
        {
            StringBuilder builder = new StringBuilder(barText.Length);
            for (int i = 0; i < barText.Length; i++)
            {
                if (barText[i] != '&')
                {
                    builder.Append(barText[i]);
                }
                else if (((i + 1) < barText.Length) && (barText[i + 1] == '&'))
                {
                    builder.Append(barText[i]);
                }
            }
            return builder.ToString();
        }

        private void InitializeComponent()
        {
            this.itemPanelCommands = new ItemPanel();
            this.itemPanelQat = new ItemPanel();
            this.buttonAddToQat = new ButtonX();
            this.buttonRemoveFromQat = new ButtonX();
            this.comboCategories = new ComboBoxEx();
            this.labelCategories = new Label();
            this.checkQatBelowRibbon = new CheckBoxX();
            base.SuspendLayout();
            this.itemPanelCommands.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.itemPanelCommands.AutoScroll = true;
            this.itemPanelCommands.BackgroundStyle.Class = ElementStyleClassKeys.ItemPanelKey;
            this.itemPanelCommands.Style = eDotNetBarStyle.StyleManagerControlled;
            this.itemPanelCommands.FadeEffect = false;
            this.itemPanelCommands.LayoutOrientation = eOrientation.Vertical;
            this.itemPanelCommands.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F";
            this.itemPanelCommands.Location = new Point(9, 0x2e);
            this.itemPanelCommands.Name = "itemPanelCommands";
            this.itemPanelCommands.Size = new Size(0xad, 0x101);
            this.itemPanelCommands.TabIndex = 2;
            this.itemPanelCommands.Text = "itemPanelCommands";
            this.itemPanelCommands.KeyUp += new KeyEventHandler(this.ItemPanelKeyUp);
            this.itemPanelCommands.ItemDoubleClick += new MouseEventHandler(this.ItemPanelCommandsDoubleClick);
            this.itemPanelQat.Anchor = AnchorStyles.Right | AnchorStyles.Bottom | AnchorStyles.Top;
            this.itemPanelQat.AutoScroll = true;
            this.itemPanelQat.BackgroundStyle.Class = ElementStyleClassKeys.ItemPanelKey;
            this.itemPanelQat.Style = eDotNetBarStyle.StyleManagerControlled;
            this.itemPanelQat.EnableDragDrop = true;
            this.itemPanelQat.FadeEffect = false;
            this.itemPanelQat.LayoutOrientation = eOrientation.Vertical;
            this.itemPanelQat.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F";
            this.itemPanelQat.Location = new Point(0x10a, 0x2e);
            this.itemPanelQat.Name = "itemPanelQat";
            this.itemPanelQat.Size = new Size(0xad, 0x101);
            this.itemPanelQat.TabIndex = 5;
            this.itemPanelQat.Text = "itemPanelCommands";
            this.itemPanelQat.DragDrop += new DragEventHandler(this.itemPanelQat_DragDrop);
            this.itemPanelQat.UserCustomize += new EventHandler(this.itemPanelQat_UserCustomize);
            this.itemPanelQat.KeyUp += new KeyEventHandler(this.ItemPanelKeyUp);
            this.itemPanelQat.ItemDoubleClick += new MouseEventHandler(this.ItemPanelQatDoubleClick);
            this.buttonAddToQat.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.buttonAddToQat.ColorTable = eButtonColor.OrangeWithBackground;
            this.buttonAddToQat.Location = new Point(0xbc, 0x7e);
            this.buttonAddToQat.Name = "buttonAddToQat";
            this.buttonAddToQat.Size = new Size(0x49, 0x15);
            this.buttonAddToQat.TabIndex = 3;
            this.buttonAddToQat.Text = "&Add >>";
            this.buttonAddToQat.Click += new EventHandler(this.buttonAddToQat_Click);
            this.buttonRemoveFromQat.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.buttonRemoveFromQat.ColorTable = eButtonColor.OrangeWithBackground;
            this.buttonRemoveFromQat.Location = new Point(0xbc, 0x99);
            this.buttonRemoveFromQat.Name = "buttonRemoveFromQat";
            this.buttonRemoveFromQat.Size = new Size(0x49, 0x15);
            this.buttonRemoveFromQat.TabIndex = 4;
            this.buttonRemoveFromQat.Text = "&Remove";
            this.buttonRemoveFromQat.Click += new EventHandler(this.buttonRemoveFromQat_Click);
            this.comboCategories.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.comboCategories.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboCategories.Location = new Point(9, 0x13);
            this.comboCategories.Name = "comboCategories";
            this.comboCategories.Size = new Size(0xad, 0x15);
            this.comboCategories.Sorted = true;
            this.comboCategories.TabIndex = 1;
            this.comboCategories.SelectedIndexChanged += new EventHandler(this.comboCategories_SelectedIndexChanged);
            this.comboCategories.Style = eDotNetBarStyle.Office2007;
            this.comboCategories.DrawMode = DrawMode.OwnerDrawFixed;
            this.comboCategories.ThemeAware = false;
            this.labelCategories.AutoSize = true;
            this.labelCategories.BackColor = Color.Transparent;
            this.labelCategories.Location = new Point(6, 3);
            this.labelCategories.Name = "labelCategories";
            this.labelCategories.Size = new Size(0x7b, 13);
            this.labelCategories.TabIndex = 0;
            this.labelCategories.Text = "&Choose commands from:";
            this.checkQatBelowRibbon.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.checkQatBelowRibbon.BackColor = Color.Transparent;
            this.checkQatBelowRibbon.Location = new Point(9, 0x137);
            this.checkQatBelowRibbon.Name = "checkQatBelowRibbon";
            this.checkQatBelowRibbon.Size = new Size(420, 0x11);
            this.checkQatBelowRibbon.TabIndex = 6;
            this.checkQatBelowRibbon.Text = "&Place Quick Access Toolbar below the Ribbon";
            this.checkQatBelowRibbon.CheckedChangedEx += new CheckBoxXChangeEventHandler(this.checkQatBelowRibbon_CheckedChanged);
            this.BackColor = Color.Transparent;
            base.Controls.Add(this.comboCategories);
            base.Controls.Add(this.checkQatBelowRibbon);
            base.Controls.Add(this.labelCategories);
            base.Controls.Add(this.buttonRemoveFromQat);
            base.Controls.Add(this.buttonAddToQat);
            base.Controls.Add(this.itemPanelQat);
            base.Controls.Add(this.itemPanelCommands);
            base.Name = "QatCustomizePanel";
            base.Size = new Size(0x1bc, 0x14e);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private bool IsSystemItem(BaseItem item) => 
            item.SystemItem || ((item is ItemContainer) || ((item is CustomizeItem) || (item is SystemCaptionItem)));

        private void ItemPanelCommandsDoubleClick(object sender, MouseEventArgs e)
        {
            this.AddCheckedButtonToQat();
        }

        private void ItemPanelKeyUp(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Up) || ((e.KeyCode == Keys.Down) || ((e.KeyCode == Keys.Left) || (e.KeyCode == Keys.Right))))
            {
                foreach (BaseItem item in (sender as ItemPanel).Items)
                {
                    ButtonItem item2 = item as ButtonItem;
                    if ((item2 != null) && (item2.IsMouseOver && !item2.Checked))
                    {
                        item2.Checked = true;
                        break;
                    }
                }
            }
        }

        private void itemPanelQat_DragDrop(object sender, DragEventArgs e)
        {
            this.m_DataChanged = true;
        }

        private void itemPanelQat_UserCustomize(object sender, EventArgs e)
        {
            this.m_DataChanged = true;
        }

        private void ItemPanelQatDoubleClick(object sender, MouseEventArgs e)
        {
            this.RemoveCheckedButtonFromQat();
        }

        private void LoadByCategory(BaseItem item)
        {
            if (this.CanCustomizeItem(item))
            {
                string category = this.GetCategory(item);
                ArrayList list = this.m_Categories[category] as ArrayList;
                if (list == null)
                {
                    list = new ArrayList();
                    this.m_Categories.Add(category, list);
                }
                list.Add(this.GetCustomizeRepresentation(item));
            }
            foreach (BaseItem item2 in item.SubItems)
            {
                this.LoadByCategory(item2);
            }
            if (item is GalleryContainer)
            {
                foreach (BaseItem item3 in (item as GalleryContainer).PopupGalleryItems)
                {
                    this.LoadByCategory(item3);
                }
            }
        }

        private void LoadByCategory(MetroShell tab)
        {
            foreach (IOwner owner in tab.RegisteredToolbars)
            {
                if (owner is MetroToolbar)
                {
                    this.LoadByCategory((MetroToolbar) owner);
                }
            }
            BaseItem applicationButton = tab.GetApplicationButton();
            if (applicationButton != null)
            {
                this.LoadByCategory(applicationButton);
            }
        }

        private void LoadByCategory(MetroToolbar toolbar)
        {
            foreach (BaseItem item in toolbar.Items)
            {
                this.LoadByCategory(item);
            }
            foreach (BaseItem item2 in toolbar.ExtraItems)
            {
                this.LoadByCategory(item2);
            }
        }

        private void LoadByCategory(RibbonBar bar)
        {
            foreach (BaseItem item in bar.Items)
            {
                this.LoadByCategory(item);
            }
        }

        private void LoadByCategory(RibbonControl rc)
        {
            foreach (Control control in rc.Controls)
            {
                this.LoadByCategory(control);
            }
            BaseItem applicationButton = rc.GetApplicationButton();
            if (applicationButton != null)
            {
                this.LoadByCategory(applicationButton);
            }
        }

        private void LoadByCategory(Control panel)
        {
            if (panel is RibbonBar)
            {
                this.LoadByCategory(panel as RibbonBar);
            }
            foreach (Control control in panel.Controls)
            {
                this.LoadByCategory(control);
            }
        }

        private void LoadByMetroToolbar(MetroShell rc)
        {
            foreach (IOwner owner in rc.RegisteredToolbars)
            {
                if (owner is MetroToolbar)
                {
                    this.LoadByMetroToolbar((MetroToolbar) owner);
                }
            }
            BaseItem applicationButton = rc.GetApplicationButton();
            if (applicationButton != null)
            {
                this.LoadByRibbonBar(applicationButton, this.GetMetroToolbarCategory(applicationButton.Text));
            }
        }

        private void LoadByMetroToolbar(MetroToolbar bar)
        {
            foreach (BaseItem item in bar.Items)
            {
                this.LoadByRibbonBar(item, this.GetMetroToolbarCategory(bar.Text));
            }
            foreach (BaseItem item2 in bar.ExtraItems)
            {
                this.LoadByRibbonBar(item2, this.GetMetroToolbarCategory(bar.Text));
            }
        }

        private void LoadByRibbonBar(RibbonBar bar)
        {
            foreach (BaseItem item in bar.Items)
            {
                this.LoadByRibbonBar(item, this.GetRibbonBarCategory(bar.Text));
            }
        }

        private void LoadByRibbonBar(RibbonControl rc)
        {
            foreach (Control control in rc.Controls)
            {
                this.LoadByRibbonBar(control);
            }
            BaseItem applicationButton = rc.GetApplicationButton();
            if (applicationButton != null)
            {
                this.LoadByRibbonBar(applicationButton, this.GetRibbonBarCategory(applicationButton.Text));
            }
        }

        private void LoadByRibbonBar(Control panel)
        {
            if (panel is RibbonBar)
            {
                this.LoadByRibbonBar(panel as RibbonBar);
            }
            foreach (Control control in panel.Controls)
            {
                this.LoadByRibbonBar(control);
            }
        }

        private void LoadByRibbonBar(BaseItem item, string category)
        {
            if (this.CanCustomizeItem(item))
            {
                ArrayList list = this.m_Categories[category] as ArrayList;
                if (list == null)
                {
                    list = new ArrayList();
                    this.m_Categories.Add(category, list);
                }
                list.Add(this.GetCustomizeRepresentation(item));
            }
            foreach (BaseItem item2 in item.SubItems)
            {
                this.LoadByRibbonBar(item2, category);
            }
            if (item is GalleryContainer)
            {
                foreach (BaseItem item3 in (item as GalleryContainer).PopupGalleryItems)
                {
                    this.LoadByRibbonBar(item3, category);
                }
            }
        }

        private void LoadCategories()
        {
            this.comboCategories.Items.Clear();
            foreach (string str in this.m_Categories.Keys)
            {
                this.comboCategories.Items.Add(str);
            }
            if (this.comboCategories.Items.Count > 0)
            {
                this.comboCategories.SelectedIndex = 0;
            }
        }

        public void LoadItems(MetroShell tab)
        {
            this.m_Categories.Clear();
            this.itemPanelCommands.Items.Clear();
            this.itemPanelQat.Items.Clear();
            this.LoadQatItems(tab);
            if (tab.CategorizeMode == eMetroCategorizeMode.Categories)
            {
                this.LoadByCategory(tab);
            }
            else
            {
                this.LoadByMetroToolbar(tab);
            }
            this.LoadCategories();
            this.checkQatBelowRibbon.Visible = false;
            this.m_DataChanged = false;
        }

        public void LoadItems(RibbonControl rc)
        {
            this.m_Categories.Clear();
            this.itemPanelCommands.Items.Clear();
            this.itemPanelQat.Items.Clear();
            this.LoadQatItems(rc);
            if (rc.CategorizeMode == eCategorizeMode.Categories)
            {
                this.LoadByCategory(rc);
            }
            else
            {
                this.LoadByRibbonBar(rc);
            }
            this.LoadCategories();
            this.checkQatBelowRibbon.Checked = rc.QatPositionedBelowRibbon;
            this.checkQatBelowRibbon.Visible = rc.EnableQatPlacement;
            this.m_DataChanged = false;
        }

        private void LoadQatItems(MetroShell tab)
        {
            int count = tab.QuickToolbarItems.Count;
            int num2 = 0;
            BaseItem applicationButton = tab.GetApplicationButton();
            if (applicationButton != null)
            {
                num2 = tab.QuickToolbarItems.IndexOf(applicationButton) + 1;
            }
            for (int i = num2; i < count; i++)
            {
                BaseItem item = tab.QuickToolbarItems[i];
                if (!this.IsSystemItem(item))
                {
                    BaseItem customizeRepresentation = this.GetCustomizeRepresentation(item);
                    customizeRepresentation.Tag = null;
                    if (!item.CanCustomize)
                    {
                        customizeRepresentation.Visible = false;
                    }
                    this.itemPanelQat.Items.Add(customizeRepresentation);
                }
            }
        }

        private void LoadQatItems(RibbonControl rc)
        {
            int count = rc.QuickToolbarItems.Count;
            int num2 = 0;
            BaseItem applicationButton = rc.GetApplicationButton();
            if (applicationButton != null)
            {
                num2 = rc.QuickToolbarItems.IndexOf(applicationButton) + 1;
            }
            for (int i = num2; i < count; i++)
            {
                BaseItem item = rc.QuickToolbarItems[i];
                if (!this.IsSystemItem(item))
                {
                    BaseItem customizeRepresentation = this.GetCustomizeRepresentation(item);
                    customizeRepresentation.Tag = null;
                    if (!item.CanCustomize)
                    {
                        customizeRepresentation.Visible = false;
                    }
                    this.itemPanelQat.Items.Add(customizeRepresentation);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if ((this.BackColor == Color.Transparent) || (this.BackColor.A < 0xff))
            {
                base.OnPaintBackground(e);
            }
            if (this.BackColor != Color.Transparent)
            {
                DisplayHelp.FillRectangle(e.Graphics, base.ClientRectangle, this.BackColor);
            }
        }

        private void RemoveCheckedButtonFromQat()
        {
            ButtonItem item = this.itemPanelQat.GetChecked();
            if (item != null)
            {
                int index = this.itemPanelQat.Items.IndexOf(item);
                this.itemPanelQat.Items.Remove(item);
                if ((index >= 0) && (this.itemPanelQat.Items.Count > 0))
                {
                    if ((index + 1) >= this.itemPanelQat.Items.Count)
                    {
                        index = this.itemPanelQat.Items.Count - 1;
                    }
                    item = this.itemPanelQat.Items[index] as ButtonItem;
                    if (item != null)
                    {
                        item.Checked = true;
                        this.itemPanelQat.EnsureVisible(item);
                    }
                }
                this.itemPanelQat.RecalcLayout();
                this.m_DataChanged = true;
            }
        }

        [DefaultValue(false), Browsable(false)]
        public bool DataChanged
        {
            get => 
                this.m_DataChanged;
            set => 
                this.m_DataChanged = value;
        }
    }
}

