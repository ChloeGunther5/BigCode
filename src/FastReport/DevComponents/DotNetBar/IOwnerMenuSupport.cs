namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public interface IOwnerMenuSupport
    {
        void ClosePopups();
        void InvokePopupClose(PopupItem item, EventArgs e);
        void InvokePopupContainerLoad(PopupItem item, EventArgs e);
        void InvokePopupContainerUnload(PopupItem item, EventArgs e);
        void InvokePopupOpen(PopupItem item, PopupOpenEventArgs e);
        void InvokePopupShowing(PopupItem item, EventArgs e);
        void RegisterPopup(PopupItem objPopup);
        bool RelayMouseHover();
        void UnregisterPopup(PopupItem objPopup);

        bool PersonalizedAllVisible { get; set; }

        bool ShowFullMenusOnHover { get; set; }

        bool AlwaysShowFullMenus { get; set; }

        bool ShowPopupShadow { get; }

        eMenuDropShadow MenuDropShadow { get; set; }

        ePopupAnimation PopupAnimation { get; set; }

        bool AlphaBlendShadow { get; set; }
    }
}

