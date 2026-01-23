namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class GradientColorTable
    {
        public BackgroundColorBlendCollection Colors;
        public eGradientType GradientType;
        public int LinearGradientAngle;

        public GradientColorTable()
        {
            this.Colors = new BackgroundColorBlendCollection();
            this.LinearGradientAngle = 90;
        }

        public GradientColorTable(Color color)
        {
            this.Colors = new BackgroundColorBlendCollection();
            this.LinearGradientAngle = 90;
            BackgroundColorBlendCollection.InitializeCollection(this.Colors, color);
        }

        public GradientColorTable(Color color1, Color color2) : this(color1, color2, 90)
        {
        }

        public GradientColorTable(int color1, int color2) : this(color1, color2, 90)
        {
        }

        public GradientColorTable(Color color1, Color color2, int linearGradientAngle)
        {
            this.Colors = new BackgroundColorBlendCollection();
            this.LinearGradientAngle = 90;
            BackgroundColorBlendCollection.InitializeCollection(this.Colors, color1, color2);
            this.LinearGradientAngle = linearGradientAngle;
        }

        public GradientColorTable(int color1, int color2, int linearGradientAngle)
        {
            this.Colors = new BackgroundColorBlendCollection();
            this.LinearGradientAngle = 90;
            BackgroundColorBlendCollection.InitializeCollection(this.Colors, color1, color2);
            this.LinearGradientAngle = linearGradientAngle;
        }

        public GradientColorTable Clone()
        {
            GradientColorTable table = new GradientColorTable();
            foreach (BackgroundColorBlend blend in this.Colors)
            {
                table.Colors.Add(new BackgroundColorBlend(blend.Color, blend.Position));
            }
            table.LinearGradientAngle = this.LinearGradientAngle;
            return table;
        }

        public bool IsEmpty =>
            this.Colors.Count == 0;
    }
}

