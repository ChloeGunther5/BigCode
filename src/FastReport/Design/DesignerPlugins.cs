namespace FastReport.Design
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    public static class DesignerPlugins
    {
        internal static List<Type> dvGID5FIEHR = new List<Type>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Add(Type plugin)
        {
            if (dvGID5FIEHR.IndexOf(plugin) == -1)
            {
                dvGID5FIEHR.Add(plugin);
            }
        }
    }
}

