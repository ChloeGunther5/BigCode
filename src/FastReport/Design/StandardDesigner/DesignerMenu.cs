namespace FastReport.Design.StandardDesigner
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Design.ToolWindows;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Forms;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using VFrm7NH3fRSC7VZeRUo;

    [ToolboxItem(false)]
    public class DesignerMenu : Bar, IDesignerPlugin
    {
        private FastReport.Design.Designer I0WwjCPsNB;
        public ButtonItem miFile;
        public ButtonItem miFileNew;
        public ButtonItem miFileOpen;
        public ButtonItem miFileClose;
        public ButtonItem miFileSave;
        public ButtonItem miFileSaveAs;
        public ButtonItem miFileSaveAll;
        public ButtonItem miFilePageSetup;
        public ButtonItem miFilePrinterSetup;
        public ButtonItem miFilePreview;
        public ButtonItem miFileSelectLanguage;
        public ButtonItem miFileExit;
        public ButtonItem miEdit;
        public ButtonItem miEditUndo;
        public ButtonItem miEditRedo;
        public ButtonItem miEditCut;
        public ButtonItem miEditCopy;
        public ButtonItem miEditPaste;
        public ButtonItem miEditDelete;
        public ButtonItem miEditDeletePage;
        public ButtonItem miEditSelectAll;
        public ButtonItem miEditGroup;
        public ButtonItem miEditUngroup;
        public ButtonItem miEditFind;
        public ButtonItem miEditReplace;
        public ButtonItem miView;
        public ButtonItem miViewToolbars;
        public ButtonItem miViewStartPage;
        public ButtonItem miViewOptions;
        public ButtonItem miInsert;
        public ButtonItem miReport;
        public ButtonItem miReportOptions;
        public ButtonItem miData;
        public ButtonItem miDataChoose;
        public ButtonItem miDataAdd;
        public ButtonItem miDataShowData;
        public ButtonItem miWindow;
        public ButtonItem miWindowCloseAll;
        public ButtonItem miHelp;
        public ButtonItem miHelpContents;
        public ButtonItem miHelpAbout;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DesignerMenu(FastReport.Design.Designer designer)
        {
            this.I0WwjCPsNB = designer;
            base.set_Name("MainMenu");
            this.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            base.set_MenuBar(true);
            base.set_BarType(1);
            this.Dock = DockStyle.Top;
            this.miFile = this.CreateMenuItem();
            this.miFileNew = this.CreateMenuItem(new EventHandler(this.Designer.cmdNew.Invoke));
            this.miFileOpen = this.CreateMenuItem(Res.GetImage(1), new EventHandler(this.Designer.cmdOpen.Invoke));
            this.miFileClose = this.CreateMenuItem(new EventHandler(this.Designer.cmdClose.Invoke));
            this.miFileSave = this.CreateMenuItem(Res.GetImage(2), new EventHandler(this.Designer.cmdSave.Invoke));
            this.miFileSave.set_BeginGroup(true);
            this.miFileSaveAs = this.CreateMenuItem(new EventHandler(this.Designer.cmdSaveAs.Invoke));
            this.miFileSaveAll = this.CreateMenuItem(Res.GetImage(0xb2), new EventHandler(this.Designer.cmdSaveAll.Invoke));
            this.miFilePageSetup = this.CreateMenuItem(new EventHandler(this.Designer.cmdPageSetup.Invoke));
            this.miFilePageSetup.set_BeginGroup(true);
            this.miFilePrinterSetup = this.CreateMenuItem(new EventHandler(this.Designer.cmdPrinterSetup.Invoke));
            this.miFilePreview = this.CreateMenuItem(Res.GetImage(3), new EventHandler(this.Designer.cmdPreview.Invoke));
            this.miFileSelectLanguage = this.CreateMenuItem(new EventHandler(this.Designer.cmdSelectLanguage.Invoke));
            this.miFileSelectLanguage.set_BeginGroup(true);
            this.miFileExit = this.CreateMenuItem(new EventHandler(this.Designer.gQI2SzKCLiD));
            this.miFileExit.set_BeginGroup(true);
            this.miEdit = this.CreateMenuItem();
            this.miEditUndo = this.CreateMenuItem(Res.GetImage(8), new EventHandler(this.Designer.cmdUndo.Invoke));
            this.miEditRedo = this.CreateMenuItem(Res.GetImage(9), new EventHandler(this.Designer.cmdRedo.Invoke));
            this.miEditCut = this.CreateMenuItem(Res.GetImage(5), new EventHandler(this.Designer.cmdCut.Invoke));
            this.miEditCut.set_BeginGroup(true);
            this.miEditCopy = this.CreateMenuItem(Res.GetImage(6), new EventHandler(this.Designer.cmdCopy.Invoke));
            this.miEditPaste = this.CreateMenuItem(Res.GetImage(7), new EventHandler(this.Designer.cmdPaste.Invoke));
            this.miEditDelete = this.CreateMenuItem(Res.GetImage(0x33), new EventHandler(this.Designer.cmdDelete.Invoke));
            this.miEditDeletePage = this.CreateMenuItem(Res.GetImage(12), new EventHandler(this.Designer.cmdDeletePage.Invoke));
            this.miEditSelectAll = this.CreateMenuItem(new EventHandler(this.Designer.cmdSelectAll.Invoke));
            this.miEditGroup = this.CreateMenuItem(Res.GetImage(0x11), new EventHandler(this.Designer.cmdGroup.Invoke));
            this.miEditGroup.set_BeginGroup(true);
            this.miEditUngroup = this.CreateMenuItem(Res.GetImage(0x10), new EventHandler(this.Designer.cmdUngroup.Invoke));
            this.miEditFind = this.CreateMenuItem(Res.GetImage(0xb5), new EventHandler(this.Designer.cmdFind.Invoke));
            this.miEditFind.set_BeginGroup(true);
            this.miEditReplace = this.CreateMenuItem(new EventHandler(this.Designer.cmdReplace.Invoke));
            this.miView = this.CreateMenuItem();
            this.miViewStartPage = this.CreateMenuItem(Res.GetImage(0xb3), new EventHandler(this.Designer.cmdViewStartPage.Invoke));
            this.miViewToolbars = this.CreateMenuItem();
            this.miViewToolbars.set_BeginGroup(true);
            this.miViewOptions = this.CreateMenuItem(new EventHandler(this.Designer.cmdOptions.Invoke));
            this.miViewOptions.set_BeginGroup(true);
            this.miInsert = this.CreateMenuItem();
            this.miReport = this.CreateMenuItem();
            this.miReportOptions = this.CreateMenuItem(new EventHandler(this.Designer.cmdReportSettings.Invoke));
            this.miReportOptions.set_BeginGroup(true);
            this.miData = this.CreateMenuItem();
            this.miDataChoose = this.CreateMenuItem(new EventHandler(this.Designer.cmdChooseData.Invoke));
            this.miDataAdd = this.CreateMenuItem(Res.GetImage(0x89), new EventHandler(this.Designer.cmdAddData.Invoke));
            this.miDataShowData = this.CreateMenuItem(Res.GetImage(0x48), new EventHandler(this.x7ywOnr5Vq));
            this.miWindow = this.CreateMenuItem();
            this.miWindowCloseAll = this.CreateMenuItem(Res.GetImage(0xca), new EventHandler(this.Designer.cmdCloseAll.Invoke));
            this.miWindowCloseAll.set_BeginGroup(true);
            this.miHelp = this.CreateMenuItem();
            this.miHelpContents = this.CreateMenuItem(Res.GetImage(90), new EventHandler(this.Designer.cmdHelpContents.Invoke));
            this.miHelpAbout = this.CreateMenuItem(new EventHandler(this.Designer.cmdAbout.Invoke));
            this.miHelpAbout.set_BeginGroup(true);
            BaseItem[] itemArray = new BaseItem[] { this.miFile, this.miEdit, this.miView, this.miInsert, this.miReport, this.miData, this.miWindow, this.miHelp };
            base.get_Items().AddRange(itemArray);
            BaseItem[] itemArray2 = new BaseItem[] { this.miFileNew, this.miFileOpen, this.miFileClose, this.miFileSave, this.miFileSaveAs, this.miFileSaveAll, this.miFilePageSetup, this.miFilePrinterSetup, this.miFilePreview };
            itemArray2[9] = this.miFileSelectLanguage;
            itemArray2[10] = this.miFileExit;
            this.miFile.get_SubItems().AddRange(itemArray2);
            BaseItem[] itemArray3 = new BaseItem[] { this.miEditUndo, this.miEditRedo, this.miEditCut, this.miEditCopy, this.miEditPaste, this.miEditDelete, this.miEditDeletePage, this.miEditSelectAll, this.miEditGroup };
            itemArray3[9] = this.miEditUngroup;
            itemArray3[10] = this.miEditFind;
            itemArray3[11] = this.miEditReplace;
            this.miEdit.get_SubItems().AddRange(itemArray3);
            BaseItem[] itemArray4 = new BaseItem[] { this.miViewStartPage, this.miViewToolbars, this.miViewOptions };
            this.miView.get_SubItems().AddRange(itemArray4);
            this.miInsert.get_SubItems().Add(new ButtonItem());
            this.miReport.get_SubItems().Add(this.miReportOptions);
            BaseItem[] itemArray5 = new BaseItem[] { this.miDataChoose, this.miDataAdd, this.miDataShowData };
            this.miData.get_SubItems().AddRange(itemArray5);
            this.miWindow.get_SubItems().Add(this.miWindowCloseAll);
            BaseItem[] itemArray6 = new BaseItem[] { this.miHelpContents, this.miHelpAbout };
            this.miHelp.get_SubItems().AddRange(itemArray6);
            this.miFileOpen.get_Shortcuts().Add(0x2004f);
            this.miFileSave.get_Shortcuts().Add(0x20053);
            this.miFileSaveAll.get_Shortcuts().Add(0x30053);
            this.miFilePreview.get_Shortcuts().Add(0x20050);
            this.miEditUndo.get_Shortcuts().Add(0x2005a);
            this.miEditRedo.get_Shortcuts().Add(0x20059);
            this.miEditCut.set_AlternateShortCutText("Ctrl+X");
            this.miEditCopy.set_AlternateShortCutText("Ctrl+C");
            this.miEditPaste.set_AlternateShortCutText("Ctrl+V");
            this.miEditFind.get_Shortcuts().Add(0x20046);
            this.miEditReplace.get_Shortcuts().Add(0x20048);
            this.miHelpContents.get_Shortcuts().Add(0x70);
            this.miFile.add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.MVZw7aUAOh));
            this.miEdit.add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.rtTw4qVBSh));
            this.miInsert.add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.CbTw1fFZ6U));
            this.miView.add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.mCQwvZ3HY2));
            this.miWindow.add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.VaGwNZl6LP));
            this.Localize();
            this.Designer.Controls.Add(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CbTw1fFZ6U(object  , PopupOpenEventArgs  )
        {
            this.miInsert.get_SubItems().Clear();
            this.MUCwSdoIJL();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ButtonItem CreateMenuItem() => 
            this.CreateMenuItem(null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ButtonItem CreateMenuItem(EventHandler click) => 
            this.CreateMenuItem(null, "", click);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ButtonItem CreateMenuItem(Image image, EventHandler click) => 
            this.CreateMenuItem(image, "", click);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ButtonItem CreateMenuItem(string text, EventHandler click) => 
            this.CreateMenuItem(null, text, click);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ButtonItem CreateMenuItem(Image image, string text, EventHandler click)
        {
            ButtonItem item = new ButtonItem();
            item.set_Image(image);
            item.set_Text(text);
            if (click != null)
            {
                item.add_Click(click);
            }
            return item;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void F3FwMMhwTA()
        {
            this.miFileNew.set_Enabled(this.Designer.cmdNew.Enabled);
            this.miFileOpen.set_Enabled(this.Designer.cmdOpen.Enabled);
            this.miFileClose.set_Enabled(this.Designer.cmdClose.Enabled);
            this.miFileClose.set_Visible(this.Designer.MdiMode);
            this.miFileSave.set_Enabled(this.Designer.cmdSave.Enabled);
            this.miFileSaveAs.set_Enabled(this.Designer.cmdSaveAs.Enabled);
            this.miFileSaveAll.set_Visible(this.Designer.MdiMode);
            this.miFileSaveAll.set_Enabled(this.Designer.cmdSaveAll.Enabled);
            this.miFilePageSetup.set_Enabled(this.Designer.cmdPageSetup.Enabled);
            this.miFilePrinterSetup.set_Enabled(this.Designer.cmdPrinterSetup.Enabled);
            this.miFilePreview.set_Enabled(this.Designer.cmdPreview.Enabled);
            this.miEditUndo.set_Enabled(this.Designer.cmdUndo.Enabled);
            this.miEditRedo.set_Enabled(this.Designer.cmdRedo.Enabled);
            this.miEditCut.set_Enabled(this.Designer.cmdCut.Enabled);
            this.miEditCopy.set_Enabled(this.Designer.cmdCopy.Enabled);
            this.miEditDeletePage.set_Enabled(this.Designer.cmdDeletePage.Enabled);
            this.miEditDelete.set_Enabled(this.Designer.cmdDelete.Enabled);
            this.miEditSelectAll.set_Enabled(this.Designer.cmdSelectAll.Enabled);
            this.miEditGroup.set_Enabled(this.Designer.cmdGroup.Enabled);
            this.miEditUngroup.set_Enabled(this.Designer.cmdUngroup.Enabled);
            this.miEditFind.set_Enabled(this.Designer.cmdFind.Enabled);
            this.miEditReplace.set_Enabled(this.Designer.cmdReplace.Enabled);
            this.miInsert.set_Visible(this.Designer.cmdInsert.Enabled);
            this.miDataChoose.set_Enabled(this.Designer.cmdChooseData.Enabled);
            this.miDataAdd.set_Enabled(this.Designer.cmdAddData.Enabled);
            this.miReportOptions.set_Enabled(this.Designer.cmdReportSettings.Enabled);
            this.miViewStartPage.set_Visible(this.Designer.MdiMode);
            this.miWindow.set_Visible(this.Designer.MdiMode);
            this.miHelpContents.set_Enabled(this.Designer.cmdHelpContents.Enabled);
            this.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gCkwRCh9e9(object  , EventArgs  )
        {
            ObjectInfo info = (  as ButtonItem).get_Tag() as ObjectInfo;
            this.Designer.SMT2ScEYpxl(info, InsertFrom.NewObject);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual DesignerOptionsPage GetOptionsPage() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Localize()
        {
            MyRes res = new MyRes("Designer,Menu");
            this.miFile.set_Text(res.Get("File"));
            this.miFileNew.set_Text(res.Get("File,New"));
            this.miFileOpen.set_Text(res.Get("File,Open"));
            this.miFileClose.set_Text(res.Get("File,Close"));
            this.miFileSave.set_Text(res.Get("File,Save"));
            this.miFileSaveAs.set_Text(res.Get("File,SaveAs"));
            this.miFileSaveAll.set_Text(res.Get("File,SaveAll"));
            this.miFilePageSetup.set_Text(res.Get("File,PageSetup"));
            this.miFilePrinterSetup.set_Text(res.Get("File,PrinterSetup"));
            this.miFilePreview.set_Text(res.Get("File,Preview"));
            this.miFileSelectLanguage.set_Text(res.Get("File,SelectLanguage"));
            this.miFileExit.set_Text(res.Get("File,Exit"));
            this.miEdit.set_Text(res.Get("Edit"));
            this.miEditUndo.set_Text(res.Get("Edit,Undo"));
            this.miEditRedo.set_Text(res.Get("Edit,Redo"));
            this.miEditCut.set_Text(res.Get("Edit,Cut"));
            this.miEditCopy.set_Text(res.Get("Edit,Copy"));
            this.miEditPaste.set_Text(res.Get("Edit,Paste"));
            this.miEditDelete.set_Text(res.Get("Edit,Delete"));
            this.miEditDeletePage.set_Text(res.Get("Edit,DeletePage"));
            this.miEditSelectAll.set_Text(res.Get("Edit,SelectAll"));
            this.miEditGroup.set_Text(res.Get("Edit,Group"));
            this.miEditUngroup.set_Text(res.Get("Edit,Ungroup"));
            this.miEditFind.set_Text(res.Get("Edit,Find"));
            this.miEditReplace.set_Text(res.Get("Edit,Replace"));
            this.miInsert.set_Text(res.Get("Insert"));
            this.miReport.set_Text(res.Get("Report"));
            this.miReportOptions.set_Text(res.Get("Report,Options"));
            this.miData.set_Text(res.Get("Data"));
            this.miDataChoose.set_Text(res.Get("Data,Choose"));
            this.miDataAdd.set_Text(res.Get("Data,Add"));
            this.miDataShowData.set_Text(res.Get("Data,ShowData"));
            this.miView.set_Text(res.Get("View"));
            this.miViewToolbars.set_Text(res.Get("View,Toolbars"));
            this.miViewStartPage.set_Text(res.Get("View,StartPage"));
            this.miViewOptions.set_Text(res.Get("View,Options"));
            this.miWindow.set_Text(res.Get("Window"));
            this.miWindowCloseAll.set_Text(res.Get("Window,CloseAll"));
            this.miHelp.set_Text(res.Get("Help"));
            this.miHelpContents.set_Text(res.Get("Help,Contents"));
            this.miHelpAbout.set_Text(res.Get("Help,About"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Lock()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mCQwvZ3HY2(object  , PopupOpenEventArgs  )
        {
            while (this.miView.get_SubItems().get_Item(0) != this.miViewStartPage)
            {
                this.miView.get_SubItems().get_Item(0).Dispose();
                this.miView.get_SubItems().RemoveAt(0);
            }
            foreach (IDesignerPlugin plugin in this.Designer.Plugins)
            {
                if (plugin is ToolWindowBase)
                {
                    ButtonItem item = new ButtonItem();
                    item.set_Text((plugin as ToolWindowBase).get_Text());
                    item.set_Image((plugin as ToolWindowBase).get_Image());
                    eShortcut shortcut = (plugin as ToolWindowBase).Shortcut;
                    if (shortcut != null)
                    {
                        item.get_Shortcuts().Add(shortcut);
                    }
                    item.set_Tag(plugin);
                    item.add_Click(new EventHandler(this.qe6wLp0WLU));
                    this.miView.get_SubItems().Insert(0, item);
                }
            }
            this.miViewToolbars.get_SubItems().Clear();
            foreach (IDesignerPlugin plugin2 in this.Designer.Plugins)
            {
                if (plugin2 is ToolbarBase)
                {
                    ButtonItem item2 = new ButtonItem();
                    item2.set_Text((plugin2 as ToolbarBase).Text);
                    item2.set_Tag(plugin2);
                    item2.set_Checked((plugin2 as ToolbarBase).get_Visible());
                    item2.set_AutoCheckOnClick(true);
                    item2.add_Click(new EventHandler(this.ng4wTTjIKf));
                    this.miViewToolbars.get_SubItems().Add(item2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MUCwSdoIJL()
        {
            if ((this.Designer.hAp27oTompN() != null) && (this.Designer.hAp27oTompN().zvj2o2lR4KP() != null))
            {
                ObjectInfo info = RegisteredObjects.H3oIAMctmIp(this.Designer.hAp27oTompN().zvj2o2lR4KP());
                if (info != null)
                {
                    this.QCwwiePAY5(info, this.miInsert.get_SubItems());
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MVZw7aUAOh(object  , PopupOpenEventArgs  )
        {
            int index = this.miFile.get_SubItems().IndexOf(this.miFileSelectLanguage) + 1;
            while (this.miFile.get_SubItems().get_Item(index) != this.miFileExit)
            {
                this.miFile.get_SubItems().get_Item(index).Dispose();
                this.miFile.get_SubItems().RemoveAt(index);
            }
            if (this.Designer.cmdRecentFiles.Enabled && (this.Designer.RecentFiles.Count > 0))
            {
                foreach (string str in this.Designer.RecentFiles)
                {
                    ButtonItem item = new ButtonItem();
                    item.set_Text(str);
                    item.add_Click(new EventHandler(this.QAgwsn5dJP));
                    this.miFile.get_SubItems().Insert(index, item);
                }
                index = this.miFile.get_SubItems().IndexOf(this.miFileSelectLanguage) + 1;
                (this.miFile.get_SubItems().get_Item(index) as ButtonItem).set_BeginGroup(true);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ng4wTTjIKf(object  , EventArgs  )
        {
            ToolbarBase base2 = (  as ButtonItem).get_Tag() as ToolbarBase;
            base2.set_Visible(!base2.get_Visible());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QAgwsn5dJP(object  , EventArgs  )
        {
            this.Designer.UpdatePlugins(null);
            this.Designer.cmdOpen.LoadFile((  as ButtonItem).get_Text());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QCwwiePAY5(ObjectInfo  , SubItemsCollection  )
        {
            foreach (ObjectInfo info in  .Items)
            {
                ButtonItem item = new ButtonItem();
                item.set_Text(Res.TryGet(info.Text));
                item.set_Tag(info);
                 .Add(item);
                if (info.Items.Count > 0)
                {
                    this.QCwwiePAY5(info, item.get_SubItems());
                    continue;
                }
                item.set_Image(info.Image);
                item.add_Click(new EventHandler(this.gCkwRCh9e9));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qe6wLp0WLU(object  , EventArgs  )
        {
            ((  as ButtonItem).get_Tag() as ToolWindowBase).Show();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RestoreState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rtTw4qVBSh(object  , PopupOpenEventArgs  )
        {
            this.miEditPaste.set_Enabled(this.Designer.cmdPaste.Enabled);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SaveState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SelectionChanged()
        {
            this.F3FwMMhwTA();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Unlock()
        {
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateContent()
        {
            this.F3FwMMhwTA();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateUIStyle()
        {
            base.set_Style(UIStyleUtils.GetDotNetBarStyle(this.Designer.UIStyle));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VaGwNZl6LP(object  , PopupOpenEventArgs  )
        {
            while (this.miWindow.get_SubItems().get_Item(0) != this.miWindowCloseAll)
            {
                this.miWindow.get_SubItems().get_Item(0).Dispose();
                this.miWindow.get_SubItems().RemoveAt(0);
            }
            int num = 0;
            foreach (MtnZLNHIyeQj1IO87JF qjiojf in this.Designer.cS027lEHExO())
            {
                ButtonItem item = new ButtonItem();
                item.set_Text((num + 1).ToString() + " " + qjiojf.get_Text());
                item.set_Tag(qjiojf);
                item.set_Checked(object.ReferenceEquals(qjiojf, this.Designer.hAp27oTompN()));
                item.add_Click(new EventHandler(this.WqIwtt4wZA));
                this.miWindow.get_SubItems().Insert(num, item);
                num++;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WqIwtt4wZA(object  , EventArgs  )
        {
            ((  as ButtonItem).get_Tag() as MtnZLNHIyeQj1IO87JF).CQ72VLyLkf8();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void x7ywOnr5Vq(object  , EventArgs  )
        {
            (this.Designer.Plugins.Find("DictionaryWindow") as ToolWindowBase).Show();
        }

        internal FastReport.Design.Designer Designer =>
            this.I0WwjCPsNB;

        public string PluginName =>
            base.get_Name();
    }
}

