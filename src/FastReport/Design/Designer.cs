namespace FastReport.Design
{
    using acdED3fxYHuU9FucY0h;
    using agRp0IJdp2uZhaw2WIx;
    using AV0UXsdWFMK4ihG2nCV;
    using cOj7afFqJww3RfaNUMT;
    using cZY84fyxnEiiJBHtSMC;
    using d6s1DrHbJD27dn2iZDF;
    using FastReport;
    using FastReport.Design.ExportPlugins.FR3;
    using FastReport.Design.ImportPlugins.ListAndLabel;
    using FastReport.Design.ImportPlugins.RDL;
    using FastReport.Design.ToolWindows;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using MemXXHJeim9sI0EXOeg;
    using Sk8veBJsN4fYkknDZrv;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading;
    using System.Windows.Forms;
    using uAgmdyGsjuS4J1qE4BU;
    using VFrm7NH3fRSC7VZeRUo;

    [Designer("FastReport.VSDesign.DesignerControlLayoutDesigner, FastReport.VSDesign, Version=1.0.0.0, Culture=neutral, PublicKeyToken=db7e5ce63278458c, processorArchitecture=MSIL"), ToolboxItem(false)]
    public class Designer : UserControl, ISupportInitialize
    {
        private IContainer Yio27RXx1yY;
        private FastReport.Report XCh27C5dlvg;
        private w33GJAHjonATNbX9poH a3527jY7Yyb;
        private PluginCollection etr27EuxrRw;
        private List<string> LMg27UnnYw6;
        private TNYH35FAZUMN752mb1U LZn279ULLd4;
        private bool isT27G5akJr;
        private List<MtnZLNHIyeQj1IO87JF> EtO273oVSCE;
        private Q2V2BbWzEEwbDTIJGhD w9y27W6oejv;
        private ObjectCollection ul227etEcbf;
        private SelectedObjectCollection vw727bRue6i;
        private SelectedObjectCollection ALs27wCgfOM;
        private FastReport.SelectedComponents sOo27hi2gU7;
        private FastReport.SelectedReportComponents Wnn27F9fEkH;
        private FastReport.SelectedTextObjects l8N27DghFLs;
        private UcDclLFzmy3V1GFAtjg MQq27qQKCwN;
        private bool ATT27K0CSSc;
        private bool VgE27aigg2A;
        private ReportComponentBase qBD27m5XFO0;
        private DesignerRestrictions txW270HuKO9;
        private bool v0927PJGOlr;
        private bool BJl27HCxCiP;
        private string SFW27xoaRKX;
        private bool mpo27f0txjF;
        private bool iHd27QF3Gsk;
        private FastReport.Utils.UIStyle gpr27dWAVx3;
        private DotNetBarManager aUM276RaiDo;
        private DockSite ISl27BSuGcG;
        private DockSite Nym27ySNmrs;
        private DockSite FpJ27uZrQLM;
        private DockSite WfT27rxRqSa;
        private DockSite ci727c9hCr9;
        private DockSite K0u27JRTkpZ;
        private DockSite mD627zZcQ7g;
        private DockSite dpj24ZpOyxI;
        private TabControl auW242OTyIL;
        private L7ZI4BysAaY8YwoF5tp wPG24IgiD6X;
        private DictionaryWindow kZ424gsKCfK;
        private FastReport.Design.ToolWindows.PropertiesWindow XqY24V8DD2q;
        private FastReport.Design.ToolWindows.ReportTreeWindow roc24o3rou8;
        private FastReport.Design.ToolWindows.MessagesWindow yC024pvJZjZ;
        private NewCommand R7X24YDjE8A;
        private NewPageCommand zSV24AM7Tr5;
        private NewDialogCommand ymL24lctT0F;
        private OpenCommand JEa24km4uyf;
        private SaveCommand UUp2482IIeH;
        private SaveAsCommand GoP245qyBBs;
        private SaveAllCommand wNa24nxi7MA;
        private CloseCommand mPf24XpSeAh;
        private CloseAllCommand o5y24MuP6MK;
        private PreviewCommand ktq24iI6fZO;
        private PrinterSettingsCommand trB24SZ8fIV;
        private PageSettingsCommand rUE247xiDPo;
        private AddDataCommand tpO244p2H2g;
        private ChooseDataCommand kBf241wUoa6;
        private UndoCommand ESf24OyfeK1;
        private RedoCommand F4j24vvYxdG;
        private CutCommand HI724NrBWYe;
        private CopyCommand jTp24LNEv5B;
        private PasteCommand E3c24Tyah6d;
        private FormatPainterCommand Hrn24s3YYSw;
        private DeleteCommand KIS24takFGL;
        private DeletePageCommand QxU24RwjLNs;
        private SelectAllCommand VI124CJDeZJ;
        private GroupCommand eFS24jV3H94;
        private UngroupCommand EQv24EXoSBb;
        private EditCommand Tb424UuWXc3;
        private FindCommand k9a249iv61D;
        private ReplaceCommand Xta24GHefS3;
        private BringToFrontCommand kO4243GZ2tZ;
        private SendToBackCommand tv524W3cU0W;
        private InsertCommand nYN24eKwIXJ;
        private InsertBandCommand CLb24bGYbn4;
        private RecentFilesCommand aFK24wj7yvi;
        private SelectLanguageCommand GIt24hyynep;
        private ViewStartPageCommand ogN24F2FPPP;
        private ReportSettingsCommand UM524DonK6O;
        private OptionsCommand UX924qiT7ir;
        private ReportStylesCommand G4Y24KUJKNc;
        private HelpContentsCommand IJl24alO6XI;
        private AboutCommand eMP24mU17Rf;
        private Timer VEO240TGpbJ;
        private EventHandler dCW24PdN42J;
        private EventHandler Rhv24H4sIAU;

        public event EventHandler LayoutChangedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.Rhv24H4sIAU;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.Rhv24H4sIAU, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.Rhv24H4sIAU;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.Rhv24H4sIAU, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler UIStateChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.dCW24PdN42J;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.dCW24PdN42J, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.dCW24PdN42J;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.dCW24PdN42J, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Designer()
        {
            FastReport.Report.rjNgMhn1sU2();
            BarUtilities.set_UseTextRenderer(true);
            this.etr27EuxrRw = new PluginCollection(this);
            this.LMg27UnnYw6 = new List<string>();
            this.LZn279ULLd4 = new TNYH35FAZUMN752mb1U(this);
            this.EtO273oVSCE = new List<MtnZLNHIyeQj1IO87JF>();
            this.ul227etEcbf = new ObjectCollection();
            this.vw727bRue6i = new SelectedObjectCollection();
            this.ALs27wCgfOM = new SelectedObjectCollection();
            this.sOo27hi2gU7 = new FastReport.SelectedComponents(this);
            this.Wnn27F9fEkH = new FastReport.SelectedReportComponents(this);
            this.l8N27DghFLs = new FastReport.SelectedTextObjects(this);
            this.txW270HuKO9 = Config.DesignerSettings.Restrictions.Clone();
            this.BJl27HCxCiP = true;
            this.MQq27qQKCwN = new UcDclLFzmy3V1GFAtjg();
            this.qB02SygcjWw();
            this.jVS2S09GrDm();
            this.YqY2SGDGPTa();
            this.UpdatePlugins(null);
            this.V4g2S3Yu6bZ();
            this.UIStyle = Config.UIStyle;
            this.mKe2SUixZlc();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal UcDclLFzmy3V1GFAtjg Agl277TEhOC() => 
            this.MQq27qQKCwN;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void BeginInit()
        {
            this.mpo27f0txjF = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BxB2SDFh0mX()
        {
            this.a3527jY7Yyb = null;
            this.Objects.Clear();
            this.SelectedObjects.Clear();
            this.SelectionChanged(null);
            this.UpdatePlugins(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void C6h2Suf5Zbw(int  )
        {
            this.hAp27oTompN().TmW2Vq9fP5K( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Cgx2SExcCnX()
        {
            this.Yio27RXx1yY = new Container();
            base.AutoScaleMode = AutoScaleMode.Font;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ClearMessages()
        {
            this.MessagesWindow.ClearMessages();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CloseAll()
        {
            while (this.cS027lEHExO().Count > 0)
            {
                MtnZLNHIyeQj1IO87JF qjiojf = this.cS027lEHExO()[this.cS027lEHExO().Count - 1];
                if (!this.fxe2SFgy7uO(qjiojf))
                {
                    qjiojf.CQ72VLyLkf8();
                    return false;
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CreateEmptyReport()
        {
            bool flag = false;
            if (!this.MdiMode)
            {
                flag = this.hAp27oTompN().FQH2V08Sw0g(true);
            }
            else
            {
                FastReport.Report report = new FastReport.Report {
                    Designer = this
                };
                Config.DesignerSettings.fLsmh00k4b(this, new ReportLoadedEventArgs(report));
                this.dPZ2Sa9oK1t(this.NsS2SK6wqLW(report));
                flag = true;
            }
            if (flag)
            {
                this.hAp27oTompN().Hpj2VeXqoCv();
                this.UpdatePlugins(null);
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal List<MtnZLNHIyeQj1IO87JF> cS027lEHExO() => 
            this.EtO273oVSCE;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void d442SQf9n9M(string  )
        {
            XmlDocument document = new XmlDocument();
              ??= "";
            int index =  .IndexOf("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            if (index != -1)
            {
                using (MemoryStream stream = new MemoryStream(new UTF8Encoding().GetBytes( .Substring(index))))
                {
                    document.Load(stream);
                }
            }
            base.SuspendLayout();
            this.GJU2SHN7P05(document.Root);
            base.ResumeLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void dPZ2Sa9oK1t(w33GJAHjonATNbX9poH  )
        {
            this.G8g2SwHSr4f( );
             .LVY2VaUNy5p();
            this.KiW27pUGcBw( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EndInit()
        {
            if (this.mpo27f0txjF)
            {
                if (this.iHd27QF3Gsk)
                {
                    this.d442SQf9n9M(this.SFW27xoaRKX);
                }
                this.mpo27f0txjF = false;
                this.iHd27QF3Gsk = false;
                if (base.DesignMode)
                {
                    this.r2x2SdvRhDG();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool fxe2SFgy7uO(MtnZLNHIyeQj1IO87JF  )
        {
            if ((  is w33GJAHjonATNbX9poH) && !(  as w33GJAHjonATNbX9poH).yX32VGyh3vJ())
            {
                return false;
            }
            this.M6S2ShSJpRP( );
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DotNetBarManager FYQ27vCvw47() => 
            this.aUM276RaiDo;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void G2t2S6h8NuK(object  , MouseEventArgs  )
        {
            this.J2e2SBWEq7g( , EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void G8g2SwHSr4f(MtnZLNHIyeQj1IO87JF  )
        {
            this.cS027lEHExO().Add( );
             .URl2VNjAPys(this.auW242OTyIL);
             .CQ72VLyLkf8();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GJU2SHN7P05(XmlItem  )
        {
            string prop =  .FindItem("Designer").FindItem("DockRibbon").GetProp("Text");
            if (prop != "")
            {
                foreach (Bar bar in this.aUM276RaiDo.get_Bars())
                {
                    if (bar.get_BarType() == null)
                    {
                        bar.set_DockLine(0);
                    }
                }
                this.aUM276RaiDo.set_LayoutDefinition(prop);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void gQI2SzKCLiD(object  , EventArgs  )
        {
            Form form = base.FindForm();
            if (form != null)
            {
                form.Close();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal w33GJAHjonATNbX9poH hAp27oTompN() => 
            this.a3527jY7Yyb;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DictionaryWindow INa275EbfLj() => 
            this.kZ424gsKCfK;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void InitPlugins()
        {
            this.wPG24IgiD6X = new L7ZI4BysAaY8YwoF5tp(this);
            this.kZ424gsKCfK = new DictionaryWindow(this);
            this.XqY24V8DD2q = new FastReport.Design.ToolWindows.PropertiesWindow(this);
            this.roc24o3rou8 = new FastReport.Design.ToolWindows.ReportTreeWindow(this);
            this.yC024pvJZjZ = new FastReport.Design.ToolWindows.MessagesWindow(this);
            this.kZ424gsKCfK.D9e7ZxxaRm(this.FpJ27uZrQLM);
            this.roc24o3rou8.vW27Ic5SMj(this.kZ424gsKCfK);
            this.XqY24V8DD2q.TCX72CLtNl(this.FpJ27uZrQLM, this.kZ424gsKCfK, 4);
            this.yC024pvJZjZ.D9e7ZxxaRm(this.ISl27BSuGcG);
            this.yC024pvJZjZ.Bar.set_AutoHide(true);
            this.yC024pvJZjZ.Hide();
            this.FpJ27uZrQLM.Width = 250;
            this.Nym27ySNmrs.MouseUp += new MouseEventHandler(this.G2t2S6h8NuK);
            this.FpJ27uZrQLM.MouseUp += new MouseEventHandler(this.G2t2S6h8NuK);
            this.WfT27rxRqSa.MouseUp += new MouseEventHandler(this.G2t2S6h8NuK);
            this.ISl27BSuGcG.MouseUp += new MouseEventHandler(this.G2t2S6h8NuK);
            this.aUM276RaiDo.add_AutoHideChanged(new EventHandler(this.J2e2SBWEq7g));
            this.aUM276RaiDo.add_BarDock(new EventHandler(this.J2e2SBWEq7g));
            this.kZ424gsKCfK.add_VisibleChanged(new EventHandler(this.J2e2SBWEq7g));
            this.XqY24V8DD2q.add_VisibleChanged(new EventHandler(this.J2e2SBWEq7g));
            this.roc24o3rou8.add_VisibleChanged(new EventHandler(this.J2e2SBWEq7g));
            this.yC024pvJZjZ.add_VisibleChanged(new EventHandler(this.J2e2SBWEq7g));
            IDesignerPlugin[] pluginArray = new IDesignerPlugin[] { this.wPG24IgiD6X, this.kZ424gsKCfK, this.XqY24V8DD2q, this.roc24o3rou8, this.yC024pvJZjZ };
            this.etr27EuxrRw.qej4ua0Cwt(pluginArray);
            this.etr27EuxrRw.u4p46mLfOx(typeof(FR3ExportPlugin));
            this.etr27EuxrRw.u4p46mLfOx(typeof(ETewm7Jx43SJdvtkKqY));
            this.etr27EuxrRw.u4p46mLfOx(typeof(RDLImportPlugin));
            this.etr27EuxrRw.u4p46mLfOx(typeof(ListAndLabelImportPlugin));
            this.etr27EuxrRw.u4p46mLfOx(typeof(xWT09RdRvk9bZH2VDBE));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void InitReport()
        {
            this.hAp27oTompN().ocD2VD2cVwD();
            this.hAp27oTompN().Hpj2VeXqoCv();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Q2V2BbWzEEwbDTIJGhD IXT27gao9dw() => 
            this.w9y27W6oejv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void J2e2SBWEq7g(object  , EventArgs  )
        {
            if (base.DesignMode && (!this.mpo27f0txjF && (this.Rhv24H4sIAU != null)))
            {
                this.Rhv24H4sIAU(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jVS2S09GrDm()
        {
            this.auW242OTyIL = new TabControl();
            this.auW242OTyIL.Dock = DockStyle.Fill;
            this.auW242OTyIL.set_TabLayoutType(1);
            this.auW242OTyIL.set_AutoHideSystemBox(false);
            this.auW242OTyIL.set_CloseButtonOnTabsVisible(true);
            this.auW242OTyIL.add_SelectedTabChanged(new TabStrip.SelectedTabChangedEventHandler(this, this.SGT2SeRV1Up));
            this.auW242OTyIL.add_TabItemClose(new TabStrip.UserActionEventHandler(this, this.mDZ2SbVkSQZ));
            base.Controls.Add(this.auW242OTyIL);
            this.aUM276RaiDo = new DotNetBarManager(this.Yio27RXx1yY);
            this.Nym27ySNmrs = new DockSite();
            this.FpJ27uZrQLM = new DockSite();
            this.WfT27rxRqSa = new DockSite();
            this.ISl27BSuGcG = new DockSite();
            this.ci727c9hCr9 = new DockSite();
            this.K0u27JRTkpZ = new DockSite();
            this.mD627zZcQ7g = new DockSite();
            this.dpj24ZpOyxI = new DockSite();
            this.aUM276RaiDo.get_AutoDispatchShortcuts().Add(0x70);
            this.aUM276RaiDo.get_AutoDispatchShortcuts().Add(0x20043);
            this.aUM276RaiDo.get_AutoDispatchShortcuts().Add(0x20041);
            this.aUM276RaiDo.get_AutoDispatchShortcuts().Add(0x20056);
            this.aUM276RaiDo.get_AutoDispatchShortcuts().Add(0x20058);
            this.aUM276RaiDo.get_AutoDispatchShortcuts().Add(0x2005a);
            this.aUM276RaiDo.get_AutoDispatchShortcuts().Add(0x20059);
            this.aUM276RaiDo.get_AutoDispatchShortcuts().Add(0x2e);
            this.aUM276RaiDo.get_AutoDispatchShortcuts().Add(0x2d);
            this.aUM276RaiDo.set_DefinitionName("");
            this.aUM276RaiDo.set_EnableFullSizeDock(false);
            this.aUM276RaiDo.set_ShowCustomizeContextMenu(false);
            this.aUM276RaiDo.set_LeftDockSite(this.Nym27ySNmrs);
            this.aUM276RaiDo.set_RightDockSite(this.FpJ27uZrQLM);
            this.aUM276RaiDo.set_TopDockSite(this.WfT27rxRqSa);
            this.aUM276RaiDo.set_BottomDockSite(this.ISl27BSuGcG);
            this.aUM276RaiDo.set_ToolbarLeftDockSite(this.ci727c9hCr9);
            this.aUM276RaiDo.set_ToolbarRightDockSite(this.K0u27JRTkpZ);
            this.aUM276RaiDo.set_ToolbarTopDockSite(this.mD627zZcQ7g);
            this.aUM276RaiDo.set_ToolbarBottomDockSite(this.dpj24ZpOyxI);
            this.Nym27ySNmrs.Dock = DockStyle.Left;
            this.Nym27ySNmrs.set_DocumentDockContainer(new DocumentDockContainer());
            this.Nym27ySNmrs.Name = "leftDockSite";
            this.FpJ27uZrQLM.Dock = DockStyle.Right;
            this.FpJ27uZrQLM.set_DocumentDockContainer(new DocumentDockContainer());
            this.FpJ27uZrQLM.Name = "rightDockSite";
            this.WfT27rxRqSa.Dock = DockStyle.Top;
            this.WfT27rxRqSa.set_DocumentDockContainer(new DocumentDockContainer());
            this.WfT27rxRqSa.Name = "topDockSite";
            this.ISl27BSuGcG.Dock = DockStyle.Bottom;
            this.ISl27BSuGcG.set_DocumentDockContainer(new DocumentDockContainer());
            this.ISl27BSuGcG.Name = "bottomDockSite";
            this.ci727c9hCr9.Dock = DockStyle.Left;
            this.ci727c9hCr9.Name = "tbLeftDockSite";
            this.K0u27JRTkpZ.Dock = DockStyle.Right;
            this.K0u27JRTkpZ.Name = "tbRightDockSite";
            this.mD627zZcQ7g.Dock = DockStyle.Top;
            this.mD627zZcQ7g.Name = "tbTopDockSite";
            this.dpj24ZpOyxI.Dock = DockStyle.Bottom;
            this.dpj24ZpOyxI.Name = "tbBottomDockSite";
            base.Controls.Add(this.Nym27ySNmrs);
            base.Controls.Add(this.FpJ27uZrQLM);
            base.Controls.Add(this.WfT27rxRqSa);
            base.Controls.Add(this.ISl27BSuGcG);
            base.Controls.Add(this.ci727c9hCr9);
            base.Controls.Add(this.K0u27JRTkpZ);
            base.Controls.Add(this.mD627zZcQ7g);
            base.Controls.Add(this.dpj24ZpOyxI);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void KiW27pUGcBw(w33GJAHjonATNbX9poH value)
        {
            if (!ReferenceEquals(this.a3527jY7Yyb, value))
            {
                if (this.a3527jY7Yyb != null)
                {
                    this.a3527jY7Yyb.iVj2VWLrby3();
                }
                this.a3527jY7Yyb = value;
                if (value != null)
                {
                    value.sF62V3H2Kog();
                }
                else
                {
                    this.BxB2SDFh0mX();
                }
                this.UpdatePlugins(null);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Lock()
        {
            if (this.hAp27oTompN() != null)
            {
                this.hAp27oTompN().Plugins.PRh1ZQRTKX();
            }
            this.etr27EuxrRw.PRh1ZQRTKX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool LPd27LgaXxi() => 
            base.DesignMode;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void M6S2ShSJpRP(MtnZLNHIyeQj1IO87JF  )
        {
            if (  is Q2V2BbWzEEwbDTIJGhD)
            {
                this.w9y27W6oejv = null;
            }
            this.cS027lEHExO().Remove( );
             .dam2VTL2GeZ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mDZ2SbVkSQZ(object  , TabStripActionEventArgs  )
        {
            w33GJAHjonATNbX9poH oh = this.auW242OTyIL.get_SelectedTab() as w33GJAHjonATNbX9poH;
            if (this.fxe2SFgy7uO(oh))
            {
                if (this.cS027lEHExO().Count > 0)
                {
                    this.cS027lEHExO()[this.cS027lEHExO().Count - 1].CQ72VLyLkf8();
                }
                else
                {
                    this.BxB2SDFh0mX();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mKe2SUixZlc()
        {
            this.VEO240TGpbJ = new Timer();
            int result = 0;
            if (!int.TryParse(Config.Root.FindItem("Designer").FindItem("Saving").GetProp("AutoSaveMinutes"), out result))
            {
                result = 5;
            }
            this.VEO240TGpbJ.Interval = result * 0xea60;
            this.VEO240TGpbJ.Tick += new EventHandler(this.moT27IfhnWP);
        }

        [MethodImpl(MethodImplOptions.NoInlining), CompilerGenerated]
        private void moT27IfhnWP(object  , EventArgs  )
        {
            if ((this != null) && !this.IsPreviewPageDesigner)
            {
                if (this.cmdSave.Enabled)
                {
                    this.hAp27oTompN().P5v2VQFR3jJ();
                }
                else
                {
                    if (File.Exists(Config.AutoSaveFileName))
                    {
                        File.Delete(Config.AutoSaveFileName);
                    }
                    if (File.Exists(Config.AutoSaveFile))
                    {
                        File.Delete(Config.AutoSaveFile);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mQH2S9OYnvM()
        {
            switch (this.UIStyle)
            {
                case FastReport.Utils.UIStyle.Office2003:
                case FastReport.Utils.UIStyle.Office2007Blue:
                case FastReport.Utils.UIStyle.Office2010Blue:
                    StyleManager.ChangeStyle(5, Color.Empty);
                    break;

                case FastReport.Utils.UIStyle.Office2007Silver:
                case FastReport.Utils.UIStyle.Office2010Silver:
                    StyleManager.ChangeStyle(4, Color.Empty);
                    break;

                case FastReport.Utils.UIStyle.Office2007Black:
                case FastReport.Utils.UIStyle.Office2010Black:
                    StyleManager.ChangeStyle(6, Color.Empty);
                    break;

                case FastReport.Utils.UIStyle.Office2013:
                    StyleManager.ChangeStyle(9, Color.Empty);
                    break;

                case FastReport.Utils.UIStyle.VisualStudio2005:
                case FastReport.Utils.UIStyle.VisualStudio2010:
                    StyleManager.ChangeStyle(8, Color.Empty);
                    break;

                case FastReport.Utils.UIStyle.VisualStudio2012Light:
                    StyleManager.ChangeStyle(10, Color.Empty);
                    break;

                case FastReport.Utils.UIStyle.VistaGlass:
                    StyleManager.ChangeStyle(7, Color.Empty);
                    break;

                default:
                    break;
            }
            this.aUM276RaiDo.set_Style(UIStyleUtils.GetDotNetBarStyle(this.UIStyle));
            foreach (MtnZLNHIyeQj1IO87JF qjiojf in this.cS027lEHExO())
            {
                if (qjiojf is w33GJAHjonATNbX9poH)
                {
                    (qjiojf as w33GJAHjonATNbX9poH).LVY2VaUNy5p();
                }
            }
            this.etr27EuxrRw.jFL1VRQQ5p();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Nai2SxdlvSi()
        {
            XmlItem item = Config.Root.FindItem("Designer");
            string str = "";
            foreach (string str2 in this.RecentFiles)
            {
                str = str + str2 + '\r';
            }
            item.SetProp("RecentFiles", str);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal w33GJAHjonATNbX9poH NsS2SK6wqLW(FastReport.Report  ) => 
            new w33GJAHjonATNbX9poH(this,  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oIm2SWfSo8v()
        {
            if (this.isT27G5akJr)
            {
                this.po62SqCl2Xe();
            }
            if (this.XCh27C5dlvg != null)
            {
                this.dPZ2Sa9oK1t(this.NsS2SK6wqLW(this.XCh27C5dlvg));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            this.aUM276RaiDo.set_ParentForm(base.FindForm());
            if (base.DesignMode)
            {
                this.r2x2SdvRhDG();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void po62SqCl2Xe()
        {
            if (this.IXT27gao9dw() == null)
            {
                this.w9y27W6oejv = new Q2V2BbWzEEwbDTIJGhD(this);
                this.G8g2SwHSr4f(this.w9y27W6oejv);
                this.UpdatePlugins(null);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qB02SygcjWw()
        {
            this.R7X24YDjE8A = new NewCommand(this);
            this.zSV24AM7Tr5 = new NewPageCommand(this);
            this.ymL24lctT0F = new NewDialogCommand(this);
            this.JEa24km4uyf = new OpenCommand(this);
            this.UUp2482IIeH = new SaveCommand(this);
            this.GoP245qyBBs = new SaveAsCommand(this);
            this.wNa24nxi7MA = new SaveAllCommand(this);
            this.mPf24XpSeAh = new CloseCommand(this);
            this.o5y24MuP6MK = new CloseAllCommand(this);
            this.ktq24iI6fZO = new PreviewCommand(this);
            this.trB24SZ8fIV = new PrinterSettingsCommand(this);
            this.rUE247xiDPo = new PageSettingsCommand(this);
            this.tpO244p2H2g = new AddDataCommand(this);
            this.kBf241wUoa6 = new ChooseDataCommand(this);
            this.ESf24OyfeK1 = new UndoCommand(this);
            this.F4j24vvYxdG = new RedoCommand(this);
            this.HI724NrBWYe = new CutCommand(this);
            this.jTp24LNEv5B = new CopyCommand(this);
            this.E3c24Tyah6d = new PasteCommand(this);
            this.Hrn24s3YYSw = new FormatPainterCommand(this);
            this.KIS24takFGL = new DeleteCommand(this);
            this.QxU24RwjLNs = new DeletePageCommand(this);
            this.VI124CJDeZJ = new SelectAllCommand(this);
            this.eFS24jV3H94 = new GroupCommand(this);
            this.EQv24EXoSBb = new UngroupCommand(this);
            this.Tb424UuWXc3 = new EditCommand(this);
            this.k9a249iv61D = new FindCommand(this);
            this.Xta24GHefS3 = new ReplaceCommand(this);
            this.kO4243GZ2tZ = new BringToFrontCommand(this);
            this.tv524W3cU0W = new SendToBackCommand(this);
            this.nYN24eKwIXJ = new InsertCommand(this);
            this.CLb24bGYbn4 = new InsertBandCommand(this);
            this.aFK24wj7yvi = new RecentFilesCommand(this);
            this.GIt24hyynep = new SelectLanguageCommand(this);
            this.ogN24F2FPPP = new ViewStartPageCommand(this);
            this.UM524DonK6O = new ReportSettingsCommand(this);
            this.UX924qiT7ir = new OptionsCommand(this);
            this.G4Y24KUJKNc = new ReportStylesCommand(this);
            this.IJl24alO6XI = new HelpContentsCommand(this);
            this.eMP24mU17Rf = new AboutCommand(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void qef27ZEvCnP(string  , string  )
        {
            this.MessagesWindow.AddMessage( ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void r2x2SdvRhDG()
        {
            foreach (Bar bar in this.aUM276RaiDo.get_Bars())
            {
                bar.set_CanUndock(false);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RefreshLayout()
        {
            this.d442SQf9n9M(this.SFW27xoaRKX);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RestoreConfig()
        {
            base.SuspendLayout();
            this.suk2SfAnpSK();
            this.GJU2SHN7P05(Config.Root);
            this.etr27EuxrRw.kaG1pD0gDj();
            base.ResumeLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Timer rqi27s3QPOf() => 
            this.VEO240TGpbJ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SaveConfig()
        {
            this.Nai2SxdlvSi();
            this.etr27EuxrRw.k0F1oeaMhg();
            this.Tng2SP2ix2L(Config.Root);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SelectionChanged(object sender)
        {
            ObjectCollection list = new ObjectCollection();
            this.SelectedObjects.CopyTo(list);
            foreach (Base base2 in list)
            {
                if ((base2 is ComponentBase) && ((base2 as ComponentBase).GroupIndex != 0))
                {
                    int groupIndex = (base2 as ComponentBase).GroupIndex;
                    foreach (Base base3 in this.Objects)
                    {
                        if ((base3 is ComponentBase) && (((base3 as ComponentBase).GroupIndex == groupIndex) && (this.SelectedObjects.IndexOf(base3) == -1)))
                        {
                            this.SelectedObjects.Add(base3);
                        }
                    }
                }
            }
            foreach (Base base4 in this.ALs27wCgfOM)
            {
                base4.SelectionChanged();
            }
            if (this.VgE27aigg2A && (this.qBD27m5XFO0 != null))
            {
                foreach (Base base5 in list)
                {
                    base5.SelectionChanged();
                    if (base5 is ReportComponentBase)
                    {
                        (base5 as ReportComponentBase).AssignFormat(this.qBD27m5XFO0);
                    }
                }
            }
            this.SelectedComponents.qmx1527MFA();
            this.SelectedReportComponents.GhDwUwGI5N();
            this.SelectedTextObjects.wEr2JgjSEe5();
            if (this.hAp27oTompN() != null)
            {
                this.hAp27oTompN().Plugins.WDC4zhULBv(sender);
            }
            this.etr27EuxrRw.WDC4zhULBv(sender);
            this.SelectedObjects.CopyTo(this.ALs27wCgfOM);
            if (this.VgE27aigg2A && (this.qBD27m5XFO0 != null))
            {
                this.SetModified();
            }
            this.zPP2SmNYxkf();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetModified()
        {
            this.SetModified(null, "Change");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetModified(object sender, string action)
        {
            this.SetModified(sender, action, null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetModified(object sender, string action, string objName)
        {
            this.ATT27K0CSSc = true;
            if (this.hAp27oTompN() != null)
            {
                this.hAp27oTompN().Ye72VbQUVhG(sender, action, objName);
            }
            this.UpdatePlugins(sender);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SGT2SeRV1Up(object  , TabStripTabChangedEventArgs  )
        {
            if ( .NewTab is MtnZLNHIyeQj1IO87JF)
            {
                if ( .NewTab is Q2V2BbWzEEwbDTIJGhD)
                {
                    this.KiW27pUGcBw(null);
                }
                else
                {
                    this.KiW27pUGcBw( .NewTab as w33GJAHjonATNbX9poH);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ShowMessage(string msg)
        {
            this.MessagesWindow.AddMessage(msg, 1, 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void ShowStatus(string location, string size, string text)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void SMT2ScEYpxl(ObjectInfo  , InsertFrom  )
        {
            ObjectInfo[] infoArray = new ObjectInfo[] {   };
            this.TIi2SrFyBaf(infoArray,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void StartAutoSave()
        {
            if (!this.IsPreviewPageDesigner)
            {
                if (File.Exists(Config.AutoSaveFile) && (File.Exists(Config.AutoSaveFileName) && (Config.Root.FindItem("Designer").FindItem("Saving").GetProp("EnableAutoSave") != "0")))
                {
                    string str = File.ReadAllText(Config.AutoSaveFileName);
                    using (hFErNEfsXwaGtIYovKH vkh = new hFErNEfsXwaGtIYovKH(str))
                    {
                        if (vkh.ShowDialog() == DialogResult.OK)
                        {
                            this.hAp27oTompN().Vu22VxYicrH(str);
                            this.SetModified();
                        }
                    }
                }
                if (File.Exists(Config.AutoSaveFileName))
                {
                    File.Delete(Config.AutoSaveFileName);
                }
                if (File.Exists(Config.AutoSaveFile))
                {
                    File.Delete(Config.AutoSaveFile);
                }
                this.VEO240TGpbJ.Enabled = Config.Root.FindItem("Designer").FindItem("Saving").GetProp("EnableAutoSave") != "0";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void StopAutoSave()
        {
            if (!this.IsPreviewPageDesigner)
            {
                this.VEO240TGpbJ.Stop();
                if (File.Exists(Config.AutoSaveFileName))
                {
                    File.Delete(Config.AutoSaveFileName);
                }
                if (File.Exists(Config.AutoSaveFile))
                {
                    File.Delete(Config.AutoSaveFile);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void suk2SfAnpSK()
        {
            string[] strArray = Config.Root.FindItem("Designer").GetProp("RecentFiles").Split(new char[] { '\r' });
            this.RecentFiles.Clear();
            foreach (string str in strArray)
            {
                if (!string.IsNullOrEmpty(str))
                {
                    this.RecentFiles.Add(str);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void TIi2SrFyBaf(ObjectInfo[]  , InsertFrom  )
        {
            ObjectCollection objects = new ObjectCollection();
            this.hAp27oTompN().JoW2oV4eio0().CancelPaste();
            this.SelectedObjects.Clear();
            foreach (ObjectInfo info in  )
            {
                Base base2 = Activator.CreateInstance(info.Object) as Base;
                this.Agl277TEhOC().xlHIipcQrTA(base2 as ReportComponentBase);
                base2.OnBeforeInsert(info.Flags);
                objects.Add(base2);
                base2.Parent = this.hAp27oTompN().JoW2oV4eio0().GetParentForPastedObjects();
                base2.CreateUniqueName();
                Config.DesignerSettings.BEXmDFR1Ph(this, new ObjectInsertedEventArgs(base2,  ));
                this.SelectedObjects.Add(base2);
                this.Objects.Add(base2);
            }
            this.hAp27oTompN().JoW2oV4eio0().Paste(objects,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Tng2SP2ix2L(XmlItem  )
        {
             .FindItem("Designer").FindItem("DockRibbon").SetProp("Text", this.aUM276RaiDo.get_LayoutDefinition());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Unlock()
        {
            if (this.hAp27oTompN() != null)
            {
                this.hAp27oTompN().Plugins.mIq12MBCb4();
            }
            this.etr27EuxrRw.mIq12MBCb4();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdatePlugins(object sender)
        {
            if (this.hAp27oTompN() != null)
            {
                this.hAp27oTompN().Plugins.A0U1IGyrYx(sender);
            }
            this.etr27EuxrRw.A0U1IGyrYx(sender);
            this.zPP2SmNYxkf();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void V4g2S3Yu6bZ()
        {
            this.auW242OTyIL.set_TabsVisible(this.isT27G5akJr);
            if (this.isT27G5akJr)
            {
                this.po62SqCl2Xe();
            }
            else if (this.IXT27gao9dw() != null)
            {
                this.IXT27gao9dw().dam2VTL2GeZ();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void xou2SJApITH(bool  )
        {
            this.wPG24IgiD6X.O8Bgg0XVr5K( );
            this.FormatPainter = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YqY2SGDGPTa()
        {
            base.SuspendLayout();
            this.InitPlugins();
            foreach (Type type in DesignerPlugins.dvGID5FIEHR)
            {
                IDesignerPlugin plugin = this.etr27EuxrRw.u4p46mLfOx(type);
                if (plugin is ToolWindowBase)
                {
                    (plugin as ToolWindowBase).d8BSzbBvjE();
                }
            }
            base.ResumeLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void YvF272CYEo3(string  , int  , int  )
        {
            this.MessagesWindow.AddMessage( ,  ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zPP2SmNYxkf()
        {
            if (this.dCW24PdN42J != null)
            {
                this.dCW24PdN42J(this, EventArgs.Empty);
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.Report Report
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.XCh27C5dlvg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.XCh27C5dlvg = value;
                if (this.XCh27C5dlvg != null)
                {
                    this.XCh27C5dlvg.Designer = this;
                }
                this.oIm2SWfSo8v();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.Report ActiveReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a3527jY7Yyb?.Report;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                foreach (MtnZLNHIyeQj1IO87JF qjiojf in this.cS027lEHExO())
                {
                    if ((qjiojf is w33GJAHjonATNbX9poH) && ReferenceEquals((qjiojf as w33GJAHjonATNbX9poH).Report, value))
                    {
                        qjiojf.CQ72VLyLkf8();
                        break;
                    }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public PluginCollection Plugins =>
            this.etr27EuxrRw;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ObjectCollection Objects =>
            this.ul227etEcbf;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public SelectedObjectCollection SelectedObjects =>
            this.vw727bRue6i;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.SelectedComponents SelectedComponents =>
            this.sOo27hi2gU7;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.SelectedReportComponents SelectedReportComponents =>
            this.Wnn27F9fEkH;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.SelectedTextObjects SelectedTextObjects =>
            this.l8N27DghFLs;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool Modified
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ATT27K0CSSc;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ATT27K0CSSc = value;
        }

        public bool AskSave
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BJl27HCxCiP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.BJl27HCxCiP = value;
        }

        public DesignerRestrictions Restrictions =>
            this.txW270HuKO9;

        [DefaultValue(false)]
        public bool MdiMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.isT27G5akJr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.isT27G5akJr = value;
                this.V4g2S3Yu6bZ();
            }
        }

        [DefaultValue(10)]
        public FastReport.Utils.UIStyle UIStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gpr27dWAVx3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.gpr27dWAVx3 = value;
                this.mQH2S9OYnvM();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsPreviewPageDesigner
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.v0927PJGOlr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.v0927PJGOlr = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public NewCommand cmdNew =>
            this.R7X24YDjE8A;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public NewPageCommand cmdNewPage =>
            this.zSV24AM7Tr5;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public NewDialogCommand cmdNewDialog =>
            this.ymL24lctT0F;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public OpenCommand cmdOpen =>
            this.JEa24km4uyf;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public SaveCommand cmdSave =>
            this.UUp2482IIeH;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SaveAsCommand cmdSaveAs =>
            this.GoP245qyBBs;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public SaveAllCommand cmdSaveAll =>
            this.wNa24nxi7MA;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public CloseCommand cmdClose =>
            this.mPf24XpSeAh;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public CloseAllCommand cmdCloseAll =>
            this.o5y24MuP6MK;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PreviewCommand cmdPreview =>
            this.ktq24iI6fZO;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PrinterSettingsCommand cmdPrinterSetup =>
            this.trB24SZ8fIV;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public PageSettingsCommand cmdPageSetup =>
            this.rUE247xiDPo;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public AddDataCommand cmdAddData =>
            this.tpO244p2H2g;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ChooseDataCommand cmdChooseData =>
            this.kBf241wUoa6;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UndoCommand cmdUndo =>
            this.ESf24OyfeK1;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public RedoCommand cmdRedo =>
            this.F4j24vvYxdG;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public CutCommand cmdCut =>
            this.HI724NrBWYe;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public CopyCommand cmdCopy =>
            this.jTp24LNEv5B;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PasteCommand cmdPaste =>
            this.E3c24Tyah6d;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FormatPainterCommand cmdFormatPainter =>
            this.Hrn24s3YYSw;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public DeleteCommand cmdDelete =>
            this.KIS24takFGL;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DeletePageCommand cmdDeletePage =>
            this.QxU24RwjLNs;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public SelectAllCommand cmdSelectAll =>
            this.VI124CJDeZJ;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GroupCommand cmdGroup =>
            this.eFS24jV3H94;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UngroupCommand cmdUngroup =>
            this.EQv24EXoSBb;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public EditCommand cmdEdit =>
            this.Tb424UuWXc3;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FindCommand cmdFind =>
            this.k9a249iv61D;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ReplaceCommand cmdReplace =>
            this.Xta24GHefS3;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public BringToFrontCommand cmdBringToFront =>
            this.kO4243GZ2tZ;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SendToBackCommand cmdSendToBack =>
            this.tv524W3cU0W;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public InsertCommand cmdInsert =>
            this.nYN24eKwIXJ;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public InsertBandCommand cmdInsertBand =>
            this.CLb24bGYbn4;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public RecentFilesCommand cmdRecentFiles =>
            this.aFK24wj7yvi;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public SelectLanguageCommand cmdSelectLanguage =>
            this.GIt24hyynep;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ViewStartPageCommand cmdViewStartPage =>
            this.ogN24F2FPPP;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ReportSettingsCommand cmdReportSettings =>
            this.UM524DonK6O;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public OptionsCommand cmdOptions =>
            this.UX924qiT7ir;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ReportStylesCommand cmdReportStyles =>
            this.G4Y24KUJKNc;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public HelpContentsCommand cmdHelpContents =>
            this.IJl24alO6XI;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AboutCommand cmdAbout =>
            this.eMP24mU17Rf;

        [Browsable(false)]
        public string LayoutState
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                XmlDocument document = new XmlDocument {
                    Root = { Name = "Config" }
                };
                this.Tng2SP2ix2L(document.Root);
                using (MemoryStream stream = new MemoryStream())
                {
                    document.Save(stream);
                    return new UTF8Encoding().GetString(stream.ToArray());
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.SFW27xoaRKX = value;
                if (this.mpo27f0txjF)
                {
                    this.iHd27QF3Gsk = true;
                }
                else
                {
                    this.d442SQf9n9M(value);
                }
            }
        }

        internal List<string> RecentFiles =>
            this.LMg27UnnYw6;

        internal TNYH35FAZUMN752mb1U Clipboard =>
            this.LZn279ULLd4;

        internal FastReport.Design.ToolWindows.PropertiesWindow PropertiesWindow =>
            this.XqY24V8DD2q;

        internal FastReport.Design.ToolWindows.ReportTreeWindow ReportTreeWindow =>
            this.roc24o3rou8;

        internal FastReport.Design.ToolWindows.MessagesWindow MessagesWindow =>
            this.yC024pvJZjZ;

        internal e2aK0oJvrewt68IdeCL Editor =>
            this.hAp27oTompN().Editor;

        internal bool FormatPainter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VgE27aigg2A;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.VgE27aigg2A != value)
                {
                    this.VgE27aigg2A = value;
                    this.qBD27m5XFO0 = value ? this.SelectedReportComponents.First : null;
                    this.UpdatePlugins(null);
                }
            }
        }
    }
}

