namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Media;
    using System.Threading;
    using System.Windows.Forms;

    [DefaultProperty("Value"), ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.CalculatorDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(DotNetBarManager), "Calculator.ico"), DefaultEvent("ValueChanged")]
    public class Calculator : Control
    {
        private EventHandler<ButtonClickEventArgs> ButtonClick;
        private EventHandler<ValueChangedEventArgs> ValueChanged;
        private EventHandler CalculatorDisplayChanged;
        private string _StringValue;
        private double _Value;
        private double _LValue;
        private double _MemValue;
        private Operators _Operator;
        private Operators _LastOp;
        private bool _IsIntValue;
        private bool _ShowMemKeys;
        private FastReport.DevComponents.Editors.DecimalKeyVisibility _DecimalKeyVisibility;
        private System.Windows.Forms.Timer _KeyTimer;
        private string _NumberDecimalSeparator;
        private Size _PreferredSize = Size.Empty;
        private bool _FocusButtonsOnMouseDown = true;
        private bool _DisplayVisible = true;
        private IContainer components;
        private PanelEx pnlCalc;
        private LabelX lbxMemory;
        private LabelX lbxOperator;
        private PanelEx pnlMem;
        private PanelEx pnlPad;
        public ButtonX BtnNegate;
        public ButtonX BtnDecimal;
        public ButtonX BtnDigit7;
        public ButtonX BtnBack;
        public ButtonX BtnMemClear;
        public ButtonX BtnMemRestore;
        public ButtonX BtnMemStore;
        public ButtonX BtnMemSubtract;
        public ButtonX BtnSqrt;
        public ButtonX BtnPercent;
        public ButtonX BtnReciprocal;
        public ButtonX BtnDivide;
        public ButtonX BtnMultiply;
        public ButtonX BtnSubtract;
        public ButtonX BtnAdd;
        public ButtonX BtnClear;
        public ButtonX BtnDigit4;
        public ButtonX BtnDigit2;
        public ButtonX BtnClearEntry;
        public ButtonX BtnDigit9;
        public ButtonX BtnDigit6;
        public ButtonX BtnDigit3;
        public ButtonX BtnDigit1;
        public ButtonX BtnDigit8;
        public ButtonX BtnDigit5;
        public ButtonX BtnDigit0;
        public ButtonX BtnMemAdd;
        public ButtonX BtnEquals;
        private LabelX labelValue;

        [Description("Occurs when a calc button has been clicked.")]
        public event EventHandler<ButtonClickEventArgs> ButtonClick
        {
            add
            {
                EventHandler<ButtonClickEventArgs> buttonClick = this.ButtonClick;
                while (true)
                {
                    EventHandler<ButtonClickEventArgs> comparand = buttonClick;
                    EventHandler<ButtonClickEventArgs> handler3 = comparand + value;
                    buttonClick = Interlocked.CompareExchange<EventHandler<ButtonClickEventArgs>>(ref this.ButtonClick, handler3, comparand);
                    if (ReferenceEquals(buttonClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<ButtonClickEventArgs> buttonClick = this.ButtonClick;
                while (true)
                {
                    EventHandler<ButtonClickEventArgs> comparand = buttonClick;
                    EventHandler<ButtonClickEventArgs> handler3 = comparand - value;
                    buttonClick = Interlocked.CompareExchange<EventHandler<ButtonClickEventArgs>>(ref this.ButtonClick, handler3, comparand);
                    if (ReferenceEquals(buttonClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler CalculatorDisplayChanged
        {
            add
            {
                EventHandler calculatorDisplayChanged = this.CalculatorDisplayChanged;
                while (true)
                {
                    EventHandler comparand = calculatorDisplayChanged;
                    EventHandler handler3 = comparand + value;
                    calculatorDisplayChanged = Interlocked.CompareExchange<EventHandler>(ref this.CalculatorDisplayChanged, handler3, comparand);
                    if (ReferenceEquals(calculatorDisplayChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler calculatorDisplayChanged = this.CalculatorDisplayChanged;
                while (true)
                {
                    EventHandler comparand = calculatorDisplayChanged;
                    EventHandler handler3 = comparand - value;
                    calculatorDisplayChanged = Interlocked.CompareExchange<EventHandler>(ref this.CalculatorDisplayChanged, handler3, comparand);
                    if (ReferenceEquals(calculatorDisplayChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the calculator value has changed.")]
        public event EventHandler<ValueChangedEventArgs> ValueChanged
        {
            add
            {
                EventHandler<ValueChangedEventArgs> valueChanged = this.ValueChanged;
                while (true)
                {
                    EventHandler<ValueChangedEventArgs> comparand = valueChanged;
                    EventHandler<ValueChangedEventArgs> handler3 = comparand + value;
                    valueChanged = Interlocked.CompareExchange<EventHandler<ValueChangedEventArgs>>(ref this.ValueChanged, handler3, comparand);
                    if (ReferenceEquals(valueChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<ValueChangedEventArgs> valueChanged = this.ValueChanged;
                while (true)
                {
                    EventHandler<ValueChangedEventArgs> comparand = valueChanged;
                    EventHandler<ValueChangedEventArgs> handler3 = comparand - value;
                    valueChanged = Interlocked.CompareExchange<EventHandler<ValueChangedEventArgs>>(ref this.ValueChanged, handler3, comparand);
                    if (ReferenceEquals(valueChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public Calculator()
        {
            this.InitializeComponent();
            this._ShowMemKeys = true;
            this._DecimalKeyVisibility = FastReport.DevComponents.Editors.DecimalKeyVisibility.Auto;
            base.SetStyle((DisplayHelp.DoubleBufferFlag | ControlStyles.AllPaintingInWmPaint) | ControlStyles.Opaque, true);
            this.labelValue.BackColor = Color.White;
            this.pnlCalc.BackColor = Color.White;
            this.pnlPad.BackColor = Color.White;
            this._NumberDecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            this.BtnDecimal.Text = this._NumberDecimalSeparator;
        }

        private void AddDigit(object sender)
        {
            ButtonX nx = sender as ButtonX;
            if (nx != null)
            {
                char ch = nx.Name[8];
                if ((this._StringValue == null) || (this._LastOp == Operators.Set))
                {
                    this._StringValue = "";
                    if ((this._LastOp == Operators.Calc) || (this._LastOp == Operators.Set))
                    {
                        this.SetOperator(Operators.None);
                    }
                }
                this._StringValue = this._StringValue + ch;
                this.UpdateDisplay();
                this.OnCalculatorDisplayChanged(EventArgs.Empty);
            }
        }

        private void AdjustSize()
        {
            if (this.AutoSize)
            {
                base.Size = base.PreferredSize;
            }
        }

        private void BtnAddClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnOperatorSelect(this.BtnAdd, Operators.Add);
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnBackClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(this.BtnBack))
            {
                this.OnBackSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnClearClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnClearSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnClearEntryClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnClearEntrySelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnDecimalClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(this.BtnDecimal))
            {
                this.OnDecimalSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnDigitClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnDigitSelect((ButtonX) sender);
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnDivideClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnOperatorSelect(this.BtnDivide, Operators.Divide);
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnEqualsClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnEqualsSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnMemAddClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnMemAddSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnMemClearClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnMemClearSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnMemRestoreClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnMemRestoreSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnMemStoreClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnMemStoreSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnMemSubtractClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnMemSubtractSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnMultiplyClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnOperatorSelect(this.BtnMultiply, Operators.Multiply);
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnNegateClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnNegateSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnPercentClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(this.BtnPercent))
            {
                this.OnPercentSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnReciprocalClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(this.BtnReciprocal))
            {
                this.OnReciprocalSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnSqrtClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnSqrtSelect();
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        private void BtnSubtractClick(object sender, EventArgs e)
        {
            if (!this.OnButtonClick(sender))
            {
                this.OnOperatorSelect(this.BtnSubtract, Operators.Subtract);
            }
            if (this._FocusButtonsOnMouseDown)
            {
                base.Focus();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void DoKeyTimerDown(ButtonX btn)
        {
            MouseEventArgs objArg = new MouseEventArgs(MouseButtons.Left, 1, btn.Location.X, btn.Location.Y, 0);
            btn.InternalItem.InternalMouseDown(objArg);
        }

        private void DoKeyTimerUp(ButtonX btn)
        {
            MouseEventArgs objArg = new MouseEventArgs(MouseButtons.Left, 1, btn.Location.X, btn.Location.Y, 0);
            btn.InternalItem.InternalMouseUp(objArg);
        }

        public void FlashKey(ButtonX keyButton)
        {
            if (this._KeyTimer == null)
            {
                this._KeyTimer = new System.Windows.Forms.Timer();
                this._KeyTimer.Interval = 0x7d;
                this._KeyTimer.Tick += new EventHandler(this.KeyTimerTick);
            }
            ButtonX tag = this._KeyTimer.Tag as ButtonX;
            if (tag != null)
            {
                this._KeyTimer.Stop();
                this.DoKeyTimerUp(tag);
            }
            this.DoKeyTimerDown(keyButton);
            this._KeyTimer.Tag = keyButton;
            this._KeyTimer.Start();
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            if (this._PreferredSize.IsEmpty)
            {
                if (!BarFunctions.IsHandleValid(this))
                {
                    return base.GetPreferredSize(proposedSize);
                }
                this._PreferredSize = this.pnlCalc.Size;
            }
            return this._PreferredSize;
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Calculator));
            this.pnlCalc = new PanelEx();
            this.pnlPad = new PanelEx();
            this.BtnBack = new ButtonX();
            this.BtnDigit8 = new ButtonX();
            this.BtnReciprocal = new ButtonX();
            this.BtnDigit5 = new ButtonX();
            this.BtnSqrt = new ButtonX();
            this.BtnDivide = new ButtonX();
            this.BtnDigit9 = new ButtonX();
            this.BtnClearEntry = new ButtonX();
            this.BtnDecimal = new ButtonX();
            this.BtnAdd = new ButtonX();
            this.BtnEquals = new ButtonX();
            this.BtnDigit4 = new ButtonX();
            this.BtnSubtract = new ButtonX();
            this.BtnMultiply = new ButtonX();
            this.BtnDigit6 = new ButtonX();
            this.BtnClear = new ButtonX();
            this.BtnDigit1 = new ButtonX();
            this.BtnDigit2 = new ButtonX();
            this.BtnNegate = new ButtonX();
            this.BtnDigit0 = new ButtonX();
            this.BtnDigit3 = new ButtonX();
            this.BtnPercent = new ButtonX();
            this.BtnDigit7 = new ButtonX();
            this.pnlMem = new PanelEx();
            this.BtnMemStore = new ButtonX();
            this.lbxOperator = new LabelX();
            this.BtnMemRestore = new ButtonX();
            this.BtnMemAdd = new ButtonX();
            this.BtnMemClear = new ButtonX();
            this.BtnMemSubtract = new ButtonX();
            this.lbxMemory = new LabelX();
            this.labelValue = new LabelX();
            this.pnlCalc.SuspendLayout();
            this.pnlPad.SuspendLayout();
            this.pnlMem.SuspendLayout();
            base.SuspendLayout();
            this.pnlCalc.CanvasColor = SystemColors.Control;
            this.pnlCalc.ColorSchemeStyle = eDotNetBarStyle.StyleManagerControlled;
            this.pnlCalc.Controls.Add(this.pnlPad);
            this.pnlCalc.Controls.Add(this.pnlMem);
            this.pnlCalc.Controls.Add(this.labelValue);
            this.pnlCalc.Location = new Point(0, 0);
            this.pnlCalc.Name = "pnlCalc";
            this.pnlCalc.Padding = new System.Windows.Forms.Padding(1);
            this.pnlCalc.Size = new Size(190, 0xd3);
            this.pnlCalc.Style.Alignment = StringAlignment.Center;
            this.pnlCalc.Style.BackColor1.ColorSchemePart = eColorSchemePart.BarBackground;
            this.pnlCalc.Style.Border = eBorderType.SingleLine;
            this.pnlCalc.Style.BorderColor.ColorSchemePart = eColorSchemePart.BarDockedBorder;
            this.pnlCalc.Style.ForeColor.ColorSchemePart = eColorSchemePart.ItemText;
            this.pnlCalc.Style.GradientAngle = 90;
            this.pnlCalc.TabIndex = 0;
            this.pnlPad.CanvasColor = SystemColors.Control;
            this.pnlPad.ColorSchemeStyle = eDotNetBarStyle.StyleManagerControlled;
            this.pnlPad.Controls.Add(this.BtnBack);
            this.pnlPad.Controls.Add(this.BtnDigit8);
            this.pnlPad.Controls.Add(this.BtnReciprocal);
            this.pnlPad.Controls.Add(this.BtnDigit5);
            this.pnlPad.Controls.Add(this.BtnSqrt);
            this.pnlPad.Controls.Add(this.BtnDivide);
            this.pnlPad.Controls.Add(this.BtnDigit9);
            this.pnlPad.Controls.Add(this.BtnClearEntry);
            this.pnlPad.Controls.Add(this.BtnDecimal);
            this.pnlPad.Controls.Add(this.BtnAdd);
            this.pnlPad.Controls.Add(this.BtnEquals);
            this.pnlPad.Controls.Add(this.BtnDigit4);
            this.pnlPad.Controls.Add(this.BtnSubtract);
            this.pnlPad.Controls.Add(this.BtnMultiply);
            this.pnlPad.Controls.Add(this.BtnDigit6);
            this.pnlPad.Controls.Add(this.BtnClear);
            this.pnlPad.Controls.Add(this.BtnDigit1);
            this.pnlPad.Controls.Add(this.BtnDigit2);
            this.pnlPad.Controls.Add(this.BtnNegate);
            this.pnlPad.Controls.Add(this.BtnDigit0);
            this.pnlPad.Controls.Add(this.BtnDigit3);
            this.pnlPad.Controls.Add(this.BtnPercent);
            this.pnlPad.Controls.Add(this.BtnDigit7);
            this.pnlPad.Location = new Point(1, 0x3a);
            this.pnlPad.Name = "pnlPad";
            this.pnlPad.Size = new Size(0xbb, 0x97);
            this.pnlPad.Style.Alignment = StringAlignment.Center;
            this.pnlPad.Style.BackColor1.ColorSchemePart = eColorSchemePart.BarBackground;
            this.pnlPad.Style.BorderColor.ColorSchemePart = eColorSchemePart.BarDockedBorder;
            this.pnlPad.Style.ForeColor.ColorSchemePart = eColorSchemePart.ItemText;
            this.pnlPad.Style.GradientAngle = 90;
            this.pnlPad.TabIndex = 0x23;
            this.BtnBack.AccessibleRole = AccessibleRole.PushButton;
            this.BtnBack.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnBack.Image = (Image) manager.GetObject("BtnBack.Image");
            this.BtnBack.Location = new Point(8, 6);
            this.BtnBack.Name = "BtnBack";
            this.BtnBack.Size = new Size(30, 0x17);
            this.BtnBack.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnBack.TabIndex = 0;
            this.BtnBack.Click += new EventHandler(this.BtnBackClick);
            this.BtnDigit8.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDigit8.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDigit8.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDigit8.Location = new Point(0x2b, 0x24);
            this.BtnDigit8.Name = "BtnDigit8";
            this.BtnDigit8.Size = new Size(30, 0x17);
            this.BtnDigit8.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDigit8.TabIndex = 6;
            this.BtnDigit8.Text = "8";
            this.BtnDigit8.Click += new EventHandler(this.BtnDigitClick);
            this.BtnReciprocal.AccessibleRole = AccessibleRole.PushButton;
            this.BtnReciprocal.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnReciprocal.Location = new Point(150, 0x41);
            this.BtnReciprocal.Name = "BtnReciprocal";
            this.BtnReciprocal.Size = new Size(30, 0x17);
            this.BtnReciprocal.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnReciprocal.TabIndex = 14;
            this.BtnReciprocal.Text = "1 / x";
            this.BtnReciprocal.Click += new EventHandler(this.BtnReciprocalClick);
            this.BtnDigit5.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDigit5.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDigit5.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDigit5.Location = new Point(0x2b, 0x41);
            this.BtnDigit5.Name = "BtnDigit5";
            this.BtnDigit5.Size = new Size(30, 0x17);
            this.BtnDigit5.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDigit5.TabIndex = 11;
            this.BtnDigit5.Text = "5";
            this.BtnDigit5.Click += new EventHandler(this.BtnDigitClick);
            this.BtnSqrt.AccessibleRole = AccessibleRole.PushButton;
            this.BtnSqrt.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnSqrt.Location = new Point(150, 6);
            this.BtnSqrt.Name = "BtnSqrt";
            this.BtnSqrt.Size = new Size(30, 0x17);
            this.BtnSqrt.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnSqrt.TabIndex = 4;
            this.BtnSqrt.Text = "√";
            this.BtnSqrt.Click += new EventHandler(this.BtnSqrtClick);
            this.BtnDivide.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDivide.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDivide.Location = new Point(0x72, 0x24);
            this.BtnDivide.Name = "BtnDivide";
            this.BtnDivide.Size = new Size(30, 0x17);
            this.BtnDivide.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDivide.TabIndex = 8;
            this.BtnDivide.Text = "/";
            this.BtnDivide.Click += new EventHandler(this.BtnDivideClick);
            this.BtnDigit9.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDigit9.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDigit9.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDigit9.Location = new Point(0x4e, 0x24);
            this.BtnDigit9.Name = "BtnDigit9";
            this.BtnDigit9.Size = new Size(30, 0x17);
            this.BtnDigit9.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDigit9.TabIndex = 7;
            this.BtnDigit9.Text = "9";
            this.BtnDigit9.Click += new EventHandler(this.BtnDigitClick);
            this.BtnClearEntry.AccessibleRole = AccessibleRole.PushButton;
            this.BtnClearEntry.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnClearEntry.Location = new Point(0x2b, 6);
            this.BtnClearEntry.Name = "BtnClearEntry";
            this.BtnClearEntry.Size = new Size(30, 0x17);
            this.BtnClearEntry.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnClearEntry.TabIndex = 1;
            this.BtnClearEntry.Text = "CE";
            this.BtnClearEntry.Click += new EventHandler(this.BtnClearEntryClick);
            this.BtnDecimal.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDecimal.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDecimal.Font = new Font("Modern No. 20", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDecimal.Location = new Point(0x4e, 0x7b);
            this.BtnDecimal.Name = "BtnDecimal";
            this.BtnDecimal.Size = new Size(30, 0x17);
            this.BtnDecimal.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDecimal.TabIndex = 0x15;
            this.BtnDecimal.Text = ".";
            this.BtnDecimal.Click += new EventHandler(this.BtnDecimalClick);
            this.BtnAdd.AccessibleRole = AccessibleRole.PushButton;
            this.BtnAdd.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnAdd.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnAdd.Location = new Point(0x72, 0x7b);
            this.BtnAdd.Name = "BtnAdd";
            this.BtnAdd.Size = new Size(30, 0x17);
            this.BtnAdd.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnAdd.TabIndex = 0x16;
            this.BtnAdd.Text = "+";
            this.BtnAdd.Click += new EventHandler(this.BtnAddClick);
            this.BtnEquals.AccessibleRole = AccessibleRole.PushButton;
            this.BtnEquals.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnEquals.Font = new Font("Microsoft Sans Serif", 14.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnEquals.Location = new Point(150, 0x5e);
            this.BtnEquals.Name = "BtnEquals";
            this.BtnEquals.Size = new Size(30, 0x34);
            this.BtnEquals.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnEquals.TabIndex = 0x13;
            this.BtnEquals.Text = "=";
            this.BtnEquals.Click += new EventHandler(this.BtnEqualsClick);
            this.BtnDigit4.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDigit4.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDigit4.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDigit4.Location = new Point(8, 0x41);
            this.BtnDigit4.Name = "BtnDigit4";
            this.BtnDigit4.Size = new Size(30, 0x17);
            this.BtnDigit4.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDigit4.TabIndex = 10;
            this.BtnDigit4.Text = "4";
            this.BtnDigit4.Click += new EventHandler(this.BtnDigitClick);
            this.BtnSubtract.AccessibleRole = AccessibleRole.PushButton;
            this.BtnSubtract.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnSubtract.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnSubtract.Location = new Point(0x72, 0x5e);
            this.BtnSubtract.Name = "BtnSubtract";
            this.BtnSubtract.Size = new Size(30, 0x17);
            this.BtnSubtract.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnSubtract.TabIndex = 0x12;
            this.BtnSubtract.Text = "-";
            this.BtnSubtract.Click += new EventHandler(this.BtnSubtractClick);
            this.BtnMultiply.AccessibleRole = AccessibleRole.PushButton;
            this.BtnMultiply.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnMultiply.Font = new Font("Symbol", 11.25f, FontStyle.Regular, GraphicsUnit.Point, 2);
            this.BtnMultiply.Location = new Point(0x72, 0x41);
            this.BtnMultiply.Name = "BtnMultiply";
            this.BtnMultiply.Size = new Size(30, 0x17);
            this.BtnMultiply.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnMultiply.TabIndex = 13;
            this.BtnMultiply.Text = "*";
            this.BtnMultiply.Click += new EventHandler(this.BtnMultiplyClick);
            this.BtnDigit6.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDigit6.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDigit6.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDigit6.Location = new Point(0x4e, 0x41);
            this.BtnDigit6.Name = "BtnDigit6";
            this.BtnDigit6.Size = new Size(30, 0x17);
            this.BtnDigit6.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDigit6.TabIndex = 12;
            this.BtnDigit6.Text = "6";
            this.BtnDigit6.Click += new EventHandler(this.BtnDigitClick);
            this.BtnClear.AccessibleRole = AccessibleRole.PushButton;
            this.BtnClear.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnClear.Location = new Point(0x4f, 6);
            this.BtnClear.Name = "BtnClear";
            this.BtnClear.Size = new Size(30, 0x17);
            this.BtnClear.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnClear.TabIndex = 2;
            this.BtnClear.Text = "C";
            this.BtnClear.Click += new EventHandler(this.BtnClearClick);
            this.BtnDigit1.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDigit1.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDigit1.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDigit1.Location = new Point(8, 0x5e);
            this.BtnDigit1.Name = "BtnDigit1";
            this.BtnDigit1.Size = new Size(30, 0x17);
            this.BtnDigit1.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDigit1.TabIndex = 15;
            this.BtnDigit1.Text = "1";
            this.BtnDigit1.Click += new EventHandler(this.BtnDigitClick);
            this.BtnDigit2.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDigit2.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDigit2.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDigit2.Location = new Point(0x2b, 0x5e);
            this.BtnDigit2.Name = "BtnDigit2";
            this.BtnDigit2.Size = new Size(30, 0x17);
            this.BtnDigit2.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDigit2.TabIndex = 0x10;
            this.BtnDigit2.Text = "2";
            this.BtnDigit2.Click += new EventHandler(this.BtnDigitClick);
            this.BtnNegate.AccessibleRole = AccessibleRole.PushButton;
            this.BtnNegate.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnNegate.Location = new Point(0x72, 6);
            this.BtnNegate.Name = "BtnNegate";
            this.BtnNegate.Size = new Size(30, 0x17);
            this.BtnNegate.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnNegate.TabIndex = 3;
            this.BtnNegate.Text = "\x00b1";
            this.BtnNegate.Click += new EventHandler(this.BtnNegateClick);
            this.BtnDigit0.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDigit0.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDigit0.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDigit0.Location = new Point(8, 0x7b);
            this.BtnDigit0.Name = "BtnDigit0";
            this.BtnDigit0.Size = new Size(0x41, 0x17);
            this.BtnDigit0.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDigit0.TabIndex = 20;
            this.BtnDigit0.Text = "0";
            this.BtnDigit0.Click += new EventHandler(this.BtnDigitClick);
            this.BtnDigit3.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDigit3.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDigit3.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDigit3.Location = new Point(0x4e, 0x5e);
            this.BtnDigit3.Name = "BtnDigit3";
            this.BtnDigit3.Size = new Size(30, 0x17);
            this.BtnDigit3.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDigit3.TabIndex = 0x11;
            this.BtnDigit3.Text = "3";
            this.BtnDigit3.Click += new EventHandler(this.BtnDigitClick);
            this.BtnPercent.AccessibleRole = AccessibleRole.PushButton;
            this.BtnPercent.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnPercent.Location = new Point(150, 0x24);
            this.BtnPercent.Name = "BtnPercent";
            this.BtnPercent.Size = new Size(30, 0x17);
            this.BtnPercent.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnPercent.TabIndex = 9;
            this.BtnPercent.Text = "%";
            this.BtnPercent.Click += new EventHandler(this.BtnPercentClick);
            this.BtnDigit7.AccessibleRole = AccessibleRole.PushButton;
            this.BtnDigit7.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnDigit7.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnDigit7.Location = new Point(8, 0x24);
            this.BtnDigit7.Name = "BtnDigit7";
            this.BtnDigit7.Size = new Size(30, 0x17);
            this.BtnDigit7.Style = eDotNetBarStyle.StyleManagerControlled;
            this.BtnDigit7.TabIndex = 5;
            this.BtnDigit7.Text = "7";
            this.BtnDigit7.Click += new EventHandler(this.BtnDigitClick);
            this.pnlMem.CanvasColor = SystemColors.Control;
            this.pnlMem.ColorSchemeStyle = eDotNetBarStyle.StyleManagerControlled;
            this.pnlMem.Controls.Add(this.BtnMemStore);
            this.pnlMem.Controls.Add(this.lbxOperator);
            this.pnlMem.Controls.Add(this.BtnMemRestore);
            this.pnlMem.Controls.Add(this.BtnMemAdd);
            this.pnlMem.Controls.Add(this.BtnMemClear);
            this.pnlMem.Controls.Add(this.BtnMemSubtract);
            this.pnlMem.Controls.Add(this.lbxMemory);
            this.pnlMem.Location = new Point(1, 0x21);
            this.pnlMem.Name = "pnlMem";
            this.pnlMem.Size = new Size(0xbb, 0x1a);
            this.pnlMem.Style.Alignment = StringAlignment.Center;
            this.pnlMem.Style.BackColor1.ColorSchemePart = eColorSchemePart.BarBackground;
            this.pnlMem.Style.BorderColor.ColorSchemePart = eColorSchemePart.BarDockedBorder;
            this.pnlMem.Style.BorderWidth = 0;
            this.pnlMem.Style.ForeColor.ColorSchemePart = eColorSchemePart.ItemText;
            this.pnlMem.Style.GradientAngle = 90;
            this.pnlMem.TabIndex = 0x22;
            this.BtnMemStore.AccessibleRole = AccessibleRole.PushButton;
            this.BtnMemStore.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnMemStore.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnMemStore.Location = new Point(80, 6);
            this.BtnMemStore.Name = "BtnMemStore";
            this.BtnMemStore.Size = new Size(0x1b, 0x12);
            this.BtnMemStore.TabIndex = 0;
            this.BtnMemStore.Text = "MS";
            this.BtnMemStore.Click += new EventHandler(this.BtnMemStoreClick);
            this.lbxOperator.BackgroundStyle.CornerType = eCornerType.Square;
            this.lbxOperator.Font = new Font("Symbol", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 2);
            this.lbxOperator.Location = new Point(0xae, 6);
            this.lbxOperator.Name = "lbxOperator";
            this.lbxOperator.Size = new Size(12, 0x12);
            this.lbxOperator.TabIndex = 0x21;
            this.lbxOperator.TextAlignment = StringAlignment.Center;
            this.BtnMemRestore.AccessibleRole = AccessibleRole.PushButton;
            this.BtnMemRestore.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnMemRestore.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnMemRestore.Location = new Point(0x30, 6);
            this.BtnMemRestore.Name = "BtnMemRestore";
            this.BtnMemRestore.Size = new Size(0x1b, 0x12);
            this.BtnMemRestore.TabIndex = 6;
            this.BtnMemRestore.Text = "MR";
            this.BtnMemRestore.Click += new EventHandler(this.BtnMemRestoreClick);
            this.BtnMemAdd.AccessibleRole = AccessibleRole.PushButton;
            this.BtnMemAdd.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnMemAdd.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnMemAdd.Location = new Point(0x70, 6);
            this.BtnMemAdd.Name = "BtnMemAdd";
            this.BtnMemAdd.Size = new Size(0x1b, 0x12);
            this.BtnMemAdd.TabIndex = 1;
            this.BtnMemAdd.Text = "M+";
            this.BtnMemAdd.Click += new EventHandler(this.BtnMemAddClick);
            this.BtnMemClear.AccessibleRole = AccessibleRole.PushButton;
            this.BtnMemClear.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnMemClear.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnMemClear.Location = new Point(0x10, 6);
            this.BtnMemClear.Name = "BtnMemClear";
            this.BtnMemClear.Size = new Size(0x1b, 0x12);
            this.BtnMemClear.TabIndex = 5;
            this.BtnMemClear.Text = "MC";
            this.BtnMemClear.Click += new EventHandler(this.BtnMemClearClick);
            this.BtnMemSubtract.AccessibleRole = AccessibleRole.PushButton;
            this.BtnMemSubtract.ColorTable = eButtonColor.OrangeWithBackground;
            this.BtnMemSubtract.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BtnMemSubtract.Location = new Point(0x90, 6);
            this.BtnMemSubtract.Name = "BtnMemSubtract";
            this.BtnMemSubtract.Size = new Size(0x1b, 0x12);
            this.BtnMemSubtract.TabIndex = 2;
            this.BtnMemSubtract.Text = "M-";
            this.BtnMemSubtract.Click += new EventHandler(this.BtnMemSubtractClick);
            this.lbxMemory.BackgroundStyle.CornerType = eCornerType.Square;
            this.lbxMemory.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.lbxMemory.Location = new Point(4, 5);
            this.lbxMemory.Name = "lbxMemory";
            this.lbxMemory.Size = new Size(12, 0x12);
            this.lbxMemory.TabIndex = 0x1f;
            this.lbxMemory.TextAlignment = StringAlignment.Center;
            this.labelValue.BackgroundStyle.BackColor2SchemePart = eColorSchemePart.MenuBackground;
            this.labelValue.BackgroundStyle.BorderBottom = eStyleBorderType.Solid;
            this.labelValue.BackgroundStyle.BorderBottomColorSchemePart = eColorSchemePart.PanelBorder;
            this.labelValue.BackgroundStyle.BorderBottomWidth = 1;
            this.labelValue.BackgroundStyle.CornerType = eCornerType.Square;
            this.labelValue.BackgroundStyle.PaddingRight = 6;
            this.labelValue.Dock = DockStyle.Top;
            this.labelValue.Font = new Font("Consolas", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.labelValue.Location = new Point(1, 1);
            this.labelValue.Name = "labelValue";
            this.labelValue.Size = new Size(0xbc, 30);
            this.labelValue.TabIndex = 1;
            this.labelValue.Text = "0";
            this.labelValue.TextAlignment = StringAlignment.Far;
            this.labelValue.BackgroundStyle.TextTrimming = eStyleTextTrimming.Character;
            base.Controls.Add(this.pnlCalc);
            base.Name = "Calculator";
            base.Size = new Size(190, 0xd4);
            this.pnlCalc.ResumeLayout(false);
            this.pnlPad.ResumeLayout(false);
            this.pnlMem.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        public void InvalidateAutoSize()
        {
            this._PreferredSize = Size.Empty;
            this.AdjustSize();
        }

        private void KeyTimerTick(object sender, EventArgs e)
        {
            ButtonX tag = this._KeyTimer.Tag as ButtonX;
            if (tag != null)
            {
                this.DoKeyTimerUp(tag);
            }
            this._KeyTimer.Stop();
        }

        private ButtonX OnBackSelect()
        {
            if (string.IsNullOrEmpty(this._StringValue))
            {
                SystemSounds.Beep.Play();
            }
            else
            {
                this._StringValue = this._StringValue.Substring(0, this._StringValue.Length - 1);
                if ((this._StringValue.Length == 0) || ((this._StringValue.Length == 1) && (this._StringValue[0] == '-')))
                {
                    this._StringValue = "0";
                }
            }
            this.OnValueChanged();
            return this.BtnBack;
        }

        private bool OnButtonClick(object button)
        {
            if (this.ButtonClick == null)
            {
                return false;
            }
            ButtonClickEventArgs e = new ButtonClickEventArgs(button);
            this.ButtonClick(this, e);
            return e.Cancel;
        }

        protected virtual void OnCalculatorDisplayChanged(EventArgs e)
        {
            EventHandler calculatorDisplayChanged = this.CalculatorDisplayChanged;
            if (calculatorDisplayChanged != null)
            {
                calculatorDisplayChanged(this, e);
            }
        }

        private ButtonX OnClearEntrySelect()
        {
            if (!string.IsNullOrEmpty(this._StringValue))
            {
                this._StringValue = "0";
            }
            else
            {
                this._Value = 0.0;
            }
            this.OnValueChanged();
            return this.BtnClearEntry;
        }

        private ButtonX OnClearSelect()
        {
            this._Value = 0.0;
            this._LValue = 0.0;
            this._StringValue = null;
            this.SetOperator(Operators.None);
            this.OnValueChanged();
            return this.BtnClear;
        }

        private ButtonX OnDecimalSelect()
        {
            if (!this._IsIntValue)
            {
                if ((this._StringValue != null) && (this._LastOp != Operators.Set))
                {
                    if (!this._StringValue.Contains(this._NumberDecimalSeparator))
                    {
                        this._StringValue = this._StringValue + this._NumberDecimalSeparator;
                    }
                }
                else
                {
                    this._StringValue = "0" + this._NumberDecimalSeparator;
                    if ((this._LastOp == Operators.Calc) || (this._LastOp == Operators.Set))
                    {
                        this.SetOperator(Operators.None);
                    }
                }
            }
            this.OnValueChanged();
            return this.BtnDecimal;
        }

        private ButtonX OnDigitSelect(ButtonX btn)
        {
            this.AddDigit(btn);
            this.OnValueChanged();
            return btn;
        }

        protected virtual void OnDisplayVisibleChanged(bool oldValue, bool newValue)
        {
            this.labelValue.Visible = newValue;
            if (newValue)
            {
                this.pnlPad.Top += this.labelValue.Height;
                this.pnlMem.Top += this.labelValue.Height;
                this.pnlCalc.Height += this.labelValue.Height;
            }
            else
            {
                this.pnlPad.Top -= this.labelValue.Height;
                this.pnlMem.Top -= this.labelValue.Height;
                this.pnlCalc.Height -= this.labelValue.Height;
            }
            this._PreferredSize = Size.Empty;
            this.AdjustSize();
        }

        private ButtonX OnEqualsSelect()
        {
            this.UpdateTotal();
            this._LastOp = Operators.Calc;
            this.lbxOperator.Text = "";
            this.OnValueChanged();
            return this.BtnEquals;
        }

        protected virtual void OnFocusButtonsOnMouseDownChanged(bool oldValue, bool newValue)
        {
            this.BtnBack.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDigit8.FocusOnLeftMouseButtonDown = newValue;
            this.BtnReciprocal.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDigit5.FocusOnLeftMouseButtonDown = newValue;
            this.BtnSqrt.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDivide.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDigit9.FocusOnLeftMouseButtonDown = newValue;
            this.BtnClearEntry.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDecimal.FocusOnLeftMouseButtonDown = newValue;
            this.BtnAdd.FocusOnLeftMouseButtonDown = newValue;
            this.BtnEquals.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDigit4.FocusOnLeftMouseButtonDown = newValue;
            this.BtnSubtract.FocusOnLeftMouseButtonDown = newValue;
            this.BtnMultiply.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDigit6.FocusOnLeftMouseButtonDown = newValue;
            this.BtnClear.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDigit1.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDigit2.FocusOnLeftMouseButtonDown = newValue;
            this.BtnNegate.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDigit0.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDigit3.FocusOnLeftMouseButtonDown = newValue;
            this.BtnPercent.FocusOnLeftMouseButtonDown = newValue;
            this.BtnDigit7.FocusOnLeftMouseButtonDown = newValue;
            this.BtnMemStore.FocusOnLeftMouseButtonDown = newValue;
            this.BtnMemRestore.FocusOnLeftMouseButtonDown = newValue;
            this.BtnMemAdd.FocusOnLeftMouseButtonDown = newValue;
            this.BtnMemClear.FocusOnLeftMouseButtonDown = newValue;
            this.BtnMemSubtract.FocusOnLeftMouseButtonDown = newValue;
        }

        protected override void OnFontChanged(EventArgs e)
        {
            this.InvalidateAutoSize();
            this.BtnMemAdd.Font = new Font(this.Font.FontFamily, this.BtnMemAdd.Font.SizeInPoints);
            this.BtnMemClear.Font = new Font(this.Font.FontFamily, this.BtnMemClear.Font.SizeInPoints);
            this.BtnMemRestore.Font = new Font(this.Font.FontFamily, this.BtnMemRestore.Font.SizeInPoints);
            this.BtnMemStore.Font = new Font(this.Font.FontFamily, this.BtnMemStore.Font.SizeInPoints);
            this.BtnMemSubtract.Font = new Font(this.Font.FontFamily, this.BtnMemSubtract.Font.SizeInPoints);
            this.BtnDigit0.Font = new Font(this.Font.FontFamily, this.BtnDigit0.Font.SizeInPoints);
            this.BtnDigit1.Font = new Font(this.Font.FontFamily, this.BtnDigit1.Font.SizeInPoints);
            this.BtnDigit2.Font = new Font(this.Font.FontFamily, this.BtnDigit2.Font.SizeInPoints);
            this.BtnDigit3.Font = new Font(this.Font.FontFamily, this.BtnDigit3.Font.SizeInPoints);
            this.BtnDigit4.Font = new Font(this.Font.FontFamily, this.BtnDigit4.Font.SizeInPoints);
            this.BtnDigit5.Font = new Font(this.Font.FontFamily, this.BtnDigit5.Font.SizeInPoints);
            this.BtnDigit6.Font = new Font(this.Font.FontFamily, this.BtnDigit6.Font.SizeInPoints);
            this.BtnDigit7.Font = new Font(this.Font.FontFamily, this.BtnDigit7.Font.SizeInPoints);
            this.BtnDigit8.Font = new Font(this.Font.FontFamily, this.BtnDigit8.Font.SizeInPoints);
            this.BtnDigit9.Font = new Font(this.Font.FontFamily, this.BtnDigit9.Font.SizeInPoints);
            this.labelValue.Font = new Font(this.Font.FontFamily, this.labelValue.Font.SizeInPoints);
            base.OnFontChanged(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            if (this.AutoSize)
            {
                this.AdjustSize();
            }
            base.OnHandleCreated(e);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            if (!e.Handled)
            {
                this.ProcessKeyPress(e);
            }
        }

        private ButtonX OnMemAddSelect()
        {
            this.StoreToMem(this._MemValue + this.DisplayValue);
            return this.BtnMemAdd;
        }

        private ButtonX OnMemClearSelect()
        {
            this.StoreToMem(0.0);
            return this.BtnMemClear;
        }

        private ButtonX OnMemRestoreSelect()
        {
            this._StringValue = this._MemValue.ToString();
            this.OnValueChanged();
            return this.BtnMemRestore;
        }

        private ButtonX OnMemStoreSelect()
        {
            this.StoreToMem(this.DisplayValue);
            return this.BtnMemStore;
        }

        private ButtonX OnMemSubtractSelect()
        {
            this.StoreToMem(this._MemValue - this.DisplayValue);
            return this.BtnMemSubtract;
        }

        private ButtonX OnNegateSelect()
        {
            if (string.IsNullOrEmpty(this._StringValue))
            {
                this._Value = -this._Value;
            }
            else
            {
                this._StringValue = '-' + this._StringValue;
                this._StringValue = this._StringValue.Replace("--", "");
            }
            this.OnValueChanged();
            return this.BtnNegate;
        }

        private ButtonX OnOperatorSelect(ButtonX btn, Operators op)
        {
            if (!string.IsNullOrEmpty(this._StringValue))
            {
                this.UpdateTotal();
            }
            this.SetOperator(op);
            this.OnValueChanged();
            return btn;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(this.BackColor))
            {
                e.Graphics.FillRectangle(brush, base.ClientRectangle);
            }
            base.OnPaint(e);
        }

        private ButtonX OnPercentSelect()
        {
            if (string.IsNullOrEmpty(this._StringValue))
            {
                this._Value = 0.0;
            }
            else
            {
                double a = double.Parse(this._StringValue);
                a = (this._Value * a) / 100.0;
                if (this.IsIntValue)
                {
                    a = Math.Round(a);
                }
                this._StringValue = a.ToString();
            }
            this.OnValueChanged();
            return this.BtnPercent;
        }

        private ButtonX OnReciprocalSelect()
        {
            if (string.IsNullOrEmpty(this._StringValue))
            {
                if (this._Value != 0.0)
                {
                    this._Value = 1.0 / this._Value;
                }
                else
                {
                    SystemSounds.Beep.Play();
                }
            }
            else
            {
                double a = double.Parse(this._StringValue);
                if (a == 0.0)
                {
                    SystemSounds.Beep.Play();
                }
                else
                {
                    a = 1.0 / a;
                    if (this.IsIntValue)
                    {
                        a = Math.Round(a);
                    }
                    this._StringValue = a.ToString();
                }
            }
            this._LastOp = Operators.Set;
            this.OnValueChanged();
            return this.BtnReciprocal;
        }

        private ButtonX OnSqrtSelect()
        {
            if (string.IsNullOrEmpty(this._StringValue))
            {
                if (this._Value > 0.0)
                {
                    this._Value = Math.Sqrt(this._Value);
                }
                else
                {
                    SystemSounds.Beep.Play();
                }
            }
            else
            {
                double d = double.Parse(this._StringValue);
                if (d <= 0.0)
                {
                    SystemSounds.Beep.Play();
                }
                else
                {
                    d = Math.Sqrt(d);
                    if (this.IsIntValue)
                    {
                        d = Math.Round(d);
                    }
                    this._StringValue = d.ToString();
                }
            }
            this._LastOp = Operators.Set;
            this.OnValueChanged();
            return this.BtnSqrt;
        }

        public void OnValueChanged()
        {
            if (this.ValueChanged != null)
            {
                this.ValueChanged(this, new ValueChangedEventArgs(this.DisplaySValue, this.DisplayValue));
            }
            this.UpdateDisplay();
            this.OnCalculatorDisplayChanged(EventArgs.Empty);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            if (base.Visible)
            {
                this._StringValue = null;
                this._LValue = 0.0;
                this.StoreToMem(0.0);
                this.SetOperator(Operators.Set);
                this.OnValueChanged();
            }
            base.OnVisibleChanged(e);
        }

        internal void ProcessKeyPress(KeyPressEventArgs e)
        {
            ButtonX keyButton = null;
            char keyChar = e.KeyChar;
            if (keyChar > '@')
            {
                switch (keyChar)
                {
                    case 'c':
                        keyButton = this.OnClearSelect();
                        break;

                    case 'd':
                        break;

                    case 'e':
                        keyButton = this.OnClearEntrySelect();
                        break;

                    default:
                        if (keyChar == 'n')
                        {
                            keyButton = this.OnNegateSelect();
                        }
                        else if (keyChar == 'r')
                        {
                            keyButton = this.OnReciprocalSelect();
                        }
                        break;
                }
            }
            else
            {
                switch (keyChar)
                {
                    case '\b':
                        keyButton = this.OnBackSelect();
                        break;

                    case '\t':
                    case '\n':
                    case '\v':
                    case '\x000e':
                    case '\x000f':
                        break;

                    case '\f':
                        keyButton = this.OnMemClearSelect();
                        break;

                    case '\r':
                        keyButton = ((Control.ModifierKeys & Keys.Control) == Keys.Control) ? this.OnMemStoreSelect() : this.OnEqualsSelect();
                        break;

                    case '\x0010':
                        keyButton = this.OnMemAddSelect();
                        break;

                    case '\x0011':
                        keyButton = this.OnMemSubtractSelect();
                        break;

                    case '\x0012':
                        keyButton = this.OnMemRestoreSelect();
                        break;

                    default:
                        switch (keyChar)
                        {
                            case '%':
                                keyButton = this.OnPercentSelect();
                                break;

                            case '*':
                                keyButton = this.OnOperatorSelect(this.BtnMultiply, Operators.Multiply);
                                break;

                            case '+':
                                keyButton = this.OnOperatorSelect(this.BtnAdd, Operators.Add);
                                break;

                            case '-':
                                keyButton = this.OnOperatorSelect(this.BtnSubtract, Operators.Subtract);
                                break;

                            case '/':
                                keyButton = this.OnOperatorSelect(this.BtnDivide, Operators.Divide);
                                break;

                            case '0':
                                keyButton = this.OnDigitSelect(this.BtnDigit0);
                                break;

                            case '1':
                                keyButton = this.OnDigitSelect(this.BtnDigit1);
                                break;

                            case '2':
                                keyButton = this.OnDigitSelect(this.BtnDigit2);
                                break;

                            case '3':
                                keyButton = this.OnDigitSelect(this.BtnDigit3);
                                break;

                            case '4':
                                keyButton = this.OnDigitSelect(this.BtnDigit4);
                                break;

                            case '5':
                                keyButton = this.OnDigitSelect(this.BtnDigit5);
                                break;

                            case '6':
                                keyButton = this.OnDigitSelect(this.BtnDigit6);
                                break;

                            case '7':
                                keyButton = this.OnDigitSelect(this.BtnDigit7);
                                break;

                            case '8':
                                keyButton = this.OnDigitSelect(this.BtnDigit8);
                                break;

                            case '9':
                                keyButton = this.OnDigitSelect(this.BtnDigit9);
                                break;

                            case '=':
                                keyButton = this.OnEqualsSelect();
                                break;

                            case '@':
                                keyButton = this.OnSqrtSelect();
                                break;

                            default:
                                break;
                        }
                        break;
                }
            }
            if ((keyButton == null) && (e.KeyChar.ToString() == this._NumberDecimalSeparator))
            {
                keyButton = this.OnDecimalSelect();
            }
            if (keyButton != null)
            {
                this.FlashKey(keyButton);
                e.Handled = true;
            }
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (this.AutoSize)
            {
                Size preferredSize = base.PreferredSize;
                width = preferredSize.Width;
                height = preferredSize.Height;
            }
            base.SetBoundsCore(x, y, width, height, specified);
        }

        private void SetOperator(Operators op)
        {
            this._Operator = op;
            this._LastOp = op;
            this.lbxOperator.Text = ((char) ((ushort) op)).ToString();
        }

        private void StoreToMem(double value)
        {
            this._MemValue = value;
            this.lbxMemory.Text = (value == 0.0) ? "" : "M";
        }

        private void UpdateDisplay()
        {
            this.labelValue.Text = this.DisplaySValue;
        }

        private void UpdateLayout()
        {
            bool flag;
            switch (this._DecimalKeyVisibility)
            {
                case FastReport.DevComponents.Editors.DecimalKeyVisibility.Auto:
                    flag = !this.IsIntValue;
                    break;

                case FastReport.DevComponents.Editors.DecimalKeyVisibility.Always:
                    flag = true;
                    break;

                default:
                    flag = false;
                    break;
            }
            if (flag)
            {
                this.BtnDecimal.Visible = true;
                this.BtnDigit0.Width = this.BtnDigit2.Bounds.Right - this.BtnDigit0.Bounds.X;
            }
            else
            {
                this.BtnDecimal.Visible = false;
                this.BtnDigit0.Width = this.BtnDecimal.Bounds.Right - this.BtnDigit0.Bounds.X;
            }
            this.InvalidateAutoSize();
        }

        private void UpdateTotal()
        {
            if (!string.IsNullOrEmpty(this._StringValue))
            {
                this._LValue = double.Parse(this._StringValue);
            }
            Operators operators = this._Operator;
            if (operators == Operators.None)
            {
                this._Value = this._LValue;
            }
            else
            {
                switch (operators)
                {
                    case Operators.Multiply:
                        this._Value *= this._LValue;
                        break;

                    case Operators.Add:
                        this._Value += this._LValue;
                        break;

                    case Operators.Subtract:
                        this._Value -= this._LValue;
                        break;

                    case Operators.Divide:
                        if (this._LValue > 0.0)
                        {
                            this._Value /= this._LValue;
                        }
                        else
                        {
                            SystemSounds.Beep.Play();
                        }
                        break;

                    default:
                        break;
                }
            }
            this._StringValue = null;
            this.OnValueChanged();
        }

        [Browsable(false)]
        public double DisplayValue =>
            !string.IsNullOrEmpty(this._StringValue) ? double.Parse(this._StringValue) : this._Value;

        [Browsable(false)]
        public string DisplaySValue =>
            string.IsNullOrEmpty(this._StringValue) ? this._Value.ToString() : this._StringValue;

        [Description("Indicates whether calculator displays only Integer values."), DefaultValue(false), Category("Behavior")]
        public bool IsIntValue
        {
            get => 
                this._IsIntValue;
            set
            {
                if (this._IsIntValue != value)
                {
                    this._IsIntValue = value;
                    this.UpdateLayout();
                }
            }
        }

        [Description("Indicates whether memory keys are visible."), Category("Appearance"), DefaultValue(true)]
        public bool ShowMemKeys
        {
            get => 
                this._ShowMemKeys;
            set
            {
                if (this._ShowMemKeys != value)
                {
                    this._ShowMemKeys = value;
                    if (this._ShowMemKeys)
                    {
                        this.pnlCalc.Height += this.pnlMem.Height - 1;
                        this.pnlPad.Location = new Point(1, this.pnlMem.Bottom);
                    }
                    else
                    {
                        this.pnlCalc.Height -= this.pnlMem.Height - 1;
                        this.pnlPad.Location = !this._DisplayVisible ? new Point(1, this.labelValue.Top) : new Point(1, this.labelValue.Bottom);
                    }
                    this.InvalidateAutoSize();
                }
            }
        }

        [Category("Appearance"), DefaultValue(0), Description("Indicates visibility of the decimal calculator key.")]
        public FastReport.DevComponents.Editors.DecimalKeyVisibility DecimalKeyVisibility
        {
            get => 
                this._DecimalKeyVisibility;
            set
            {
                if (this._DecimalKeyVisibility != value)
                {
                    this._DecimalKeyVisibility = value;
                    this.UpdateLayout();
                }
            }
        }

        [DefaultValue((string) null), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StringValue
        {
            get => 
                this._StringValue;
            set
            {
                this._StringValue = value;
                this.OnValueChanged();
            }
        }

        [Browsable(false), DefaultValue((double) 0.0), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Value
        {
            get => 
                this._Value;
            set
            {
                this._Value = value;
                this.OnValueChanged();
            }
        }

        [DefaultValue(false), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), EditorBrowsable(EditorBrowsableState.Always)]
        public override bool AutoSize
        {
            get => 
                base.AutoSize;
            set
            {
                if (this.AutoSize != value)
                {
                    base.AutoSize = value;
                    this.AdjustSize();
                }
            }
        }

        internal bool FocusButtonsOnMouseDown
        {
            get => 
                this._FocusButtonsOnMouseDown;
            set
            {
                if (value != this._FocusButtonsOnMouseDown)
                {
                    bool oldValue = this._FocusButtonsOnMouseDown;
                    this._FocusButtonsOnMouseDown = value;
                    this.OnFocusButtonsOnMouseDownChanged(oldValue, value);
                }
            }
        }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether calculator display is visible.")]
        public bool DisplayVisible
        {
            get => 
                this._DisplayVisible;
            set
            {
                if (value != this._DisplayVisible)
                {
                    bool oldValue = this._DisplayVisible;
                    this._DisplayVisible = value;
                    this.OnDisplayVisibleChanged(oldValue, value);
                }
            }
        }
    }
}

