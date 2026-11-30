namespace Umbraco.Community.Forms.ExcelExport;

public sealed class ExcelExportOptions
{
    public string ExcelDateTimeFormat { get; set; } = "yyyy-mm-dd hh:mm:ss";

    public string? DateTimeFormat { get; set; }
}
