namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [DefaultEvent("Executed"), DesignTimeVisible(true), ToolboxBitmap(typeof(Command), "Command.ico"), ToolboxItem(true)]
    public class Command : Component, ICommand
    {
        private EventHandler Executed;
        private CancelEventHandler PreviewExecuted;
        private string _Text;
        private bool _TextSet;
        private bool _Checked;
        private bool _CheckedSet;
        private bool _IsSyncingCommand;
        private bool _Visible;
        private bool _VisibleSet;
        private System.Drawing.Image _Image;
        private bool _ImageSet;
        private System.Drawing.Image _ImageSmall;
        private bool _ImageSmallSet;
        private bool _Enabled;
        private bool _EnabledSet;
        private string _Name;

        public event EventHandler Executed;

        public event CancelEventHandler PreviewExecuted;

        public Command();
        public Command(IContainer container);
        public Command(EventHandler commandExecutedEventHandler);
        public Command(IContainer container, EventHandler commandExecutedEventHandler);
        public virtual void CommandSourceRegistered(ICommandSource source);
        public virtual void CommandSourceUnregistered(ICommandSource source);
        protected override void Dispose(bool disposing);
        public virtual void Execute();
        public virtual void Execute(ICommandSource commandSource);
        private bool GetDesignMode();
        protected virtual object GetPropertyValue(object item, string propertyName);
        private ArrayList GetSubscribers();
        private void InvokeRecalcLayout(Control control);
        private bool IsTextPropertyChanged(object item, string text);
        protected virtual void OnCheckedChanged();
        protected virtual void OnEnabledChanged();
        protected virtual void OnExecuted(ICommandSource commandSource, EventArgs e);
        protected virtual void OnImageChanged();
        protected virtual void OnImageSmallChanged();
        protected virtual void OnPreviewExecuted(ICommandSource commandSource, CancelEventArgs e);
        protected virtual void OnTextChanged();
        protected virtual void OnVisibleChanged();
        private void RecalcLayout(ArrayList list);
        public void ResetChecked();
        public void ResetEnabled();
        public void ResetImage();
        public void ResetImageSmall();
        public void ResetText();
        public void ResetVisible();
        protected virtual void SetCheckedProperty();
        protected virtual void SetCheckedProperty(object item, bool check);
        protected virtual void SetEnabledProperty();
        protected virtual void SetEnabledProperty(object item, bool enabled);
        protected virtual void SetImageProperty();
        protected virtual void SetImageProperty(object item, System.Drawing.Image image);
        protected virtual void SetImageSmallProperty();
        protected virtual void SetImageSmallProperty(object item, System.Drawing.Image image);
        protected virtual void SetPropertyValue(object item, string propertyName, object value);
        protected virtual void SetTextProperty();
        protected virtual void SetTextProperty(object item, string text);
        public void SetValue(string propertyName, object value);
        protected virtual void SetVisibleProperty();
        protected virtual void SetVisibleProperty(object item, bool visible);
        public bool ShouldSerializeChecked();
        public bool ShouldSerializeEnabled();
        public bool ShouldSerializeImage();
        public bool ShouldSerializeImageSmall();
        public bool ShouldSerializeText();
        public bool ShouldSerializeVisible();

        [Localizable(true), Description("Indicates Text that is assigned to all command sources that are using this command and have Text property."), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string Text { get; set; }

        [Description("Indicates value for the Checked property that is assigned to the command subscribers using this command and have Checked property.")]
        public bool Checked { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsSyncingCommand { get; private set; }

        [Description("Indicates value for the Visible property that is assigned to the command subscribers using this command and have Visible property.")]
        public bool Visible { get; set; }

        [Description("Indicates image that is assigned to the command subscribers using this command and have Image property."), Localizable(true)]
        public System.Drawing.Image Image { get; set; }

        [Description("Indicates small image that is assigned to the command subscribers using this command and have ImageSmall property."), Localizable(true)]
        public System.Drawing.Image ImageSmall { get; set; }

        [Description("Indicates value for Enabled property assigned to the command subscribers using this command and have Enabled property.")]
        public bool Enabled { get; set; }

        [Browsable(false), Category("Design"), Description("Indicates the name used to identify node.")]
        public string Name { get; set; }
    }
}

