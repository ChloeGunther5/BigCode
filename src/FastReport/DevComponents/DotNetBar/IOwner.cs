namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Windows.Forms;

    public interface IOwner
    {
        void AddShortcutsFromItem(BaseItem objItem);
        void Customize();
        void DesignTimeContextMenu(BaseItem objItem);
        BaseItem GetExpandedItem();
        BaseItem GetFocusItem();
        BaseItem GetItem(string ItemName);
        ArrayList GetItems(string ItemName);
        ArrayList GetItems(string ItemName, System.Type itemType);
        ArrayList GetItems(string ItemName, System.Type itemType, bool useGlobalName);
        MdiClient GetMdiClient(Form MdiForm);
        void InvokeDefinitionLoaded(object sender, EventArgs e);
        void InvokeEndUserCustomize(object sender, EndUserCustomizeEventArgs e);
        void InvokeResetDefinition(BaseItem item, EventArgs e);
        void InvokeUserCustomize(object sender, EventArgs e);
        void OnApplicationActivate();
        void OnApplicationDeactivate();
        void OnParentPositionChanging();
        void RemoveShortcutsFromItem(BaseItem objItem);
        void SetExpandedItem(BaseItem objItem);
        void SetFocusItem(BaseItem objFocusItem);
        void StartItemDrag(BaseItem objItem);

        Form ParentForm { get; set; }

        ImageList Images { get; set; }

        ImageList ImagesMedium { get; set; }

        ImageList ImagesLarge { get; set; }

        BaseItem DragItem { get; }

        bool DragInProgress { get; }

        bool ShowToolTips { get; set; }

        bool ShowShortcutKeysInToolTips { get; set; }

        bool AlwaysDisplayKeyAccelerators { get; set; }

        Form ActiveMdiChild { get; }

        bool ShowResetButton { get; set; }

        bool DesignMode { get; }

        bool DisabledImagesGrayScale { get; set; }
    }
}

