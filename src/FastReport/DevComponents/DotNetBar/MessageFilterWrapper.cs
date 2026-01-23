namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Windows.Forms;

    internal class MessageFilterWrapper : IMessageFilter
    {
        public void PostFilterMessage(ref Message m)
        {
        }

        public bool PreFilterMessage(ref Message m)
        {
            int msg = m.Msg;
            if (msg > 0x100)
            {
                if (msg > 0x204)
                {
                    if (msg != 0x207)
                    {
                        return ((msg == 0x20a) && MessageHandler.OnMouseWheel(m.HWnd, m.WParam, m.LParam));
                    }
                }
                else
                {
                    switch (msg)
                    {
                        case 260:
                            return MessageHandler.OnSysKeyDown(m.HWnd, m.WParam, m.LParam);

                        case 0x105:
                            return MessageHandler.OnSysKeyUp(m.HWnd, m.WParam, m.LParam);

                        default:
                            switch (msg)
                            {
                                case 0x200:
                                    return MessageHandler.OnMouseMove(m.HWnd, m.WParam, m.LParam);

                                case 0x201:
                                case 0x204:
                                    break;

                                default:
                                    goto TR_0000;
                            }
                            break;
                    }
                }
            }
            else if (msg > 0xa4)
            {
                if (msg != 0xa7)
                {
                    return ((msg == 0x100) && MessageHandler.OnKeyDown(m.HWnd, m.WParam, m.LParam));
                }
            }
            else if ((msg != 0xa1) && (msg != 0xa4))
            {
                goto TR_0000;
            }
            return MessageHandler.OnMouseDown(m.HWnd, m.WParam, m.LParam);
        TR_0000:
            return false;
        }
    }
}

