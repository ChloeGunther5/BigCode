namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Reflection;

    public class BackgroundColorBlendCollection : CollectionBase
    {
        private ElementStyle m_Parent;

        public int Add(BackgroundColorBlend item);
        public void AddRange(BackgroundColorBlend[] items);
        public bool Contains(BackgroundColorBlend value);
        public void CopyFrom(BackgroundColorBlendCollection col);
        internal void CopyTo(BackgroundColorBlend[] array);
        public void CopyTo(BackgroundColorBlend[] array, int index);
        internal eBackgroundColorBlendType GetBlendType();
        public ColorBlend GetColorBlend();
        public int IndexOf(BackgroundColorBlend value);
        public static void InitializeCollection(BackgroundColorBlendCollection collection, Color backColor);
        public static void InitializeCollection(BackgroundColorBlendCollection collection, Color backColor1, Color backColor2);
        public static void InitializeCollection(BackgroundColorBlendCollection collection, int backColor1, int backColor2);
        public void Insert(int index, BackgroundColorBlend value);
        public void Remove(BackgroundColorBlend value);

        internal ElementStyle Parent { get; set; }

        public BackgroundColorBlend this[int index] { get; set; }
    }
}

