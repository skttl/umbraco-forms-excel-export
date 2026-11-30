# Changelog

## 17.1.0 and 18.1.0 (2026-11-30)

- Fixed raw translation keys in the Forms export menu by serving the manifest
  and language files under `/App_Plugins/`. Danish translations now register
  for the neutral `da` culture. [Issue #1](https://github.com/skttl/umbraco-forms-excel-export/issues/1)
- Added configuration schema and editor completion under
  `Umbraco:Community:FormsExcelExport`.
- Added configurable date formats for native Excel dates and display-value
  text. System timestamps such as Created and Last edited now export as
  sortable date cells in **Excel**. [Issue #2](https://github.com/skttl/umbraco-forms-excel-export/issues/2)
