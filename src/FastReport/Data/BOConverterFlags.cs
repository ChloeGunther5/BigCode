namespace FastReport.Data
{
    using System;

    [Flags]
    public enum BOConverterFlags
    {
        public const BOConverterFlags None = BOConverterFlags.None;,
        public const BOConverterFlags AllowFields = BOConverterFlags.AllowFields;,
        public const BOConverterFlags BrowsableOnly = BOConverterFlags.BrowsableOnly;
    }
}

