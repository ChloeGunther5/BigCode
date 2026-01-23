namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;

    [ToolboxItem(false), TypeConverter(typeof(DocumentDockContainerConverter)), DesignTimeVisible(false)]
    public class DocumentDockContainer : DocumentBaseContainer
    {
        private eOrientation m_Orientation;
        private DocumentBaseContainerCollection m_Documents;
        private int m_SplitterSize;
        private Size m_MinimumSize;
        private bool m_RecordDocumentSize;

        public DocumentDockContainer() : this(null, eOrientation.Horizontal)
        {
        }

        public DocumentDockContainer(DocumentBaseContainer[] documents, eOrientation orientation)
        {
            this.m_Documents = new DocumentBaseContainerCollection();
            this.m_SplitterSize = 3;
            this.m_MinimumSize = Size.Empty;
            this.m_Orientation = orientation;
            this.m_Documents.Owner = this;
            this.m_Documents.DocumentAdded += new EventHandler(this.DocumentAdded);
            this.m_Documents.DocumentRemoved += new EventHandler(this.DocumentRemoved);
            if (documents != null)
            {
                foreach (DocumentBaseContainer container in documents)
                {
                    this.m_Documents.Add(container);
                }
            }
        }

        private bool AdjustLayoutBoundsForMinimumSize(float m, Rectangle layoutBounds)
        {
            bool flag = false;
            foreach (DocumentBaseContainer container in this.m_Documents)
            {
                if (container.Visible)
                {
                    Rectangle rectangle;
                    if (this.m_Orientation == eOrientation.Horizontal)
                    {
                        rectangle = new Rectangle(layoutBounds.X, layoutBounds.Y, (int) (container.LayoutBounds.Width * m), layoutBounds.Height);
                        if (rectangle.Width >= container.MinimumSize.Width)
                        {
                            continue;
                        }
                        flag = true;
                    }
                    else
                    {
                        rectangle = new Rectangle(layoutBounds.X, layoutBounds.Y, layoutBounds.Width, (int) (container.LayoutBounds.Height * m));
                        if (rectangle.Height >= container.MinimumSize.Height)
                        {
                            continue;
                        }
                        flag = true;
                    }
                    break;
                }
            }
            if (flag)
            {
                foreach (DocumentBaseContainer container2 in this.m_Documents)
                {
                    container2.SetLayoutBounds(Rectangle.Empty);
                }
            }
            return flag;
        }

        private unsafe void DocumentAdded(object sender, EventArgs e)
        {
            Size minimumSize = (sender as DocumentBaseContainer).MinimumSize;
            if (this.m_Orientation != eOrientation.Horizontal)
            {
                Size* sizePtr2 = &this.m_MinimumSize;
                sizePtr2.Height += minimumSize.Height + this.m_SplitterSize;
                if (minimumSize.Width > this.m_MinimumSize.Width)
                {
                    this.m_MinimumSize.Width = minimumSize.Width;
                }
            }
            else
            {
                Size* sizePtr1 = &this.m_MinimumSize;
                sizePtr1.Width += minimumSize.Width + this.m_SplitterSize;
                if (minimumSize.Height > this.m_MinimumSize.Height)
                {
                    this.m_MinimumSize.Height = minimumSize.Height;
                }
            }
        }

        internal void DocumentRemoved(object sender, EventArgs e)
        {
            this.RefreshMinimumSize();
        }

        public DocumentBarContainer GetBarDocumentContainer(Bar bar)
        {
            DocumentBarContainer container3;
            using (IEnumerator enumerator = this.m_Documents.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        DocumentBaseContainer current = (DocumentBaseContainer) enumerator.Current;
                        if ((current is DocumentBarContainer) && ReferenceEquals(((DocumentBarContainer) current).Bar, bar))
                        {
                            container3 = (DocumentBarContainer) current;
                        }
                        else
                        {
                            if (!(current is DocumentDockContainer))
                            {
                                continue;
                            }
                            DocumentBarContainer barDocumentContainer = ((DocumentDockContainer) current).GetBarDocumentContainer(bar);
                            if (barDocumentContainer == null)
                            {
                                continue;
                            }
                            container3 = barDocumentContainer;
                        }
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return container3;
        }

        public override void Layout(Rectangle bounds)
        {
            if (this.LayoutInternal(bounds))
            {
                base.SetDisplayBounds(bounds);
            }
            else
            {
                base.SetDisplayBounds(Rectangle.Empty);
            }
        }

        private unsafe bool LayoutInternal(Rectangle bounds)
        {
            if (this.m_Documents.Count == 0)
            {
                return false;
            }
            int num = (this.m_Orientation == eOrientation.Horizontal) ? bounds.Width : bounds.Height;
            DocumentMeasureInfo info = this.MeasureDocuments(bounds);
            if (info.VisibleCount == 0)
            {
                return false;
            }
            int totalSize = info.TotalSize;
            int visibleCount = info.VisibleCount;
            float m = ((float) num) / ((float) totalSize);
            if (this.AdjustLayoutBoundsForMinimumSize(m, bounds))
            {
                info = this.MeasureDocuments(bounds);
            }
            Rectangle rectangle = bounds;
            int num5 = 0;
            bool flag = true;
            if (!this.m_RecordDocumentSize && ((Math.Abs((int) (totalSize - num)) / this.m_Documents.Count) != ((Math.Abs((int) (totalSize - num)) / this.m_Documents.Count) * this.m_Documents.Count)))
            {
                flag = false;
            }
            bool flag2 = totalSize != num;
            for (int i = 0; i < this.m_Documents.Count; i++)
            {
                DocumentBaseContainer container = this.m_Documents[i];
                if (container.Visible)
                {
                    Rectangle rectangle2;
                    num5++;
                    if (flag2)
                    {
                        if (this.m_Orientation == eOrientation.Horizontal)
                        {
                            rectangle2 = new Rectangle(rectangle.X, rectangle.Y, (int) (container.LayoutBounds.Width * m), rectangle.Height);
                        }
                        else
                        {
                            rectangle2 = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, (int) (container.LayoutBounds.Height * m));
                        }
                    }
                    else if (this.m_Orientation == eOrientation.Horizontal)
                    {
                        rectangle2 = new Rectangle(rectangle.X, rectangle.Y, container.LayoutBounds.Width, rectangle.Height);
                    }
                    else
                    {
                        rectangle2 = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, container.LayoutBounds.Height);
                    }
                    if (num5 == visibleCount)
                    {
                        rectangle2 = rectangle;
                    }
                    container.Layout(rectangle2);
                    if (flag)
                    {
                        container.SetLayoutBounds(rectangle2);
                    }
                    if (this.m_Orientation == eOrientation.Horizontal)
                    {
                        Rectangle* rectanglePtr1 = &rectangle;
                        rectanglePtr1.Width -= rectangle2.Width + this.m_SplitterSize;
                        Rectangle* rectanglePtr2 = &rectangle;
                        rectanglePtr2.X += rectangle2.Width + this.m_SplitterSize;
                    }
                    else
                    {
                        Rectangle* rectanglePtr3 = &rectangle;
                        rectanglePtr3.Height -= rectangle2.Height + this.m_SplitterSize;
                        Rectangle* rectanglePtr4 = &rectangle;
                        rectanglePtr4.Y += rectangle2.Height + this.m_SplitterSize;
                    }
                }
            }
            return true;
        }

        private DocumentMeasureInfo MeasureDocuments(Rectangle bounds)
        {
            DocumentMeasureInfo info = new DocumentMeasureInfo();
            if (this.m_Documents.Count == 0)
            {
                return info;
            }
            int num = (this.m_Orientation == eOrientation.Horizontal) ? bounds.Width : bounds.Height;
            int num2 = 0;
            int[] numArray = new int[this.m_Documents.Count];
            bool flag = false;
            int count = this.m_Documents.Count;
            while (true)
            {
                while (true)
                {
                    num2 = (num - ((count - 1) * this.m_SplitterSize)) / count;
                    flag = false;
                    for (int i = 0; i < this.m_Documents.Count; i++)
                    {
                        if (numArray[i] == 0)
                        {
                            DocumentBaseContainer container = this.m_Documents[i];
                            if ((this.m_Orientation == eOrientation.Horizontal) && ((container.LayoutBounds.Width == 0) && (container.MinimumSize.Width > num2)))
                            {
                                numArray[i] = container.MinimumSize.Width;
                                flag = true;
                                num -= numArray[i];
                                count--;
                                break;
                            }
                            if ((this.m_Orientation == eOrientation.Vertical) && ((container.LayoutBounds.Height == 0) && (container.MinimumSize.Height > num2)))
                            {
                                numArray[i] = container.MinimumSize.Height;
                                flag = true;
                                num -= numArray[i];
                                count--;
                                break;
                            }
                        }
                    }
                    break;
                }
                if (!flag || (count <= 0))
                {
                    int num5 = 0;
                    int num6 = 0;
                    for (int i = 0; i < this.m_Documents.Count; i++)
                    {
                        DocumentBaseContainer container2 = this.m_Documents[i];
                        if ((this.m_Orientation == eOrientation.Horizontal) && (container2.LayoutBounds.Width == 0))
                        {
                            container2.SetLayoutBounds(new Rectangle(0, 0, (numArray[i] > 0) ? numArray[i] : num2, bounds.Height));
                        }
                        else if ((this.m_Orientation == eOrientation.Vertical) && (container2.LayoutBounds.Height == 0))
                        {
                            container2.SetLayoutBounds(new Rectangle(0, 0, bounds.Width, (numArray[i] > 0) ? numArray[i] : num2));
                        }
                        if (container2.Visible)
                        {
                            num5 += ((this.m_Orientation == eOrientation.Horizontal) ? container2.LayoutBounds.Width : container2.LayoutBounds.Height) + this.m_SplitterSize;
                            num6++;
                        }
                    }
                    if (num6 > 0)
                    {
                        num5 -= this.m_SplitterSize;
                    }
                    info.TotalSize = num5;
                    info.VisibleCount = num6;
                    return info;
                }
            }
        }

        private void OnOrientationChanged()
        {
            this.ResetDocumentsLayout();
        }

        protected internal override bool OnSetHeight(DocumentBaseContainer doc, int height)
        {
            bool flag = false;
            if ((this.m_Orientation == eOrientation.Vertical) && ((height >= doc.MinimumSize.Height) || (doc.MinimumSize.Height <= 0)))
            {
                DocumentBaseContainer container = null;
                DocumentBaseContainer container2 = null;
                int index = this.m_Documents.IndexOf(doc);
                for (int i = 0; i < this.m_Documents.Count; i++)
                {
                    DocumentBaseContainer container3 = this.m_Documents[i];
                    if (container3.Visible)
                    {
                        if (container3.DisplayBounds.Height > 0)
                        {
                            container3.SetLayoutBounds(container3.DisplayBounds);
                        }
                        if ((i > index) && (container3.Visible && (container == null)))
                        {
                            container = container3;
                        }
                        else if ((i < index) && container3.Visible)
                        {
                            container2 = container3;
                        }
                    }
                }
                container ??= container2;
                int num3 = doc.LayoutBounds.Height - height;
                if ((container != null) && ((container.LayoutBounds.Height > 0) && (((container.LayoutBounds.Height + num3) > 0) && (((container.LayoutBounds.Height + num3) >= container.MinimumSize.Height) || (container.MinimumSize.Height == 0)))))
                {
                    container.SetLayoutBounds(new Rectangle(container.LayoutBounds.X, container.LayoutBounds.Y, container.LayoutBounds.Width, container.LayoutBounds.Height + num3));
                    flag = true;
                }
                else if (((container == null) && (container2 != null)) && ((container2.LayoutBounds.Height > 0) && (((container2.LayoutBounds.Height + num3) > 0) && (((container2.LayoutBounds.Height + num3) >= container2.MinimumSize.Height) || (container2.MinimumSize.Height == 0)))))
                {
                    doc.SetLayoutBounds(new Rectangle(doc.LayoutBounds.X, doc.LayoutBounds.Y, doc.LayoutBounds.Width, height));
                    container2.SetLayoutBounds(new Rectangle(container2.LayoutBounds.X, container2.LayoutBounds.Y, container2.LayoutBounds.Width, 0));
                    flag = true;
                }
            }
            return flag;
        }

        protected internal override bool OnSetWidth(DocumentBaseContainer doc, int width)
        {
            bool flag = false;
            if ((this.m_Orientation == eOrientation.Horizontal) && ((width >= doc.MinimumSize.Width) || (doc.MinimumSize.Width <= 0)))
            {
                DocumentBaseContainer container = null;
                DocumentBaseContainer container2 = null;
                int index = this.m_Documents.IndexOf(doc);
                for (int i = 0; i < this.m_Documents.Count; i++)
                {
                    DocumentBaseContainer container3 = this.m_Documents[i];
                    if (container3.Visible)
                    {
                        if (container3.DisplayBounds.Width > 0)
                        {
                            container3.SetLayoutBounds(container3.DisplayBounds);
                        }
                        if ((i > index) && (container3.Visible && (container == null)))
                        {
                            container = container3;
                        }
                        else if ((i < index) && container3.Visible)
                        {
                            container2 = container3;
                        }
                    }
                }
                int num3 = doc.LayoutBounds.Width - width;
                if ((container != null) && ((container.LayoutBounds.Width > 0) && (((container.LayoutBounds.Width + num3) > 0) && (((container.LayoutBounds.Width + num3) >= container.MinimumSize.Width) || (container.MinimumSize.Width == 0)))))
                {
                    container.SetLayoutBounds(new Rectangle(container.LayoutBounds.X, container.LayoutBounds.Y, container.LayoutBounds.Width + num3, container.LayoutBounds.Height));
                    flag = true;
                }
                else if (((container == null) && (container2 != null)) && ((container2.LayoutBounds.Width > 0) && (((container2.LayoutBounds.Width + num3) > 0) && (((container2.LayoutBounds.Width + num3) >= container2.MinimumSize.Width) || (container2.MinimumSize.Width == 0)))))
                {
                    doc.SetLayoutBounds(new Rectangle(doc.LayoutBounds.X, doc.LayoutBounds.Y, width, doc.LayoutBounds.Height));
                    flag = true;
                }
            }
            return flag;
        }

        internal unsafe void RefreshMinimumSize()
        {
            this.m_MinimumSize = Size.Empty;
            foreach (DocumentBaseContainer container in this.m_Documents)
            {
                Size minimumSize = container.MinimumSize;
                if (this.m_Orientation == eOrientation.Horizontal)
                {
                    Size* sizePtr1 = &this.m_MinimumSize;
                    sizePtr1.Width += minimumSize.Width + this.m_SplitterSize;
                    if (minimumSize.Height <= this.m_MinimumSize.Height)
                    {
                        continue;
                    }
                    this.m_MinimumSize.Height = minimumSize.Height;
                    continue;
                }
                Size* sizePtr2 = &this.m_MinimumSize;
                sizePtr2.Height += minimumSize.Height + this.m_SplitterSize;
                if (minimumSize.Width > this.m_MinimumSize.Width)
                {
                    this.m_MinimumSize.Width = minimumSize.Width;
                }
            }
        }

        private void ResetDocumentsLayout()
        {
            foreach (DocumentBaseContainer container in this.m_Documents)
            {
                container.SetLayoutBounds(Rectangle.Empty);
            }
        }

        public override bool Visible
        {
            get
            {
                bool flag;
                using (IEnumerator enumerator = this.m_Documents.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            DocumentBaseContainer current = (DocumentBaseContainer) enumerator.Current;
                            if (!current.Visible)
                            {
                                continue;
                            }
                            flag = true;
                        }
                        else
                        {
                            return false;
                        }
                        break;
                    }
                }
                return flag;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public eOrientation Orientation
        {
            get => 
                this.m_Orientation;
            set
            {
                if (this.m_Orientation != value)
                {
                    this.m_Orientation = value;
                    this.OnOrientationChanged();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DocumentBaseContainerCollection Documents =>
            this.m_Documents;

        protected internal override Size MinimumSize =>
            this.m_MinimumSize;

        [Browsable(true), Category("Layout"), DefaultValue(3), Description("Indicates the splitter size between the documents docking inside the container.")]
        public virtual int SplitterSize
        {
            get => 
                this.m_SplitterSize;
            set => 
                this.m_SplitterSize = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool RecordDocumentSize
        {
            get => 
                this.m_RecordDocumentSize;
            set => 
                this.m_RecordDocumentSize = value;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DocumentMeasureInfo
        {
            public int TotalSize;
            public int VisibleCount;
        }
    }
}

