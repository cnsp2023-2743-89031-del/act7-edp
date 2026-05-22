using Excel = Microsoft.Office.Interop.Excel;
using System;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FujiPootInformationSystem
{
    public class ExcelReportExporter
    {
        public void Export(DataTable table, string reportTitle)
        {
            if (table == null || table.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Excel.Application excelApp = null!;
            Excel.Workbook workbook = null!;
            Excel.Worksheet worksheet = null!;
            Excel.Range headerRange = null!;
            Excel.Range titleRange = null!;
            Excel.Range tableRange = null!;
            Excel.ChartObjects chartObjects = null!;
            Excel.ChartObject chartObject = null!;
            Excel.Chart chart = null!;

            try
            {
                excelApp = new Excel.Application();
                workbook = excelApp.Workbooks.Add();
                worksheet = (Excel.Worksheet)workbook.Worksheets[1];

                worksheet.Name = "Report";

                // Header
                worksheet.Cells[1, 1] = "FujiPoot Information System";
                worksheet.Cells[2, 1] = reportTitle;
                worksheet.Cells[3, 1] = "Generated Date:";
                worksheet.Cells[3, 2] = DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt");

                headerRange = worksheet.Range["A1", "F1"];
                headerRange.Merge();
                headerRange.Font.Bold = true;
                headerRange.Font.Size = 18;
                headerRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                titleRange = worksheet.Range["A2", "F2"];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 14;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                // Column headers
                int startRow = 5;
                for (int col = 0; col < table.Columns.Count; col++)
                {
                    worksheet.Cells[startRow, col + 1] = table.Columns[col].ColumnName;
                }

                // Data rows
                for (int row = 0; row < table.Rows.Count; row++)
                {
                    for (int col = 0; col < table.Columns.Count; col++)
                    {
                        worksheet.Cells[startRow + row + 1, col + 1] = table.Rows[row][col]?.ToString();
                    }
                }

                int lastRow = startRow + table.Rows.Count;
                int lastCol = table.Columns.Count;

                tableRange = worksheet.Range[
                    worksheet.Cells[startRow, 1],
                    worksheet.Cells[lastRow, lastCol]
                ];

                tableRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                tableRange.Columns.AutoFit();

                Excel.Range headerTableRange = worksheet.Range[
                    worksheet.Cells[startRow, 1],
                    worksheet.Cells[startRow, lastCol]
                ];
                headerTableRange.Font.Bold = true;
                headerTableRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightSteelBlue);

                // Signature placeholder
                int signatureRow = lastRow + 4;
                worksheet.Cells[signatureRow, 1] = "Prepared by:";
                worksheet.Cells[signatureRow + 2, 1] = "____________________________";
                worksheet.Cells[signatureRow + 3, 1] = "Signature over Printed Name";

                worksheet.Cells[signatureRow, 4] = "Checked by:";
                worksheet.Cells[signatureRow + 2, 4] = "____________________________";
                worksheet.Cells[signatureRow + 3, 4] = "Signature over Printed Name";

                // Simple chart
                int chartStartRow = signatureRow + 6;
                worksheet.Cells[chartStartRow, 1] = "Report Summary";
                worksheet.Cells[chartStartRow + 1, 1] = "Total Records";
                worksheet.Cells[chartStartRow + 1, 2] = table.Rows.Count;

                chartObjects = (Excel.ChartObjects)worksheet.ChartObjects(Type.Missing);
                chartObject = chartObjects.Add(350, (chartStartRow - 1) * 18, 360, 220);
                chart = chartObject.Chart;

                Excel.Range chartRange = worksheet.Range[
                    worksheet.Cells[chartStartRow + 1, 1],
                    worksheet.Cells[chartStartRow + 1, 2]
                ];

                chart.SetSourceData(chartRange);
                chart.ChartType = Excel.XlChartType.xlColumnClustered;
                chart.HasTitle = true;
                chart.ChartTitle.Text = reportTitle + " Summary";

                // Save file
                string fileName = reportTitle.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";
                string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                workbook.SaveAs(filePath);
                excelApp.Visible = true;

                MessageBox.Show("Excel report exported successfully.\n\nSaved to Desktop:\n" + fileName,
                    "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Excel export failed:\n" + ex.Message,
                    "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ReleaseObject(chart);
                ReleaseObject(chartObject);
                ReleaseObject(chartObjects);
                ReleaseObject(tableRange);
                ReleaseObject(titleRange);
                ReleaseObject(headerRange);
                ReleaseObject(worksheet);

                if ((object)workbook != null)
                {
                    // Do not close if Excel is visible for demo.
                }

                ReleaseObject(workbook);
                ReleaseObject(excelApp);
            }
        }

        private void ReleaseObject(object obj)
        {
            try
            {
                if (obj != null && Marshal.IsComObject(obj))
                {
                    Marshal.ReleaseComObject(obj);
                }
            }
            catch
            {
                // Ignore cleanup errors.
            }
        }
    }
}