namespace FastReport
{
    using FastReport.Design;
    using FastReport.Export.Email;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    [ToolboxItem(true), ToolboxBitmap(typeof(Report), "Resources.EnvironmentSettings.bmp")]
    public class EnvironmentSettings : Component
    {
        [Description("Occurs after the database connection is established."), SRCategory("Report")]
        public event AfterDatabaseLoginEventHandler AfterDatabaseLogin
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.ReportSettings.AfterDatabaseLogin += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.ReportSettings.AfterDatabaseLogin -= value;
            }
        }

        [SRCategory("Designer"), Description("Occurs when the report designer is about to show the 'Open' dialog.")]
        public event OpenSaveDialogEventHandler CustomOpenDialog
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.DesignerSettings.CustomOpenDialog += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.DesignerSettings.CustomOpenDialog -= value;
            }
        }

        [Description("Occurs when the report designer is about to load the report."), SRCategory("Designer")]
        public event OpenSaveReportEventHandler CustomOpenReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.DesignerSettings.CustomOpenReport += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.DesignerSettings.CustomOpenReport -= value;
            }
        }

        [Description("Occurs when previewing a report from the designer."), SRCategory("Designer")]
        public event EventHandler CustomPreviewReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.DesignerSettings.CustomPreviewReport += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.DesignerSettings.CustomPreviewReport -= value;
            }
        }

        [Description("Occurs when the report designer is about to show the 'Save' dialog."), SRCategory("Designer")]
        public event OpenSaveDialogEventHandler CustomSaveDialog
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.DesignerSettings.CustomSaveDialog += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.DesignerSettings.CustomSaveDialog -= value;
            }
        }

        [SRCategory("Designer"), Description("Occurs when the report designer is about to save the report.")]
        public event OpenSaveReportEventHandler CustomSaveReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.DesignerSettings.CustomSaveReport += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.DesignerSettings.CustomSaveReport -= value;
            }
        }

        [Description("Occurs when database connection is about to open."), SRCategory("Report")]
        public event DatabaseLoginEventHandler DatabaseLogin
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.ReportSettings.DatabaseLogin += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.ReportSettings.DatabaseLogin -= value;
            }
        }

        [Description("Occurs when the designer is loaded.")]
        public event EventHandler DesignerLoaded
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.DesignerSettings.DesignerLoaded += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.DesignerSettings.DesignerLoaded -= value;
            }
        }

        [Description("Occurs when discovering the business object's structure."), SRCategory("Report")]
        public event FilterPropertiesEventHandler FilterBusinessObjectProperties
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.ReportSettings.FilterBusinessObjectProperties += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.ReportSettings.FilterBusinessObjectProperties -= value;
            }
        }

        [SRCategory("Designer"), Description("Occurs when getting available table names from the connection.")]
        public event FilterConnectionTablesEventHandler FilterConnectionTables
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.DesignerSettings.FilterConnectionTables += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.DesignerSettings.FilterConnectionTables -= value;
            }
        }

        [Description("Occurs after closing a progress window."), SRCategory("Report")]
        public event EventHandler FinishProgress
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.ReportSettings.FinishProgress += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.ReportSettings.FinishProgress -= value;
            }
        }

        [SRCategory("Report"), Description("Occurs when determining the kind of business object's property.")]
        public event GetPropertyKindEventHandler GetBusinessObjectPropertyKind
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.ReportSettings.GetBusinessObjectPropertyKind += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.ReportSettings.GetBusinessObjectPropertyKind -= value;
            }
        }

        [Description("Occurs when object is inserted in the designer."), SRCategory("Designer")]
        public event ObjectInsertedEventHandler ObjectInserted
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.DesignerSettings.ObjectInserted += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.DesignerSettings.ObjectInserted -= value;
            }
        }

        [Description("Occurs when progress state is changed."), SRCategory("Report")]
        public event ProgressEventHandler Progress
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.ReportSettings.Progress += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.ReportSettings.Progress -= value;
            }
        }

        [Description("Occurs when report is loaded in the designer."), SRCategory("Designer")]
        public event ReportLoadedEventHandler ReportLoaded
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.DesignerSettings.ReportLoaded += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.DesignerSettings.ReportLoaded -= value;
            }
        }

        [Description("Occurs before displaying a progress window."), SRCategory("Report")]
        public event EventHandler StartProgress
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                Config.ReportSettings.StartProgress += value;
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                Config.ReportSettings.StartProgress -= value;
            }
        }

        [SRCategory("UI"), Description("UI style of the designer and preview window.")]
        public FastReport.Utils.UIStyle UIStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                Config.UIStyle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                Config.UIStyle = value;
        }

        [DefaultValue(true), SRCategory("UI"), Description("Indicates whether the Ribbon-style window should be used.")]
        public bool UseRibbonUI
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                Config.UseRibbon;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                Config.UseRibbon = value;
        }

        [Description("The report settings.")]
        public FastReport.ReportSettings ReportSettings
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                Config.ReportSettings;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                Config.ReportSettings = value;
        }

        [Description("The designer settings.")]
        public FastReport.Design.DesignerSettings DesignerSettings
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                Config.DesignerSettings;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                Config.DesignerSettings = value;
        }

        [Description("The preview settings.")]
        public FastReport.PreviewSettings PreviewSettings
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                Config.PreviewSettings;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                Config.PreviewSettings = value;
        }

        [Description("The email settings.")]
        public FastReport.Export.Email.EmailSettings EmailSettings
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                Config.EmailSettings;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                Config.EmailSettings = value;
        }
    }
}

