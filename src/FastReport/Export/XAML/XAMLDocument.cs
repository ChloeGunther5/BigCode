namespace FastReport.Export.XAML
{
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Xml;
    using UDVCqqf7l4GPQkmaFZk;

    public class XAMLDocument
    {
        private XmlAttribute Puh2hWlkRsN;
        private XmlElement tHe2hefUTDW;
        private XmlElement l422hbiFovp;
        private XmlElement Ylp2hw64mWi;
        private XmlElement Vys2hhcRgyn;
        private XmlDocument PmB2hFWhggS;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XAMLDocument()
        {
            this.PmB2hFWhggS = new XmlDocument();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XAMLDocument(string name, float Width, float Height)
        {
            this.PmB2hFWhggS = new XmlDocument();
            this.CreateWindow(name, Width, Height);
            this.cqr2hGFURMM();
            this.AddCanvas();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddCanvas()
        {
            this.Vys2hhcRgyn = this.PmB2hFWhggS.CreateElement("Canvas");
            this.tHe2hefUTDW.AppendChild(this.Vys2hhcRgyn);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddDiamond(float MarginLeft, float MarginTop, float Width, float Height, string Stroke, float StrokeThickness, string Fill)
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Polygon");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Style");
            this.Puh2hWlkRsN.Value = "{StaticResource rPl}";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            if ((MarginLeft != 0f) || (MarginTop != 0f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Margin");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) MarginLeft) + "," + this.hEe2h3ME3NA((double) MarginTop);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Width != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Width");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Width);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Height != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Height");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Height);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            float num = Width / 2f;
            float num2 = 0f;
            float num3 = Width;
            float num4 = Height / 2f;
            float num5 = Width / 2f;
            float num6 = Height;
            float num7 = 0f;
            float num8 = Height / 2f;
            string[] strArray = new string[] { this.hEe2h3ME3NA((double) num), ",", this.hEe2h3ME3NA((double) num2), ",", this.hEe2h3ME3NA((double) num3), ",", this.hEe2h3ME3NA((double) num4), ",", this.hEe2h3ME3NA((double) num5) };
            strArray[9] = ",";
            strArray[10] = this.hEe2h3ME3NA((double) num6);
            strArray[11] = ",";
            strArray[12] = this.hEe2h3ME3NA((double) num7);
            strArray[13] = ",";
            strArray[14] = this.hEe2h3ME3NA((double) num8);
            string str = string.Concat(strArray);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Points");
            this.Puh2hWlkRsN.Value = str;
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            if (Stroke != null)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Stroke");
                this.Puh2hWlkRsN.Value = Stroke;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((StrokeThickness != 0f) && (StrokeThickness != 1f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("StrokeThickness");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) StrokeThickness);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Fill != null)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Fill");
                this.Puh2hWlkRsN.Value = Fill;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            this.Vys2hhcRgyn.AppendChild(newChild);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddEllipse(float MarginLeft, float MarginTop, float Width, float Height, string Stroke, float StrokeThickness, string Fill)
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Ellipse");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Style");
            this.Puh2hWlkRsN.Value = "{StaticResource rEl}";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            if ((MarginLeft != 0f) || (MarginTop != 0f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Margin");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) (MarginLeft + StrokeThickness)) + "," + this.hEe2h3ME3NA((double) (MarginTop + StrokeThickness));
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Width != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Width");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Width);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Height != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Height");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Height);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((Stroke != null) && ((Stroke != "Black") && (Stroke != "#ff000000")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Stroke");
                this.Puh2hWlkRsN.Value = Stroke;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((StrokeThickness != 0f) && (StrokeThickness != 1f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("StrokeThickness");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) StrokeThickness);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Fill != null)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Fill");
                this.Puh2hWlkRsN.Value = Fill;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            this.Vys2hhcRgyn.AppendChild(newChild);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddGrid()
        {
            this.l422hbiFovp = this.PmB2hFWhggS.CreateElement("Grid");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("x", "Name", "http://schemas.microsoft.com/winfx/2006/xaml");
            this.Puh2hWlkRsN.Value = "LayoutRoot";
            this.l422hbiFovp.Attributes.Append(this.Puh2hWlkRsN);
            this.tHe2hefUTDW.AppendChild(this.l422hbiFovp);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddImage(string filename, float left, float top, float width, float height)
        {
            if (!string.IsNullOrEmpty(filename))
            {
                XmlElement newChild = this.PmB2hFWhggS.CreateElement("Image");
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Source");
                this.Puh2hWlkRsN.Value = filename;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
                if ((left != 0f) || (top != 0f))
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Margin");
                    this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) left) + "," + this.hEe2h3ME3NA((double) top);
                    newChild.Attributes.Append(this.Puh2hWlkRsN);
                }
                if (width != 0f)
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Width");
                    this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) width);
                    newChild.Attributes.Append(this.Puh2hWlkRsN);
                }
                if (height != 0f)
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Height");
                    this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) height);
                    newChild.Attributes.Append(this.Puh2hWlkRsN);
                }
                this.Vys2hhcRgyn.AppendChild(newChild);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddLine(float MarginLeft, float MarginTop, float X2, float Y2, string Stroke, float StrokeThickness, string Fill)
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Line");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Style");
            this.Puh2hWlkRsN.Value = "{StaticResource rLn}";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            if (MarginLeft != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("X1");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) MarginLeft);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (MarginTop != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Y1");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) MarginTop);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (X2 != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("X2");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) X2);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Y2 != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Y2");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Y2);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((Stroke != null) && ((Stroke != "Black") && (Stroke != "#ff000000")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Stroke");
                this.Puh2hWlkRsN.Value = Stroke;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((StrokeThickness != 0f) && (StrokeThickness != 1f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("StrokeThickness");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) StrokeThickness);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            this.Vys2hhcRgyn.AppendChild(newChild);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddLine(float MarginLeft, float MarginTop, float X2, float Y2, string Stroke, float StrokeThickness, string Fill, Dashes dash)
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Line");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Style");
            this.Puh2hWlkRsN.Value = "{StaticResource rLn}";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            if (MarginLeft != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("X1");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) MarginLeft);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (MarginTop != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Y1");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) MarginTop);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (X2 != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("X2");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) X2);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Y2 != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Y2");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Y2);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((Stroke != null) && ((Stroke != "Black") && (Stroke != "#ff000000")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Stroke");
                this.Puh2hWlkRsN.Value = Stroke;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((StrokeThickness != 0f) && (StrokeThickness != 1f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("StrokeThickness");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) StrokeThickness);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            string str = null;
            if (dash == Dashes.Dash)
            {
                str = "3";
            }
            if (dash == Dashes.Dot)
            {
                str = "1";
            }
            if (dash == Dashes.DashDot)
            {
                str = "1 3 1";
            }
            if (dash == Dashes.DashDotDot)
            {
                str = "1 1 3 1 1";
            }
            if (str != null)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("StrokeDashArray");
                this.Puh2hWlkRsN.Value = str;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            this.Vys2hhcRgyn.AppendChild(newChild);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRectangle(float MarginLeft, float MarginTop, float Width, float Height, string Stroke, float StrokeThickness, string Fill, bool Rounded)
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Rectangle");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Style");
            this.Puh2hWlkRsN.Value = "{StaticResource rRc}";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            if ((MarginLeft != 0f) || (MarginTop != 0f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Margin");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) (MarginLeft + StrokeThickness)) + "," + this.hEe2h3ME3NA((double) (MarginTop + StrokeThickness));
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Width != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Width");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Width);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Height != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Height");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Height);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((Stroke != null) && ((Stroke != "Black") && (Stroke != "#ff000000")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Stroke");
                this.Puh2hWlkRsN.Value = Stroke;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((StrokeThickness != 0f) && (StrokeThickness != 1f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("StrokeThickness");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) StrokeThickness);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Fill != null)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Fill");
                this.Puh2hWlkRsN.Value = Fill;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Rounded)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("RadiusX");
                this.Puh2hWlkRsN.Value = "10";
                newChild.Attributes.Append(this.Puh2hWlkRsN);
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("RadiusY");
                this.Puh2hWlkRsN.Value = "10";
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            this.Vys2hhcRgyn.AppendChild(newChild);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddResourceEllipse()
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Style");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("TargetType");
            this.Puh2hWlkRsN.Value = "Ellipse";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("x", "Key", "http://schemas.microsoft.com/winfx/2006/xaml");
            this.Puh2hWlkRsN.Value = "rEl";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Ylp2hw64mWi.AppendChild(newChild);
            XmlElement element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "Stroke";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "Black";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddResourceLine()
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Style");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("TargetType");
            this.Puh2hWlkRsN.Value = "Line";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("x", "Key", "http://schemas.microsoft.com/winfx/2006/xaml");
            this.Puh2hWlkRsN.Value = "rLn";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Ylp2hw64mWi.AppendChild(newChild);
            XmlElement element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "Stroke";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "Black";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddResourcePolygon()
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Style");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("TargetType");
            this.Puh2hWlkRsN.Value = "Polygon";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("x", "Key", "http://schemas.microsoft.com/winfx/2006/xaml");
            this.Puh2hWlkRsN.Value = "rPl";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Ylp2hw64mWi.AppendChild(newChild);
            XmlElement element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "Stroke";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "Black";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddResourceRectangle()
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Style");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("TargetType");
            this.Puh2hWlkRsN.Value = "Rectangle";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("x", "Key", "http://schemas.microsoft.com/winfx/2006/xaml");
            this.Puh2hWlkRsN.Value = "rRc";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Ylp2hw64mWi.AppendChild(newChild);
            XmlElement element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "Stroke";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "Black";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddResourceTextObject()
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Style");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("TargetType");
            this.Puh2hWlkRsN.Value = "TextBox";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("x", "Key", "http://schemas.microsoft.com/winfx/2006/xaml");
            this.Puh2hWlkRsN.Value = "rTxt";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Ylp2hw64mWi.AppendChild(newChild);
            XmlElement element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "Background";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "{x:Null}";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "BorderBrush";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "Black";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "BorderThickness";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "0";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "FontSize";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "10pt";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "FontFamily";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "Arial";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "Padding";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "2,0,2,0";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "TextWrapping";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "Wrap";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "IsHitTestVisible";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "false";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddResourceTextObjectAngle()
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Style");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("TargetType");
            this.Puh2hWlkRsN.Value = "UserControl";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("x", "Key", "http://schemas.microsoft.com/winfx/2006/xaml");
            this.Puh2hWlkRsN.Value = "rTxtE";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            this.Ylp2hw64mWi.AppendChild(newChild);
            XmlElement element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "BorderBrush";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "Black";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "FontSize";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "10pt";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "FontFamily";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "Arial";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "Padding";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "2,0,2,0";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
            element2 = this.PmB2hFWhggS.CreateElement("Setter");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Property");
            this.Puh2hWlkRsN.Value = "IsHitTestVisible";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Value");
            this.Puh2hWlkRsN.Value = "False";
            element2.Attributes.Append(this.Puh2hWlkRsN);
            newChild.AppendChild(element2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddTextObject(float MarginLeft, float MarginTop, float Width, float Height, string HorizontalAlignment, string VerticalAlignment, string BorderBrush, float BorderThickness, float LeftLine, float TopLine, float RightLine, float BottomLine, string LeftLineDashStile, string TopLineDashStile, string RightLineDashStile, string BottomLineDashStile, string colorLeftLine, string colorTopLine, string colorRightLine, string colorBottomLine, bool Shadow, string ShadowColor, float ShadowWidth, string Background, string BorderLines, string Text, float FontSize, string Foreground, string FontFamily, bool Bold, bool Italic, bool Underline, float PaddingLeft, float PaddingTop, float PaddingRight, float PaddingBottom, bool WordWrap, bool Glass, string colorTop)
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("TextBox");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Style");
            this.Puh2hWlkRsN.Value = "{StaticResource rTxt}";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            MarginLeft += BorderThickness;
            MarginTop += BorderThickness;
            if ((MarginLeft != 0f) || (MarginTop != 0f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Margin");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) MarginLeft) + "," + this.hEe2h3ME3NA((double) MarginTop);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            Width += BorderThickness;
            Height += BorderThickness;
            if (Width != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Width");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Width);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Height != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Height");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Height);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((HorizontalAlignment != "Left") && ((HorizontalAlignment != null) && ((HorizontalAlignment != "") && (HorizontalAlignment != "Justify"))))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("HorizontalAlignment");
                this.Puh2hWlkRsN.Value = HorizontalAlignment;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((VerticalAlignment != "Top") && ((VerticalAlignment != null) && (VerticalAlignment != "")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("VerticalAlignment");
                this.Puh2hWlkRsN.Value = VerticalAlignment;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            string[] strArray = BorderLines.Split(new char[] { ',', ' ' });
            string str = null;
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5 = false;
            bool flag6 = false;
            for (int i = 0; i < strArray.Length; i++)
            {
                if (strArray[i] == "All")
                {
                    flag = true;
                }
                if (strArray[i] == "None")
                {
                    flag2 = true;
                }
                if (strArray[i] == "Left")
                {
                    flag3 = true;
                }
                if (strArray[i] == "Right")
                {
                    flag4 = true;
                }
                if (strArray[i] == "Top")
                {
                    flag5 = true;
                }
                if (strArray[i] == "Bottom")
                {
                    flag6 = true;
                }
            }
            if (!flag2)
            {
                if (!flag3 && !flag)
                {
                    if (!flag3)
                    {
                        LeftLine = 0f;
                        str = "0";
                    }
                }
                else
                {
                    if ((LeftLineDashStile != "Solid") && (LeftLineDashStile != "Double"))
                    {
                        LeftLine = 0f;
                    }
                    else if (LeftLine == 0f)
                    {
                        LeftLine = 1f;
                    }
                    str = this.hEe2h3ME3NA((double) LeftLine);
                }
                if (!flag5 && !flag)
                {
                    if (!flag5)
                    {
                        TopLine = 0f;
                        str = str + ",0";
                    }
                }
                else
                {
                    if ((TopLineDashStile != "Solid") && (TopLineDashStile != "Double"))
                    {
                        TopLine = 0f;
                    }
                    else if (TopLine == 0f)
                    {
                        TopLine = 1f;
                    }
                    str = str + "," + this.hEe2h3ME3NA((double) TopLine);
                }
                if (!flag4 && !flag)
                {
                    if (!flag4)
                    {
                        RightLine = 0f;
                        str = str + ",0";
                    }
                }
                else
                {
                    if ((RightLineDashStile != "Solid") && (RightLineDashStile != "Double"))
                    {
                        RightLine = 0f;
                    }
                    else if (RightLine == 0f)
                    {
                        RightLine = 1f;
                    }
                    str = str + "," + this.hEe2h3ME3NA((double) RightLine);
                }
                if (!flag6 && !flag)
                {
                    if (!flag6)
                    {
                        BottomLine = 0f;
                        str = str + ",0";
                    }
                }
                else
                {
                    if ((BottomLineDashStile != "Solid") && (BottomLineDashStile != "Double"))
                    {
                        BottomLine = 0f;
                    }
                    else if (BottomLine == 0f)
                    {
                        BottomLine = 1f;
                    }
                    str = str + "," + this.hEe2h3ME3NA((double) BottomLine);
                }
            }
            if ((LeftLine == TopLine) && ((TopLine == RightLine) && ((RightLine == BottomLine) && (BottomLine == LeftLine))))
            {
                str = this.hEe2h3ME3NA((double) BottomLine);
            }
            if ((!flag2 && (flag3 || (flag5 || (flag4 || (flag6 || flag))))) && ((LeftLine != 0f) || ((TopLine != 0f) || ((RightLine != 0f) || (BottomLine != 0f)))))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("BorderThickness");
                this.Puh2hWlkRsN.Value = str;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (flag3 || flag)
            {
                if (LeftLineDashStile == "Dash")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft, MarginTop + Height, colorLeftLine, BorderThickness, colorLeftLine, Dashes.Dash);
                }
                if (LeftLineDashStile == "Dot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft, MarginTop + Height, colorLeftLine, BorderThickness, colorLeftLine, Dashes.Dot);
                }
                if (LeftLineDashStile == "DashDot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft, MarginTop + Height, colorLeftLine, BorderThickness, colorLeftLine, Dashes.DashDot);
                }
                if (LeftLineDashStile == "DashDotDot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft, MarginTop + Height, colorLeftLine, BorderThickness, colorLeftLine, Dashes.DashDotDot);
                }
                if (LeftLineDashStile == "Double")
                {
                    this.AddLine(MarginLeft + 4f, MarginTop + 4f, MarginLeft + 4f, (MarginTop + Height) + 4f, colorLeftLine, BorderThickness, colorLeftLine);
                }
            }
            if (flag5 || flag)
            {
                if (TopLineDashStile == "Dash")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft + Width, MarginTop, colorTopLine, BorderThickness, colorTopLine, Dashes.Dash);
                }
                if (TopLineDashStile == "Dot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft + Width, MarginTop, colorTopLine, BorderThickness, colorTopLine, Dashes.Dot);
                }
                if (TopLineDashStile == "DashDot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft + Width, MarginTop, colorTopLine, BorderThickness, colorTopLine, Dashes.DashDot);
                }
                if (TopLineDashStile == "DashDotDot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft + Width, MarginTop, colorTopLine, BorderThickness, colorTopLine, Dashes.DashDotDot);
                }
                if (TopLineDashStile == "Double")
                {
                    this.AddLine(MarginLeft, MarginTop, (MarginLeft + Width) + 4f, MarginTop + 4f, colorTopLine, BorderThickness, colorTopLine);
                }
            }
            if (flag4 || flag)
            {
                if (RightLineDashStile == "Dash")
                {
                    this.AddLine(MarginLeft + Width, MarginTop, MarginLeft + Width, MarginTop + Height, colorRightLine, BorderThickness, colorRightLine, Dashes.Dash);
                }
                if (RightLineDashStile == "Dot")
                {
                    this.AddLine(MarginLeft + Width, MarginTop, MarginLeft + Width, MarginTop + Height, colorRightLine, BorderThickness, colorRightLine, Dashes.Dot);
                }
                if (RightLineDashStile == "DashDot")
                {
                    this.AddLine(MarginLeft + Width, MarginTop, MarginLeft + Width, MarginTop + Height, colorRightLine, BorderThickness, colorRightLine, Dashes.DashDot);
                }
                if (RightLineDashStile == "DashDotDot")
                {
                    this.AddLine(MarginLeft + Width, MarginTop, MarginLeft + Width, MarginTop + Height, colorRightLine, BorderThickness, colorRightLine, Dashes.DashDotDot);
                }
                if (RightLineDashStile == "Double")
                {
                    this.AddLine(MarginLeft + Width, MarginTop, MarginLeft + Width, MarginTop + Height, colorRightLine, BorderThickness, colorRightLine);
                }
            }
            if (flag6 || flag)
            {
                if (BottomLineDashStile == "Dash")
                {
                    this.AddLine(MarginLeft, MarginTop + Height, MarginLeft + Width, MarginTop + Height, colorBottomLine, BorderThickness, colorBottomLine, Dashes.Dash);
                }
                if (BottomLineDashStile == "Dot")
                {
                    this.AddLine(MarginLeft, MarginTop + Height, MarginLeft + Width, MarginTop + Height, colorBottomLine, BorderThickness, colorBottomLine, Dashes.Dot);
                }
                if (BottomLineDashStile == "DashDot")
                {
                    this.AddLine(MarginLeft, MarginTop + Height, MarginLeft + Width, MarginTop + Height, colorBottomLine, BorderThickness, colorBottomLine, Dashes.DashDot);
                }
                if (BottomLineDashStile == "DashDotDot")
                {
                    this.AddLine(MarginLeft, MarginTop + Height, MarginLeft + Width, MarginTop + Height, colorBottomLine, BorderThickness, colorBottomLine, Dashes.DashDotDot);
                }
                if (BottomLineDashStile == "Double")
                {
                    this.AddLine(MarginLeft, MarginTop + Height, MarginLeft + Width, MarginTop + Height, colorBottomLine, BorderThickness, colorBottomLine);
                }
            }
            if (Shadow)
            {
                this.AddLine(MarginLeft + ShadowWidth, (MarginTop + Height) + (ShadowWidth / 2f), (MarginLeft + Width) + ShadowWidth, (MarginTop + Height) + (ShadowWidth / 2f), ShadowColor, ShadowWidth, ShadowColor);
                this.AddLine((MarginLeft + Width) + (ShadowWidth / 2f), MarginTop + ShadowWidth, (MarginLeft + Width) + (ShadowWidth / 2f), (MarginTop + Height) + ShadowWidth, ShadowColor, ShadowWidth, ShadowColor);
            }
            if (!flag2 && ((BorderBrush != "#ff000000") && ((BorderBrush != null) && (BorderBrush != "Black"))))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("BorderBrush");
                this.Puh2hWlkRsN.Value = BorderBrush;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (!Glass)
            {
                if (Background != null)
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Background");
                    this.Puh2hWlkRsN.Value = Background;
                    newChild.Attributes.Append(this.Puh2hWlkRsN);
                }
            }
            else
            {
                XmlElement element2 = this.PmB2hFWhggS.CreateElement("TextBox.Background");
                newChild.AppendChild(element2);
                XmlElement element3 = this.PmB2hFWhggS.CreateElement("LinearGradientBrush");
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("StartPoint");
                this.Puh2hWlkRsN.Value = "0,0";
                element3.Attributes.Append(this.Puh2hWlkRsN);
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("EndPoint");
                this.Puh2hWlkRsN.Value = "0,1";
                element3.Attributes.Append(this.Puh2hWlkRsN);
                element2.AppendChild(element3);
                XmlElement element4 = this.PmB2hFWhggS.CreateElement("GradientStop");
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Color");
                this.Puh2hWlkRsN.Value = colorTop;
                element4.Attributes.Append(this.Puh2hWlkRsN);
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Offset");
                this.Puh2hWlkRsN.Value = "0.5";
                element4.Attributes.Append(this.Puh2hWlkRsN);
                element3.AppendChild(element4);
                element4 = this.PmB2hFWhggS.CreateElement("GradientStop");
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Color");
                this.Puh2hWlkRsN.Value = Background;
                element4.Attributes.Append(this.Puh2hWlkRsN);
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Offset");
                this.Puh2hWlkRsN.Value = "0.5";
                element4.Attributes.Append(this.Puh2hWlkRsN);
                element3.AppendChild(element4);
            }
            if ((Text != null) && (Text != ""))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Text");
                this.Puh2hWlkRsN.Value = Text;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((FontSize != 0f) && (FontSize != 10f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("FontSize");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) FontSize) + "pt";
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((Foreground != null) && ((Foreground != "") && (Foreground != "#ff000000")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Foreground");
                this.Puh2hWlkRsN.Value = Foreground;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((HorizontalAlignment != "Left") && ((HorizontalAlignment != null) && ((HorizontalAlignment != "") && (HorizontalAlignment != "Justify"))))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("HorizontalContentAlignment");
                this.Puh2hWlkRsN.Value = HorizontalAlignment;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((VerticalAlignment != "Top") && ((VerticalAlignment != null) && (VerticalAlignment != "")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("VerticalContentAlignment");
                this.Puh2hWlkRsN.Value = VerticalAlignment;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((FontFamily != "Arial") && ((FontFamily != null) && (FontFamily != "")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("FontFamily");
                this.Puh2hWlkRsN.Value = FontFamily;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Bold)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("FontWeight");
                this.Puh2hWlkRsN.Value = "Bold";
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Italic)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("FontStyle");
                this.Puh2hWlkRsN.Value = "Italic";
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Underline)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("TextDecorations");
                this.Puh2hWlkRsN.Value = "Underline";
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((PaddingLeft != 2f) || ((PaddingTop != 0f) || ((PaddingRight != 2f) || (PaddingBottom != 0f))))
            {
                string str2;
                if ((PaddingLeft == 0f) && ((PaddingTop == 0f) && ((PaddingRight == 0f) && (PaddingBottom == 0f))))
                {
                    str2 = Convert.ToString(0);
                }
                else if ((PaddingLeft == PaddingTop) && ((PaddingLeft == PaddingRight) && ((PaddingLeft == PaddingBottom) && (PaddingLeft != 0f))))
                {
                    str2 = this.hEe2h3ME3NA((double) PaddingLeft);
                }
                else
                {
                    string[] strArray2 = new string[] { this.hEe2h3ME3NA((double) PaddingLeft), ",", this.hEe2h3ME3NA((double) PaddingTop), ",", this.hEe2h3ME3NA((double) PaddingRight), ",", this.hEe2h3ME3NA((double) PaddingBottom) };
                    str2 = string.Concat(strArray2);
                }
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Padding");
                this.Puh2hWlkRsN.Value = str2;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (!WordWrap)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("TextWrapping");
                this.Puh2hWlkRsN.Value = "NoWrap";
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            this.Vys2hhcRgyn.AppendChild(newChild);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddTextObject(float MarginLeft, float MarginTop, float Width, float Height, string HorizontalAlignment, string VerticalAlignment, string BorderBrush, float BorderThickness, float LeftLine, float TopLine, float RightLine, float BottomLine, string LeftLineDashStile, string TopLineDashStile, string RightLineDashStile, string BottomLineDashStile, string colorLeftLine, string colorTopLine, string colorRightLine, string colorBottomLine, bool Shadow, string ShadowColor, float ShadowWidth, string Background, string BorderLines, string Text, float FontSize, string Foreground, string FontFamily, bool Bold, bool Italic, bool Underline, float PaddingLeft, float PaddingTop, float PaddingRight, float PaddingBottom, bool WordWrap, float Angle, bool Glass, string colorTop)
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("UserControl");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Style");
            this.Puh2hWlkRsN.Value = "{StaticResource rTxtE}";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            if ((MarginLeft != 0f) || (MarginTop != 0f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Margin");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) MarginLeft) + "," + this.hEe2h3ME3NA((double) MarginTop);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Width != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Width");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Width);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Height != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Height");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Height);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((HorizontalAlignment != "Left") && ((HorizontalAlignment != null) && ((HorizontalAlignment != "") && (HorizontalAlignment != "Justify"))))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("HorizontalAlignment");
                this.Puh2hWlkRsN.Value = HorizontalAlignment;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((VerticalAlignment != "Top") && ((VerticalAlignment != null) && (VerticalAlignment != "")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("VerticalAlignment");
                this.Puh2hWlkRsN.Value = VerticalAlignment;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            string[] strArray = BorderLines.Split(new char[] { ',', ' ' });
            string str = null;
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5 = false;
            bool flag6 = false;
            for (int i = 0; i < strArray.Length; i++)
            {
                if (strArray[i] == "All")
                {
                    flag = true;
                }
                if (strArray[i] == "None")
                {
                    flag2 = true;
                }
                if (strArray[i] == "Left")
                {
                    flag3 = true;
                }
                if (strArray[i] == "Right")
                {
                    flag4 = true;
                }
                if (strArray[i] == "Top")
                {
                    flag5 = true;
                }
                if (strArray[i] == "Bottom")
                {
                    flag6 = true;
                }
            }
            if ((LeftLine == 0f) && ((TopLine == 0f) && ((RightLine == 0f) && (BottomLine == 0f))))
            {
                str = Convert.ToString(0);
            }
            else if ((LeftLine == TopLine) && ((LeftLine == RightLine) && ((LeftLine == BottomLine) && (LeftLine != 0f))))
            {
                str = this.hEe2h3ME3NA((double) LeftLine);
            }
            else if (!flag2)
            {
                if (!flag3 && !flag)
                {
                    if (!flag3)
                    {
                        LeftLine = 0f;
                        str = "0";
                    }
                }
                else
                {
                    if ((LeftLineDashStile != "Solid") && (LeftLineDashStile != "Double"))
                    {
                        LeftLine = 0f;
                    }
                    else if (LeftLine == 0f)
                    {
                        LeftLine = 1f;
                    }
                    str = this.hEe2h3ME3NA((double) LeftLine);
                }
                if (!flag5 && !flag)
                {
                    if (!flag5)
                    {
                        TopLine = 0f;
                        str = str + ",0";
                    }
                }
                else
                {
                    if ((TopLineDashStile != "Solid") && (TopLineDashStile != "Double"))
                    {
                        TopLine = 0f;
                    }
                    else if (TopLine == 0f)
                    {
                        TopLine = 1f;
                    }
                    str = str + "," + this.hEe2h3ME3NA((double) TopLine);
                }
                if (!flag4 && !flag)
                {
                    if (!flag4)
                    {
                        RightLine = 0f;
                        str = str + ",0";
                    }
                }
                else
                {
                    if ((RightLineDashStile != "Solid") && (RightLineDashStile != "Double"))
                    {
                        RightLine = 0f;
                    }
                    else if (RightLine == 0f)
                    {
                        RightLine = 1f;
                    }
                    str = str + "," + this.hEe2h3ME3NA((double) RightLine);
                }
                if (!flag6 && !flag)
                {
                    if (!flag6)
                    {
                        BottomLine = 0f;
                        str = str + ",0";
                    }
                }
                else
                {
                    if ((BottomLineDashStile != "Solid") && (BottomLineDashStile != "Double"))
                    {
                        BottomLine = 0f;
                    }
                    else if (BottomLine == 0f)
                    {
                        BottomLine = 1f;
                    }
                    str = str + "," + this.hEe2h3ME3NA((double) BottomLine);
                }
            }
            if ((LeftLine == 0f) && ((TopLine == 0f) && ((RightLine == 0f) && (BottomLine == 0f))))
            {
                str = "0";
            }
            if ((LeftLine == TopLine) && ((TopLine == RightLine) && ((RightLine == BottomLine) && (BottomLine == LeftLine))))
            {
                str = this.hEe2h3ME3NA((double) BottomLine);
            }
            if ((!flag2 && (flag3 || (flag5 || (flag4 || (flag6 || flag))))) && ((LeftLine != 0f) || ((TopLine != 0f) || ((RightLine != 0f) || (BottomLine != 0f)))))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("BorderThickness");
                this.Puh2hWlkRsN.Value = str;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (!flag2 && ((BorderBrush != null) && (BorderBrush != "Black")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("BorderBrush");
                this.Puh2hWlkRsN.Value = BorderBrush;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (flag3 || flag)
            {
                if (LeftLineDashStile == "Dash")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft, MarginTop + Height, colorLeftLine, BorderThickness, colorLeftLine, Dashes.Dash);
                }
                if (LeftLineDashStile == "Dot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft, MarginTop + Height, colorLeftLine, BorderThickness, colorLeftLine, Dashes.Dot);
                }
                if (LeftLineDashStile == "DashDot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft, MarginTop + Height, colorLeftLine, BorderThickness, colorLeftLine, Dashes.DashDot);
                }
                if (LeftLineDashStile == "DashDotDot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft, MarginTop + Height, colorLeftLine, BorderThickness, colorLeftLine, Dashes.DashDotDot);
                }
                if (LeftLineDashStile == "Double")
                {
                    this.AddLine(MarginLeft + 4f, MarginTop + 4f, MarginLeft + 4f, (MarginTop + Height) + 4f, colorLeftLine, BorderThickness, colorLeftLine);
                }
            }
            if (flag5 || flag)
            {
                if (TopLineDashStile == "Dash")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft + Width, MarginTop, colorTopLine, BorderThickness, colorTopLine, Dashes.Dash);
                }
                if (TopLineDashStile == "Dot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft + Width, MarginTop, colorTopLine, BorderThickness, colorTopLine, Dashes.Dot);
                }
                if (TopLineDashStile == "DashDot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft + Width, MarginTop, colorTopLine, BorderThickness, colorTopLine, Dashes.DashDot);
                }
                if (TopLineDashStile == "DashDotDot")
                {
                    this.AddLine(MarginLeft, MarginTop, MarginLeft + Width, MarginTop, colorTopLine, BorderThickness, colorTopLine, Dashes.DashDotDot);
                }
                if (TopLineDashStile == "Double")
                {
                    this.AddLine(MarginLeft, MarginTop, (MarginLeft + Width) + 4f, MarginTop + 4f, colorTopLine, BorderThickness, colorTopLine);
                }
            }
            if (flag4 || flag)
            {
                if (RightLineDashStile == "Dash")
                {
                    this.AddLine(MarginLeft + Width, MarginTop, MarginLeft + Width, MarginTop + Height, colorRightLine, BorderThickness, colorRightLine, Dashes.Dash);
                }
                if (RightLineDashStile == "Dot")
                {
                    this.AddLine(MarginLeft + Width, MarginTop, MarginLeft + Width, MarginTop + Height, colorRightLine, BorderThickness, colorRightLine, Dashes.Dot);
                }
                if (RightLineDashStile == "DashDot")
                {
                    this.AddLine(MarginLeft + Width, MarginTop, MarginLeft + Width, MarginTop + Height, colorRightLine, BorderThickness, colorRightLine, Dashes.DashDot);
                }
                if (RightLineDashStile == "DashDotDot")
                {
                    this.AddLine(MarginLeft + Width, MarginTop, MarginLeft + Width, MarginTop + Height, colorRightLine, BorderThickness, colorRightLine, Dashes.DashDotDot);
                }
                if (RightLineDashStile == "Double")
                {
                    this.AddLine(MarginLeft + Width, MarginTop, MarginLeft + Width, MarginTop + Height, colorRightLine, BorderThickness, colorRightLine);
                }
            }
            if (flag6 || flag)
            {
                if (BottomLineDashStile == "Dash")
                {
                    this.AddLine(MarginLeft, MarginTop + Height, MarginLeft + Width, MarginTop + Height, colorBottomLine, BorderThickness, colorBottomLine, Dashes.Dash);
                }
                if (BottomLineDashStile == "Dot")
                {
                    this.AddLine(MarginLeft, MarginTop + Height, MarginLeft + Width, MarginTop + Height, colorBottomLine, BorderThickness, colorBottomLine, Dashes.Dot);
                }
                if (BottomLineDashStile == "DashDot")
                {
                    this.AddLine(MarginLeft, MarginTop + Height, MarginLeft + Width, MarginTop + Height, colorBottomLine, BorderThickness, colorBottomLine, Dashes.DashDot);
                }
                if (BottomLineDashStile == "DashDotDot")
                {
                    this.AddLine(MarginLeft, MarginTop + Height, MarginLeft + Width, MarginTop + Height, colorBottomLine, BorderThickness, colorBottomLine, Dashes.DashDotDot);
                }
                if (BottomLineDashStile == "Double")
                {
                    this.AddLine(MarginLeft, MarginTop + Height, MarginLeft + Width, MarginTop + Height, colorBottomLine, BorderThickness, colorBottomLine);
                }
            }
            if (Shadow)
            {
                this.AddLine(MarginLeft + ShadowWidth, (MarginTop + Height) + (ShadowWidth / 2f), (MarginLeft + Width) + ShadowWidth, (MarginTop + Height) + (ShadowWidth / 2f), ShadowColor, ShadowWidth, ShadowColor);
                this.AddLine((MarginLeft + Width) + (ShadowWidth / 2f), MarginTop + ShadowWidth, (MarginLeft + Width) + (ShadowWidth / 2f), (MarginTop + Height) + ShadowWidth, ShadowColor, ShadowWidth, ShadowColor);
            }
            if (!Glass)
            {
                if ((Background != null) && (Background == ""))
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Background");
                    this.Puh2hWlkRsN.Value = Background;
                    newChild.Attributes.Append(this.Puh2hWlkRsN);
                }
            }
            else
            {
                XmlElement element2 = this.PmB2hFWhggS.CreateElement("UserControl.Background");
                newChild.AppendChild(element2);
                XmlElement element3 = this.PmB2hFWhggS.CreateElement("LinearGradientBrush");
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("StartPoint");
                this.Puh2hWlkRsN.Value = "0,0";
                element3.Attributes.Append(this.Puh2hWlkRsN);
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("EndPoint");
                this.Puh2hWlkRsN.Value = "0,1";
                element3.Attributes.Append(this.Puh2hWlkRsN);
                element2.AppendChild(element3);
                XmlElement element4 = this.PmB2hFWhggS.CreateElement("GradientStop");
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Color");
                this.Puh2hWlkRsN.Value = colorTop;
                element4.Attributes.Append(this.Puh2hWlkRsN);
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Offset");
                this.Puh2hWlkRsN.Value = "0.5";
                element4.Attributes.Append(this.Puh2hWlkRsN);
                element3.AppendChild(element4);
                element4 = this.PmB2hFWhggS.CreateElement("GradientStop");
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Color");
                this.Puh2hWlkRsN.Value = Background;
                element4.Attributes.Append(this.Puh2hWlkRsN);
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Offset");
                this.Puh2hWlkRsN.Value = "0.5";
                element4.Attributes.Append(this.Puh2hWlkRsN);
                element3.AppendChild(element4);
            }
            if ((Text != null) && (Text != ""))
            {
                XmlElement element5 = this.PmB2hFWhggS.CreateElement("TextBox");
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Style");
                this.Puh2hWlkRsN.Value = "{StaticResource rTxt}";
                element5.Attributes.Append(this.Puh2hWlkRsN);
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Text");
                this.Puh2hWlkRsN.Value = Text;
                element5.Attributes.Append(this.Puh2hWlkRsN);
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Width");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) (Width - Math.Max(Math.Max(LeftLine, TopLine), Math.Max(RightLine, BottomLine))));
                element5.Attributes.Append(this.Puh2hWlkRsN);
                if ((FontSize != 0f) && (FontSize != 10f))
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("FontSize");
                    this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) FontSize) + "pt";
                    element5.Attributes.Append(this.Puh2hWlkRsN);
                }
                if ((Foreground != null) && ((Foreground != "") && (Foreground != "#ff000000")))
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Foreground");
                    this.Puh2hWlkRsN.Value = Foreground;
                    element5.Attributes.Append(this.Puh2hWlkRsN);
                }
                if ((FontFamily != "Arial") && ((FontFamily != null) && (FontFamily != "")))
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("FontFamily");
                    this.Puh2hWlkRsN.Value = FontFamily;
                    element5.Attributes.Append(this.Puh2hWlkRsN);
                }
                if (Bold)
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("FontWeight");
                    this.Puh2hWlkRsN.Value = "Bold";
                    element5.Attributes.Append(this.Puh2hWlkRsN);
                }
                if (Italic)
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("FontStyle");
                    this.Puh2hWlkRsN.Value = "Italic";
                    element5.Attributes.Append(this.Puh2hWlkRsN);
                }
                if (Underline)
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("TextDecorations");
                    this.Puh2hWlkRsN.Value = "Underline";
                    element5.Attributes.Append(this.Puh2hWlkRsN);
                }
                if ((PaddingLeft != 2f) || ((PaddingTop != 0f) || !((PaddingRight == 2f) & (PaddingBottom == 0f))))
                {
                    string str2;
                    if ((PaddingLeft == 0f) && ((PaddingTop == 0f) && ((PaddingRight == 0f) && (PaddingBottom == 0f))))
                    {
                        str2 = Convert.ToString(0);
                    }
                    else if ((PaddingLeft == PaddingTop) && ((PaddingLeft == PaddingRight) && ((PaddingLeft == PaddingBottom) && (PaddingLeft != 0f))))
                    {
                        str2 = this.hEe2h3ME3NA((double) PaddingLeft);
                    }
                    else
                    {
                        string[] strArray2 = new string[] { this.hEe2h3ME3NA((double) PaddingLeft), ",", this.hEe2h3ME3NA((double) PaddingTop), ",", this.hEe2h3ME3NA((double) PaddingRight), ",", this.hEe2h3ME3NA((double) PaddingBottom) };
                        str2 = string.Concat(strArray2);
                    }
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Padding");
                    this.Puh2hWlkRsN.Value = str2;
                    element5.Attributes.Append(this.Puh2hWlkRsN);
                }
                if (!WordWrap)
                {
                    this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("TextWrapping");
                    this.Puh2hWlkRsN.Value = "NoWrap";
                    element5.Attributes.Append(this.Puh2hWlkRsN);
                }
                newChild.AppendChild(element5);
                XmlElement element6 = this.PmB2hFWhggS.CreateElement("TextBox.LayoutTransform");
                element5.AppendChild(element6);
                XmlElement element7 = this.PmB2hFWhggS.CreateElement("TransformGroup");
                element6.AppendChild(element7);
                XmlElement element8 = this.PmB2hFWhggS.CreateElement("RotateTransform");
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Angle");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Angle);
                element8.Attributes.Append(this.Puh2hWlkRsN);
                element7.AppendChild(element8);
            }
            this.Vys2hhcRgyn.AppendChild(newChild);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddTriangle(float MarginLeft, float MarginTop, float Width, float Height, string Stroke, float StrokeThickness, string Fill)
        {
            XmlElement newChild = this.PmB2hFWhggS.CreateElement("Polygon");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Style");
            this.Puh2hWlkRsN.Value = "{StaticResource rPl}";
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            if ((MarginLeft != 0f) || (MarginTop != 0f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Margin");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) MarginLeft) + "," + this.hEe2h3ME3NA((double) MarginTop);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Width != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Width");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Width);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Height != 0f)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Height");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Height);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            float num = Width / 2f;
            float num2 = 0f;
            float num3 = Width;
            float num4 = Height;
            float num5 = 0f;
            float num6 = Height;
            string[] strArray = new string[] { this.hEe2h3ME3NA((double) num), ",", this.hEe2h3ME3NA((double) num2), ",", this.hEe2h3ME3NA((double) num3), ",", this.hEe2h3ME3NA((double) num4), ",", this.hEe2h3ME3NA((double) num5) };
            strArray[9] = ",";
            strArray[10] = this.hEe2h3ME3NA((double) num6);
            string str = string.Concat(strArray);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Points");
            this.Puh2hWlkRsN.Value = str;
            newChild.Attributes.Append(this.Puh2hWlkRsN);
            if ((Stroke != null) && ((Stroke != "Black") && (Stroke != "#ff000000")))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Stroke");
                this.Puh2hWlkRsN.Value = Stroke;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if ((StrokeThickness != 0f) && (StrokeThickness != 1f))
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("StrokeThickness");
                this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) StrokeThickness);
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            if (Fill != null)
            {
                this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Fill");
                this.Puh2hWlkRsN.Value = Fill;
                newChild.Attributes.Append(this.Puh2hWlkRsN);
            }
            this.Vys2hhcRgyn.AppendChild(newChild);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cqr2hGFURMM()
        {
            this.Ylp2hw64mWi = this.PmB2hFWhggS.CreateElement("Page.Resources");
            this.tHe2hefUTDW.AppendChild(this.Ylp2hw64mWi);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CreateWindow(string name, float Width, float Height)
        {
            this.tHe2hefUTDW = this.PmB2hFWhggS.CreateElement("Page");
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("xmlns");
            this.Puh2hWlkRsN.Value = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
            this.tHe2hefUTDW.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("xmlns", "x", "http://www.w3.org/2000/xmlns/");
            this.Puh2hWlkRsN.Value = "http://schemas.microsoft.com/winfx/2006/xaml";
            this.tHe2hefUTDW.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("x", "Name", "http://schemas.microsoft.com/winfx/2006/xaml");
            this.Puh2hWlkRsN.Value = "Window";
            this.tHe2hefUTDW.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Title");
            this.Puh2hWlkRsN.Value = "MainWindow";
            this.tHe2hefUTDW.Attributes.Append(this.Puh2hWlkRsN);
            if (Width == 0f)
            {
                Width = 640f;
            }
            if (Height == 0f)
            {
                Height = 480f;
            }
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Width");
            this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Width);
            this.tHe2hefUTDW.Attributes.Append(this.Puh2hWlkRsN);
            this.Puh2hWlkRsN = this.PmB2hFWhggS.CreateAttribute("Height");
            this.Puh2hWlkRsN.Value = this.hEe2h3ME3NA((double) Height);
            this.tHe2hefUTDW.Attributes.Append(this.Puh2hWlkRsN);
            this.PmB2hFWhggS.AppendChild(this.tHe2hefUTDW);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string hEe2h3ME3NA(double  ) => 
            w263TxfTVOCeGs55XTA.u4RIEiciERA( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(Stream stream)
        {
            this.PmB2hFWhggS.Save(stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(string filename)
        {
            this.PmB2hFWhggS.Save(filename);
        }
    }
}

