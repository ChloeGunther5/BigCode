namespace acdED3fxYHuU9FucY0h
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class hFErNEfsXwaGtIYovKH : Form
    {
        private IContainer MokIsZNGEmH;
        private Button FfLIs2O8oxF;
        private Button SfFIsI4cAMO;
        private Label SJxIsgk9ZpM;
        private PictureBox hgaIsV6fO0x;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public hFErNEfsXwaGtIYovKH(string  )
        {
            this.fuXITzp8JFY();
            MyRes res = new MyRes("Forms,LoadAutoSave");
            this.Text = res.Get("");
            this.SfFIsI4cAMO.Text = res.Get("Restore");
            this.FfLIs2O8oxF.Text = Res.Get("Buttons,Cancel");
            this.SJxIsgk9ZpM.Text = res.Get("Message") + (string.IsNullOrEmpty( ) ? "" : ("\n\n\"" +   + "\""));
            this.hgaIsV6fO0x.Image = ResourceLoader.GetBitmap("autosave.png");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.MokIsZNGEmH != null))
            {
                this.MokIsZNGEmH.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fuXITzp8JFY()
        {
            this.FfLIs2O8oxF = new Button();
            this.SfFIsI4cAMO = new Button();
            this.SJxIsgk9ZpM = new Label();
            this.hgaIsV6fO0x = new PictureBox();
            ((ISupportInitialize) this.hgaIsV6fO0x).BeginInit();
            base.SuspendLayout();
            this.FfLIs2O8oxF.DialogResult = DialogResult.Cancel;
            this.FfLIs2O8oxF.Location = new Point(0x222, 0x94);
            this.FfLIs2O8oxF.Name = "btnCancel";
            this.FfLIs2O8oxF.Size = new Size(0x4b, 0x17);
            this.FfLIs2O8oxF.TabIndex = 0;
            this.FfLIs2O8oxF.Text = "Cancel";
            this.FfLIs2O8oxF.UseVisualStyleBackColor = true;
            this.SfFIsI4cAMO.DialogResult = DialogResult.OK;
            this.SfFIsI4cAMO.Location = new Point(0x1a7, 0x94);
            this.SfFIsI4cAMO.Name = "btnRestore";
            this.SfFIsI4cAMO.Size = new Size(0x75, 0x17);
            this.SfFIsI4cAMO.TabIndex = 1;
            this.SfFIsI4cAMO.Text = "Restore";
            this.SfFIsI4cAMO.UseVisualStyleBackColor = true;
            this.SJxIsgk9ZpM.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.SJxIsgk9ZpM.Location = new Point(0xa7, 9);
            this.SJxIsgk9ZpM.Name = "lblMessage";
            this.SJxIsgk9ZpM.Size = new Size(0x1c6, 0x88);
            this.SJxIsgk9ZpM.TabIndex = 2;
            this.SJxIsgk9ZpM.Text = "Do you want to restore file?";
            this.SJxIsgk9ZpM.TextAlign = ContentAlignment.MiddleCenter;
            this.hgaIsV6fO0x.Location = new Point(0x21, 0x11);
            this.hgaIsV6fO0x.Name = "picture";
            this.hgaIsV6fO0x.Size = new Size(0x80, 0x80);
            this.hgaIsV6fO0x.TabIndex = 3;
            this.hgaIsV6fO0x.TabStop = false;
            base.AcceptButton = this.SfFIsI4cAMO;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.CancelButton = this.FfLIs2O8oxF;
            base.ClientSize = new Size(0x279, 0xb7);
            base.Controls.Add(this.hgaIsV6fO0x);
            base.Controls.Add(this.SJxIsgk9ZpM);
            base.Controls.Add(this.SfFIsI4cAMO);
            base.Controls.Add(this.FfLIs2O8oxF);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "LoadAutoSaveForm";
            base.ShowIcon = false;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "LoadAutoSaveForm";
            ((ISupportInitialize) this.hgaIsV6fO0x).EndInit();
            base.ResumeLayout(false);
        }
    }
}

