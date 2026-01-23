namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Windows.Forms;

    internal class ContainerKeyboardNavigation
    {
        private static bool CanFocus(BaseItem objNew) => 
            (objNew != null) ? (objNew.Visible && (objNew.GetEnabled() && ((!(objNew is ListBoxItem) || !((ListBoxItem) objNew).IsSelected) && !(objNew is LabelItem)))) : false;

        internal static void ProcessKeyDown(BaseItem container, KeyEventArgs objArg)
        {
            if ((container.SubItems.Count != 0) && !objArg.Handled)
            {
                BaseItem item = container.ExpandedItem();
                if (item != null)
                {
                    item.InternalKeyDown(objArg);
                    if (objArg.Handled)
                    {
                        return;
                    }
                }
                eOrientation layoutOrientation = container.Orientation;
                if (container is ItemContainer)
                {
                    layoutOrientation = ((ItemContainer) container).LayoutOrientation;
                }
                if (((layoutOrientation != eOrientation.Horizontal) || ((objArg.KeyCode != Keys.Left) && ((objArg.KeyCode != Keys.Right) && ((container.HotSubItem != null) || ((objArg.KeyCode != Keys.Down) && (objArg.KeyCode != Keys.Up)))))) && ((layoutOrientation != eOrientation.Vertical) || ((objArg.KeyCode != Keys.Up) && ((objArg.KeyCode != Keys.Down) && ((container.HotSubItem != null) || ((objArg.KeyCode != Keys.Right) && (objArg.KeyCode != Keys.Left)))))))
                {
                    if (objArg.KeyCode != Keys.Escape)
                    {
                        BaseItem item4 = container.ExpandedItem();
                        if (item4 != null)
                        {
                            item4.InternalKeyDown(objArg);
                        }
                        else
                        {
                            int num5 = 0;
                            if (objArg.Shift)
                            {
                                try
                                {
                                    byte[] state = new byte[0x100];
                                    if (NativeFunctions.GetKeyboardState(state))
                                    {
                                        byte[] lpChar = new byte[2];
                                        if (NativeFunctions.ToAscii((uint) objArg.KeyValue, 0, state, lpChar, 0) != 0)
                                        {
                                            num5 = lpChar[0];
                                        }
                                    }
                                }
                                catch (Exception)
                                {
                                    num5 = 0;
                                }
                            }
                            num5 ??= ((int) NativeFunctions.MapVirtualKey((uint) objArg.KeyValue, 2));
                            if (container.HotSubItem != null)
                            {
                                container.HotSubItem.InternalKeyDown(objArg);
                            }
                        }
                    }
                    else if (item != null)
                    {
                        item.Expanded = false;
                        objArg.Handled = true;
                    }
                    else
                    {
                        Control containerControl = container.ContainerControl as Control;
                        if (containerControl is Bar)
                        {
                            Bar bar = containerControl as Bar;
                            if (bar.BarState == eBarState.Popup)
                            {
                                bar.ParentItem.Expanded = false;
                            }
                            else if (container.AutoExpand)
                            {
                                container.AutoExpand = false;
                            }
                            else if (bar.Focused || bar.MenuFocus)
                            {
                                bar.MenuFocus = false;
                                bar.ReleaseFocus();
                            }
                            objArg.Handled = true;
                        }
                        else if (containerControl is ItemControl)
                        {
                            ItemControl control3 = containerControl as ItemControl;
                            if (container.AutoExpand)
                            {
                                container.AutoExpand = false;
                            }
                            else if (control3.Focused || control3.MenuFocus)
                            {
                                control3.MenuFocus = false;
                                control3.ReleaseFocus();
                            }
                        }
                    }
                }
                else
                {
                    if (container.HotSubItem != null)
                    {
                        container.HotSubItem.InternalMouseLeave();
                        if (container.AutoExpand && container.HotSubItem.Expanded)
                        {
                            container.HotSubItem.Expanded = false;
                        }
                    }
                    if ((objArg.KeyCode == Keys.Left) || (objArg.KeyCode == Keys.Up))
                    {
                        int num = 0;
                        if (container.HotSubItem != null)
                        {
                            num = container.SubItems.IndexOf(container.HotSubItem) - 1;
                        }
                        if (num < 0)
                        {
                            num = container.SubItems.Count - 1;
                        }
                        BaseItem objNew = null;
                        bool flag = false;
                        while (true)
                        {
                            int num2 = num;
                            while (true)
                            {
                                if (num2 >= 0)
                                {
                                    objNew = container.SubItems[num2];
                                    if (!CanFocus(objNew))
                                    {
                                        num2--;
                                        continue;
                                    }
                                    num = num2;
                                }
                                if (CanFocus(container.SubItems[num]))
                                {
                                    flag = false;
                                }
                                else if (flag)
                                {
                                    flag = false;
                                }
                                else
                                {
                                    num = container.SubItems.Count - 1;
                                    flag = true;
                                }
                                if (!flag)
                                {
                                    container.HotSubItem = container.SubItems[num];
                                }
                                break;
                            }
                        }
                    }
                    else
                    {
                        int num3 = 0;
                        if (container.HotSubItem != null)
                        {
                            num3 = container.SubItems.IndexOf(container.HotSubItem) + 1;
                        }
                        while (true)
                        {
                            if ((num3 >= container.SubItems.Count) || CanFocus(container.SubItems[num3]))
                            {
                                if (num3 >= container.SubItems.Count)
                                {
                                    num3 = 0;
                                }
                                BaseItem objNew = null;
                                int num4 = num3;
                                while (true)
                                {
                                    if (num4 < container.SubItems.Count)
                                    {
                                        objNew = container.SubItems[num4];
                                        if (!CanFocus(objNew))
                                        {
                                            num4++;
                                            continue;
                                        }
                                        num3 = num4;
                                    }
                                    container.HotSubItem = container.SubItems[num3];
                                    break;
                                }
                                break;
                            }
                            num3++;
                        }
                    }
                    if (container.HotSubItem != null)
                    {
                        if (container.HotSubItem is ItemContainer)
                        {
                            ((ItemContainer) container.HotSubItem).SelectFirstItem();
                        }
                        else
                        {
                            container.HotSubItem.InternalMouseEnter();
                            container.HotSubItem.InternalMouseMove(new MouseEventArgs(MouseButtons.None, 0, container.HotSubItem.LeftInternal + 1, container.HotSubItem.TopInternal + 1, 0));
                            IScrollableItemControl containerControl = container.ContainerControl as IScrollableItemControl;
                            if (containerControl != null)
                            {
                                containerControl.KeyboardItemSelected(container.HotSubItem);
                            }
                        }
                    }
                    objArg.Handled = true;
                }
            }
        }
    }
}

