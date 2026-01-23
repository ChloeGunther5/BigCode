namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public interface IPropertyGridLocalizer
    {
        string GetCategoryName(string categoryName);
        string GetErrorTooltipMessage(string message);
        string GetPropertyName(string propertyName);
    }
}

