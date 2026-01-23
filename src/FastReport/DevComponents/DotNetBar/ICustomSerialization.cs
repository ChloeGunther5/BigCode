namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public interface ICustomSerialization
    {
        event SerializeItemEventHandler DeserializeItem;

        event SerializeItemEventHandler SerializeItem;

        void InvokeDeserializeItem(SerializeItemEventArgs e);
        void InvokeSerializeItem(SerializeItemEventArgs e);

        bool HasSerializeItemHandlers { get; }

        bool HasDeserializeItemHandlers { get; }
    }
}

