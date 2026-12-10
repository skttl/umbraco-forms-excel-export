# Umbraco Forms Excel Export

![Umbraco Forms Excel Export logo](docs/logo.png)

Umbraco Forms Excel Export adds native `.xlsx` exports to Umbraco Forms. It
registers two export types in the existing Forms export menu and streams the
workbook directly to the browser. No configuration is required.

The exported workbook contains an `Entries` worksheet with the columns and
records selected by the standard Umbraco Forms export filters.

## Export types

- **Excel** preserves dates, booleans, and safe integer values as native Excel
  cells. Other values are written as text, and fields with multiple values are
  joined with commas.
- **Excel (display values)** writes values as text and replaces stored prevalue
  keys with their captions. This is useful for fields such as dropdowns,
  checkboxes, and radio buttons where the value shown to an editor differs from
  the stored value.

The package writes workbooks as a stream, so it does not need to build the
entire file in memory before the download starts. It also checks Excel's limits
for rows, columns, and cell length and reports an error instead of creating an
invalid workbook.

## Date formats

**Excel** writes date values, including Created and Last edited, as sortable
Excel dates. **Excel (display values)** writes dates as text. To display
16 May 2024 at 09:49:54 as `16-05-2024 09:49:54` in both exports, add this
section to your site's `appsettings.json`:

```json
{
  "Umbraco": {
    "Community": {
      "FormsExcelExport": {
        "ExcelDateTimeFormat": "dd-mm-yyyy hh:mm:ss",
        "DateTimeFormat": "dd-MM-yyyy HH:mm:ss"
      }
    }
  }
}
```

The package registers both settings with the site's generated JSON schema for editor completion.
Both settings are optional. `ExcelDateTimeFormat` uses Excel number-format
syntax and defaults to `yyyy-mm-dd hh:mm:ss`. `DateTimeFormat` uses .NET
date/time format strings with the invariant culture. Its default is the
invariant general date/time format. Dates already stored as strings are
exported as supplied.

## Supported versions

- Package version 17.x supports Umbraco Forms 17.
- Package version 18.x supports Umbraco Forms 18.
- Package version 19.x supports Umbraco Forms 19 on .NET 11.

Install the package version that matches the major version of Umbraco Forms in
your site.

```shell
dotnet add package Umbraco.Community.Forms.ExcelExport
```

After installation, the two Excel options appear alongside the built-in export
types in Umbraco Forms.

## License

This package is licensed under the MIT License. See [LICENSE](LICENSE) for
details.

## Links

- [Documentation](https://github.com/skttl/umbraco-forms-excel-export#readme)
- [Issues](https://github.com/skttl/umbraco-forms-excel-export/issues)
- [Repository](https://github.com/skttl/umbraco-forms-excel-export)
