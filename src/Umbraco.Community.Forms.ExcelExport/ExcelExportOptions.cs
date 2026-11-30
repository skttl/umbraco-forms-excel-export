namespace Umbraco.Community.Forms.ExcelExport;

public sealed class ExcelExportOptions
{
    public const string SectionName = "Umbraco:Community:FormsExcelExport";

    public string ExcelDateTimeFormat { get; set; } = "yyyy-mm-dd hh:mm:ss";

    public string? DateTimeFormat { get; set; }
}
