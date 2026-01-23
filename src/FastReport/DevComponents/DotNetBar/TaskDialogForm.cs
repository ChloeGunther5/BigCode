namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Media;
    using System.Windows.Forms;

    internal class TaskDialogForm : OfficeForm
    {
        private eTaskDialogBackgroundColor _TaskBackgroundColor;
        private eTaskDialogButton _DefaultButton = eTaskDialogButton.Yes;
        private static readonly int MinimumWidth = 420;
        private static readonly int MinimumHeight = 200;
        private eTaskDialogResult _Result;
        private bool _AntiAlias = true;
        private IContainer components;
        private PictureBox headerImage;
        private LabelX headerLabel;
        private LabelX contentLabel;
        private ItemPanel buttonsPanel;
        private PanelEx bottomPanel;
        private ButtonX buttonOk;
        private ButtonX buttonClose;
        private ButtonX buttonRetry;
        private ButtonX buttonCancel;
        private ButtonX buttonNo;
        private ButtonX buttonYes;
        private CheckBoxX taskCheckBox;
        private LabelX footerLabel;
        private PictureBox footerImage;
        private PanelEx footerPanel;
        private FlowLayoutPanel flowLayoutPanel1;

        public TaskDialogForm()
        {
            this.InitializeComponent();
            Office2007ColorTable colorTable = ((Office2007Renderer) GlobalManager.Renderer).ColorTable;
            this.bottomPanel.Style.BackColor1.Color = colorTable.Form.BackColor;
            this.headerLabel.MarkupLinkClick += new MarkupLinkClickEventHandler(this.MarkupLinkClick);
            this.contentLabel.MarkupLinkClick += new MarkupLinkClickEventHandler(this.MarkupLinkClick);
            this.footerLabel.MarkupLinkClick += new MarkupLinkClickEventHandler(this.MarkupLinkClick);
            base.ShowInTaskbar = false;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.CloseDialog(eTaskDialogResult.Cancel);
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.CloseDialog(eTaskDialogResult.Close);
        }

        private void buttonNo_Click(object sender, EventArgs e)
        {
            this.CloseDialog(eTaskDialogResult.No);
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            this.CloseDialog(eTaskDialogResult.Ok);
        }

        private void buttonRetry_Click(object sender, EventArgs e)
        {
            this.CloseDialog(eTaskDialogResult.Retry);
        }

        private void buttonYes_Click(object sender, EventArgs e)
        {
            this.CloseDialog(eTaskDialogResult.Yes);
        }

        internal void CloseDialog(eTaskDialogResult result)
        {
            this._Result = result;
            base.Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerImage = new PictureBox();
            this.headerLabel = new LabelX();
            this.contentLabel = new LabelX();
            this.buttonsPanel = new ItemPanel();
            this.bottomPanel = new PanelEx();
            this.footerLabel = new LabelX();
            this.footerImage = new PictureBox();
            this.taskCheckBox = new CheckBoxX();
            this.footerPanel = new PanelEx();
            this.flowLayoutPanel1 = new FlowLayoutPanel();
            this.buttonClose = new ButtonX();
            this.buttonRetry = new ButtonX();
            this.buttonCancel = new ButtonX();
            this.buttonOk = new ButtonX();
            this.buttonNo = new ButtonX();
            this.buttonYes = new ButtonX();
            ((ISupportInitialize) this.headerImage).BeginInit();
            this.bottomPanel.SuspendLayout();
            ((ISupportInitialize) this.footerImage).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            base.SuspendLayout();
            this.headerImage.Location = new Point(12, 12);
            this.headerImage.Name = "headerImage";
            this.headerImage.Size = new Size(0x20, 0x20);
            this.headerImage.TabIndex = 0;
            this.headerImage.TabStop = false;
            this.headerLabel.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.headerLabel.BackgroundStyle.Class = "";
            this.headerLabel.BackgroundStyle.CornerType = eCornerType.Square;
            this.headerLabel.Font = new Font("Microsoft Sans Serif", 14.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.headerLabel.Location = new Point(50, 12);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new Size(0x1bc, 0x20);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "Task Dialog Header Instructions";
            this.headerLabel.TextLineAlignment = StringAlignment.Near;
            this.headerLabel.WordWrap = true;
            this.contentLabel.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.contentLabel.BackgroundStyle.Class = "";
            this.contentLabel.BackgroundStyle.CornerType = eCornerType.Square;
            this.contentLabel.Location = new Point(50, 60);
            this.contentLabel.Name = "contentLabel";
            this.contentLabel.Size = new Size(0x1bc, 0x23);
            this.contentLabel.TabIndex = 1;
            this.contentLabel.Text = "Task Dialog actual content of the dialog with some instructions and more text with text-markup support and word wrapping.";
            this.contentLabel.TextLineAlignment = StringAlignment.Near;
            this.contentLabel.WordWrap = true;
            this.buttonsPanel.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.buttonsPanel.BackgroundStyle.Class = "";
            this.buttonsPanel.BackgroundStyle.CornerType = eCornerType.Square;
            this.buttonsPanel.ContainerControlProcessDialogKey = true;
            this.buttonsPanel.LayoutOrientation = eOrientation.Vertical;
            this.buttonsPanel.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F";
            this.buttonsPanel.Location = new Point(50, 0x65);
            this.buttonsPanel.Name = "buttonsPanel";
            this.buttonsPanel.Size = new Size(0x1bc, 120);
            this.buttonsPanel.TabIndex = 2;
            this.buttonsPanel.Text = "itemPanel1";
            this.bottomPanel.CanvasColor = SystemColors.Control;
            this.bottomPanel.ColorSchemeStyle = eDotNetBarStyle.StyleManagerControlled;
            this.bottomPanel.Controls.Add(this.footerLabel);
            this.bottomPanel.Controls.Add(this.footerImage);
            this.bottomPanel.Controls.Add(this.taskCheckBox);
            this.bottomPanel.Controls.Add(this.footerPanel);
            this.bottomPanel.Controls.Add(this.flowLayoutPanel1);
            this.bottomPanel.Dock = DockStyle.Bottom;
            this.bottomPanel.Location = new Point(0, 240);
            this.bottomPanel.Name = "bottomPanel";
            this.bottomPanel.Padding = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.bottomPanel.Size = new Size(0x1fa, 70);
            this.bottomPanel.Style.Alignment = StringAlignment.Center;
            this.bottomPanel.Style.BackColor1.Color = Color.FromArgb(0xe3, 0xef, 0xff);
            this.bottomPanel.Style.Border = eBorderType.SingleLine;
            this.bottomPanel.Style.BorderColor.ColorSchemePart = eColorSchemePart.BarDockedBorder;
            this.bottomPanel.Style.BorderSide = FastReport.DevComponents.DotNetBar.eBorderSide.Top;
            this.bottomPanel.Style.ForeColor.ColorSchemePart = eColorSchemePart.PanelText;
            this.bottomPanel.Style.GradientAngle = 90;
            this.bottomPanel.TabIndex = 0;
            this.footerLabel.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.footerLabel.BackgroundStyle.Class = "";
            this.footerLabel.BackgroundStyle.CornerType = eCornerType.Square;
            this.footerLabel.Location = new Point(0x21, 0x31);
            this.footerLabel.Name = "footerLabel";
            this.footerLabel.Size = new Size(0x1d3, 15);
            this.footerLabel.TabIndex = 2;
            this.footerLabel.Text = "Footer Label with text-markup support";
            this.footerImage.Location = new Point(8, 0x30);
            this.footerImage.Name = "footerImage";
            this.footerImage.Size = new Size(0x10, 0x10);
            this.footerImage.TabIndex = 8;
            this.footerImage.TabStop = false;
            this.taskCheckBox.AutoSize = true;
            this.taskCheckBox.BackgroundStyle.Class = "";
            this.taskCheckBox.BackgroundStyle.CornerType = eCornerType.Square;
            this.taskCheckBox.Location = new Point(3, 10);
            this.taskCheckBox.Name = "taskCheckBox";
            this.taskCheckBox.Size = new Size(0x4b, 15);
            this.taskCheckBox.Style = eDotNetBarStyle.StyleManagerControlled;
            this.taskCheckBox.TabIndex = 10;
            this.taskCheckBox.Text = "Check-box";
            this.footerPanel.CanvasColor = SystemColors.Control;
            this.footerPanel.ColorSchemeStyle = eDotNetBarStyle.StyleManagerControlled;
            this.footerPanel.Dock = DockStyle.Bottom;
            this.footerPanel.Location = new Point(3, 40);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new Size(500, 30);
            this.footerPanel.Style.Alignment = StringAlignment.Center;
            this.footerPanel.Style.Border = eBorderType.Raised;
            this.footerPanel.Style.BorderColor.ColorSchemePart = eColorSchemePart.BarDockedBorder;
            this.footerPanel.Style.BorderSide = FastReport.DevComponents.DotNetBar.eBorderSide.Top;
            this.footerPanel.Style.ForeColor.ColorSchemePart = eColorSchemePart.PanelText;
            this.footerPanel.Style.GradientAngle = 90;
            this.footerPanel.TabIndex = 10;
            this.flowLayoutPanel1.Controls.Add(this.buttonClose);
            this.flowLayoutPanel1.Controls.Add(this.buttonCancel);
            this.flowLayoutPanel1.Controls.Add(this.buttonOk);
            this.flowLayoutPanel1.Controls.Add(this.buttonRetry);
            this.flowLayoutPanel1.Controls.Add(this.buttonNo);
            this.flowLayoutPanel1.Controls.Add(this.buttonYes);
            this.flowLayoutPanel1.Dock = DockStyle.Top;
            this.flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new Point(3, 3);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new Size(500, 0x23);
            this.flowLayoutPanel1.TabIndex = 0;
            this.flowLayoutPanel1.WrapContents = false;
            this.buttonClose.AccessibleRole = AccessibleRole.PushButton;
            this.buttonClose.ColorTable = eButtonColor.OrangeWithBackground;
            this.buttonClose.Location = new Point(0x1b4, 5);
            this.buttonClose.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new Size(0x3d, 0x18);
            this.buttonClose.MinimumSize = new Size(0x3d, 0x18);
            this.buttonClose.AutoSize = true;
            this.buttonClose.Style = eDotNetBarStyle.StyleManagerControlled;
            this.buttonClose.TabIndex = 5;
            this.buttonClose.Text = "&Close";
            this.buttonClose.Click += new EventHandler(this.buttonClose_Click);
            this.buttonRetry.AccessibleRole = AccessibleRole.PushButton;
            this.buttonRetry.ColorTable = eButtonColor.OrangeWithBackground;
            this.buttonRetry.Location = new Point(0x171, 5);
            this.buttonRetry.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.buttonRetry.Name = "buttonRetry";
            this.buttonRetry.Size = new Size(0x3d, 0x18);
            this.buttonRetry.MinimumSize = new Size(0x3d, 0x18);
            this.buttonRetry.AutoSize = true;
            this.buttonRetry.Style = eDotNetBarStyle.StyleManagerControlled;
            this.buttonRetry.TabIndex = 4;
            this.buttonRetry.Text = "&Retry";
            this.buttonRetry.Click += new EventHandler(this.buttonRetry_Click);
            this.buttonCancel.AccessibleRole = AccessibleRole.PushButton;
            this.buttonCancel.ColorTable = eButtonColor.OrangeWithBackground;
            this.buttonCancel.Location = new Point(0x12e, 5);
            this.buttonCancel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new Size(0x3d, 0x18);
            this.buttonCancel.MinimumSize = new Size(0x3d, 0x18);
            this.buttonCancel.AutoSize = true;
            this.buttonCancel.Style = eDotNetBarStyle.StyleManagerControlled;
            this.buttonCancel.TabIndex = 3;
            this.buttonCancel.Text = "&Cancel";
            this.buttonCancel.Click += new EventHandler(this.buttonCancel_Click);
            this.buttonOk.AccessibleRole = AccessibleRole.PushButton;
            this.buttonOk.ColorTable = eButtonColor.OrangeWithBackground;
            this.buttonOk.Location = new Point(0xeb, 5);
            this.buttonOk.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new Size(0x3d, 0x18);
            this.buttonOk.MinimumSize = new Size(0x3d, 0x18);
            this.buttonOk.AutoSize = true;
            this.buttonOk.Style = eDotNetBarStyle.StyleManagerControlled;
            this.buttonOk.TabIndex = 2;
            this.buttonOk.Text = "&OK";
            this.buttonOk.Click += new EventHandler(this.buttonOk_Click);
            this.buttonNo.AccessibleRole = AccessibleRole.PushButton;
            this.buttonNo.ColorTable = eButtonColor.OrangeWithBackground;
            this.buttonNo.Location = new Point(0xa8, 5);
            this.buttonNo.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.buttonNo.Name = "buttonNo";
            this.buttonNo.Size = new Size(0x3d, 0x18);
            this.buttonNo.MinimumSize = new Size(0x3d, 0x18);
            this.buttonNo.AutoSize = true;
            this.buttonNo.Style = eDotNetBarStyle.StyleManagerControlled;
            this.buttonNo.TabIndex = 1;
            this.buttonNo.Text = "&No";
            this.buttonNo.Click += new EventHandler(this.buttonNo_Click);
            this.buttonYes.AccessibleRole = AccessibleRole.PushButton;
            this.buttonYes.ColorTable = eButtonColor.OrangeWithBackground;
            this.buttonYes.Location = new Point(0x65, 5);
            this.buttonYes.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.buttonYes.Name = "buttonYes";
            this.buttonYes.Size = new Size(0x3d, 0x18);
            this.buttonYes.MinimumSize = new Size(0x3d, 0x18);
            this.buttonYes.AutoSize = true;
            this.buttonYes.Style = eDotNetBarStyle.StyleManagerControlled;
            this.buttonYes.TabIndex = 0;
            this.buttonYes.Text = "&Yes";
            this.buttonYes.Click += new EventHandler(this.buttonYes_Click);
            this.BackColor = Color.White;
            base.ClientSize = new Size(0x1fa, 310);
            base.Controls.Add(this.bottomPanel);
            base.Controls.Add(this.buttonsPanel);
            base.Controls.Add(this.contentLabel);
            base.Controls.Add(this.headerLabel);
            base.Controls.Add(this.headerImage);
            this.DoubleBuffered = true;
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "TaskDialogForm";
            this.Text = "DotNetBar Task Dialog";
            base.Load += new EventHandler(this.TaskDialogForm_Load);
            ((ISupportInitialize) this.headerImage).EndInit();
            this.bottomPanel.ResumeLayout(false);
            this.bottomPanel.PerformLayout();
            ((ISupportInitialize) this.footerImage).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        private void LocalizeText()
        {
            this.buttonCancel.Text = LocalizationManager.GetLocalizedString(LocalizationKeys.MessageBoxCancelButton, this.buttonCancel.Text);
            this.buttonClose.Text = LocalizationManager.GetLocalizedString(LocalizationKeys.MessageBoxCloseButton, this.buttonClose.Text);
            this.buttonNo.Text = LocalizationManager.GetLocalizedString(LocalizationKeys.MessageBoxNoButton, this.buttonNo.Text);
            this.buttonOk.Text = LocalizationManager.GetLocalizedString(LocalizationKeys.MessageBoxOkButton, this.buttonOk.Text);
            this.buttonRetry.Text = LocalizationManager.GetLocalizedString(LocalizationKeys.MessageBoxRetryButton, this.buttonRetry.Text);
            this.buttonYes.Text = LocalizationManager.GetLocalizedString(LocalizationKeys.MessageBoxYesButton, this.buttonYes.Text);
        }

        private void MarkupLinkClick(object sender, MarkupLinkClickEventArgs e)
        {
            TaskDialog.InvokeMarkupLinkClick(sender, e);
        }

        protected override void OnShown(EventArgs e)
        {
            if ((this._DefaultButton == eTaskDialogButton.Cancel) && this.buttonCancel.Visible)
            {
                this.buttonCancel.Focus();
            }
            else if ((this._DefaultButton == eTaskDialogButton.Close) && this.buttonClose.Visible)
            {
                this.buttonClose.Focus();
            }
            else if ((this._DefaultButton == eTaskDialogButton.No) && this.buttonNo.Visible)
            {
                this.buttonNo.Focus();
            }
            else if ((this._DefaultButton == eTaskDialogButton.Ok) && this.buttonOk.Visible)
            {
                this.buttonOk.Focus();
            }
            else if ((this._DefaultButton == eTaskDialogButton.Retry) && this.buttonRetry.Visible)
            {
                this.buttonRetry.Focus();
            }
            else if ((this._DefaultButton == eTaskDialogButton.Yes) && this.buttonYes.Visible)
            {
                this.buttonYes.Focus();
            }
            base.OnShown(e);
        }

        public eTaskDialogResult ShowTaskDialog(IWin32Window owner, TaskDialogInfo dialogInfo)
        {
            base.StartPosition = (owner == null) ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
            this.UpdateDialogColor(dialogInfo);
            int num = 20;
            int num2 = 0;
            int num3 = 0x20;
            this.Text = dialogInfo.Title;
            this.headerLabel.Text = dialogInfo.Header;
            this.contentLabel.Text = dialogInfo.Text;
            this._DefaultButton = dialogInfo.DefaultButton;
            if (dialogInfo.TaskDialogIcon != eTaskDialogIcon.None)
            {
                this.headerImage.Image = TaskDialog.GetImage(dialogInfo.TaskDialogIcon);
            }
            else
            {
                int num4 = base.Width - this.headerLabel.Right;
                this.headerLabel.Left = this.headerImage.Left;
                this.headerLabel.Width = (base.Width - num4) - this.headerLabel.Left;
                num4 = base.Width - this.contentLabel.Right;
                this.contentLabel.Left = this.headerImage.Left;
                this.contentLabel.Width = (base.Width - num4) - this.contentLabel.Left;
                num4 = base.Width - this.buttonsPanel.Right;
                this.buttonsPanel.Left = this.headerImage.Left;
                this.buttonsPanel.Width = (base.Width - num4) - this.buttonsPanel.Left;
                this.headerImage.Visible = false;
            }
            if (dialogInfo.CheckBoxCommand == null)
            {
                this.taskCheckBox.Visible = false;
            }
            else
            {
                this.taskCheckBox.Command = dialogInfo.CheckBoxCommand;
                num += this.taskCheckBox.Width + 12;
            }
            if (string.IsNullOrEmpty(dialogInfo.FooterText))
            {
                this.footerLabel.Visible = false;
            }
            else
            {
                this.footerLabel.Text = dialogInfo.FooterText;
                num2 += this.footerLabel.Width + 12;
            }
            if (dialogInfo.FooterImage != null)
            {
                this.footerImage.Image = dialogInfo.FooterImage;
                num2 += this.footerImage.Width;
            }
            else
            {
                this.footerImage.Visible = false;
                this.footerLabel.Left = this.footerImage.Left;
            }
            if ((dialogInfo.RadioButtons != null) && (dialogInfo.RadioButtons.Length > 0))
            {
                foreach (FastReport.DevComponents.DotNetBar.Command command in dialogInfo.RadioButtons)
                {
                    CheckBoxItem item = new CheckBoxItem {
                        CheckBoxStyle = eCheckBoxStyle.RadioButton,
                        Command = command
                    };
                    this.buttonsPanel.Items.Add(item);
                }
            }
            if ((dialogInfo.Buttons != null) && (dialogInfo.Buttons.Length > 0))
            {
                foreach (FastReport.DevComponents.DotNetBar.Command command2 in dialogInfo.Buttons)
                {
                    ButtonItem item = new ButtonItem();
                    if (command2.Image != null)
                    {
                        item.ButtonStyle = eButtonStyle.ImageAndText;
                        item.ImagePosition = eImagePosition.Left;
                    }
                    item.Command = command2;
                    this.buttonsPanel.Items.Add(item);
                    ButtonItemLayout.LayoutButton(item);
                    num2 = Math.Max(num2, item.WidthInternal + (this.buttonsPanel.Left * 2));
                }
            }
            if ((dialogInfo.DialogButtons & eTaskDialogButton.Ok) == 0)
            {
                this.buttonOk.Visible = false;
            }
            else
            {
                num += this.buttonOk.Width + 3;
                if (dialogInfo.DefaultButton == eTaskDialogButton.Ok)
                {
                    base.AcceptButton = this.buttonOk;
                }
            }
            if ((dialogInfo.DialogButtons & eTaskDialogButton.Cancel) == 0)
            {
                this.buttonCancel.Visible = false;
            }
            else
            {
                num += this.buttonCancel.Width + 3;
                base.CancelButton = this.buttonCancel;
                if (dialogInfo.DefaultButton == eTaskDialogButton.Cancel)
                {
                    base.AcceptButton = this.buttonCancel;
                }
            }
            if ((dialogInfo.DialogButtons & eTaskDialogButton.Yes) == 0)
            {
                this.buttonYes.Visible = false;
            }
            else
            {
                num += this.buttonYes.Width + 3;
                if (dialogInfo.DefaultButton == eTaskDialogButton.Yes)
                {
                    base.AcceptButton = this.buttonYes;
                }
            }
            if ((dialogInfo.DialogButtons & eTaskDialogButton.No) == 0)
            {
                this.buttonNo.Visible = false;
            }
            else
            {
                num += this.buttonNo.Width + 3;
                base.CancelButton ??= this.buttonNo;
                if (dialogInfo.DefaultButton == eTaskDialogButton.No)
                {
                    base.AcceptButton = this.buttonNo;
                }
            }
            if ((dialogInfo.DialogButtons & eTaskDialogButton.Close) == 0)
            {
                this.buttonClose.Visible = false;
            }
            else
            {
                num += this.buttonClose.Width + 3;
                if (base.CancelButton == null)
                {
                    base.CancelButton = this.buttonClose;
                }
                else if (dialogInfo.DefaultButton == eTaskDialogButton.Close)
                {
                    base.AcceptButton = this.buttonClose;
                }
            }
            if ((dialogInfo.DialogButtons & eTaskDialogButton.Retry) == 0)
            {
                this.buttonRetry.Visible = false;
            }
            else
            {
                num += this.buttonRetry.Width + 3;
                if (dialogInfo.DefaultButton == eTaskDialogButton.Retry)
                {
                    base.AcceptButton = this.buttonRetry;
                }
            }
            if (dialogInfo.DialogButtons == eTaskDialogButton.Ok)
            {
                base.CancelButton = this.buttonOk;
            }
            if (!string.IsNullOrEmpty(dialogInfo.FooterText) || (dialogInfo.FooterImage != null))
            {
                num3 += this.footerImage.Height;
            }
            else
            {
                this.footerPanel.Visible = false;
                this.bottomPanel.Height = this.flowLayoutPanel1.Height + 4;
            }
            base.Width = Math.Max(MinimumWidth, Math.Max(num2, num));
            using (this.headerLabel.CreateGraphics())
            {
            }
            this.headerLabel.MaximumSize = new Size(this.headerLabel.Width, 0x3e8);
            this.headerLabel.Height = this.headerLabel.GetPreferredSize(Size.Empty).Height;
            num3 += this.headerLabel.Height + 3;
            float dpiY = 96f;
            using (Graphics graphics2 = this.contentLabel.CreateGraphics())
            {
                dpiY = graphics2.DpiY;
            }
            this.contentLabel.Top = this.headerLabel.Bounds.Bottom + 3;
            this.contentLabel.MaximumSize = new Size(this.contentLabel.Width, 0x3e8);
            this.contentLabel.Height = (int) (this.contentLabel.GetPreferredSize(Size.Empty).Height * ((dpiY >= 120f) ? 1.05 : 1.0));
            num3 += this.contentLabel.Height + 3;
            if (this.contentLabel.IsUsingTextMarkup)
            {
                num3 += 8;
            }
            this.buttonsPanel.Top = this.contentLabel.Bottom + 3;
            if (this.buttonsPanel.Items.Count == 0)
            {
                this.buttonsPanel.Visible = false;
            }
            else
            {
                using (this.buttonsPanel.CreateGraphics())
                {
                }
                this.buttonsPanel.Height = this.buttonsPanel.GetAutoSizeHeight() + 2;
                num3 += this.buttonsPanel.Height + 6;
                if (string.IsNullOrEmpty(dialogInfo.FooterText) && (dialogInfo.FooterImage == null))
                {
                    num3 += 8;
                }
            }
            num3 += this.bottomPanel.Height;
            base.Height = Math.Max(MinimumHeight, num3);
            if (dialogInfo.TaskDialogIcon == eTaskDialogIcon.Help)
            {
                SystemSounds.Question.Play();
            }
            else if (dialogInfo.TaskDialogIcon == eTaskDialogIcon.Information)
            {
                SystemSounds.Asterisk.Play();
            }
            else
            {
                SystemSounds.Exclamation.Play();
            }
            this.LocalizeText();
            base.ShowDialog(owner);
            return this._Result;
        }

        private void TaskDialogForm_Load(object sender, EventArgs e)
        {
        }

        private void UpdateDialogColor(TaskDialogInfo dialogInfo)
        {
            eTaskDialogBackgroundColor dialogColor = dialogInfo.DialogColor;
            if (StyleManager.IsMetro(StyleManager.Style))
            {
                dialogColor = eTaskDialogBackgroundColor.Default;
            }
            if (dialogColor == eTaskDialogBackgroundColor.Aqua)
            {
                this.bottomPanel.Style.BackColor1.Color = ColorScheme.GetColor(0xdbeef3);
                this.headerLabel.ForeColor = ColorScheme.GetColor(0x205867);
                this.contentLabel.ForeColor = ColorScheme.GetColor(0x205867);
            }
            else if (dialogColor == eTaskDialogBackgroundColor.Blue)
            {
                this.bottomPanel.Style.BackColor1.Color = ColorScheme.GetColor(0xdbe5f1);
                this.headerLabel.ForeColor = ColorScheme.GetColor(0x244061);
                this.contentLabel.ForeColor = ColorScheme.GetColor(0x244061);
            }
            else if (dialogColor == eTaskDialogBackgroundColor.DarkBlue)
            {
                this.bottomPanel.Style.BackColor1.Color = ColorScheme.GetColor(0xc6d9f0);
                this.headerLabel.ForeColor = ColorScheme.GetColor(0xf243e);
                this.contentLabel.ForeColor = ColorScheme.GetColor(0xf243e);
            }
            else if (dialogColor == eTaskDialogBackgroundColor.OliveGreen)
            {
                this.bottomPanel.Style.BackColor1.Color = ColorScheme.GetColor(0xebf1dd);
                this.headerLabel.ForeColor = ColorScheme.GetColor(0x4f6128);
                this.contentLabel.ForeColor = ColorScheme.GetColor(0x4f6128);
            }
            else if (dialogColor == eTaskDialogBackgroundColor.Orange)
            {
                this.bottomPanel.Style.BackColor1.Color = ColorScheme.GetColor(0xfdeada);
                this.headerLabel.ForeColor = ColorScheme.GetColor(0x974806);
                this.contentLabel.ForeColor = ColorScheme.GetColor(0x974806);
            }
            else if (dialogColor == eTaskDialogBackgroundColor.Purple)
            {
                this.bottomPanel.Style.BackColor1.Color = ColorScheme.GetColor(0xe5e0ec);
                this.headerLabel.ForeColor = ColorScheme.GetColor(0x3f3151);
                this.contentLabel.ForeColor = ColorScheme.GetColor(0x3f3151);
            }
            else if (dialogColor == eTaskDialogBackgroundColor.Red)
            {
                this.bottomPanel.Style.BackColor1.Color = ColorScheme.GetColor(0xf2dcdb);
                this.headerLabel.ForeColor = ColorScheme.GetColor(0x632423);
                this.contentLabel.ForeColor = ColorScheme.GetColor(0x632423);
            }
            else if (dialogColor == eTaskDialogBackgroundColor.Silver)
            {
                this.bottomPanel.Style.BackColor1.Color = ColorScheme.GetColor(0xf2f2f2);
                this.headerLabel.ForeColor = ColorScheme.GetColor(0xc0c0c);
                this.contentLabel.ForeColor = ColorScheme.GetColor(0xc0c0c);
            }
            else if (dialogColor == eTaskDialogBackgroundColor.Tan)
            {
                this.bottomPanel.Style.BackColor1.Color = ColorScheme.GetColor(0xddd9c3);
                this.headerLabel.ForeColor = ColorScheme.GetColor(0x1d1b10);
                this.contentLabel.ForeColor = ColorScheme.GetColor(0x1d1b10);
            }
            if (dialogColor != eTaskDialogBackgroundColor.Default)
            {
                this.bottomPanel.Style.BorderColor.Color = this.headerLabel.ForeColor;
            }
            if (StyleManager.IsMetro(StyleManager.Style))
            {
                this.BackColor = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Form.BackColor;
            }
        }

        [DefaultValue(0)]
        public eTaskDialogBackgroundColor TaskBackgroundColor
        {
            get => 
                this._TaskBackgroundColor;
            set => 
                this._TaskBackgroundColor = value;
        }

        public eTaskDialogResult Result =>
            this._Result;

        public bool AntiAlias
        {
            get => 
                this._AntiAlias;
            set
            {
                this._AntiAlias = value;
                this.headerLabel.AntiAlias = value;
                this.contentLabel.AntiAlias = value;
                this.buttonsPanel.AntiAlias = value;
                this.buttonOk.AntiAlias = value;
                this.buttonCancel.AntiAlias = value;
                this.buttonYes.AntiAlias = value;
                this.buttonNo.AntiAlias = value;
                this.buttonRetry.AntiAlias = value;
                this.footerLabel.AntiAlias = value;
                this.taskCheckBox.AntiAlias = value;
            }
        }
    }
}

