namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public class SystemCaptionItem : MDISystemItem
    {
        private bool m_MinimizeVisible;
        private bool m_RestoreMaximizeVisible;
        private bool m_CloseVisible;
        private bool m_HelpVisible;
        private bool m_GlassEnabled;
        private Size _CustomButtonSize;
        private bool _QueryIconOnPaint;
        private bool _ToolWindowButtons;

        public SystemCaptionItem();
        internal override SystemButton GetButton(int x, int y);
        internal override Size GetButtonSize();
        public override void Paint(ItemPaintArgs pa);
        public override void RecalcSize();
        public override void Refresh();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Size CustomButtonSize { get; set; }

        protected override bool ShowToolTips { get; }

        [Browsable(false), DefaultValue(true)]
        public bool MinimizeVisible { get; set; }

        [Browsable(false), DefaultValue(true)]
        public bool RestoreMaximizeVisible { get; set; }

        [DefaultValue(true), Browsable(false)]
        public bool CloseVisible { get; set; }

        [Browsable(false), DefaultValue(false)]
        public bool HelpVisible { get; set; }

        [Browsable(false)]
        public bool QueryIconOnPaint { get; set; }

        internal bool ToolWindowButtons { get; set; }
    }
}

