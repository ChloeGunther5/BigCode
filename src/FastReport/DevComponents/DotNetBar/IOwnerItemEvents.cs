namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Windows.Forms;

    public interface IOwnerItemEvents
    {
        void InvokeCheckedChanged(ButtonItem item, EventArgs e);
        void InvokeContainerControlDeserialize(BaseItem item, ControlContainerSerializationEventArgs e);
        void InvokeContainerControlSerialize(BaseItem item, ControlContainerSerializationEventArgs e);
        void InvokeContainerLoadControl(BaseItem item, EventArgs e);
        void InvokeExpandedChange(BaseItem item, EventArgs e);
        void InvokeGotFocus(BaseItem item, EventArgs e);
        void InvokeItemAdded(BaseItem item, EventArgs e);
        void InvokeItemClick(BaseItem objItem);
        void InvokeItemDoubleClick(BaseItem objItem, MouseEventArgs e);
        void InvokeItemRemoved(BaseItem item, BaseItem parent);
        void InvokeItemTextChanged(BaseItem item, EventArgs e);
        void InvokeLostFocus(BaseItem item, EventArgs e);
        void InvokeMouseDown(BaseItem item, MouseEventArgs e);
        void InvokeMouseEnter(BaseItem item, EventArgs e);
        void InvokeMouseHover(BaseItem item, EventArgs e);
        void InvokeMouseLeave(BaseItem item, EventArgs e);
        void InvokeMouseMove(BaseItem item, MouseEventArgs e);
        void InvokeMouseUp(BaseItem item, MouseEventArgs e);
        void InvokeOptionGroupChanging(BaseItem item, OptionGroupChangingEventArgs e);
        void InvokeToolTipShowing(object item, EventArgs e);
    }
}

