namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class ConditionCollection : CollectionBase, IFRSerializable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Add(HighlightCondition value) => 
            (value != null) ? base.List.Add(value) : -1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRange(HighlightCondition[] range)
        {
            foreach (HighlightCondition condition in range)
            {
                this.Add(condition);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(ConditionCollection collection)
        {
            base.Clear();
            foreach (HighlightCondition condition in collection)
            {
                this.Add(condition.Clone());
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(HighlightCondition value) => 
            base.List.Contains(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader)
        {
            base.Clear();
            while (reader.NextItem())
            {
                HighlightCondition condition = new HighlightCondition();
                reader.Read(condition);
                this.Add(condition);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            ConditionCollection conditions = obj as ConditionCollection;
            if ((conditions == null) || (base.Count != conditions.Count))
            {
                return false;
            }
            for (int i = 0; i < base.Count; i++)
            {
                if (!this[i].Equals(conditions[i]))
                {
                    return false;
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            base.GetHashCode();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(HighlightCondition value) => 
            base.List.IndexOf(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Insert(int index, HighlightCondition value)
        {
            if (value != null)
            {
                base.List.Insert(index, value);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Remove(HighlightCondition value)
        {
            if (this.Contains(value))
            {
                base.List.Remove(value);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer)
        {
            writer.ItemName = "Highlight";
            foreach (HighlightCondition condition in this)
            {
                writer.Write(condition);
            }
        }

        public HighlightCondition this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as HighlightCondition;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

