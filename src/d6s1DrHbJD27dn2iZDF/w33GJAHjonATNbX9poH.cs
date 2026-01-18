namespace d6s1DrHbJD27dn2iZDF
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Dialog;
    using FastReport.Forms;
    using FastReport.Utils;
    using iIKuw8aQyPQUQw2v0tJ;
    using MemXXHJeim9sI0EXOeg;
    using mVVNk5xpFyB5oHAVQCo;
    using n4RD3KHmo5SVOGUsul6;
    using ppCA47qJ92CWhPINVx;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using VFrm7NH3fRSC7VZeRUo;

    internal class w33GJAHjonATNbX9poH : MtnZLNHIyeQj1IO87JF
    {
        private bool SnW2oNNpyIp;
        private FastReport.Design.Designer znp2oLjUydE;
        private FastReport.Report dbg2oT8UyTX;
        private fMb0x0A2rKYtFkneI6 qNM2osZ3yvc;
        private RP0G8DaBTa41UJ0lTb8 R8j2otbAy46;
        private bool amC2oRHe3Wn;
        private PageBase q9X2oCrKhas;
        private PluginCollection rZE2ojBUFcc;
        private TabStrip TrR2oE4B8Hl;
        private bool L1Y2oUkfHCG;
        private bool fKu2o9tMNqR;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public w33GJAHjonATNbX9poH(FastReport.Design.Designer  , FastReport.Report  )
        {
            this.znp2oLjUydE =  ;
            this.dbg2oT8UyTX =  ;
            this.rZE2ojBUFcc = new PluginCollection(this.znp2oLjUydE);
            this.qNM2osZ3yvc = new fMb0x0A2rKYtFkneI6(this);
            if (! .IsPreviewPageDesigner)
            {
                this.R8j2otbAy46 = new RP0G8DaBTa41UJ0lTb8(false);
            }
            this.TrR2oE4B8Hl = new TabStrip();
            this.TrR2oE4B8Hl.Height = 30;
            this.TrR2oE4B8Hl.Dock = DockStyle.Bottom;
            this.TrR2oE4B8Hl.set_TabAlignment(3);
            this.TrR2oE4B8Hl.set_TabLayoutType(1);
            this.TrR2oE4B8Hl.set_AutoHideSystemBox(true);
            this.TrR2oE4B8Hl.set_ShowFocusRectangle(false);
            this.TrR2oE4B8Hl.set_CloseButtonVisible(false);
            this.TrR2oE4B8Hl.add_TabItemClose(new TabStrip.UserActionEventHandler(this, this.qc52VE7VTm3));
            this.TrR2oE4B8Hl.add_TabMoved(new TabStrip.TabMovedEventHandler(this, this.Rt02VCk5w11));
            this.TrR2oE4B8Hl.MouseUp += new MouseEventHandler(this.yfA2Vjx1fgG);
            this.TrR2oE4B8Hl.add_SelectedTabChanged(new TabStrip.SelectedTabChangedEventHandler(this, this.A2T2VUDYrim));
            base.XKQ2VsnRkZ3().Controls.Add(this.TrR2oE4B8Hl);
            base.XKQ2VsnRkZ3().Resize += new EventHandler(this.RKI2V9YnVuo);
            this.ocD2VD2cVwD();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void A2T2VUDYrim(object  , TabStripTabChangedEventArgs  )
        {
            if (!this.fKu2o9tMNqR)
            {
                this.UDg2oIGp3vV(this.TrR2oE4B8Hl.get_SelectedTab().get_Tag() as PageBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private GP1vqyHlpY8WBAOSwum aPE2VRC6fSd(PageBase  )
        {
            GP1vqyHlpY8WBAOSwum swum2;
            Type type = (  == null) ? typeof(e2aK0oJvrewt68IdeCL) :  .GetPageDesignerType();
            using (IEnumerator enumerator = this.rZE2ojBUFcc.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        IDesignerPlugin current = (IDesignerPlugin) enumerator.Current;
                        if (!(current.GetType() == type))
                        {
                            continue;
                        }
                        swum2 = current as GP1vqyHlpY8WBAOSwum;
                    }
                    else
                    {
                        object[] args = new object[] { this.znp2oLjUydE };
                        GP1vqyHlpY8WBAOSwum swum = Activator.CreateInstance(type, args) as GP1vqyHlpY8WBAOSwum;
                        swum.Location = new Point(this.FWd2oOSkbj7().X, 0);
                        swum.Size = new Size(base.XKQ2VsnRkZ3().Width - this.FWd2oOSkbj7().X, (base.XKQ2VsnRkZ3().Height - this.TrR2oE4B8Hl.Height) - this.FWd2oOSkbj7().Y);
                        base.XKQ2VsnRkZ3().Controls.Add(swum);
                        this.rZE2ojBUFcc.huL4BqdMFs(swum);
                        swum.RestoreState();
                        swum.UpdateUIStyle();
                        return swum;
                    }
                    break;
                }
            }
            return swum2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int B762opfpl8U() => 
            this.TrR2oE4B8Hl.get_SelectedTabIndex();

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            base.Dispose( );
            if (!this.SnW2oNNpyIp)
            {
                int index = 0;
                while (true)
                {
                    if (index >= this.rZE2ojBUFcc.Count)
                    {
                        if (this.znp2oLjUydE.MdiMode && (this.dbg2oT8UyTX != null))
                        {
                            this.dbg2oT8UyTX.Dispose();
                        }
                        this.qNM2osZ3yvc.Dispose();
                        if (this.R8j2otbAy46 != null)
                        {
                            this.R8j2otbAy46.Dispose();
                        }
                        this.SnW2oNNpyIp = true;
                        break;
                    }
                    IDesignerPlugin plugin = this.rZE2ojBUFcc.HN51Y2U6mn(index);
                    if (plugin is IDisposable)
                    {
                        (plugin as IDisposable).Dispose();
                    }
                    index++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void dSA2Vdu0Tn8()
        {
            this.JoW2oV4eio0().CancelPaste();
            int num = this.B762opfpl8U();
            this.Report.ScriptText = this.Script;
            this.Designer.MessagesWindow.ClearMessages();
            this.LPp2oXogxpG().kV72jnXZ6M("Preview", "Report");
            this.Designer.Lock();
            bool showProgress = Config.ReportSettings.ShowProgress;
            Config.ReportSettings.ShowProgress = true;
            try
            {
                if (this.Report.Prepare())
                {
                    Config.DesignerSettings.kC1m0BGiKR(this.Report, EventArgs.Empty);
                }
            }
            catch (Exception exception)
            {
                if (exception is CompilerException)
                {
                    this.Designer.MessagesWindow.Show();
                }
                else
                {
                    using (ExceptionForm form = new ExceptionForm(exception))
                    {
                        form.ShowDialog();
                    }
                }
            }
            finally
            {
                Config.ReportSettings.ShowProgress = showProgress;
                Image picture = null;
                if (this.Report.ReportInfo.SavePreviewPicture)
                {
                    picture = this.Report.ReportInfo.Picture;
                    this.Report.ReportInfo.Picture = null;
                }
                this.LPp2oXogxpG().pxW2EKYnMt(1);
                this.LPp2oXogxpG().pYp2CiC0xT();
                if (this.Report.ReportInfo.SavePreviewPicture)
                {
                    this.Report.ReportInfo.Picture = picture;
                }
                this.Designer.Objects.Clear();
                this.Designer.SelectedObjects.Clear();
                this.TmW2Vq9fP5K(num);
                this.Designer.Unlock();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool FQH2V08Sw0g(bool  )
        {
            if (  && !this.TxJ2VmJCXU1())
            {
                return false;
            }
            this.Designer.Lock();
            try
            {
                this.Report.FileName = "";
                this.Report.Clear();
                this.Report.Dictionary.ReRegisterData();
                Config.DesignerSettings.fLsmh00k4b(this, new ReportLoadedEventArgs(this.Report));
            }
            finally
            {
                this.ocD2VD2cVwD();
                this.Designer.Unlock();
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Point FWd2oOSkbj7() => 
            new Point();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool guP2o71ZsUp() => 
            (this.B762opfpl8U() != 0) ? (this.LPp2oXogxpG().Gb72whHGaq() > 0) : this.Editor.BJjI4XGt069();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Hpj2VeXqoCv()
        {
            this.amC2oRHe3Wn = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void IlF2Vh7kYZT()
        {
            this.UDg2oIGp3vV(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void iVj2VWLrby3()
        {
            this.JoW2oV4eio0().PageDeactivated();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void iya2VBhgr7Q(int  )
        {
            int num = this.B762opfpl8U();
            if (num == 0)
            {
                this.Editor.Source.Redo();
            }
            else
            {
                this.Designer.Lock();
                this.LPp2oXogxpG().WWb2UR6bsy( );
                this.Script = this.Report.ScriptText;
                this.TmW2Vq9fP5K(num);
                this.Designer.Unlock();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GP1vqyHlpY8WBAOSwum JoW2oV4eio0() => 
            this.aPE2VRC6fSd(this.zvj2o2lR4KP());

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void KAu2oYAAvsP(int  )
        {
            this.TrR2oE4B8Hl.set_SelectedTabIndex( );
            this.UDg2oIGp3vV(this.TrR2oE4B8Hl.get_SelectedTab().get_Tag() as PageBase);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal fMb0x0A2rKYtFkneI6 LPp2oXogxpG() => 
            this.qNM2osZ3yvc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void lUt2VyJFYnq()
        {
            ReportPage page = new ReportPage();
            this.Report.Pages.Add(page);
            page.SetDefaults();
            page.CreateUniqueName();
            this.TmW2Vq9fP5K(this.Report.Pages.Count);
            this.Designer.SetModified(this, "AddPage");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LVY2VaUNy5p()
        {
            this.TrR2oE4B8Hl.set_Style(UIStyleUtils.GetTabStripStyle1(this.Designer.UIStyle));
            if (StyleManager.get_Style() != 10)
            {
                this.TrR2oE4B8Hl.set_ColorScheme(new TabColorScheme(this.TrR2oE4B8Hl.get_Style()));
            }
            else
            {
                this.TrR2oE4B8Hl.get_ColorScheme().set_TabItemHotText(Color.White);
                this.TrR2oE4B8Hl.get_ColorScheme().set_TabItemSelectedText(Color.White);
            }
            this.Plugins.jFL1VRQQ5p();
            this.RKI2V9YnVuo(this, EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void mEp2VFIBl62()
        {
            base.set_Text(this.ReportName);
            string str = "";
            str = !string.IsNullOrEmpty(Config.DesignerSettings.Text) ? (Config.DesignerSettings.Text + this.ReportName) : ("FastReport - " + this.ReportName);
            Form form = this.Designer.FindForm();
            if ((form != null) && (form.GetType().Name.EndsWith("DesignerForm") || form.GetType().Name.EndsWith("DesignerRibbonForm")))
            {
                form.Text = str;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void mUp2V6aarYZ(int  )
        {
            int num = this.B762opfpl8U();
            if (num == 0)
            {
                this.Editor.Source.Undo();
            }
            else
            {
                this.Designer.Lock();
                this.Report.ScriptText = this.Script;
                this.LPp2oXogxpG().pxW2EKYnMt( );
                this.Script = this.Report.ScriptText;
                this.TmW2Vq9fP5K(num);
                this.Designer.Unlock();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool NkG2oiFP10D() => 
            (this.B762opfpl8U() != 0) ? (this.LPp2oXogxpG().BKp2ejmCff() > 1) : this.Editor.fKQI4n0bh4o();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ocD2VD2cVwD()
        {
            bool flag = false;
            foreach (PageBase base2 in this.Report.Pages)
            {
                if (base2 is ReportPage)
                {
                    flag = true;
                }
            }
            if (!flag)
            {
                ReportPage page = new ReportPage();
                this.Report.Pages.Add(page);
                page.CreateUniqueName();
                page.SetDefaults();
            }
            this.TmW2Vq9fP5K(1);
            this.Script = this.Report.ScriptText;
            this.mEp2VFIBl62();
            this.vLA2VwpfYo5();
            this.rZE2ojBUFcc.mIq12MBCb4();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OqL2VuGJkjZ()
        {
            DialogPage page = new DialogPage();
            this.Report.Pages.Add(page);
            page.SetDefaults();
            page.CreateUniqueName();
            this.TmW2Vq9fP5K(this.Report.Pages.Count);
            this.Designer.SetModified(this, "AddPage");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Ovm2VfUD9FL(bool  )
        {
            bool flag;
            if (File.Exists(Config.AutoSaveFileName))
            {
                File.Delete(Config.AutoSaveFileName);
            }
            if (File.Exists(Config.AutoSaveFile))
            {
                File.Delete(Config.AutoSaveFile);
            }
            this.Report.ScriptText = this.Script;
            while (true)
            {
                OpenSaveDialogEventArgs args = new OpenSaveDialogEventArgs(this.Designer);
                string fileName = this.Report.FileName;
                if (  || string.IsNullOrEmpty(fileName))
                {
                    if (string.IsNullOrEmpty(fileName))
                    {
                        fileName = Res.Get("Designer,Untitled");
                    }
                    args.FileName = fileName;
                    Config.DesignerSettings.gl0mKCZqxM(this.Designer, args);
                    if (args.Cancel)
                    {
                        return false;
                    }
                    fileName = args.FileName;
                }
                OpenSaveReportEventArgs args2 = new OpenSaveReportEventArgs(this.Report, fileName, args.Data, args.nvvkJ1GORY());
                try
                {
                    Config.DesignerSettings.imnmmDc9CI(this.Designer, args2);
                    if (args.nvvkJ1GORY())
                    {
                        fileName = this.Report.FileName;
                    }
                    this.Report.FileName = fileName;
                    this.amC2oRHe3Wn = false;
                    this.Designer.UpdatePlugins(null);
                    if (!args.nvvkJ1GORY())
                    {
                        this.Designer.cmdRecentFiles.MYIIFC6Ig91(fileName);
                    }
                    this.mEp2VFIBl62();
                    flag = true;
                    break;
                }
                catch
                {
                    Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Messages,CantSaveReport"));
                      = true;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool P5v2VQFR3jJ()
        {
            bool flag = false;
            this.Report.ScriptText = this.Script;
            OpenSaveDialogEventArgs args = new OpenSaveDialogEventArgs(this.Designer);
            OpenSaveReportEventArgs args1 = new OpenSaveReportEventArgs(this.Report, Config.AutoSaveFile, args.Data, args.nvvkJ1GORY());
            try
            {
                this.Designer.Lock();
                Directory.CreateDirectory(Config.AutoSaveFolder);
                using (FileStream stream = new FileStream(Config.AutoSaveFile, FileMode.Create))
                {
                    this.Report.Save(stream);
                }
                File.WriteAllText(Config.AutoSaveFileName, this.Report.FileName);
                flag = true;
            }
            catch
            {
                flag = false;
            }
            finally
            {
                this.Designer.Unlock();
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qc52VE7VTm3(object  , TabStripActionEventArgs  )
        {
            if (this.TrR2oE4B8Hl.get_SelectedTab().get_Tag() == null)
            {
                 .Cancel = true;
            }
            else
            {
                this.Designer.cmdDeletePage.Invoke();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RKI2V9YnVuo(object  , EventArgs  )
        {
            foreach (Control control in base.XKQ2VsnRkZ3().Controls)
            {
                if (control is GP1vqyHlpY8WBAOSwum)
                {
                    control.Size = new Size(base.XKQ2VsnRkZ3().Width - this.FWd2oOSkbj7().X, (base.XKQ2VsnRkZ3().Height - this.TrR2oE4B8Hl.Height) - this.FWd2oOSkbj7().Y);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Rt02VCk5w11(object  , TabStripTabMovedEventArgs  )
        {
            if (( .OldIndex != 0) && ( .NewIndex != 0))
            {
                this.L1Y2oUkfHCG = true;
            }
            else
            {
                 .Cancel = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private DialogResult saa2VPtYnQ6() => 
            Dyta3Wx934djXSeCRgt.FibSUTRYIh(this.Designer.IsPreviewPageDesigner ? Res.Get("Messages,SaveChangesToPreviewPage") : string.Format(Res.Get("Messages,SaveChanges"), this.ReportName), MessageBoxButtons.YesNoCancel);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void sF62V3H2Kog()
        {
            this.JoW2oV4eio0().FillObjects(true);
            this.JoW2oV4eio0().PageActivated();
            this.mEp2VFIBl62();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RP0G8DaBTa41UJ0lTb8 tBI2VzutoTb() => 
            this.R8j2otbAy46;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void TmW2Vq9fP5K(int  )
        {
            this.fKu2o9tMNqR = true;
            this.TrR2oE4B8Hl.get_Tabs().Clear();
            TabItem item = new TabItem();
            item.set_Text(Res.Get("Designer,Workspace,Code"));
            item.set_Image(Res.GetImage(0x3d));
            this.TrR2oE4B8Hl.get_Tabs().Add(item);
            if (this.Designer.Restrictions.DontEditCode)
            {
                item.set_Visible(false);
            }
            foreach (PageBase base2 in this.dbg2oT8UyTX.Pages)
            {
                TabItem item2 = new TabItem();
                item2.set_Tag(base2);
                item2.set_Text(base2.PageName);
                ObjectInfo info = RegisteredObjects.H3oIAMctmIp(base2);
                item2.set_Image(info.Image);
                this.TrR2oE4B8Hl.get_Tabs().Add(item2);
            }
            this.fKu2o9tMNqR = false;
            this.KAu2oYAAvsP( );
            this.TrR2oE4B8Hl.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool TxJ2VmJCXU1()
        {
            if (this.Modified)
            {
                DialogResult result = this.saa2VPtYnQ6();
                if (result == DialogResult.Cancel)
                {
                    return false;
                }
                if (!this.Designer.IsPreviewPageDesigner)
                {
                    return ((result != DialogResult.Yes) || this.Ovm2VfUD9FL(false));
                }
                if (result == DialogResult.No)
                {
                    this.Designer.Modified = false;
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UDg2oIGp3vV(PageBase  )
        {
            if (!object.ReferenceEquals(this.q9X2oCrKhas,  ))
            {
                GP1vqyHlpY8WBAOSwum objA = this.aPE2VRC6fSd(this.q9X2oCrKhas);
                GP1vqyHlpY8WBAOSwum objB = this.aPE2VRC6fSd( );
                objA.CancelPaste();
                if (!object.ReferenceEquals(objA, objB))
                {
                    objA.PageDeactivated();
                }
                this.q9X2oCrKhas =  ;
                foreach (TabItem item in this.TrR2oE4B8Hl.get_Tabs())
                {
                    if (item.get_Tag() == this.q9X2oCrKhas)
                    {
                        this.TrR2oE4B8Hl.set_SelectedTab(item);
                        break;
                    }
                }
                objB.Page =  ;
                objB.FillObjects(true);
                objB.BringToFront();
                if (!object.ReferenceEquals(objA, objB))
                {
                    objB.PageActivated();
                }
                this.znp2oLjUydE.SelectionChanged(null);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool UqO2VHNJQ84(string  )
        {
            OpenSaveDialogEventArgs args = new OpenSaveDialogEventArgs(this.Designer);
            if (string.IsNullOrEmpty( ))
            {
                Config.DesignerSettings.msJmqlWycA(this.Designer, args);
                if (args.Cancel)
                {
                    return false;
                }
                  = args.FileName;
            }
            bool flag = this.TxJ2VmJCXU1();
            if (flag)
            {
                try
                {
                    this.Designer.Lock();
                    OpenSaveReportEventArgs args2 = new OpenSaveReportEventArgs(this.Report,  , args.Data, false);
                    Config.DesignerSettings.BTlmaXw6E7(this.Designer, args2);
                    this.Report.FileName =  ;
                    if (Path.GetExtension( ).ToLower() != ".rpt")
                    {
                        this.Designer.cmdRecentFiles.MYIIFC6Ig91( );
                    }
                    Config.DesignerSettings.fLsmh00k4b(this, new ReportLoadedEventArgs(this.Report));
                    flag = true;
                }
                catch (Exception exception)
                {
                    this.FQH2V08Sw0g(false);
                    Dyta3Wx934djXSeCRgt.trRSE409WX(string.Format(Res.Get("Messages,CantLoadReport") + "\r\n" + exception.Message,  ));
                    flag = false;
                }
                finally
                {
                    this.ocD2VD2cVwD();
                    this.Designer.Unlock();
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void vLA2VwpfYo5()
        {
            this.amC2oRHe3Wn = false;
            this.qNM2osZ3yvc.BOh2RNxaQI();
            this.qNM2osZ3yvc.pYp2CiC0xT();
            this.qNM2osZ3yvc.kV72jnXZ6M("Load", null);
            this.Editor.Edit.set_Modified(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Vu22VxYicrH(string  )
        {
            OpenSaveDialogEventArgs args = new OpenSaveDialogEventArgs(this.Designer);
            string autoSaveFile = Config.AutoSaveFile;
            bool flag = this.TxJ2VmJCXU1();
            if (flag)
            {
                try
                {
                    this.Designer.Lock();
                    OpenSaveReportEventArgs args2 = new OpenSaveReportEventArgs(this.Report, autoSaveFile, args.Data, false);
                    Config.DesignerSettings.BTlmaXw6E7(this.Designer, args2);
                    this.Report.FileName =  ;
                    Config.DesignerSettings.fLsmh00k4b(this, new ReportLoadedEventArgs(this.Report));
                    flag = true;
                }
                catch (Exception exception)
                {
                    this.FQH2V08Sw0g(false);
                    Dyta3Wx934djXSeCRgt.trRSE409WX(string.Format(Res.Get("Messages,CantLoadReport") + "\r\n" + exception.Message, autoSaveFile));
                    flag = false;
                }
                finally
                {
                    this.ocD2VD2cVwD();
                    this.Designer.Unlock();
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void yDl2VrkbB83()
        {
            this.Designer.Lock();
            this.Report.Pages.Remove(this.zvj2o2lR4KP());
            this.TmW2Vq9fP5K(this.Report.Pages.Count);
            this.Designer.Unlock();
            this.Designer.SetModified(this, "DeletePage");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Ye72VbQUVhG(object  , string  , string  )
        {
            this.amC2oRHe3Wn = true;
            this.dbg2oT8UyTX.ScriptText = this.Script;
            if (  != "Script-no-undo")
            {
                this.qNM2osZ3yvc.kV72jnXZ6M( ,  );
                this.qNM2osZ3yvc.pYp2CiC0xT();
            }
            bool flag =   == "Delete";
            this.JoW2oV4eio0().FillObjects(flag);
            this.TmW2Vq9fP5K(this.B762opfpl8U());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yfA2Vjx1fgG(object  , MouseEventArgs  )
        {
            if (this.L1Y2oUkfHCG)
            {
                while (true)
                {
                    if (this.dbg2oT8UyTX.Pages.Count <= 0)
                    {
                        foreach (TabItem item in this.TrR2oE4B8Hl.get_Tabs())
                        {
                            if (item.get_Tag() is PageBase)
                            {
                                this.dbg2oT8UyTX.Pages.Add(item.get_Tag() as PageBase);
                            }
                        }
                        this.Designer.SetModified(null, "ChangePagesOrder");
                        break;
                    }
                    this.dbg2oT8UyTX.Pages.RemoveAt(0);
                }
            }
            this.L1Y2oUkfHCG = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void YMm2VK7putp()
        {
            this.Plugins.iMr1g50uGP();
            this.TmW2Vq9fP5K(this.B762opfpl8U());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool yX32VGyh3vJ()
        {
            this.JoW2oV4eio0().PageDeactivated();
            if (!this.Designer.AskSave || this.TxJ2VmJCXU1())
            {
                return true;
            }
            this.JoW2oV4eio0().PageActivated();
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PageBase zvj2o2lR4KP() => 
            this.q9X2oCrKhas;

        public FastReport.Report Report =>
            this.dbg2oT8UyTX;

        public FastReport.Design.Designer Designer =>
            this.znp2oLjUydE;

        public bool Modified =>
            this.amC2oRHe3Wn;

        public e2aK0oJvrewt68IdeCL Editor =>
            this.aPE2VRC6fSd(null) as e2aK0oJvrewt68IdeCL;

        public string Script
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Editor.Script;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Editor.Script = value;
        }

        public string ReportName =>
            !string.IsNullOrEmpty(this.dbg2oT8UyTX.FileName) ? this.dbg2oT8UyTX.FileName : Res.Get("Designer,Untitled");

        public PluginCollection Plugins =>
            this.rZE2ojBUFcc;
    }
}

