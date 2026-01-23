namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;

    internal class ShortcutTableEntry
    {
        public eShortcut Shortcut;
        public Hashtable Items;

        public ShortcutTableEntry(eShortcut key);
        public override int GetHashCode();
    }
}

