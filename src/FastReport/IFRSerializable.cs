namespace FastReport
{
    using FastReport.Utils;
    using System;

    public interface IFRSerializable
    {
        void Deserialize(FRReader reader);
        void Serialize(FRWriter writer);
    }
}

