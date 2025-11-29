using ClosedXML.Excel;
using HRPortal.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OfficeOpenXml;
using System.Data;

namespace HRPortal.Controllers
{
    [Route("api/[controller]/[action]")]
    public class DocumentsController : Controller
    {
        private readonly IExportDataService _exportDataService;
        public DocumentsController(IExportDataService exportDataService)
        {
            _exportDataService = exportDataService;
        }


        // GET: DocumentsController/Create
        public ActionResult Create()
        {
            var employees = _exportDataService.GetCurrentData();

            string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "exports");
            Directory.CreateDirectory(folder);

            string fileName = $"Employees_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string fullPath = Path.Combine(folder, fileName);

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Employees");

                // ===== TITLE =====
                ws.Cell("A1").Value = "Employee Export Report";
                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.FontSize = 14;

                // ===== METADATA =====
                ws.Cell("A2").Value = "Exported Time:";
                ws.Cell("B2").Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                ws.Cell("A3").Value = "Department Filter:";
                //ws.Cell("B3").Value = department ?? "All";

                // ===== TABLE HEADERS =====
                int headerRow = 5;
                ws.Cell(headerRow, 1).Value = "Employee ID";
                ws.Cell(headerRow, 2).Value = "Full Name";
                ws.Cell(headerRow, 3).Value = "Position";
                ws.Cell(headerRow, 4).Value = "Department";
                ws.Cell(headerRow, 5).Value = "Hire Date";
                ws.Cell(headerRow, 6).Value = "Email";
                ws.Cell(headerRow, 7).Value = "Phone";
                ws.Cell(headerRow, 8).Value = "Salary";

                ws.Range(headerRow, 1, headerRow, 8).Style.Font.Bold = true;

                // ===== DATA =====
                int row = headerRow + 1;
                foreach (var e in employees)
                {
                    ws.Cell(row, 1).Value = e.EmployeeID;
                    ws.Cell(row, 2).Value = e.FullName;
                    ws.Cell(row, 3).Value = e.Position;
                    ws.Cell(row, 4).Value = e.Department;
                    //ws.Cell(row, 5).Value = e.HireDate;
                    ws.Cell(row, 6).Value = e.Email;
                    ws.Cell(row, 7).Value = e.Phone;
                    ws.Cell(row, 8).Value = e.Salary;
                    row++;
                }

                // ===== SIGNATURE =====
                ws.Cell(row + 2, 1).Value = "Signature:";
                ws.Cell(row + 2, 2).Value = "________________________";

                ws.Columns().AdjustToContents();

                wb.SaveAs(fullPath);
            }

            string url = $"/exports/{fileName}";
            return Ok(new { url });
        }

    }
}
