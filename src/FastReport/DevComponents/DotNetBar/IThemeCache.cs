namespace FastReport.DevComponents.DotNetBar
{
    internal interface IThemeCache
    {
        FastReport.DevComponents.DotNetBar.ThemeWindow ThemeWindow { get; }

        FastReport.DevComponents.DotNetBar.ThemeRebar ThemeRebar { get; }

        FastReport.DevComponents.DotNetBar.ThemeToolbar ThemeToolbar { get; }

        FastReport.DevComponents.DotNetBar.ThemeHeader ThemeHeader { get; }

        FastReport.DevComponents.DotNetBar.ThemeScrollBar ThemeScrollBar { get; }

        FastReport.DevComponents.DotNetBar.ThemeExplorerBar ThemeExplorerBar { get; }

        FastReport.DevComponents.DotNetBar.ThemeProgress ThemeProgress { get; }

        FastReport.DevComponents.DotNetBar.ThemeButton ThemeButton { get; }
    }
}

