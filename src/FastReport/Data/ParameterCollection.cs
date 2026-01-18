namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class ParameterCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ParameterCollection(Base owner) : base(owner)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(ParameterCollection source)
        {
            base.Clear();
            foreach (Parameter parameter in source)
            {
                Parameter parameter2 = new Parameter(parameter.Name);
                base.Add(parameter2);
                parameter2.DataType = parameter.DataType;
                parameter2.Value = parameter.Value;
                parameter2.Expression = parameter.Expression;
                parameter2.Description = parameter.Description;
                parameter2.Parameters.Assign(parameter.Parameters);
            }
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
        public Parameter FindByName(string name)
        {
            Parameter parameter2;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Parameter current = (Parameter) enumerator.Current;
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

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void IaM23DBoiUP(ParameterCollection  )
        {
            SortedList<string, Parameter> list = new SortedList<string, Parameter>();
            this.UM923FUu29O(this, list);
            SortedList<string, Parameter> list2 = new SortedList<string, Parameter>();
            this.UM923FUu29O( , list2);
            foreach (KeyValuePair<string, Parameter> pair in list2)
            {
                if (list.ContainsKey(pair.Key))
                {
                    list[pair.Key].Value = pair.Value.Value;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void qqW23q9JmN3(Parameter  )
        {
            int index = base.IndexOf( );
            if (index > 0)
            {
                base.RemoveAt(index);
                base.Insert(index - 1,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void RkL23KyqcJa(Parameter  )
        {
            int index = base.IndexOf( );
            if ((index != -1) && (index < (base.Count - 1)))
            {
                base.RemoveAt(index);
                base.Insert(index + 1,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UM923FUu29O(ParameterCollection  , SortedList<string, Parameter> PoZ7TMATp7IIujeln1T)
        {
            foreach (Parameter parameter in  )
            {
                PoZ7TMATp7IIujeln1T.Add(parameter.FullName, parameter);
                this.UM923FUu29O(parameter.Parameters, PoZ7TMATp7IIujeln1T);
            }
        }

        public Parameter this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as Parameter;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

