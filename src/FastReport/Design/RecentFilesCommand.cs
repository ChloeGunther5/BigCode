namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class RecentFilesCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal RecentFilesCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontShowRecentFiles && (base.Designer.MdiMode || !ReferenceEquals(base.XIEIFSiCiiU(), null));

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void MYIIFC6Ig91(string  )
        {
            if (!string.IsNullOrEmpty( ))
            {
                if (base.Designer.RecentFiles.IndexOf( ) != -1)
                {
                    base.Designer.RecentFiles.RemoveAt(base.Designer.RecentFiles.IndexOf( ));
                }
                base.Designer.RecentFiles.Add( );
                while (base.Designer.RecentFiles.Count > 8)
                {
                    base.Designer.RecentFiles.RemoveAt(0);
                }
            }
        }
    }
}

