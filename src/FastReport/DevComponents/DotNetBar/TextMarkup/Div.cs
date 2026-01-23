namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Drawing;
    using System.Xml;

    internal class Div : ContainerElement
    {
        private eParagraphAlignment m_Align;
        private eParagraphVerticalAlignment m_VAlign;
        private int m_Width;
        private int m_Height;
        private Padding m_Padding = new Padding(0, 0, 0, 0);
        private Color m_BackColor = Color.Empty;

        protected override unsafe void ArrangeInternal(Rectangle bounds, MarkupDrawContext d)
        {
            Rectangle rectangle = bounds;
            if (this.m_Width > 0)
            {
                rectangle.Width = this.m_Width;
            }
            if (this.m_Height > 0)
            {
                rectangle.Height = this.m_Height;
            }
            if (this.m_Padding.IsEmpty)
            {
                base.ArrangeInternal(rectangle, d);
                if (this.m_Width > 0)
                {
                    this.Bounds = new Rectangle(base.Bounds.X, base.Bounds.Y, this.m_Width, (this.m_Height > 0) ? this.m_Height : (base.Bounds.Height + this.m_Padding.Bottom));
                }
                else if (this.m_Height > 0)
                {
                    base.Bounds = new Rectangle(base.Bounds.X, base.Bounds.Y, base.Bounds.Width, this.m_Height);
                }
            }
            else
            {
                Rectangle* rectanglePtr1 = &rectangle;
                rectanglePtr1.X += this.m_Padding.Left;
                Rectangle* rectanglePtr2 = &rectangle;
                rectanglePtr2.Y += this.m_Padding.Top;
                Rectangle* rectanglePtr3 = &rectangle;
                rectanglePtr3.Width -= this.m_Padding.Horizontal;
                Rectangle* rectanglePtr4 = &rectangle;
                rectanglePtr4.Height -= this.m_Padding.Vertical;
                base.ArrangeInternal(rectangle, d);
                rectangle = new Rectangle(bounds.X, bounds.Y, base.Bounds.Width + this.m_Padding.Horizontal, base.Bounds.Height + this.m_Padding.Vertical);
                if (this.m_Width > 0)
                {
                    rectangle.Width = this.m_Width;
                }
                if (this.m_Height > 0)
                {
                    rectangle.Height = this.m_Height;
                }
                base.Bounds = rectangle;
            }
        }

        protected override unsafe Point GetContainerOffset()
        {
            if ((this.m_Padding.Left == 0) && (this.m_Padding.Top == 0))
            {
                return base.GetContainerOffset();
            }
            Point containerOffset = base.GetContainerOffset();
            Point* pointPtr1 = &containerOffset;
            pointPtr1.X += this.m_Padding.Left;
            Point* pointPtr2 = &containerOffset;
            pointPtr2.Y += this.m_Padding.Top;
            return containerOffset;
        }

        protected override SerialContentLayoutManager GetLayoutManager(bool multiLine)
        {
            SerialContentLayoutManager layoutManager = base.GetLayoutManager(multiLine);
            if (this.m_Align == eParagraphAlignment.Left)
            {
                layoutManager.ContentAlignment = eContentAlignment.Left;
            }
            else if (this.m_Align == eParagraphAlignment.Right)
            {
                layoutManager.ContentAlignment = eContentAlignment.Right;
            }
            else if (this.m_Align == eParagraphAlignment.Center)
            {
                layoutManager.ContentAlignment = eContentAlignment.Center;
            }
            if (this.m_VAlign != eParagraphVerticalAlignment.Top)
            {
                layoutManager.EvenHeight = false;
                layoutManager.BlockLineAlignment = (this.m_VAlign == eParagraphVerticalAlignment.Bottom) ? eContentVerticalAlignment.Bottom : eContentVerticalAlignment.Middle;
            }
            return layoutManager;
        }

        public override void ReadAttributes(XmlTextReader reader)
        {
            for (int i = 0; i < reader.AttributeCount; i++)
            {
                reader.MoveToAttribute(i);
                if (reader.Name.ToLower() == "align")
                {
                    string str = reader.Value.ToLower();
                    if (str == "left")
                    {
                        this.m_Align = eParagraphAlignment.Left;
                    }
                    else if (str == "right")
                    {
                        this.m_Align = eParagraphAlignment.Right;
                    }
                    else if (str == "center")
                    {
                        this.m_Align = eParagraphAlignment.Center;
                    }
                }
                else if (reader.Name.ToLower() == "valign")
                {
                    string str2 = reader.Value.ToLower();
                    if (str2 == "top")
                    {
                        this.m_VAlign = eParagraphVerticalAlignment.Top;
                    }
                    else if (str2 == "middle")
                    {
                        this.m_VAlign = eParagraphVerticalAlignment.Middle;
                    }
                    else if (str2 == "bottom")
                    {
                        this.m_VAlign = eParagraphVerticalAlignment.Bottom;
                    }
                }
                else if (reader.Name.ToLower() == "width")
                {
                    try
                    {
                        this.m_Width = int.Parse(reader.Value);
                    }
                    catch
                    {
                        this.m_Width = 0;
                    }
                }
                else if (reader.Name.ToLower() == "height")
                {
                    try
                    {
                        this.m_Height = int.Parse(reader.Value);
                    }
                    catch
                    {
                        this.m_Height = 0;
                    }
                }
                else if (reader.Name.ToLower() != "padding")
                {
                    if (reader.Name.ToLower() == "bgcolor")
                    {
                        try
                        {
                            string name = reader.Value;
                            if (!name.StartsWith("#"))
                            {
                                this.m_BackColor = Color.FromName(name);
                            }
                            else if (name.Length == 7)
                            {
                                this.m_BackColor = ColorScheme.GetColor(name.Substring(1));
                            }
                        }
                        catch
                        {
                            this.m_BackColor = Color.Empty;
                        }
                    }
                }
                else
                {
                    try
                    {
                        string[] strArray = reader.Value.Split(new char[] { ',' });
                        if (strArray.Length > 0)
                        {
                            this.m_Padding.Left = int.Parse(strArray[0]);
                        }
                        if (strArray.Length > 1)
                        {
                            this.m_Padding.Right = int.Parse(strArray[1]);
                        }
                        if (strArray.Length > 2)
                        {
                            this.m_Padding.Top = int.Parse(strArray[2]);
                        }
                        if (strArray.Length > 3)
                        {
                            this.m_Padding.Bottom = int.Parse(strArray[3]);
                        }
                    }
                    catch
                    {
                        this.m_Padding = new Padding(0, 0, 0, 0);
                    }
                }
            }
        }

        public override void Render(MarkupDrawContext d)
        {
            Rectangle bounds = base.Bounds;
            bounds.Offset(d.Offset);
            if (!this.m_BackColor.IsEmpty)
            {
                DisplayHelp.FillRectangle(d.Graphics, bounds, this.m_BackColor);
            }
            base.Render(d);
        }

        public eParagraphAlignment Align
        {
            get => 
                this.m_Align;
            set => 
                this.m_Align = value;
        }
    }
}

