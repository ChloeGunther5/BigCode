namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public class ButtonItemStaticColorTables
    {
        public static Office2007ButtonItemColorTable CreateBlueOrbColorTable() => 
            CreateBlueOrbColorTable(new ColorFactory());

        public static Office2007ButtonItemColorTable CreateBlueOrbColorTable(ColorFactory factory)
        {
            Office2007ButtonItemColorTable table = new Office2007ButtonItemColorTable {
                Name = Enum.GetName(typeof(eButtonColor), eButtonColor.BlueOrb),
                Default = new Office2007ButtonItemStateColorTable()
            };
            table.Default.OuterBorder.Start = factory.GetColor(0x5273af);
            table.Default.OuterBorder.End = factory.GetColor(0x8387f);
            table.Default.InnerBorder.Start = factory.GetColor(0xd6dfef);
            table.Default.InnerBorder.End = factory.GetColor(0xc0, 0x5699d4);
            table.Default.TopBackground.Start = factory.GetColor(0xb5bede);
            table.Default.TopBackground.End = factory.GetColor(0x3568b1);
            table.Default.BottomBackground.Start = factory.GetColor(0x1b5f);
            table.Default.BottomBackground.End = factory.GetColor(0x4bd6ff);
            table.Default.BottomBackgroundHighlight.Start = factory.GetColor(0x56daff);
            table.Default.BottomBackgroundHighlight.End = Color.Transparent;
            table.Default.Text = factory.GetColor(0xffffff);
            table.MouseOver = new Office2007ButtonItemStateColorTable();
            table.MouseOver.OuterBorder.Start = factory.GetColor(0x5185c8);
            table.MouseOver.OuterBorder.End = factory.GetColor(0x754d2);
            table.MouseOver.InnerBorder.Start = factory.GetColor(0xdbe7f7);
            table.MouseOver.InnerBorder.End = factory.GetColor(0x80, 0x6677ab);
            table.MouseOver.TopBackground.Start = factory.GetColor(0xb5caeb);
            table.MouseOver.TopBackground.End = factory.GetColor(0x448bd6);
            table.MouseOver.BottomBackground.Start = factory.GetColor(0x3b91);
            table.MouseOver.BottomBackground.End = factory.GetColor(0x68c5fb);
            table.MouseOver.BottomBackgroundHighlight.Start = factory.GetColor(0xbdffff);
            table.MouseOver.BottomBackgroundHighlight.End = Color.Transparent;
            table.MouseOver.Text = factory.GetColor(0xffffff);
            table.Pressed = new Office2007ButtonItemStateColorTable();
            table.Pressed.OuterBorder.Start = factory.GetColor(0x303949);
            table.Pressed.OuterBorder.End = factory.GetColor(0x22963);
            table.Pressed.InnerBorder.Start = factory.GetColor(0x9ca8bd);
            table.Pressed.InnerBorder.End = Color.Transparent;
            table.Pressed.TopBackground.Start = factory.GetColor(0x747c95);
            table.Pressed.TopBackground.End = factory.GetColor(0x324d7b);
            table.Pressed.BottomBackground.Start = factory.GetColor(0x3a70);
            table.Pressed.BottomBackground.End = factory.GetColor(0x599b);
            table.Pressed.BottomBackgroundHighlight.Start = factory.GetColor(0x61daff);
            table.Pressed.BottomBackgroundHighlight.End = Color.Transparent;
            table.Pressed.Text = factory.GetColor(0xffffff);
            table.Disabled = new Office2007ButtonItemStateColorTable();
            table.Disabled.OuterBorder.Start = factory.GetColor(0x8498a9);
            table.Disabled.OuterBorder.End = factory.GetColor(0x343947);
            table.Disabled.InnerBorder.Start = Color.Transparent;
            table.Disabled.InnerBorder.End = factory.GetColor(0xd7e4f3);
            table.Disabled.TopBackground.Start = factory.GetColor(0xf4f7fa);
            table.Disabled.TopBackground.End = factory.GetColor(0xc5d9e8);
            table.Disabled.BottomBackground.Start = factory.GetColor(0xaec2d8);
            table.Disabled.BottomBackground.End = factory.GetColor(0xbed2e8);
            table.Disabled.Text = factory.GetColor(0xdceaf2);
            table.Expanded = new Office2007ButtonItemStateColorTable();
            table.Expanded.OuterBorder.Start = factory.GetColor(0x5273af);
            table.Expanded.OuterBorder.End = factory.GetColor(0x8387f);
            table.Expanded.InnerBorder.Start = factory.GetColor(0xd6dfef);
            table.Expanded.InnerBorder.End = factory.GetColor(0xc0, 0x5699d4);
            table.Expanded.TopBackground.Start = factory.GetColor(0xb5bede);
            table.Expanded.TopBackground.End = factory.GetColor(0x3568b1);
            table.Expanded.BottomBackground.Start = factory.GetColor(0x1656);
            table.Expanded.BottomBackground.End = factory.GetColor(0x4bd6ff);
            table.Expanded.BottomBackgroundHighlight.Start = factory.GetColor(0x56daff);
            table.Expanded.BottomBackgroundHighlight.End = Color.Transparent;
            table.Expanded.Text = factory.GetColor(0xffffff);
            table.Checked = new Office2007ButtonItemStateColorTable();
            table.Checked.OuterBorder.Start = factory.GetColor(0x303949);
            table.Checked.OuterBorder.End = factory.GetColor(0x22963);
            table.Checked.InnerBorder.Start = factory.GetColor(0x9ca8bd);
            table.Checked.InnerBorder.End = Color.Transparent;
            table.Checked.TopBackground.Start = factory.GetColor(0xb5bede);
            table.Checked.TopBackground.End = factory.GetColor(0x3568b1);
            table.Checked.BottomBackground.Start = factory.GetColor(0x636);
            table.Checked.BottomBackground.End = factory.GetColor(0x599b);
            table.Checked.BottomBackgroundHighlight.Start = factory.GetColor(0x61daff);
            table.Checked.BottomBackgroundHighlight.End = Color.Transparent;
            table.Checked.Text = factory.GetColor(0xffffff);
            return table;
        }
    }
}

