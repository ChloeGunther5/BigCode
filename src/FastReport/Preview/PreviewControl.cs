namespace FastReport.Preview
{
    using AArxQqJQnH8NlhHfLTi;
    using FastReport;
    using FastReport.Cloud.StorageClient;
    using FastReport.Cloud.StorageClient.Box;
    using FastReport.Cloud.StorageClient.Dropbox;
    using FastReport.Cloud.StorageClient.FastCloud;
    using FastReport.Cloud.StorageClient.Ftp;
    using FastReport.Cloud.StorageClient.GoogleDrive;
    using FastReport.Cloud.StorageClient.SkyDrive;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.Export;
    using FastReport.Export.Email;
    using FastReport.Forms;
    using FastReport.Utils;
    using oHtgRGQoxBfcqLiOKQ;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(FastReport.Report), "Resources.PreviewControl.bmp"), ToolboxItem(true)]
    public class PreviewControl : UserControl
    {
        private IContainer H38IRdqjgPD;
        private TabControl sStIR6b6UsQ;
        private GiLXt0B7dOfUboQ3Lt T2VIRBnCQSB;
        private ExpandableSplitter VQaIRytUO25;
        private LabelItem JJGIRue2EIs;
        private LabelItem wO2IRrOyeON;
        private LabelItem EWqIRcbpGbA;
        private ItemContainer LvJIRJqOkKd;
        private ItemContainer KM3IRzkYfLw;
        private SliderItem ax6ICZDABwN;
        private ButtonItem TpAIC2Q9aqB;
        private ButtonItem RYZICINjexY;
        private ButtonItem GJNICgeifDf;
        private ButtonItem EXEICVUlq0L;
        private ButtonItem laOICoDunTC;
        private ButtonItem Gb5ICpo7ohp;
        private ButtonItem gwNICYrrxLq;
        private ButtonItem XCeICALoBiB;
        private ButtonItem NgHIClgrixU;
        private ButtonItem IB6ICk73qIV;
        private ButtonItem wNEIC8CjSmM;
        private ButtonItem nnHIC5J70Fq;
        private ButtonItem kF9ICnTyn5s;
        private ButtonItem WUxICX7YMg4;
        private ButtonItem fV0ICMjdNUH;
        private ButtonItem h8tICiMYCbt;
        private ButtonItem PQ2ICSYG5RF;
        private ButtonItem rJBIC7PVSnw;
        private ButtonItem NUTIC4ZxZLV;
        private TextBoxX DirIC1ZQWYG;
        private ControlContainerItem tmOICOob7Er;
        private LabelItem pGUICvDwkG8;
        private Bar RVYICNpVI9Y;
        private Bar NxDICLvyjkD;
        private FastReport.Report nWaICTsmgT5;
        private List<hcMVmmJBpyXeaqwvuhv> cJKICsLxZfA;
        private bool TVfICtmpLKl;
        private bool gvIICRY2wCo;
        private Color STKICCabfOU;
        private Color OL4ICjqtgbs;
        private PreviewButtons rKnICETXhuY;
        private bool FZrICUVxnDZ;
        private Timer aNfIC97c9QS;
        private float PNPICGpfu1d;
        private float s95IC3QNRMd;
        private bool vRDICWTHPgF;
        private hcMVmmJBpyXeaqwvuhv pUiICeagxmu;
        private bool h9qICbNMTvP;
        private FastReport.Utils.UIStyle Xa4ICwoSAEh;
        private bool gmLIChvRtv3;
        private Point ki6ICF5Ox0H;
        private EventHandler nZNICD1jlXu;

        public event EventHandler PageChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.nZNICD1jlXu;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.nZNICD1jlXu, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.nZNICD1jlXu;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.nZNICD1jlXu, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PreviewControl()
        {
            new FastReport.Report().Dispose();
            BarUtilities.set_UseTextRenderer(true);
            this.cJKICsLxZfA = new List<hcMVmmJBpyXeaqwvuhv>();
            this.ALQItdj2ETB();
            this.TVfICtmpLKl = true;
            this.gvIICRY2wCo = true;
            this.OutlineVisible = false;
            this.UIStyle = Config.UIStyle;
            this.maMIRglwO5d();
            this.XmLIRVvLxmH();
            this.NysIRlwaHOI();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aAgIRYEytL0()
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
            eDotNetBarStyle dotNetBarStyle = UIStyleUtils.GetDotNetBarStyle(this.UIStyle);
            this.NxDICLvyjkD.set_Style(dotNetBarStyle);
            this.RVYICNpVI9Y.set_Style(dotNetBarStyle);
            this.sStIR6b6UsQ.set_Style(UIStyleUtils.GetTabStripStyle(this.UIStyle));
            this.T2VIRBnCQSB.Style = this.UIStyle;
            foreach (hcMVmmJBpyXeaqwvuhv xeaqwvuhv in this.cJKICsLxZfA)
            {
                xeaqwvuhv.Style = this.UIStyle;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddTab(FastReport.Report report, string text)
        {
            this.AddTab(report, text, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddTab(FastReport.Report report, string text, bool setActive)
        {
            if (this.nWaICTsmgT5 == null)
            {
                this.NkwIRn7hKcd(report);
            }
            this.fdpIR1Syfqi(report, text, null, setActive);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ALgIRicRGOB(string  )
        {
            this.wO2IRrOyeON.set_Text( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ALQItdj2ETB()
        {
            this.sStIR6b6UsQ = new TabControl();
            this.VQaIRytUO25 = new ExpandableSplitter();
            this.NxDICLvyjkD = new Bar();
            this.DirIC1ZQWYG = new TextBoxX();
            this.TpAIC2Q9aqB = new ButtonItem();
            this.RYZICINjexY = new ButtonItem();
            this.GJNICgeifDf = new ButtonItem();
            this.EXEICVUlq0L = new ButtonItem();
            this.laOICoDunTC = new ButtonItem();
            this.Gb5ICpo7ohp = new ButtonItem();
            this.gwNICYrrxLq = new ButtonItem();
            this.XCeICALoBiB = new ButtonItem();
            this.NgHIClgrixU = new ButtonItem();
            this.IB6ICk73qIV = new ButtonItem();
            this.wNEIC8CjSmM = new ButtonItem();
            this.nnHIC5J70Fq = new ButtonItem();
            this.kF9ICnTyn5s = new ButtonItem();
            this.tmOICOob7Er = new ControlContainerItem();
            this.pGUICvDwkG8 = new LabelItem();
            this.WUxICX7YMg4 = new ButtonItem();
            this.fV0ICMjdNUH = new ButtonItem();
            this.h8tICiMYCbt = new ButtonItem();
            this.RVYICNpVI9Y = new Bar();
            this.JJGIRue2EIs = new LabelItem();
            this.wO2IRrOyeON = new LabelItem();
            this.EWqIRcbpGbA = new LabelItem();
            this.LvJIRJqOkKd = new ItemContainer();
            this.KM3IRzkYfLw = new ItemContainer();
            this.PQ2ICSYG5RF = new ButtonItem();
            this.rJBIC7PVSnw = new ButtonItem();
            this.NUTIC4ZxZLV = new ButtonItem();
            this.ax6ICZDABwN = new SliderItem();
            this.T2VIRBnCQSB = new GiLXt0B7dOfUboQ3Lt();
            this.sStIR6b6UsQ.BeginInit();
            this.NxDICLvyjkD.BeginInit();
            this.NxDICLvyjkD.SuspendLayout();
            this.RVYICNpVI9Y.BeginInit();
            base.SuspendLayout();
            this.sStIR6b6UsQ.set_AutoCloseTabs(true);
            this.sStIR6b6UsQ.BackColor = SystemColors.AppWorkspace;
            this.sStIR6b6UsQ.set_CanReorderTabs(true);
            this.sStIR6b6UsQ.set_CloseButtonOnTabsVisible(true);
            this.sStIR6b6UsQ.set_CloseButtonVisible(true);
            this.sStIR6b6UsQ.Dock = DockStyle.Fill;
            this.sStIR6b6UsQ.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.sStIR6b6UsQ.ForeColor = Color.Black;
            this.sStIR6b6UsQ.Location = new Point(0x99, 0x1c);
            this.sStIR6b6UsQ.Name = "tabControl";
            this.sStIR6b6UsQ.set_SelectedTabFont(new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xcc));
            this.sStIR6b6UsQ.set_SelectedTabIndex(-1);
            this.sStIR6b6UsQ.Size = new Size(490, 0xe2);
            this.sStIR6b6UsQ.set_Style(9);
            this.sStIR6b6UsQ.TabIndex = 2;
            this.sStIR6b6UsQ.set_TabLayoutType(1);
            this.sStIR6b6UsQ.set_TabsVisible(false);
            this.sStIR6b6UsQ.Text = "tabControl1";
            this.sStIR6b6UsQ.add_SelectedTabChanged(new TabStrip.SelectedTabChangedEventHandler(this, this.XoqIRZ7sIqW));
            this.sStIR6b6UsQ.add_TabItemClose(new TabStrip.UserActionEventHandler(this, this.i83ItzuwHof));
            this.sStIR6b6UsQ.Resize += new EventHandler(this.wKqIR23fhvA);
            this.VQaIRytUO25.set_BackColor(Color.FromArgb(0xef, 0xef, 0xf2));
            this.VQaIRytUO25.set_BackColor2(Color.FromArgb(0xe2, 0xe2, 0xe5));
            this.VQaIRytUO25.set_BackColor2SchemePart(0x35);
            this.VQaIRytUO25.set_BackColorSchemePart(0x33);
            this.VQaIRytUO25.set_Expandable(false);
            this.VQaIRytUO25.set_ExpandFillColor(Color.FromArgb(0xe2, 0xe2, 0xe5));
            this.VQaIRytUO25.set_ExpandFillColorSchemePart(0x35);
            this.VQaIRytUO25.set_ExpandLineColor(Color.Black);
            this.VQaIRytUO25.set_ExpandLineColorSchemePart(40);
            this.VQaIRytUO25.ForeColor = Color.Black;
            this.VQaIRytUO25.set_GripDarkColor(Color.Black);
            this.VQaIRytUO25.set_GripDarkColorSchemePart(40);
            this.VQaIRytUO25.set_GripLightColor(Color.FromArgb(0xef, 0xef, 0xf2));
            this.VQaIRytUO25.set_GripLightColorSchemePart(0);
            this.VQaIRytUO25.set_HotBackColor(Color.FromArgb(0, 0x7a, 0xcc));
            this.VQaIRytUO25.set_HotBackColor2(Color.Empty);
            this.VQaIRytUO25.set_HotBackColor2SchemePart(0x23);
            this.VQaIRytUO25.set_HotBackColorSchemePart(0x22);
            this.VQaIRytUO25.set_HotExpandFillColor(Color.FromArgb(0xe2, 0xe2, 0xe5));
            this.VQaIRytUO25.set_HotExpandFillColorSchemePart(0x35);
            this.VQaIRytUO25.set_HotExpandLineColor(Color.Black);
            this.VQaIRytUO25.set_HotExpandLineColorSchemePart(40);
            this.VQaIRytUO25.set_HotGripDarkColor(Color.FromArgb(0xe2, 0xe2, 0xe5));
            this.VQaIRytUO25.set_HotGripDarkColorSchemePart(0x35);
            this.VQaIRytUO25.set_HotGripLightColor(Color.FromArgb(0xef, 0xef, 0xf2));
            this.VQaIRytUO25.set_HotGripLightColorSchemePart(0);
            this.VQaIRytUO25.Location = new Point(150, 0x1c);
            this.VQaIRytUO25.Name = "splitter";
            this.VQaIRytUO25.Size = new Size(3, 0xe2);
            this.VQaIRytUO25.set_Style(2);
            this.VQaIRytUO25.TabIndex = 4;
            this.VQaIRytUO25.TabStop = false;
            this.NxDICLvyjkD.AccessibleDescription = "bar1 (toolBar)";
            this.NxDICLvyjkD.AccessibleName = "bar1";
            this.NxDICLvyjkD.AccessibleRole = AccessibleRole.ToolBar;
            this.NxDICLvyjkD.Controls.Add(this.DirIC1ZQWYG);
            this.NxDICLvyjkD.Dock = DockStyle.Top;
            this.NxDICLvyjkD.Font = new Font("Tahoma", 9f);
            BaseItem[] itemArray = new BaseItem[] { this.TpAIC2Q9aqB, this.RYZICINjexY, this.GJNICgeifDf, this.EXEICVUlq0L, this.laOICoDunTC, this.Gb5ICpo7ohp, this.gwNICYrrxLq, this.XCeICALoBiB, this.NgHIClgrixU };
            itemArray[9] = this.IB6ICk73qIV;
            itemArray[10] = this.wNEIC8CjSmM;
            itemArray[11] = this.nnHIC5J70Fq;
            itemArray[12] = this.kF9ICnTyn5s;
            itemArray[13] = this.tmOICOob7Er;
            itemArray[14] = this.pGUICvDwkG8;
            itemArray[15] = this.WUxICX7YMg4;
            itemArray[0x10] = this.fV0ICMjdNUH;
            itemArray[0x11] = this.h8tICiMYCbt;
            this.NxDICLvyjkD.get_Items().AddRange(itemArray);
            this.NxDICLvyjkD.set_Location(new Point(0, 0));
            this.NxDICLvyjkD.set_Name("toolBar");
            this.NxDICLvyjkD.set_RoundCorners(false);
            this.NxDICLvyjkD.set_Size(new Size(0x283, 0x1c));
            this.NxDICLvyjkD.set_Stretch(true);
            this.NxDICLvyjkD.set_Style(4);
            this.NxDICLvyjkD.set_TabIndex(6);
            this.NxDICLvyjkD.set_TabStop(false);
            this.NxDICLvyjkD.Text = "bar1";
            this.DirIC1ZQWYG.BackColor = Color.White;
            this.DirIC1ZQWYG.get_Border().set_Class("TextBoxBorder");
            this.DirIC1ZQWYG.get_Border().set_CornerType(1);
            this.DirIC1ZQWYG.set_DisabledBackColor(Color.White);
            this.DirIC1ZQWYG.ForeColor = Color.Black;
            this.DirIC1ZQWYG.Location = new Point(0x223, 2);
            this.DirIC1ZQWYG.Name = "tbPageNo";
            this.DirIC1ZQWYG.Size = new Size(40, 0x17);
            this.DirIC1ZQWYG.TabIndex = 1;
            this.DirIC1ZQWYG.TextAlign = HorizontalAlignment.Right;
            this.DirIC1ZQWYG.Click += new EventHandler(this.C2qIRa0Q7IE);
            this.DirIC1ZQWYG.KeyDown += new KeyEventHandler(this.pu0IRwGIt7S);
            this.DirIC1ZQWYG.KeyPress += new KeyPressEventHandler(this.HlQIRhZN9Gb);
            this.TpAIC2Q9aqB.set_ButtonStyle(2);
            this.TpAIC2Q9aqB.set_Name("btnDesign");
            this.TpAIC2Q9aqB.set_Text("Design");
            this.TpAIC2Q9aqB.add_Click(new EventHandler(this.Hr4IRTAJkfC));
            this.RYZICINjexY.set_ButtonStyle(2);
            this.RYZICINjexY.set_Name("btnPrint");
            this.RYZICINjexY.set_Text("Print");
            this.RYZICINjexY.add_Click(new EventHandler(this.xuWIRs3B2ja));
            this.GJNICgeifDf.set_Name("btnOpen");
            this.GJNICgeifDf.set_Text("Open");
            this.GJNICgeifDf.add_Click(new EventHandler(this.v1HIRtHOUtn));
            this.EXEICVUlq0L.set_AutoExpandOnClick(true);
            this.EXEICVUlq0L.set_ButtonStyle(2);
            this.EXEICVUlq0L.set_Name("btnSave");
            this.EXEICVUlq0L.set_Text("Save");
            this.laOICoDunTC.set_Name("btnEmail");
            this.laOICoDunTC.set_Text("Email");
            this.laOICoDunTC.add_Click(new EventHandler(this.E5xIRRNFqRG));
            this.Gb5ICpo7ohp.set_AutoExpandOnClick(true);
            this.Gb5ICpo7ohp.set_Name("btnEmailMapi");
            this.Gb5ICpo7ohp.set_Text("Email");
            this.gwNICYrrxLq.set_Name("btnFind");
            this.gwNICYrrxLq.set_Text("Find");
            this.gwNICYrrxLq.add_Click(new EventHandler(this.e3rIRCdH5MJ));
            this.XCeICALoBiB.set_AutoCheckOnClick(true);
            this.XCeICALoBiB.set_BeginGroup(true);
            this.XCeICALoBiB.set_Name("btnOutline");
            this.XCeICALoBiB.set_Text("Outline");
            this.XCeICALoBiB.add_Click(new EventHandler(this.JqUIRDPPCH5));
            this.NgHIClgrixU.set_Name("btnPageSetup");
            this.NgHIClgrixU.set_Text("Page Setup");
            this.NgHIClgrixU.add_Click(new EventHandler(this.mFyIRqXPd6F));
            this.IB6ICk73qIV.set_Name("btnEdit");
            this.IB6ICk73qIV.set_Text("Edit");
            this.IB6ICk73qIV.add_Click(new EventHandler(this.PLXIRG7phj4));
            this.wNEIC8CjSmM.set_Name("btnWatermark");
            this.wNEIC8CjSmM.set_Text("Watermark");
            this.wNEIC8CjSmM.add_Click(new EventHandler(this.IjYIRF7oXRI));
            this.nnHIC5J70Fq.set_BeginGroup(true);
            this.nnHIC5J70Fq.set_Name("btnFirst");
            this.nnHIC5J70Fq.set_Text("First");
            this.nnHIC5J70Fq.add_Click(new EventHandler(this.kjaIR3J8cJf));
            this.kF9ICnTyn5s.set_Name("btnPrior");
            this.kF9ICnTyn5s.set_Text("Prior");
            this.kF9ICnTyn5s.add_Click(new EventHandler(this.osYIRWogOlF));
            this.tmOICOob7Er.set_AllowItemResize(false);
            this.tmOICOob7Er.set_Control(this.DirIC1ZQWYG);
            this.tmOICOob7Er.set_MenuVisibility(0);
            this.tmOICOob7Er.set_Name("controlContainerItem1");
            this.pGUICvDwkG8.set_ForeColor(SystemColors.WindowText);
            this.pGUICvDwkG8.set_Name("lblTotalPages");
            this.pGUICvDwkG8.set_Text("ofM");
            this.WUxICX7YMg4.set_Name("btnNext");
            this.WUxICX7YMg4.set_Text("Next");
            this.WUxICX7YMg4.add_Click(new EventHandler(this.OwgIRetVeGC));
            this.fV0ICMjdNUH.set_Name("btnLast");
            this.fV0ICMjdNUH.set_Text("Last");
            this.fV0ICMjdNUH.add_Click(new EventHandler(this.sMiIRbH6wb7));
            this.h8tICiMYCbt.set_BeginGroup(true);
            this.h8tICiMYCbt.set_Name("btnClose");
            this.h8tICiMYCbt.set_Text("Close");
            this.h8tICiMYCbt.add_Click(new EventHandler(this.BjmIRKi1O2m));
            this.RVYICNpVI9Y.AccessibleDescription = "DotNetBar Bar (statusBar)";
            this.RVYICNpVI9Y.AccessibleName = "DotNetBar Bar";
            this.RVYICNpVI9Y.AccessibleRole = AccessibleRole.StatusBar;
            this.RVYICNpVI9Y.set_BarType(2);
            this.RVYICNpVI9Y.Dock = DockStyle.Bottom;
            this.RVYICNpVI9Y.Font = new Font("Tahoma", 9f);
            BaseItem[] itemArray2 = new BaseItem[] { this.JJGIRue2EIs, this.wO2IRrOyeON, this.EWqIRcbpGbA, this.LvJIRJqOkKd };
            this.RVYICNpVI9Y.get_Items().AddRange(itemArray2);
            this.RVYICNpVI9Y.set_Location(new Point(0, 0xfe));
            this.RVYICNpVI9Y.set_Name("statusBar");
            this.RVYICNpVI9Y.set_PaddingBottom(2);
            this.RVYICNpVI9Y.set_PaddingRight(0x10);
            this.RVYICNpVI9Y.set_PaddingTop(3);
            this.RVYICNpVI9Y.set_Size(new Size(0x283, 0x1d));
            this.RVYICNpVI9Y.set_Stretch(true);
            this.RVYICNpVI9Y.set_Style(4);
            this.RVYICNpVI9Y.set_TabIndex(5);
            this.RVYICNpVI9Y.set_TabStop(false);
            this.JJGIRue2EIs.set_Height(0x13);
            this.JJGIRue2EIs.set_Name("lblStatus");
            this.JJGIRue2EIs.set_Text("   ");
            this.JJGIRue2EIs.set_Width(200);
            this.wO2IRrOyeON.set_Height(0x13);
            this.wO2IRrOyeON.set_Name("lblUrl");
            this.wO2IRrOyeON.set_Stretch(true);
            this.wO2IRrOyeON.set_Text("   ");
            this.EWqIRcbpGbA.set_Height(0x13);
            this.EWqIRcbpGbA.set_Name("lblPerformance");
            this.EWqIRcbpGbA.set_Text("   ");
            this.LvJIRJqOkKd.get_BackgroundStyle().set_Class("Office2007StatusBarBackground2");
            this.LvJIRJqOkKd.get_BackgroundStyle().set_CornerType(1);
            this.LvJIRJqOkKd.set_Name("itemContainer1");
            BaseItem[] itemArray3 = new BaseItem[] { this.KM3IRzkYfLw, this.ax6ICZDABwN };
            this.LvJIRJqOkKd.get_SubItems().AddRange(itemArray3);
            this.LvJIRJqOkKd.get_TitleStyle().set_CornerType(1);
            this.KM3IRzkYfLw.get_BackgroundStyle().set_CornerType(1);
            this.KM3IRzkYfLw.set_BeginGroup(true);
            this.KM3IRzkYfLw.set_Name("itemContainer2");
            BaseItem[] itemArray4 = new BaseItem[] { this.PQ2ICSYG5RF, this.rJBIC7PVSnw, this.NUTIC4ZxZLV };
            this.KM3IRzkYfLw.get_SubItems().AddRange(itemArray4);
            this.KM3IRzkYfLw.get_TitleStyle().set_CornerType(1);
            this.KM3IRzkYfLw.set_VerticalItemAlignment(1);
            this.PQ2ICSYG5RF.set_Name("btnZoomPageWidth");
            this.PQ2ICSYG5RF.set_Text("PageWidth");
            this.PQ2ICSYG5RF.add_Click(new EventHandler(this.cbqIREdAMny));
            this.rJBIC7PVSnw.set_Name("btnZoomWholePage");
            this.rJBIC7PVSnw.set_Text("WholePage");
            this.rJBIC7PVSnw.add_Click(new EventHandler(this.SvsIRUgfi11));
            this.NUTIC4ZxZLV.set_Name("btnZoom100");
            this.NUTIC4ZxZLV.set_Text("Zoom100");
            this.NUTIC4ZxZLV.add_Click(new EventHandler(this.nLRIR9w45dq));
            this.ax6ICZDABwN.set_Maximum(200);
            this.ax6ICZDABwN.set_Name("slZoom");
            this.ax6ICZDABwN.set_Step(5);
            this.ax6ICZDABwN.set_Text("100%");
            this.ax6ICZDABwN.set_Value(100);
            this.ax6ICZDABwN.set_Width(120);
            this.ax6ICZDABwN.add_ValueChanged(new EventHandler(this.f5SIRjsiwVu));
            this.T2VIRBnCQSB.Dock = DockStyle.Left;
            this.T2VIRBnCQSB.Location = new Point(0, 0x1c);
            this.T2VIRBnCQSB.Name = "outlineControl";
            this.T2VIRBnCQSB.Size = new Size(150, 0xe2);
            this.T2VIRBnCQSB.TabIndex = 3;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = SystemColors.AppWorkspace;
            base.Controls.Add(this.sStIR6b6UsQ);
            base.Controls.Add(this.VQaIRytUO25);
            base.Controls.Add(this.T2VIRBnCQSB);
            base.Controls.Add(this.NxDICLvyjkD);
            base.Controls.Add(this.RVYICNpVI9Y);
            base.Name = "PreviewControl";
            base.Size = new Size(0x283, 0x11b);
            this.sStIR6b6UsQ.EndInit();
            this.NxDICLvyjkD.EndInit();
            this.NxDICLvyjkD.ResumeLayout(false);
            this.RVYICNpVI9Y.EndInit();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void as7It6FbbxC(ButtonItem  , EventHandler  )
        {
            List<ObjectInfo> list = new List<ObjectInfo>();
            RegisteredObjects.Objects.EnumItems(list);
            ButtonItem item = new ButtonItem("", Res.Get("Preview,SaveNative") + "...");
            item.add_Click( );
             .get_SubItems().Add(item);
            foreach (ObjectInfo info in list)
            {
                if ((info.Object != null) && (info.Enabled && info.Object.IsSubclassOf(typeof(ExportBase))))
                {
                    ButtonItem item2 = new ButtonItem("", Res.TryGet(info.Text) + "...");
                    item2.set_Tag(info);
                    item2.add_Click( );
                    if (info.ImageIndex != -1)
                    {
                        Bitmap image = Res.GetImage(info.ImageIndex);
                        lock (image)
                        {
                            item2.set_Image(image);
                        }
                    }
                     .get_SubItems().Add(item2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void aYoIRNRLnV5()
        {
            this.vRDICWTHPgF = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BjLIR0wavXd()
        {
            this.YhqIRAOmJFs();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BjmIRKi1O2m(object  , EventArgs  )
        {
            if (base.FindForm() != null)
            {
                base.FindForm().Close();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void C2qIRa0Q7IE(object  , EventArgs  )
        {
            this.DirIC1ZQWYG.SelectAll();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void C8kIR4b93I9()
        {
            while (this.cJKICsLxZfA.Count > 1)
            {
                this.mBMIRvJS98Z(this.cJKICsLxZfA[this.cJKICsLxZfA.Count - 1]);
            }
            if (this.cJKICsLxZfA.Count == 1)
            {
                this.cJKICsLxZfA[0].yasI14k9q4r(true);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cbqIREdAMny(object  , EventArgs  )
        {
            this.ZoomPageWidth();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Clear()
        {
            while (this.cJKICsLxZfA.Count > 0)
            {
                this.mBMIRvJS98Z(this.cJKICsLxZfA[0]);
            }
            this.JJGIRue2EIs.set_Text("");
            this.DirIC1ZQWYG.Text = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DeleteTab(string text)
        {
            hcMVmmJBpyXeaqwvuhv xeaqwvuhv = this.K7LIR8e1PEs(text);
            if (xeaqwvuhv != null)
            {
                this.mBMIRvJS98Z(xeaqwvuhv);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Design()
        {
            if (this.Report != null)
            {
                using (FastReport.Report report = new FastReport.Report())
                {
                    this.Report.PreparedPages.Clear();
                    this.Report.PreparedPages.kZLI23i6HuW();
                    report.FileName = this.Report.FileName;
                    if (!string.IsNullOrEmpty(this.Report.FileName))
                    {
                        report.Load(report.FileName);
                    }
                    else
                    {
                        using (MemoryStream stream = new MemoryStream())
                        {
                            this.Report.Save(stream);
                            stream.Position = 0L;
                            report.Load(stream);
                        }
                    }
                    this.Report.Dictionary.PlZ29BhadV8(report.Dictionary);
                    if (report.Design())
                    {
                        this.Report.LoadFromString(report.SaveToString());
                        this.Report.PreparedPages.Clear();
                        if (this.p5jIRHTOFGt() != null)
                        {
                            this.Report.Preview = this.p5jIRHTOFGt().Preview;
                            this.Report.Show();
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private hcMVmmJBpyXeaqwvuhv dI8IR5DI4qp(string  )
        {
            hcMVmmJBpyXeaqwvuhv xeaqwvuhv2;
            using (List<hcMVmmJBpyXeaqwvuhv>.Enumerator enumerator = this.cJKICsLxZfA.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        hcMVmmJBpyXeaqwvuhv current = enumerator.Current;
                        if (current.zOFI4ziuwWu() !=  )
                        {
                            continue;
                        }
                        xeaqwvuhv2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return xeaqwvuhv2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (this.H38IRdqjgPD != null)
                {
                    this.H38IRdqjgPD.Dispose();
                }
                this.aNfIC97c9QS.Dispose();
                this.tKaIRpPjeCT();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void e3rIRCdH5MJ(object  , EventArgs  )
        {
            this.Find();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void E5xIRRNFqRG(object  , EventArgs  )
        {
            this.SendEmail();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EditPage()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().qtpI4BMVd15();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EditWatermark()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().t5wI4y7RaWE();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void f5SIRjsiwVu(object  , EventArgs  )
        {
            if (!this.FZrICUVxnDZ)
            {
                int num = this.ax6ICZDABwN.get_Value();
                num = (num >= 100) ? (((num - 100) * 4) + 100) : (((int) Math.Round((double) (num * 0.75f))) + 0x19);
                this.Zoom = ((float) num) / 100f;
                this.ax6ICZDABwN.set_Text(num.ToString() + "%");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal hcMVmmJBpyXeaqwvuhv fdpIR1Syfqi(FastReport.Report  , string  , Hyperlink  , bool  )
        {
            hcMVmmJBpyXeaqwvuhv item = new hcMVmmJBpyXeaqwvuhv(this,  ,  ,  );
            this.cJKICsLxZfA.Add(item);
             .PreparedPages.kZLI23i6HuW();
            item.YHQI4EDKFdp(this.sStIR6b6UsQ);
            item.kunI4GHsxWY();
            this.GvdIRkNGYOq();
            item.Em1I4RQojyg();
            if (! )
            {
                this.sStIR6b6UsQ.Refresh();
            }
            else
            {
                this.sStIR6b6UsQ.get_TabStrip().set_AutoSelectAttachedControl(false);
                this.sStIR6b6UsQ.set_SelectedTab(item);
                this.sStIR6b6UsQ.get_TabStrip().set_AutoSelectAttachedControl(true);
            }
            if ((this.cJKICsLxZfA.Count == 2) && this.cJKICsLxZfA[0].NodI17Yy81E())
            {
                this.mBMIRvJS98Z(this.cJKICsLxZfA[0]);
            }
            return item;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Find()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().PdiI4fXjBK7();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Find(string text, bool matchCase, bool wholeWord) => 
            (this.p5jIRHTOFGt() != null) ? this.p5jIRHTOFGt().VayI4QZlLf2(text, matchCase, wholeWord) : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool FindNext() => 
            (this.p5jIRHTOFGt() != null) ? this.p5jIRHTOFGt().GhCI46JHh3o() : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void First()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().VFbI4q9g1Kh();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Focus()
        {
            if (this.pUiICeagxmu != null)
            {
                this.pUiICeagxmu.O2mI4UdteXT();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GoqIRoURJxl()
        {
            XmlItem item = Config.Root.FindItem("Preview");
            string prop = item.GetProp("Zoom");
            if (!string.IsNullOrEmpty(prop))
            {
                this.s95IC3QNRMd = (float) Converter.FromString(typeof(float), prop);
            }
            string str2 = item.GetProp("OutlineWidth");
            if (!string.IsNullOrEmpty(str2))
            {
                this.T2VIRBnCQSB.Width = int.Parse(str2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GvdIRkNGYOq()
        {
            this.sStIR6b6UsQ.set_TabsVisible((this.cJKICsLxZfA.Count > 1) && !this.cJKICsLxZfA[0].NodI17Yy81E());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void gXLIR7DxEE7()
        {
            this.OnClick(EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HlQIRhZN9Gb(object  , KeyPressEventArgs  )
        {
            if (( .KeyChar != '\b') && (( .KeyChar < '0') || ( .KeyChar > '9')))
            {
                 .Handled = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Hr4IRTAJkfC(object  , EventArgs  )
        {
            this.Design();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i83ItzuwHof(object  , TabStripActionEventArgs  )
        {
            this.mBMIRvJS98Z(this.pUiICeagxmu);
             .Cancel = true;
            this.sStIR6b6UsQ.RecalcLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IjYIRF7oXRI(object  , EventArgs  )
        {
            this.EditWatermark();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void j5BItrv1vuy(object  , EventArgs  )
        {
            if (!this.sDEIRfET2Be())
            {
                ObjectInfo info = (  as ButtonItem).get_Tag() as ObjectInfo;
                if (info != null)
                {
                    CloudStorageClient client = Activator.CreateInstance(info.Object) as CloudStorageClient;
                    if (client is FtpStorageClient)
                    {
                        XmlItem item = Config.Root.FindItem("FtpServer").FindItem("StorageSettings");
                        new FtpStorageClientForm(item.GetProp("FtpServer"), item.GetProp("FtpUsername"), "", this.Report).ShowDialog();
                    }
                    else if (client is BoxStorageClient)
                    {
                        XmlItem item2 = Config.Root.FindItem("BoxCloud").FindItem("StorageSettings");
                        string prop = item2.GetProp("ClientId");
                        string secret = item2.GetProp("ClientSecret");
                        if (string.IsNullOrEmpty(prop) || string.IsNullOrEmpty(secret))
                        {
                            ClientInfoForm form2 = new ClientInfoForm();
                            form2.ShowDialog();
                            prop = form2.Id;
                            secret = form2.Secret;
                        }
                        new BoxStorageClientForm(new ClientInfo("", prop, secret), this.Report).ShowDialog();
                    }
                    else if (client is DropboxStorageClient)
                    {
                        XmlItem item3 = Config.Root.FindItem("DropboxCloud").FindItem("StorageSettings");
                        string prop = item3.GetProp("ApplicationKey");
                        string secret = item3.GetProp("ApplicationSecret");
                        if (string.IsNullOrEmpty(prop) || string.IsNullOrEmpty(secret))
                        {
                            ApplicationInfoForm form4 = new ApplicationInfoForm();
                            form4.ShowDialog();
                            prop = form4.Key;
                            secret = form4.Secret;
                        }
                        new DropboxStorageClientForm(new AppInfo("", prop, secret, ""), this.Report).ShowDialog();
                    }
                    else if (client is FastCloudStorageClient)
                    {
                        new FastCloudStorageClientSimpleForm(this.Report).ShowDialog();
                    }
                    else if (client is GoogleDriveStorageClient)
                    {
                        XmlItem item4 = Config.Root.FindItem("GoogleDriveCloud").FindItem("StorageSettings");
                        string prop = item4.GetProp("ClientId");
                        string secret = item4.GetProp("ClientSecret");
                        if (string.IsNullOrEmpty(prop) || string.IsNullOrEmpty(secret))
                        {
                            ClientInfoForm form7 = new ClientInfoForm();
                            form7.ShowDialog();
                            prop = form7.Id;
                            secret = form7.Secret;
                        }
                        new GoogleDriveStorageClientForm(new ClientInfo("", prop, secret), this.Report).ShowDialog();
                    }
                    else if (client is SkyDriveStorageClient)
                    {
                        XmlItem item5 = Config.Root.FindItem("SkyDriveCloud").FindItem("StorageSettings");
                        string prop = item5.GetProp("ClientId");
                        string secret = item5.GetProp("ClientSecret");
                        if (string.IsNullOrEmpty(prop) || string.IsNullOrEmpty(secret))
                        {
                            ClientInfoForm form9 = new ClientInfoForm();
                            form9.ShowDialog();
                            prop = form9.Id;
                            secret = form9.Secret;
                        }
                        new SkyDriveStorageClientForm(new ClientInfo("", prop, secret), this.Report).ShowDialog();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JqUIRDPPCH5(object  , EventArgs  )
        {
            this.OutlineVisible = this.XCeICALoBiB.get_Checked();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private hcMVmmJBpyXeaqwvuhv K7LIR8e1PEs(string  )
        {
            hcMVmmJBpyXeaqwvuhv xeaqwvuhv2;
            using (List<hcMVmmJBpyXeaqwvuhv>.Enumerator enumerator = this.cJKICsLxZfA.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        hcMVmmJBpyXeaqwvuhv current = enumerator.Current;
                        if (current.get_Text() !=  )
                        {
                            continue;
                        }
                        xeaqwvuhv2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return xeaqwvuhv2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kjaIR3J8cJf(object  , EventArgs  )
        {
            this.First();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Last()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().R7OI4mGObav();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load()
        {
            if (this.XbZIRmYaPVe())
            {
                this.p5jIRHTOFGt().pd7I4wZC801();
                this.BjLIR0wavXd();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(Stream stream)
        {
            if (this.XbZIRmYaPVe())
            {
                this.p5jIRHTOFGt().Yh8I4FHb5GR(stream);
                this.BjLIR0wavXd();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(string fileName)
        {
            if (this.XbZIRmYaPVe())
            {
                this.p5jIRHTOFGt().CHvI4hqHikf(fileName);
                this.BjLIR0wavXd();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void maMIRglwO5d()
        {
            MyRes res = new MyRes("Preview");
            this.TpAIC2Q9aqB.set_Text(res.Get("DesignText"));
            this.TpAIC2Q9aqB.set_Tooltip(res.Get("Design"));
            this.RYZICINjexY.set_Text(res.Get("PrintText"));
            this.RYZICINjexY.set_Tooltip(res.Get("Print"));
            this.GJNICgeifDf.set_Tooltip(res.Get("Open"));
            this.EXEICVUlq0L.set_Tooltip(res.Get("Save"));
            this.EXEICVUlq0L.set_Text(res.Get("SaveText"));
            this.laOICoDunTC.set_Tooltip(res.Get("Email"));
            this.Gb5ICpo7ohp.set_Tooltip(res.Get("Email"));
            this.gwNICYrrxLq.set_Tooltip(res.Get("Find"));
            this.XCeICALoBiB.set_Tooltip(res.Get("Outline"));
            this.NgHIClgrixU.set_Tooltip(res.Get("PageSetup"));
            this.IB6ICk73qIV.set_Tooltip(res.Get("Edit"));
            this.wNEIC8CjSmM.set_Tooltip(res.Get("Watermark"));
            this.nnHIC5J70Fq.set_Tooltip(res.Get("First"));
            this.kF9ICnTyn5s.set_Tooltip(res.Get("Prior"));
            this.WUxICX7YMg4.set_Tooltip(res.Get("Next"));
            this.pGUICvDwkG8.set_Text(string.Format(Res.Get("Misc,ofM"), 1));
            this.fV0ICMjdNUH.set_Tooltip(res.Get("Last"));
            this.h8tICiMYCbt.set_Text(Res.Get("Buttons,Close"));
            this.TpAIC2Q9aqB.set_Image(Res.GetImage(0x44));
            this.RYZICINjexY.set_Image(Res.GetImage(0xc3));
            this.GJNICgeifDf.set_Image(Res.GetImage(1));
            this.EXEICVUlq0L.set_Image(Res.GetImage(2));
            this.laOICoDunTC.set_Image(Res.GetImage(200));
            this.Gb5ICpo7ohp.set_Image(Res.GetImage(200));
            this.gwNICYrrxLq.set_Image(Res.GetImage(0xb5));
            this.XCeICALoBiB.set_Image(Res.GetImage(0xc4));
            this.NgHIClgrixU.set_Image(Res.GetImage(13));
            this.IB6ICk73qIV.set_Image(Res.GetImage(0xc6));
            this.wNEIC8CjSmM.set_Image(Res.GetImage(0xc2));
            this.nnHIC5J70Fq.set_Image(Res.GetImage(0xb9));
            this.kF9ICnTyn5s.set_Image(Res.GetImage(0xba));
            this.WUxICX7YMg4.set_Image(Res.GetImage(0xbb));
            this.fV0ICMjdNUH.set_Image(Res.GetImage(0xbc));
            this.PQ2ICSYG5RF.set_Image(ResourceLoader.GetBitmap("ZoomPageWidth.png"));
            this.rJBIC7PVSnw.set_Image(ResourceLoader.GetBitmap("ZoomWholePage.png"));
            this.NUTIC4ZxZLV.set_Image(ResourceLoader.GetBitmap("Zoom100.png"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool MAwIRIyOIqR(hcMVmmJBpyXeaqwvuhv  )
        {
            bool flag;
            if ((  == null) || ( .Report == null))
            {
                return false;
            }
            if (ReferenceEquals(this.nWaICTsmgT5,  .Report))
            {
                return false;
            }
            using (List<hcMVmmJBpyXeaqwvuhv>.Enumerator enumerator = this.cJKICsLxZfA.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        hcMVmmJBpyXeaqwvuhv current = enumerator.Current;
                        if (ReferenceEquals(current,  ) || !ReferenceEquals(current.Report,  .Report))
                        {
                            continue;
                        }
                        flag = false;
                    }
                    else
                    {
                        return true;
                    }
                    break;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void mBMIRvJS98Z(hcMVmmJBpyXeaqwvuhv  )
        {
            if (this.MAwIRIyOIqR( ))
            {
                 .Report.Dispose();
            }
            this.cJKICsLxZfA.Remove( );
            this.sStIR6b6UsQ.get_Tabs().Remove( );
             .Dispose();
            this.GvdIRkNGYOq();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mFyIRqXPd6F(object  , EventArgs  )
        {
            this.PageSetup();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Next()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().aogI4a9waci();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void NkwIRn7hKcd(FastReport.Report  )
        {
            this.nWaICTsmgT5 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nLRIR9w45dq(object  , EventArgs  )
        {
            this.Zoom = 1f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NysIRlwaHOI()
        {
            hcMVmmJBpyXeaqwvuhv item = new hcMVmmJBpyXeaqwvuhv(this, null, "", null);
            item.yasI14k9q4r(true);
            this.cJKICsLxZfA.Add(item);
            item.YHQI4EDKFdp(this.sStIR6b6UsQ);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void oSTIRX2YVok(int  , int  )
        {
            this.JJGIRue2EIs.set_Text(string.Format(Res.Get("Misc,PageNofM"),  ,  ));
            this.DirIC1ZQWYG.Text =  .ToString();
            this.pGUICvDwkG8.set_Text(string.Format(Res.Get("Misc,ofM"),  ));
            if (this.nZNICD1jlXu != null)
            {
                this.nZNICD1jlXu(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void osYIRWogOlF(object  , EventArgs  )
        {
            this.Prior();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OwgIRetVeGC(object  , EventArgs  )
        {
            this.Next();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal hcMVmmJBpyXeaqwvuhv p5jIRHTOFGt() => 
            this.pUiICeagxmu;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PageSetup()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().gFJI4uVphsd();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PLXIRG7phj4(object  , EventArgs  )
        {
            this.EditPage();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PositionTo(int pageNo, PointF point)
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().XbcI4CcFJ4e(pageNo, point);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PPuItB971JU(ButtonItem  , EventHandler  )
        {
            List<ObjectInfo> list = new List<ObjectInfo>();
            RegisteredObjects.Objects.EnumItems(list);
            bool flag = true;
            foreach (ObjectInfo info in list)
            {
                if ((info.Object != null) && (info.Enabled && info.Object.IsSubclassOf(typeof(CloudStorageClient))))
                {
                    ButtonItem item = new ButtonItem("", Res.TryGet(info.Text) + "...");
                    item.set_Tag(info);
                    item.add_Click( );
                    if (info.ImageIndex != -1)
                    {
                        Bitmap image = Res.GetImage(info.ImageIndex);
                        lock (image)
                        {
                            item.set_Image(image);
                        }
                    }
                    if (flag)
                    {
                        item.set_BeginGroup(true);
                    }
                     .get_SubItems().Add(item);
                    flag = false;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Print() => 
            (this.p5jIRHTOFGt() != null) ? this.p5jIRHTOFGt().mUEI43Jw2no() : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Prior()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().zcPI4KedxAR();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pu0IRwGIt7S(object  , KeyEventArgs  )
        {
            if ( .KeyCode == Keys.Enter)
            {
                try
                {
                    this.PageNo = int.Parse(this.DirIC1ZQWYG.Text);
                }
                catch
                {
                    this.PageNo = this.PageCount;
                }
                this.p5jIRHTOFGt().O2mI4UdteXT();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool R32IROKluJY(Hyperlink  )
        {
            hcMVmmJBpyXeaqwvuhv xeaqwvuhv = this.dI8IR5DI4qp( .Value);
            if (xeaqwvuhv == null)
            {
                return false;
            }
            this.sStIR6b6UsQ.set_SelectedTab(xeaqwvuhv);
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RaXItcwQncp(object  , EventArgs  )
        {
            if (!this.sDEIRfET2Be())
            {
                List<string> generatedFiles = new List<string>();
                ObjectInfo info = (  as ButtonItem).get_Tag() as ObjectInfo;
                if (info != null)
                {
                    ExportBase base2 = Activator.CreateInstance(info.Object) as ExportBase;
                    base2.CurPage = this.p5jIRHTOFGt().LHxI1leobLy();
                    base2.AllowOpenAfter = false;
                    base2.ShowProgress = true;
                    base2.Export(this.p5jIRHTOFGt().Report);
                    generatedFiles = base2.GeneratedFiles;
                }
                else
                {
                    using (SaveFileDialog dialog = new SaveFileDialog())
                    {
                        dialog.Filter = Res.Get("FileFilters,PreparedReport");
                        dialog.DefaultExt = "*.fpx";
                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            this.Save(dialog.FileName);
                            generatedFiles.Add(dialog.FileName);
                        }
                    }
                }
                if (generatedFiles.Count > 0)
                {
                    Form form = base.FindForm();
                    string[] recipientAddress = (this.p5jIRHTOFGt().Report.EmailSettings.Recipients == null) ? new string[0] : this.p5jIRHTOFGt().Report.EmailSettings.Recipients;
                    int error = MAPI.SendMail((form == null) ? IntPtr.Zero : form.Handle, generatedFiles.ToArray(), this.p5jIRHTOFGt().Report.EmailSettings.Subject, this.p5jIRHTOFGt().Report.EmailSettings.Message, new string[0], recipientAddress);
                    if (error > 1)
                    {
                        MessageBox.Show("MAPISendMail failed! " + MAPI.GetErrorText(error));
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RefreshReport()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().k2eI4jxxJ3l();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().tDsI4WaLhWy();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(Stream stream)
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().IlaI4bnWPJ1(stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(string fileName)
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().amNI4eUCKqA(fileName);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool sDEIRfET2Be() => 
            (this.p5jIRHTOFGt() == null) || this.p5jIRHTOFGt().WqLI1iP4mqQ();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SendEmail()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().BoqI4DKvLTC();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ShowStatus(string text)
        {
            this.JJGIRue2EIs.set_Text(text);
            this.RVYICNpVI9Y.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sMiIRbH6wb7(object  , EventArgs  )
        {
            this.Last();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SvsIRUgfi11(object  , EventArgs  )
        {
            this.ZoomWholePage();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool SwitchToTab(string text)
        {
            hcMVmmJBpyXeaqwvuhv xeaqwvuhv = this.K7LIR8e1PEs(text);
            if (xeaqwvuhv == null)
            {
                return false;
            }
            this.sStIR6b6UsQ.set_SelectedTab(xeaqwvuhv);
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool TabExists(string text) => 
            !ReferenceEquals(this.K7LIR8e1PEs(text), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ThwIRSJRbSH(string  )
        {
            this.EWqIRcbpGbA.set_Text( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tKaIRpPjeCT()
        {
            this.Clear();
            this.T2VIRBnCQSB.Hide();
            XmlItem item = Config.Root.FindItem("Preview");
            item.SetProp("Zoom", Converter.ToString(this.Zoom));
            item.SetProp("OutlineWidth", this.T2VIRBnCQSB.Width.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void uwiIRLJUERL()
        {
            this.vRDICWTHPgF = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UZqItJeJjlj(object  , EventArgs  )
        {
            this.FZrICUVxnDZ = true;
            int num = (int) (this.PNPICGpfu1d * 100f);
            this.ax6ICZDABwN.set_Text(num.ToString() + "%");
            if (num < 100)
            {
                num = (int) Math.Round((double) (((float) (num - 0x19)) / 0.75f));
            }
            else if (num > 100)
            {
                num = ((num - 100) / 4) + 100;
            }
            this.ax6ICZDABwN.set_Value(num);
            this.FZrICUVxnDZ = false;
            this.aNfIC97c9QS.Stop();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void v1HIRtHOUtn(object  , EventArgs  )
        {
            this.Load();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wKqIR23fhvA(object  , EventArgs  )
        {
            foreach (hcMVmmJBpyXeaqwvuhv xeaqwvuhv in this.cJKICsLxZfA)
            {
                xeaqwvuhv.Em1I4RQojyg();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wORItyTJf32()
        {
            this.RYZICINjexY.set_Visible((this.Buttons & PreviewButtons.Print) != PreviewButtons.None);
            this.GJNICgeifDf.set_Visible((this.Buttons & PreviewButtons.Open) != PreviewButtons.None);
            this.EXEICVUlq0L.set_Visible((this.Buttons & PreviewButtons.Save) != PreviewButtons.None);
            this.laOICoDunTC.set_Visible(((this.Buttons & PreviewButtons.Email) != PreviewButtons.None) && !Config.EmailSettings.UseMAPI);
            this.Gb5ICpo7ohp.set_Visible(((this.Buttons & PreviewButtons.Email) != PreviewButtons.None) && Config.EmailSettings.UseMAPI);
            this.gwNICYrrxLq.set_Visible((this.Buttons & PreviewButtons.Find) != PreviewButtons.None);
            this.XCeICALoBiB.set_Visible((this.Buttons & PreviewButtons.Outline) != PreviewButtons.None);
            this.NgHIClgrixU.set_Visible((this.Buttons & PreviewButtons.PageSetup) != PreviewButtons.None);
            this.TpAIC2Q9aqB.set_Visible((this.Buttons & PreviewButtons.Design) != PreviewButtons.None);
            this.IB6ICk73qIV.set_Visible((this.Buttons & PreviewButtons.Edit) != PreviewButtons.None);
            this.wNEIC8CjSmM.set_Visible((this.Buttons & PreviewButtons.Watermark) != PreviewButtons.None);
            this.nnHIC5J70Fq.set_Visible((this.Buttons & PreviewButtons.Navigator) != PreviewButtons.None);
            this.kF9ICnTyn5s.set_Visible((this.Buttons & PreviewButtons.Navigator) != PreviewButtons.None);
            this.DirIC1ZQWYG.Visible = (this.Buttons & PreviewButtons.Navigator) != PreviewButtons.None;
            this.pGUICvDwkG8.set_Visible((this.Buttons & PreviewButtons.Navigator) != PreviewButtons.None);
            this.WUxICX7YMg4.set_Visible((this.Buttons & PreviewButtons.Navigator) != PreviewButtons.None);
            this.fV0ICMjdNUH.set_Visible((this.Buttons & PreviewButtons.Navigator) != PreviewButtons.None);
            this.h8tICiMYCbt.set_Visible((this.Buttons & PreviewButtons.Close) != PreviewButtons.None);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool XbZIRmYaPVe()
        {
            if (this.p5jIRHTOFGt() == null)
            {
                return false;
            }
            if ((this.cJKICsLxZfA.Count == 1) && this.cJKICsLxZfA[0].NodI17Yy81E())
            {
                FastReport.Report report = new FastReport.Report();
                report.tUtgMUC21mD(new PreparedPages(report));
                this.AddTab(report, "");
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XmLIRVvLxmH()
        {
            this.T2VIRBnCQSB.yWjVGtHfGy(this);
            this.aNfIC97c9QS = new Timer();
            this.aNfIC97c9QS.Interval = 50;
            this.aNfIC97c9QS.Tick += new EventHandler(this.UZqItJeJjlj);
            this.STKICCabfOU = Color.FromArgb(80, 80, 80);
            this.OL4ICjqtgbs = Color.FromArgb(0xff, 0xc7, 60);
            this.ki6ICF5Ox0H = new Point(10, 10);
            this.s95IC3QNRMd = 1f;
            this.rKnICETXhuY = PreviewButtons.All;
            this.Font = FNF0rwJJ4ldsuMELpeu.wwSISDcYX9q();
            this.NxDICLvyjkD.Font = this.Font;
            this.RVYICNpVI9Y.Font = this.Font;
            this.as7It6FbbxC(this.EXEICVUlq0L, new EventHandler(this.yFIItuj5nkt));
            this.as7It6FbbxC(this.Gb5ICpo7ohp, new EventHandler(this.RaXItcwQncp));
            this.PPuItB971JU(this.EXEICVUlq0L, new EventHandler(this.j5BItrv1vuy));
            this.GoqIRoURJxl();
            this.wORItyTJf32();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XoqIRZ7sIqW(object  , TabStripTabChangedEventArgs  )
        {
            if (!this.vRDICWTHPgF)
            {
                this.pUiICeagxmu = this.sStIR6b6UsQ.get_SelectedTab() as hcMVmmJBpyXeaqwvuhv;
                if ((this.pUiICeagxmu != null) && !this.pUiICeagxmu.NodI17Yy81E())
                {
                    this.pUiICeagxmu.eY1I4tCJuYQ();
                    this.YhqIRAOmJFs();
                    this.zMaIRMW2xGf(this.pUiICeagxmu.Zoom);
                    this.oSTIRX2YVok(this.pUiICeagxmu.LHxI1leobLy(), this.pUiICeagxmu.uKkI15hY6S6());
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xuWIRs3B2ja(object  , EventArgs  )
        {
            this.Print();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yFIItuj5nkt(object  , EventArgs  )
        {
            if (!this.sDEIRfET2Be())
            {
                ObjectInfo info = (  as ButtonItem).get_Tag() as ObjectInfo;
                if (info == null)
                {
                    this.Save();
                }
                else
                {
                    ExportBase base2 = Activator.CreateInstance(info.Object) as ExportBase;
                    base2.CurPage = this.p5jIRHTOFGt().LHxI1leobLy();
                    base2.hXbn5eRYup(true);
                    base2.ShowProgress = true;
                    try
                    {
                        base2.Export(this.p5jIRHTOFGt().Report);
                    }
                    catch (Exception exception1)
                    {
                        using (ExceptionForm form = new ExceptionForm(exception1))
                        {
                            form.ShowDialog();
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YhqIRAOmJFs()
        {
            this.T2VIRBnCQSB.qvsVWJ72o5(this.pUiICeagxmu.tQDI1YSqcOq());
            this.OutlineVisible = !this.pUiICeagxmu.tQDI1YSqcOq().Outline.zW52AA03oB9();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void zMaIRMW2xGf(float  )
        {
            this.PNPICGpfu1d =  ;
            this.aNfIC97c9QS.Start();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ZoomIn()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().TnII40Emujb();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ZoomOut()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().RUyI4P20b3d();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ZoomPageWidth()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().jHhI4xc5L0U();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ZoomWholePage()
        {
            if (this.p5jIRHTOFGt() != null)
            {
                this.p5jIRHTOFGt().G0mI4HR7FZd();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.Report Report =>
            this.nWaICTsmgT5;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color PageBorderColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.STKICCabfOU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.STKICCabfOU = value;
        }

        [DefaultValue(typeof(Color), "255, 199, 60")]
        public Color ActivePageBorderColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OL4ICjqtgbs;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OL4ICjqtgbs = value;
        }

        public Point PageOffset
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ki6ICF5Ox0H;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ki6ICF5Ox0H = value;
        }

        [DefaultValue(true)]
        public bool ToolbarVisible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TVfICtmpLKl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.TVfICtmpLKl = value;
                this.NxDICLvyjkD.set_Visible(value);
            }
        }

        [DefaultValue(true)]
        public bool StatusbarVisible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gvIICRY2wCo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.gvIICRY2wCo = value;
                this.RVYICNpVI9Y.set_Visible(value);
            }
        }

        [DefaultValue(false)]
        public bool OutlineVisible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.T2VIRBnCQSB.Visible;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.VQaIRytUO25.Visible = value;
                this.T2VIRBnCQSB.Visible = value;
                this.XCeICALoBiB.set_Checked(value);
            }
        }

        [DefaultValue(0xfff)]
        public PreviewButtons Buttons
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rKnICETXhuY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.rKnICETXhuY = value;
                this.wORItyTJf32();
            }
        }

        [DefaultValue(false)]
        public bool FastScrolling
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.h9qICbNMTvP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.h9qICbNMTvP = value;
        }

        [DefaultValue(10)]
        public FastReport.Utils.UIStyle UIStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Xa4ICwoSAEh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Xa4ICwoSAEh = value;
                this.aAgIRYEytL0();
            }
        }

        [DefaultValue(false)]
        public bool UseBackColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gmLIChvRtv3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.gmLIChvRtv3 = value;
                this.aAgIRYEytL0();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Bar ToolBar =>
            this.NxDICLvyjkD;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Bar StatusBar =>
            this.RVYICNpVI9Y;

        internal float DefaultZoom =>
            this.s95IC3QNRMd;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int PageNo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.p5jIRHTOFGt() != null) ? this.p5jIRHTOFGt().LHxI1leobLy() : 1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.p5jIRHTOFGt() != null)
                {
                    this.p5jIRHTOFGt().MD5I1kZ0FXN(value);
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PageCount =>
            (this.p5jIRHTOFGt() != null) ? this.p5jIRHTOFGt().uKkI15hY6S6() : 0;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public float Zoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.p5jIRHTOFGt() != null) ? this.p5jIRHTOFGt().Zoom : 1f;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.p5jIRHTOFGt() != null)
                {
                    this.p5jIRHTOFGt().Zoom = value;
                }
            }
        }
    }
}

