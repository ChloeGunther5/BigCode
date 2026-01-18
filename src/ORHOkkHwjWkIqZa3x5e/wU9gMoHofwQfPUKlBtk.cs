namespace ORHOkkHwjWkIqZa3x5e
{
    using FastReport;
    using FastReport.Editor.Syntax.Parsers;
    using FastReport.Utils;
    using GE2K4By5Dc2nwQKnmIe;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Globalization;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;
    using System.Windows.Forms.Design;
    using System.Windows.Forms.PropertyGridInternal;
    using xKLp6a0vcGwTY2c71W7;

    internal class wU9gMoHofwQfPUKlBtk : PropertyGrid
    {
        private bool w6h2g1kHhkH;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public wU9gMoHofwQfPUKlBtk()
        {
            base.DrawFlatToolbar = true;
            base.PropertySort = PropertySort.Alphabetical;
            base.PropertyTabs.RemoveTabType(typeof(PropertiesTab));
            base.PropertyTabs.AddTabType(typeof(CYnrZiHpHuThAelONKX));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int Ddj2gSt5L39() => 
            (base.SelectedTab is CYnrZiHpHuThAelONKX) ? 0 : 1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void EuM2g7mwkpv(int  )
        {
            this.t172gnCoZ12( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void t172gnCoZ12(int  )
        {
            if ((  < 0) || (  >= base.PropertyTabs.Count))
            {
                throw new ArgumentException("Invalid tab index to select: " +  );
            }
            object[] args = new object[] { ((ToolStripButton[]) typeof(PropertyGrid).GetField("viewTabButtons", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(this))[ ], EventArgs.Empty };
            typeof(PropertyGrid).InvokeMember("OnViewTabButtonClick", BindingFlags.InvokeMethod | BindingFlags.NonPublic | BindingFlags.Instance, null, this, args);
        }

        [DefaultValue(false)]
        public bool Clg2giniaIS
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.w6h2g1kHhkH;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.w6h2g1kHhkH = value;
                if (value)
                {
                    base.PropertyTabs.AddTabType(typeof(eiSag8HMtXEb6TbGHWM));
                }
                else
                {
                    base.PropertyTabs.RemoveTabType(typeof(eiSag8HMtXEb6TbGHWM));
                }
            }
        }

        private class CYnrZiHpHuThAelONKX : PropertyTab
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            public override bool CanExtend(object  ) => 
                true;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override PropertyDescriptorCollection GetProperties(object  , Attribute[]  )
            {
                PropertyDescriptorCollection descriptors2 = new PropertyDescriptorCollection(null);
                foreach (PropertyDescriptor descriptor in TypeDescriptor.GetProperties( ))
                {
                    BrowsableAttribute attribute = descriptor.Attributes[typeof(BrowsableAttribute)] as BrowsableAttribute;
                    if (((attribute == null) || attribute.Browsable) && ((!(  is Base) || (!(  as Base).HasRestriction(Restrictions.DontModify) || (descriptor.Name == "Restrictions"))) && ((!(  is Base) || !(  as Base).HasRestriction(Restrictions.HideAllProperties)) && !descriptor.Name.EndsWith("Event"))))
                    {
                        descriptors2.Add(new wU9gMoHofwQfPUKlBtk.ENqcE0HLkdOXdjfKD87(descriptor));
                    }
                }
                return descriptors2;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext  , object  , Attribute[]  ) => 
                this.GetProperties( ,  );

            public override System.Drawing.Bitmap Bitmap =>
                Res.GetImage(0x4e);

            public override string TabName =>
                Res.Get("Designer,ToolWindow,Properties,PropertiesTab");
        }

        private class eiSag8HMtXEb6TbGHWM : PropertyTab
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            public override bool CanExtend(object  ) => 
                true;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override PropertyDescriptorCollection GetProperties(object  , Attribute[]  )
            {
                PropertyDescriptorCollection descriptors2 = new PropertyDescriptorCollection(null);
                foreach (PropertyDescriptor descriptor in TypeDescriptor.GetProperties( ))
                {
                    BrowsableAttribute attribute = descriptor.Attributes[typeof(BrowsableAttribute)] as BrowsableAttribute;
                    if (((attribute == null) || attribute.Browsable) && descriptor.Name.EndsWith("Event"))
                    {
                        descriptors2.Add(new wU9gMoHofwQfPUKlBtk.ISbotHH9cuHPLTVgKvR(descriptor));
                    }
                }
                return descriptors2;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext  , object  , Attribute[]  ) => 
                this.GetProperties( ,  );

            public override System.Drawing.Bitmap Bitmap =>
                Res.GetImage(0x4f);

            public override string TabName =>
                Res.Get("Designer,ToolWindow,Properties,EventsTab");
        }

        private class ENqcE0HLkdOXdjfKD87 : PropertyDescriptor
        {
            private PropertyDescriptor a1U2gvGwTLf;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public ENqcE0HLkdOXdjfKD87(PropertyDescriptor  ) : base( )
            {
                this.a1U2gvGwTLf =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override bool CanResetValue(object  ) => 
                this.a1U2gvGwTLf.CanResetValue( );

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override object GetValue(object  ) => 
                this.a1U2gvGwTLf.GetValue( );

            [MethodImpl(MethodImplOptions.NoInlining)]
            private string r0E2gOvbIHx()
            {
                CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
                Thread.CurrentThread.CurrentUICulture = Config.EngCultureInfo;
                string category = this.a1U2gvGwTLf.Category;
                Thread.CurrentThread.CurrentUICulture = currentUICulture;
                return (!Res.StringExists("Properties,Categories," + category) ? category : Res.Get("Properties,Categories," + category));
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override void ResetValue(object  )
            {
                this.a1U2gvGwTLf.ResetValue( );
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override void SetValue(object  , object  )
            {
                this.a1U2gvGwTLf.SetValue( ,  );
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public override bool ShouldSerializeValue(object  ) => 
                this.a1U2gvGwTLf.ShouldSerializeValue( );

            public override string Category =>
                this.r0E2gOvbIHx();

            public override string DisplayName =>
                this.a1U2gvGwTLf.DisplayName;

            public override string Description
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get
                {
                    string description;
                    try
                    {
                        description = ReflectionRepository.DescriptionHelper.GetDescription(this.ComponentType.GetProperty(this.Name));
                    }
                    catch
                    {
                        return this.a1U2gvGwTLf.Description;
                    }
                    return description;
                }
            }

            public override Type ComponentType =>
                this.a1U2gvGwTLf.ComponentType;

            public override bool IsReadOnly =>
                this.a1U2gvGwTLf.IsReadOnly;

            public override Type PropertyType =>
                this.a1U2gvGwTLf.PropertyType;
        }

        private class ISbotHH9cuHPLTVgKvR : wU9gMoHofwQfPUKlBtk.ENqcE0HLkdOXdjfKD87
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            public ISbotHH9cuHPLTVgKvR(PropertyDescriptor  ) : base( )
            {
            }

            public override string DisplayName =>
                base.DisplayName.Replace("Event", "");

            protected override Attribute[] AttributeArray
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get => 
                    new Attribute[] { new EditorAttribute(typeof(OqTjAxymYVH0NqR1L6Q), typeof(UITypeEditor)), new TypeConverterAttribute(typeof(aZHWEI07OQBiK5nr7dr)) };
                [MethodImpl(MethodImplOptions.NoInlining)]
                set => 
                    base.AttributeArray = value;
            }
        }
    }
}

