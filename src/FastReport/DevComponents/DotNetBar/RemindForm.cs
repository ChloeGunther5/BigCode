namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    internal class RemindForm : Form
    {
        private Label label1;
        private Label label2;
        private Button button1;
        private Button button2;
        private Timer timer1;
        private Label label3;
        private Label label4;
        private GroupBox groupBox1;
        private Label label5;
        private Label label6;
        private LinkLabel linkOrder;
        private Label label7;
        private LinkLabel linkEmail;
        private LinkLabel linkHome;
        private IContainer components;
        private static DateTime _LastShown;

        static RemindForm();
        public RemindForm();
        private void button1_Click(object sender, EventArgs e);
        private void button2_Click(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        private void InitializeComponent();
        private void linkEmail_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e);
        private void linkHome_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e);
        private void linkOrder_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e);
        public void ShowDialog();
        private void timer1_Tick(object sender, EventArgs e);
    }
}

