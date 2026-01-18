namespace FastReport.Design
{
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    [DefaultMember("Item")]
    public class PluginCollection : CollectionBase
    {
        private Designer Vln1lS78Xn;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PluginCollection(Designer designer)
        {
            this.Vln1lS78Xn = designer;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void A0U1IGyrYx(object  )
        {
            foreach (IDesignerPlugin plugin in this)
            {
                if (!ReferenceEquals(plugin,  ))
                {
                    plugin.UpdateContent();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public IDesignerPlugin Find(string pluginName)
        {
            IDesignerPlugin plugin2;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        IDesignerPlugin current = (IDesignerPlugin) enumerator.Current;
                        if (current.PluginName != pluginName)
                        {
                            continue;
                        }
                        plugin2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return plugin2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public IDesignerPlugin FindType(string typeName)
        {
            IDesignerPlugin plugin2;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        IDesignerPlugin current = (IDesignerPlugin) enumerator.Current;
                        if (current.GetType().ToString() != typeName)
                        {
                            continue;
                        }
                        plugin2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return plugin2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void fve4cgDgvX(IDesignerPlugin  )
        {
            base.List.Remove( );
             .SaveState();
            if (  is IDisposable)
            {
                (  as IDisposable).Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal IDesignerPlugin HN51Y2U6mn(int index) => 
            base.List[index] as IDesignerPlugin;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void huL4BqdMFs(IDesignerPlugin  )
        {
            if (base.List.IndexOf( ) == -1)
            {
                base.List.Add( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void iMr1g50uGP()
        {
            foreach (IDesignerPlugin plugin in this)
            {
                plugin.Localize();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void jFL1VRQQ5p()
        {
            foreach (IDesignerPlugin plugin in this)
            {
                plugin.UpdateUIStyle();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void k0F1oeaMhg()
        {
            foreach (IDesignerPlugin plugin in this)
            {
                plugin.SaveState();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void kaG1pD0gDj()
        {
            foreach (IDesignerPlugin plugin in this)
            {
                plugin.RestoreState();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void mIq12MBCb4()
        {
            foreach (IDesignerPlugin plugin in this)
            {
                plugin.Unlock();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void o1L4JDeX5V(Type[]  )
        {
            if (  != null)
            {
                foreach (Type type in  )
                {
                    this.xbq4rbcnCX(type);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void PRh1ZQRTKX()
        {
            foreach (IDesignerPlugin plugin in this)
            {
                plugin.Lock();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void qej4ua0Cwt(IDesignerPlugin[]  )
        {
            if (  != null)
            {
                foreach (IDesignerPlugin plugin in  )
                {
                    this.huL4BqdMFs(plugin);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void sm74yJZFVT(Type[]  )
        {
            if (  != null)
            {
                foreach (Type type in  )
                {
                    this.u4p46mLfOx(type);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal IDesignerPlugin u4p46mLfOx(Type  )
        {
            IDesignerPlugin plugin3;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        IDesignerPlugin current = (IDesignerPlugin) enumerator.Current;
                        if (!(current.GetType() ==  ))
                        {
                            continue;
                        }
                        plugin3 = current;
                    }
                    else
                    {
                        object[] args = new object[] { this.Vln1lS78Xn };
                        IDesignerPlugin plugin2 = Activator.CreateInstance( , args) as IDesignerPlugin;
                        this.huL4BqdMFs(plugin2);
                        return plugin2;
                    }
                    break;
                }
            }
            return plugin3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void WDC4zhULBv(object  )
        {
            foreach (IDesignerPlugin plugin in this)
            {
                if (!ReferenceEquals(plugin,  ))
                {
                    plugin.SelectionChanged();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void xbq4rbcnCX(Type  )
        {
            for (int i = 0; i < base.Count; i++)
            {
                IDesignerPlugin plugin = this.HN51Y2U6mn(i);
                if (plugin.GetType() ==  )
                {
                    this.fve4cgDgvX(plugin);
                    return;
                }
            }
        }
    }
}

