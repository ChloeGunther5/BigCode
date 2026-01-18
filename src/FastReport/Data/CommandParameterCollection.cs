namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class CommandParameterCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public CommandParameterCollection(Base owner) : base(owner)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string CreateUniqueName(string name)
        {
            string str = name;
            for (int i = 1; this.FindByName(name) != null; i++)
            {
                name = str + i.ToString();
            }
            return name;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CommandParameter FindByName(string name)
        {
            CommandParameter parameter2;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        CommandParameter current = (CommandParameter) enumerator.Current;
                        if (current.Name != name)
                        {
                            continue;
                        }
                        parameter2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return parameter2;
        }

        public CommandParameter this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as CommandParameter;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

