namespace FastReport
{
    using System;

    public interface IParent
    {
        void AddChild(Base child);
        bool CanContain(Base child);
        void GetChildObjects(ObjectCollection list);
        int GetChildOrder(Base child);
        void RemoveChild(Base child);
        void SetChildOrder(Base child, int order);
        void UpdateLayout(float dx, float dy);
    }
}

