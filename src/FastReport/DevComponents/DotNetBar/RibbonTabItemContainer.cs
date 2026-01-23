namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;

    internal class RibbonTabItemContainer : GenericItemContainer
    {
        protected override bool OnBeforeLayout()
        {
            if (this.Orientation != eOrientation.Horizontal)
            {
                return true;
            }
            ArrayList list = new ArrayList();
            int num = 0;
            int num2 = 0;
            int num3 = 0x18;
            int num4 = this.WidthInternal - (base.PaddingLeft + base.PaddingRight);
            foreach (BaseItem item in this.SubItems)
            {
                if (item.Visible)
                {
                    item.RecalcSize();
                    num += item.WidthInternal + base.ItemSpacing;
                    if (item is RibbonTabItem)
                    {
                        ((RibbonTabItem) item).ReducedSize = false;
                        list.Add(item);
                        num2 += item.WidthInternal + base.ItemSpacing;
                    }
                }
            }
            int num5 = num - num4;
            if ((num > num4) && (num2 > 0))
            {
                if (num5 >= (num2 - (((num3 * list.Count) + list.Count) - 1)))
                {
                    foreach (RibbonTabItem item2 in list)
                    {
                        item2.WidthInternal = num3;
                        item2.ReducedSize = true;
                    }
                }
                else
                {
                    float num6 = 1f - (((float) num5) / ((float) num2));
                    bool flag = false;
                    if (num6 <= 0.75)
                    {
                        flag = true;
                    }
                    for (int i = 0; i < list.Count; i++)
                    {
                        RibbonTabItem item3 = list[i] as RibbonTabItem;
                        item3.ReducedSize = flag;
                        if (i == (list.Count - 1))
                        {
                            item3.WidthInternal -= num5;
                        }
                        else
                        {
                            int num8 = (int) (item3.WidthInternal * num6);
                            if (num8 < num3)
                            {
                                num8 = num3;
                            }
                            num5 -= item3.WidthInternal - num8;
                            item3.WidthInternal = num8;
                        }
                    }
                }
            }
            return false;
        }

        protected override void OnStyleChanged()
        {
            eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
            if (effectiveStyle == eDotNetBarStyle.Windows7)
            {
                base.PaddingLeft = 0;
                base.PaddingRight = 0;
                base.PaddingTop = 0;
            }
            else if ((effectiveStyle != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(effectiveStyle))
            {
                base.PaddingLeft = 1;
                base.PaddingRight = 1;
                base.PaddingTop = 1;
            }
            else
            {
                base.PaddingLeft = 0;
                base.PaddingRight = 1;
                base.PaddingTop = 1;
            }
            base.OnStyleChanged();
        }
    }
}

