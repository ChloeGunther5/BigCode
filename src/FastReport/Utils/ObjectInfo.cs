namespace FastReport.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class ObjectInfo
    {
        private string kvJIYyKFRTC;
        private object RMpIYuH1u3j;
        private Bitmap ntcIYrdBphb;
        private int ql9IYc6aCu2;
        private string pLZIYJCvCXV;
        private int LV4IYz3kbpg;
        private bool dj7IAZkOFwo;
        private bool StVIA2LgVrD;
        private List<ObjectInfo> z8vIAIIKAYE;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ObjectInfo()
        {
            this.z8vIAIIKAYE = new List<ObjectInfo>();
            this.kvJIYyKFRTC = "";
            this.StVIA2LgVrD = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ObjectInfo(string name, object obj, Bitmap image, int imageIndex, string text, int flags, bool multiInsert) : this()
        {
            this.kvJIYyKFRTC = name;
            this.aOVIYdZf138(obj, image, imageIndex, text, flags, multiInsert);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void aOVIYdZf138(object  , Bitmap  , int  , string  , int  , bool  )
        {
            this.RMpIYuH1u3j =  ;
            this.Image =  ;
            if (  == null)
            {
                this.ImageIndex =  ;
            }
            this.Text =  ;
            this.Flags =  ;
            this.MultiInsert =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ObjectInfo CwxIYQt5nBT(string  )
        {
            ObjectInfo info = this;
            string[] strArray2 =  .Split(new char[] { ',' });
            int index = 0;
            while (index < strArray2.Length)
            {
                string str = strArray2[index];
                ObjectInfo item = null;
                int num = 0;
                while (true)
                {
                    if (num < info.Items.Count)
                    {
                        if ((info.Items[num].Name == "") || (info.Items[num].Name != str))
                        {
                            num++;
                            continue;
                        }
                        item = info.Items[num];
                    }
                    if (item == null)
                    {
                        item = new ObjectInfo {
                            Name = str,
                            Text = str
                        };
                        info.Items.Add(item);
                    }
                    info = item;
                    index++;
                    break;
                }
            }
            return info;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EnumItems(List<ObjectInfo> list)
        {
            list.Add(this);
            foreach (ObjectInfo info in this.z8vIAIIKAYE)
            {
                info.EnumItems(list);
            }
        }

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kvJIYyKFRTC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kvJIYyKFRTC = value;
        }

        public Type Object
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RMpIYuH1u3j as Type;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RMpIYuH1u3j = value;
        }

        internal MethodInfo Function
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RMpIYuH1u3j as MethodInfo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RMpIYuH1u3j = value;
        }

        public Bitmap Image
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ntcIYrdBphb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.ntcIYrdBphb = value;
                if (this.ntcIYrdBphb != null)
                {
                    Res.GetImages().Images.Add(this.ntcIYrdBphb, this.ntcIYrdBphb.GetPixel(0, 15));
                    this.ql9IYc6aCu2 = Res.GetImages().Images.Count - 1;
                }
            }
        }

        public int ImageIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ql9IYc6aCu2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.ql9IYc6aCu2 = value;
                if (this.ql9IYc6aCu2 != -1)
                {
                    this.ntcIYrdBphb = Res.GetImage(this.ql9IYc6aCu2);
                }
            }
        }

        public string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pLZIYJCvCXV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.pLZIYJCvCXV = value;
                if ((this.pLZIYJCvCXV == "") && (this.Object != null))
                {
                    this.pLZIYJCvCXV = "Objects," + this.Object.Name;
                }
            }
        }

        public int Flags
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.LV4IYz3kbpg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.LV4IYz3kbpg = value;
        }

        public bool MultiInsert
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dj7IAZkOFwo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dj7IAZkOFwo = value;
        }

        public bool Enabled
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.StVIA2LgVrD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.StVIA2LgVrD = value;
        }

        public List<ObjectInfo> Items =>
            this.z8vIAIIKAYE;
    }
}

