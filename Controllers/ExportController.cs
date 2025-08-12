using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Saga.Domain.Dtos.Attendances;
using Saga.Domain.Entities.Attendance;
using Saga.Domain.Entities.Employees;
using Saga.Domain.Enums;
using Saga.Domain.ViewModels.Attendances;
using Saga.Domain.ViewModels.Employees;
using Saga.WebApi.Infrastructures.Services;
using SidoAgung.WebApi.Common.Model;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.Threading;
using Saga.DomainShared.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Saga.WebApi.Infrastructures.Attributes;
using Saga.WebApi.Common.Model;
using System.Reflection.Metadata;

using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Colors = QuestPDF.Helpers.Colors;
using IContainer = QuestPDF.Infrastructure.IContainer;
using Document = QuestPDF.Fluent.Document;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;


namespace Saga.WebApi.Controllers;

[Route("wongnormal/[controller]/[action]")]
[ApiController]
[ApiLoggedIn]

public class ExportController(IRepositoryService _repositoryService) : ControllerBase
{

    #region ExportAttendanceTransaction
    [HttpPost("export-pdf")]
    public async Task<IActionResult> ExportAttendancePdf([FromBody] ExportRequest request)
    {
        try
        {
            var dataEmployee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var dataList = await _repositoryService.GetAttendanceTransactions(request.EmployeeKey);

            // Filter berdasarkan range tanggal
            var filteredData = dataList.AsQueryable();

            // Cek range tanggal adalah hari ini
            var today = DateTime.Today;
            bool isToday = request.StartDate.Date == today && request.EndDate.Date == today;

            // Cek range tanggal adalah default/kosong (DateTime.MinValue)
            bool isDefaultDate = request.StartDate == DateTime.MinValue && request.EndDate == DateTime.MinValue;

            // Jika range tanggal adalah hari ini ATAU tanggal default, maka ambil semua data
            if (isToday || isDefaultDate)
            {
                filteredData = dataList.AsQueryable();
            }
            else
            {
                // Jika ada range tanggal dan bukan hari ini, maka filter berdasarkan range
                filteredData = dataList
                    .Where(x => x.AbsenceTime.Date >= request.StartDate.Date &&
                               x.AbsenceTime.Date <= request.EndDate.Date)
                    .AsQueryable();
            }

            var finalData = filteredData
                .OrderBy(x => x.AbsenceTime)
                .ToList();

            if (!finalData.Any())
                return BadRequest("Data absensi tidak ditemukan dalam rentang tanggal yang diberikan.");

            QuestPDF.Settings.License = LicenseType.Community;

            using var stream = new MemoryStream();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);

                    page.Header().Column(col =>
                    {
                        col.Item().Text("LAPORAN ABSENSI KARYAWAN").FontSize(18).Bold().AlignCenter();
                        col.Item().Text($"Nama: {dataEmployee.FullName}").FontSize(12).AlignCenter();

                        // Tambahkan informasi periode
                        if (!isToday && !isDefaultDate)
                        {
                            col.Item().Text($"Periode: {request.StartDate:dd MMM yyyy} - {request.EndDate:dd MMM yyyy}")
                                .FontSize(10).AlignCenter();
                        }
                        else
                        {
                            col.Item().Text("Periode: Semua Data").FontSize(10).AlignCenter();
                        }
                    });

                    page.Content().PaddingTop(20).Column(col =>
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("No").Bold();
                                header.Cell().Element(CellStyle).Text("Tanggal").Bold();
                                header.Cell().Element(CellStyle).Text("In/Out").Bold();
                                header.Cell().Element(CellStyle).Text("Jam Absen").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container
                                        .Border(1)
                                        .Background(Colors.Grey.Lighten3)
                                        .Padding(8)
                                        .AlignCenter();
                                }
                            });

                            for (int i = 0; i < finalData.Count; i++)
                            {
                                var item = finalData[i];
                                var isEven = i % 2 == 0;

                                table.Cell().Element(c => RowStyle(c, isEven)).Text((i + 1).ToString()).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.AbsenceTime.ToUniversalTime().ToString("dd MMM yyyy")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.InOutMode.ToString()).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.AbsenceTime.ToUniversalTime().ToString("HH:mm")).AlignCenter();
                            }

                            static IContainer RowStyle(IContainer container, bool isEven)
                            {
                                var bg = isEven ? Colors.White : Colors.Grey.Lighten4;
                                return container.Border(1).Background(bg).Padding(6);
                            }
                        });

                        col.Item().PaddingTop(20).Text($"Total Absensi: {finalData.Count} Absensi").Bold();
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Dicetak pada: ");
                        text.Span($"{DateTime.Now:dd MMM yyyy HH:mm}").Bold();
                    });
                });
            });

            document.GeneratePdf(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanAbsensi_{dataEmployee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(stream.ToArray(), "application/pdf", fileName);

        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat PDF: {ex.Message}");
        }
    }

    [HttpPost("export-excel")]
    public async Task<IActionResult> ExportAttendanceExcel([FromBody] ExportRequest request)
    {
        try
        {
            var dataEmployee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var dataList = await _repositoryService.GetAttendanceTransactions(request.EmployeeKey);
             
            var filteredData = dataList.AsQueryable();
             
            var today = DateTime.Today;
            bool isToday = request.StartDate.Date == today && request.EndDate.Date == today;
             
            bool isDefaultDate = request.StartDate == DateTime.MinValue && request.EndDate == DateTime.MinValue;
             
            if (isToday || isDefaultDate)
            {
                filteredData = dataList.AsQueryable();
            }
            else
            { 
                filteredData = dataList
                    .Where(x => x.AbsenceTime.Date >= request.StartDate.Date &&
                               x.AbsenceTime.Date <= request.EndDate.Date)
                    .AsQueryable();
            }

            var finalData = filteredData
                .OrderBy(x => x.AbsenceTime)
                .ToList();

            if (!finalData.Any())
                return BadRequest("Data absensi tidak ditemukan dalam rentang tanggal yang diberikan.");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add($"Absensi {dataEmployee.FullName}");
             
            worksheet.Cell(1, 1).Value = "LAPORAN ABSENSI KARYAWAN";
            worksheet.Range("A1:D1").Merge();
            worksheet.Range("A1:D1").Style.Font.Bold = true;
            worksheet.Range("A1:D1").Style.Font.FontSize = 14;
            worksheet.Range("A1:D1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
             
            worksheet.Cell(2, 1).Value = $"Nama: {dataEmployee.FullName}";
            worksheet.Range("A2:D2").Merge();
            worksheet.Range("A2:D2").Style.Font.Bold = true;
            worksheet.Range("A2:D2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
             
            string periodeText = (!isToday && !isDefaultDate)
                ? $"Periode: {request.StartDate:dd MMM yyyy} - {request.EndDate:dd MMM yyyy}"
                : "Periode: Semua Data";
            worksheet.Cell(3, 1).Value = periodeText;
            worksheet.Range("A3:D3").Merge();
            worksheet.Range("A3:D3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
             
            var headerRange = worksheet.Range("A5:D5");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            worksheet.Cell(5, 1).Value = "No";
            worksheet.Cell(5, 2).Value = "Tanggal";
            worksheet.Cell(5, 3).Value = "In/Out";
            worksheet.Cell(5, 4).Value = "Jam Absen";
             
            for (int i = 0; i < finalData.Count; i++)
            {
                var row = i + 6; // Mulai dari baris 6
                var item = finalData[i];

                worksheet.Cell(row, 1).Value = i + 1;
                worksheet.Cell(row, 2).Value = item.AbsenceTime.ToUniversalTime().ToString("dd/MM/yyyy");
                worksheet.Cell(row, 3).Value = item.InOutMode.ToString();
                worksheet.Cell(row, 4).Value = item.AbsenceTime.ToUniversalTime().ToString("HH:mm");
                  
                var dataRange = worksheet.Range($"A{row}:D{row}");
                dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                 
                worksheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(row, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
             
            var totalRow = finalData.Count + 7;  
            worksheet.Cell(totalRow, 1).Value = $"Total Absensi: {finalData.Count} Absensi";
            worksheet.Range($"A{totalRow}:D{totalRow}").Merge();
            worksheet.Range($"A{totalRow}:D{totalRow}").Style.Font.Bold = true;
 
            var printRow = totalRow + 2;
            worksheet.Cell(printRow, 1).Value = $"Dicetak pada: {DateTime.Now:dd MMM yyyy HH:mm}";
            worksheet.Range($"A{printRow}:D{printRow}").Merge();
            worksheet.Range($"A{printRow}:D{printRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
 
            worksheet.Columns().AdjustToContents();
 
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"Absensi_{dataEmployee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat Excel: {ex.Message}");
        }
    }
    #endregion

    #region ExportOvertime
    [HttpPost("export-overtime-excel")]
    public async Task<IActionResult> ExportOvertimeExcel([FromBody] ExportRequest request)
    {
        try
        {
            var dataEmployee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var dataList = await _repositoryService.GetOvertimeLetters(request.EmployeeKey);

            var filteredData = dataList.AsQueryable();

            var today = DateTime.Today;
            bool isToday = request.StartDate.Date == today && request.EndDate.Date == today;
            bool isDefaultDate = request.StartDate == DateTime.MinValue && request.EndDate == DateTime.MinValue;

            if (isToday || isDefaultDate)
            {
                filteredData = dataList.AsQueryable();
            }
            else
            {
                var startDateOnly = DateOnly.FromDateTime(request.StartDate);
                var endDateOnly = DateOnly.FromDateTime(request.EndDate);

                filteredData = dataList
                    .Where(x => x.DateSubmission >= startDateOnly &&
                                x.DateSubmission <= endDateOnly)
                    .AsQueryable();

            }

            var finalData = filteredData.OrderBy(x => x.DateSubmission).ToList();

            if (!finalData.Any())
                return BadRequest("Data lembur tidak ditemukan dalam rentang tanggal yang diberikan.");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add($"Lembur {dataEmployee.FullName}");

            worksheet.Cell(1, 1).Value = "LAPORAN LEMBUR KARYAWAN";
            worksheet.Range("A1:E1").Merge();
            worksheet.Range("A1:E1").Style.Font.Bold = true;
            worksheet.Range("A1:E1").Style.Font.FontSize = 14;
            worksheet.Range("A1:E1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            worksheet.Cell(2, 1).Value = $"Nama: {dataEmployee.FullName}";
            worksheet.Range("A2:E2").Merge();
            worksheet.Range("A2:E2").Style.Font.Bold = true;
            worksheet.Range("A2:E2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            string periodeText = (!isToday && !isDefaultDate)
                ? $"Periode: {request.StartDate:dd MMM yyyy} - {request.EndDate:dd MMM yyyy}"
                : "Periode: Semua Data";
            worksheet.Cell(3, 1).Value = periodeText;
            worksheet.Range("A3:E3").Merge();
            worksheet.Range("A3:E3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var headerRange = worksheet.Range("A5:E5");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            worksheet.Cell(5, 1).Value = "No";
            worksheet.Cell(5, 2).Value = "Tanggal";
            worksheet.Cell(5, 3).Value = "Jam Mulai";
            worksheet.Cell(5, 4).Value = "Jam Selesai";
            worksheet.Cell(5, 5).Value = "Keperluan";

            for (int i = 0; i < finalData.Count; i++)
            {
                var row = i + 6;
                var item = finalData[i];

                worksheet.Cell(row, 1).Value = i + 1;
                worksheet.Cell(row, 2).Value = item.DateSubmission.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 3).Value = item.OvertimeIn.ToString("HH:mm");
                worksheet.Cell(row, 4).Value = item.OvertimeOut.ToString("HH:mm");
                worksheet.Cell(row, 5).Value = item.Description;

                var dataRange = worksheet.Range($"A{row}:E{row}");
                dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                worksheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(row, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            var totalRow = finalData.Count + 7;
            worksheet.Cell(totalRow, 1).Value = $"Total Lembur: {finalData.Count}";
            worksheet.Range($"A{totalRow}:E{totalRow}").Merge();
            worksheet.Range($"A{totalRow}:E{totalRow}").Style.Font.Bold = true;

            var printRow = totalRow + 2;
            worksheet.Cell(printRow, 1).Value = $"Dicetak pada: {DateTime.Now:dd MMM yyyy HH:mm}";
            worksheet.Range($"A{printRow}:E{printRow}").Merge();
            worksheet.Range($"A{printRow}:E{printRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"Lembur_{dataEmployee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat file Excel: {ex.Message}");
        }
    }

    [HttpPost("export-overtime-pdf")]
    public async Task<IActionResult> ExportOvertimePdf([FromBody] ExportRequest request)
    {
        try
        {
            var dataEmployee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var dataList = await _repositoryService.GetOvertimeLetters(request.EmployeeKey);

            var filteredData = dataList.AsQueryable();

            var today = DateTime.Today;
            bool isToday = request.StartDate.Date == today && request.EndDate.Date == today;
            bool isDefaultDate = request.StartDate == DateTime.MinValue && request.EndDate == DateTime.MinValue;

            if (isToday || isDefaultDate)
            {
                filteredData = dataList.AsQueryable();
            }
            else
            {
                var startDateOnly = DateOnly.FromDateTime(request.StartDate);
                var endDateOnly = DateOnly.FromDateTime(request.EndDate);

                filteredData = dataList
                    .Where(x => x.DateSubmission >= startDateOnly &&
                                x.DateSubmission <= endDateOnly)
                    .AsQueryable();

            }

            var finalData = filteredData.OrderBy(x => x.DateSubmission).ToList();

            if (!finalData.Any())
                return BadRequest("Data lembur tidak ditemukan dalam rentang tanggal yang diberikan.");

            QuestPDF.Settings.License = LicenseType.Community;

            using var stream = new MemoryStream();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);

                    page.Header().Column(col =>
                    {
                        col.Item().Text("LAPORAN LEMBUR KARYAWAN").FontSize(18).Bold().AlignCenter();
                        col.Item().Text($"Nama: {dataEmployee.FullName}").FontSize(12).AlignCenter();

                        if (!isToday && !isDefaultDate)
                        {
                            col.Item().Text($"Periode: {request.StartDate:dd MMM yyyy} - {request.EndDate:dd MMM yyyy}")
                                .FontSize(10).AlignCenter();
                        }
                        else
                        {
                            col.Item().Text("Periode: Semua Data").FontSize(10).AlignCenter();
                        }
                    });

                    page.Content().PaddingTop(20).Column(col =>
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(4);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("No").Bold();
                                header.Cell().Element(CellStyle).Text("Tanggal").Bold();
                                header.Cell().Element(CellStyle).Text("Jam Mulai").Bold();
                                header.Cell().Element(CellStyle).Text("Jam Selesai").Bold();
                                header.Cell().Element(CellStyle).Text("Keperluan").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container
                                        .Border(1)
                                        .Background(Colors.Grey.Lighten3)
                                        .Padding(8)
                                        .AlignCenter();
                                }
                            });

                            for (int i = 0; i < finalData.Count; i++)
                            {
                                var item = finalData[i];
                                var isEven = i % 2 == 0;

                                table.Cell().Element(c => RowStyle(c, isEven)).Text((i + 1).ToString()).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.DateSubmission.ToString("dd/MM/yyyy")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.OvertimeIn.ToString("HH:mm")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.OvertimeOut.ToString("HH:mm")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.Description).AlignLeft();
                            }

                            static IContainer RowStyle(IContainer container, bool isEven)
                            {
                                var bg = isEven ? Colors.White : Colors.Grey.Lighten4;
                                return container.Border(1).Background(bg).Padding(6);
                            }
                        });

                        col.Item().PaddingTop(20).Text($"Total Lembur: {finalData.Count}").Bold();
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Dicetak pada: ");
                        text.Span($"{DateTime.Now:dd MMM yyyy HH:mm}").Bold();
                    });
                });
            });

            document.GeneratePdf(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanLembur_{dataEmployee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(stream.ToArray(), "application/pdf", fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat PDF: {ex.Message}");
        }
    }
    #endregion

    #region ExportLeaves
    [HttpPost("export-leaves-pdf")]
    public async Task<IActionResult> ExportLeavesPdf([FromBody] ExportRequest request)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var leaves = await _repositoryService.GetLeaves(request.EmployeeKey);
            if (leaves == null || !leaves.Any())
                return BadRequest("Data cuti tidak ditemukan.");

            QuestPDF.Settings.License = LicenseType.Community;

            using var stream = new MemoryStream();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);

                    page.Header().Column(col =>
                    {
                        col.Item().Text("LAPORAN CUTI KARYAWAN").FontSize(18).Bold().AlignCenter();
                        col.Item().Text($"Nama: {employee.FullName}").FontSize(12).AlignCenter();
                    });

                    page.Content().PaddingTop(20).Column(col =>
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // No
                                columns.RelativeColumn(2); // Tgl Pengajuan
                                columns.RelativeColumn(3); // Periode
                                columns.RelativeColumn(2); // Jenis
                                columns.RelativeColumn(2); // Status
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("No").Bold();
                                header.Cell().Element(CellStyle).Text("Pengajuan").Bold();
                                header.Cell().Element(CellStyle).Text("Periode").Bold();
                                header.Cell().Element(CellStyle).Text("Jenis").Bold();
                                header.Cell().Element(CellStyle).Text("Status").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.Border(1).Background(Colors.Grey.Lighten3).Padding(6).AlignCenter();
                                }
                            });

                            for (int i = 0; i < leaves.Count; i++)
                            {
                                var item = leaves[i];
                                var isEven = i % 2 == 0;

                                table.Cell().Element(c => RowStyle(c, isEven)).Text((i + 1).ToString()).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.CreatedAt?.ToString("dd/MM/yyyy")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text($"{item.DateStart:dd MMM} - {item.DateEnd:dd MMM}").AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.LeaveCode).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.ApprovalStatus.ToString()).AlignCenter();
                            }

                            static IContainer RowStyle(IContainer container, bool isEven)
                            {
                                var bg = isEven ? Colors.White : Colors.Grey.Lighten4;
                                return container.Border(1).Background(bg).Padding(5);
                            }
                        });

                        col.Item().PaddingTop(20).Text($"Total Cuti: {leaves.Count}").Bold();
                    });

                    page.Footer().AlignCenter().Text($"Dicetak pada: {DateTime.Now:dd MMM yyyy HH:mm}");
                });
            });

            document.GeneratePdf(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanCuti_{employee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(stream.ToArray(), "application/pdf", fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat PDF: {ex.Message}");
        }
    }

    [HttpPost("export-leaves-excel")]
    public async Task<IActionResult> ExportLeavesExcel([FromBody] ExportRequest request)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var leaves = await _repositoryService.GetLeaves(request.EmployeeKey);
            if (leaves == null || !leaves.Any())
                return BadRequest("Data cuti tidak ditemukan.");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Data Cuti");

            worksheet.Cell(1, 1).Value = "No";
            worksheet.Cell(1, 2).Value = "Tanggal Pengajuan";
            worksheet.Cell(1, 3).Value = "Periode Cuti";
            worksheet.Cell(1, 4).Value = "Jenis Cuti";
            worksheet.Cell(1, 5).Value = "Status";

            for (int i = 0; i < leaves.Count; i++)
            {
                var row = i + 2;
                worksheet.Cell(row, 1).Value = i + 1;
                worksheet.Cell(row, 2).Value = leaves[i].CreatedAt?.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 3).Value = $"{leaves[i].DateStart:dd MMM} - {leaves[i].DateEnd:dd MMM}";
                worksheet.Cell(row, 4).Value = leaves[i].LeaveCode;
                worksheet.Cell(row, 5).Value = leaves[i].ApprovalStatus.ToString();
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanCuti_{employee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat Excel: {ex.Message}");
        }
    }
    #endregion

    #region ExportLatePermit
    [HttpPost("export-latepermits-pdf")]
    public async Task<IActionResult> ExportLatePermitsPdf([FromBody] ExportRequest request)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var data = await _repositoryService.GetLatePermits(request.EmployeeKey);
            if (data == null || !data.Any())
                return BadRequest("Data izin terlambat tidak ditemukan.");

            QuestPDF.Settings.License = LicenseType.Community;

            using var stream = new MemoryStream();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);

                    page.Header().Column(col =>
                    {
                        col.Item().Text("LAPORAN IZIN TERLAMBAT").FontSize(18).Bold().AlignCenter();
                        col.Item().Text($"Nama: {employee.FullName}").FontSize(12).AlignCenter();
                    });

                    page.Content().PaddingTop(20).Column(col =>
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // No
                                columns.RelativeColumn(2); // No Surat
                                columns.RelativeColumn(3); // Tanggal
                                columns.RelativeColumn(2); // Jam Masuk
                                columns.RelativeColumn(4); // Keterangan
                                columns.RelativeColumn(2); // Status
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("No").Bold();
                                header.Cell().Element(CellStyle).Text("No Surat").Bold();
                                header.Cell().Element(CellStyle).Text("Tanggal").Bold();
                                header.Cell().Element(CellStyle).Text("Jam Masuk").Bold();
                                header.Cell().Element(CellStyle).Text("Keterangan").Bold();
                                header.Cell().Element(CellStyle).Text("Status").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.Border(1).Background(Colors.Grey.Lighten3).Padding(5).AlignCenter();
                                }
                            });

                            for (int i = 0; i < data.Count; i++)
                            {
                                var item = data[i];
                                var isEven = i % 2 == 0;

                                table.Cell().Element(c => RowStyle(c, isEven)).Text((i + 1).ToString()).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.Number).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.DateSubmission.ToString("dd/MM/yyyy")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.TimeIn.ToString("HH:mm")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.Description).AlignLeft();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.ApprovalStatus.ToString()).AlignCenter();
                            }

                            static IContainer RowStyle(IContainer container, bool isEven)
                            {
                                var bg = isEven ? Colors.White : Colors.Grey.Lighten4;
                                return container.Border(1).Background(bg).Padding(5);
                            }
                        });

                        col.Item().PaddingTop(20).Text($"Total: {data.Count} izin terlambat").Bold();
                    });

                    page.Footer().AlignCenter().Text($"Dicetak pada: {DateTime.Now:dd MMM yyyy HH:mm}");
                });
            });

            document.GeneratePdf(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanIzinTerlambat_{employee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(stream.ToArray(), "application/pdf", fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat PDF: {ex.Message}");
        }
    }


    [HttpPost("export-latepermits-excel")]
    public async Task<IActionResult> ExportLatePermitsExcel([FromBody] ExportRequest request)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var data = await _repositoryService.GetLatePermits(request.EmployeeKey);
            if (data == null || !data.Any())
                return BadRequest("Data izin terlambat tidak ditemukan.");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Izin Terlambat");

            worksheet.Cell(1, 1).Value = "No";
            worksheet.Cell(1, 2).Value = "No Surat";
            worksheet.Cell(1, 3).Value = "Tanggal";
            worksheet.Cell(1, 4).Value = "Jam Masuk";
            worksheet.Cell(1, 5).Value = "Keterangan";
            worksheet.Cell(1, 6).Value = "Status";

            for (int i = 0; i < data.Count; i++)
            {
                var row = i + 2;
                worksheet.Cell(row, 1).Value = i + 1;
                worksheet.Cell(row, 2).Value = data[i].Number;
                worksheet.Cell(row, 3).Value = data[i].DateSubmission.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 4).Value = data[i].TimeIn.ToString("HH:mm");
                worksheet.Cell(row, 5).Value = data[i].Description ?? "-";
                worksheet.Cell(row, 6).Value = data[i].ApprovalStatus.ToString();
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanIzinTerlambat_{employee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat Excel: {ex.Message}");
        }
    }

    #endregion

    #region ExportEarlyPermit
    [HttpPost("export-earlyoutpermits-pdf")]
    public async Task<IActionResult> ExportEarlyOutPermitsPdf([FromBody] ExportRequest request)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var data = await _repositoryService.GetEarlyOuts(request.EmployeeKey);
            if (data == null || !data.Any())
                return BadRequest("Data izin pulang lebih awal tidak ditemukan.");

            QuestPDF.Settings.License = LicenseType.Community;

            using var stream = new MemoryStream();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);

                    page.Header().Column(col =>
                    {
                        col.Item().Text("LAPORAN IZIN PULANG AWAL").FontSize(18).Bold().AlignCenter();
                        col.Item().Text($"Nama: {employee.FullName}").FontSize(12).AlignCenter();
                    });

                    page.Content().PaddingTop(20).Column(col =>
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // No
                                columns.RelativeColumn(2); // No Surat
                                columns.RelativeColumn(3); // Tanggal
                                columns.RelativeColumn(2); // Jam Keluar
                                columns.RelativeColumn(4); // Keterangan
                                columns.RelativeColumn(2); // Status
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("No").Bold();
                                header.Cell().Element(CellStyle).Text("No Surat").Bold();
                                header.Cell().Element(CellStyle).Text("Tanggal").Bold();
                                header.Cell().Element(CellStyle).Text("Jam Keluar").Bold();
                                header.Cell().Element(CellStyle).Text("Keterangan").Bold();
                                header.Cell().Element(CellStyle).Text("Status").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.Border(1).Background(Colors.Grey.Lighten3).Padding(5).AlignCenter();
                                }
                            });

                            for (int i = 0; i < data.Count; i++)
                            {
                                var item = data[i];
                                var isEven = i % 2 == 0;

                                table.Cell().Element(c => RowStyle(c, isEven)).Text((i + 1).ToString()).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.Number).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.DateSubmission.ToString("dd/MM/yyyy")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.TimeOut.ToString("HH:mm")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.Description).AlignLeft();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.ApprovalStatus.ToString()).AlignCenter();
                            }

                            static IContainer RowStyle(IContainer container, bool isEven)
                            {
                                var bg = isEven ? Colors.White : Colors.Grey.Lighten4;
                                return container.Border(1).Background(bg).Padding(5);
                            }
                        });

                        col.Item().PaddingTop(20).Text($"Total: {data.Count} izin pulang awal").Bold();
                    });

                    page.Footer().AlignCenter().Text($"Dicetak pada: {DateTime.Now:dd MMM yyyy HH:mm}");
                });
            });

            document.GeneratePdf(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanIzinPulangAwal_{employee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(stream.ToArray(), "application/pdf", fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat PDF: {ex.Message}");
        }
    }

    [HttpPost("export-earlyoutpermits-excel")]
    public async Task<IActionResult> ExportEarlyOutPermitsExcel([FromBody] ExportRequest request)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var data = await _repositoryService.GetEarlyOuts(request.EmployeeKey);
            if (data == null || !data.Any())
                return BadRequest("Data izin pulang lebih awal tidak ditemukan.");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Izin Pulang Awal");

            worksheet.Cell(1, 1).Value = "No";
            worksheet.Cell(1, 2).Value = "No Surat";
            worksheet.Cell(1, 3).Value = "Tanggal";
            worksheet.Cell(1, 4).Value = "Jam Keluar";
            worksheet.Cell(1, 5).Value = "Keterangan";
            worksheet.Cell(1, 6).Value = "Status";

            for (int i = 0; i < data.Count; i++)
            {
                var row = i + 2;
                worksheet.Cell(row, 1).Value = i + 1;
                worksheet.Cell(row, 2).Value = data[i].Number;
                worksheet.Cell(row, 3).Value = data[i].DateSubmission.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 4).Value = data[i].TimeOut.ToString("HH:mm");
                worksheet.Cell(row, 5).Value = data[i].Description ?? "-";
                worksheet.Cell(row, 6).Value = data[i].ApprovalStatus.ToString();
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanIzinPulangAwal_{employee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat Excel: {ex.Message}");
        }
    }


    #endregion

    #region ExportOutPermit
    [HttpPost("export-outpermits-pdf")]
    public async Task<IActionResult> ExportOutPermitsPdf([FromBody] ExportRequest request)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var data = await _repositoryService.GetOutPermits(request.EmployeeKey);
            if (data == null || !data.Any())
                return BadRequest("Data izin keluar tidak ditemukan.");

            QuestPDF.Settings.License = LicenseType.Community;

            using var stream = new MemoryStream();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);

                    page.Header().Column(col =>
                    {
                        col.Item().Text("LAPORAN IZIN KELUAR").FontSize(18).Bold().AlignCenter();
                        col.Item().Text($"Nama: {employee.FullName}").FontSize(12).AlignCenter();
                    });

                    page.Content().PaddingTop(20).Column(col =>
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // No
                                columns.RelativeColumn(2); // No Surat
                                columns.RelativeColumn(3); // Tanggal
                                columns.RelativeColumn(2); // Jam Keluar
                                columns.RelativeColumn(2); // Jam Kembali Kerja
                                columns.RelativeColumn(4); // Keterangan
                                columns.RelativeColumn(2); // Status
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("No").Bold();
                                header.Cell().Element(CellStyle).Text("No Surat").Bold();
                                header.Cell().Element(CellStyle).Text("Tanggal").Bold();
                                header.Cell().Element(CellStyle).Text("Jam Keluar").Bold();
                                header.Cell().Element(CellStyle).Text("Jam Kembali").Bold();
                                header.Cell().Element(CellStyle).Text("Keterangan").Bold();
                                header.Cell().Element(CellStyle).Text("Status").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.Border(1).Background(Colors.Grey.Lighten3).Padding(5).AlignCenter();
                                }
                            });

                            for (int i = 0; i < data.Count; i++)
                            {
                                var item = data[i];
                                var isEven = i % 2 == 0;

                                table.Cell().Element(c => RowStyle(c, isEven)).Text((i + 1).ToString()).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.Number).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.DateSubmission.ToString("dd/MM/yyyy")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.OutPermitSubmission.ToString("HH:mm")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.BackToWork.ToString("HH:mm")).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.Description).AlignLeft();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.ApprovalStatus.ToString()).AlignCenter();
                            }

                            static IContainer RowStyle(IContainer container, bool isEven)
                            {
                                var bg = isEven ? Colors.White : Colors.Grey.Lighten4;
                                return container.Border(1).Background(bg).Padding(5);
                            }
                        });

                        col.Item().PaddingTop(20).Text($"Total: {data.Count} izin keluar").Bold();
                    });

                    page.Footer().AlignCenter().Text($"Dicetak pada: {DateTime.Now:dd MMM yyyy HH:mm}");
                });
            });

            document.GeneratePdf(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanIzinKeluar_{employee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(stream.ToArray(), "application/pdf", fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat PDF: {ex.Message}");
        }
    }


    [HttpPost("export-outpermits-excel")]
    public async Task<IActionResult> ExportOutPermitsExcel([FromBody] ExportRequest request)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(request.EmployeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan.");

            var data = await _repositoryService.GetOutPermits(request.EmployeeKey);
            if (data == null || !data.Any())
                return BadRequest("Data izin keluar tidak ditemukan.");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Izin Keluar");

            worksheet.Cell(1, 1).Value = "No";
            worksheet.Cell(1, 2).Value = "No Surat";
            worksheet.Cell(1, 3).Value = "Tanggal";
            worksheet.Cell(1, 4).Value = "Jam Keluar";
            worksheet.Cell(1, 5).Value = "Jam Kembali";
            worksheet.Cell(1, 6).Value = "Keterangan";
            worksheet.Cell(1, 7).Value = "Status";

            for (int i = 0; i < data.Count; i++)
            {
                var row = i + 2;
                worksheet.Cell(row, 1).Value = i + 1;
                worksheet.Cell(row, 2).Value = data[i].Number;
                worksheet.Cell(row, 3).Value = data[i].DateSubmission.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 4).Value = data[i].OutPermitSubmission.ToString("HH:mm");
                worksheet.Cell(row, 5).Value = data[i].BackToWork.ToString("HH:mm");
                worksheet.Cell(row, 6).Value = data[i].Description ?? "-";
                worksheet.Cell(row, 7).Value = data[i].ApprovalStatus.ToString();
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanIzinKeluar_{employee.FullName}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat Excel: {ex.Message}");
        }
    }

    #endregion


    #region ExportEmployeeTeam
    [HttpPost("export-team-pdf")]
    public async Task<IActionResult> ExportEmployeeTeamPdf([FromBody] ExportRequest request)
    {
        try
        {
            // Validasi input
            if (request == null || request.EmployeeKey == Guid.Empty)
                return BadRequest("Request tidak valid atau EmployeeKey kosong.");

            var employee = await _repositoryService.GetEmployee(request.EmployeeKey);
            if (employee == null)
                return BadRequest("Data karyawan tidak ditemukan.");

            var teamData = await _repositoryService.GetListEmployeeTeam(employee);
            if (teamData == null || !teamData.Any())
                return BadRequest("Data tim tidak ditemukan untuk karyawan ini.");

            QuestPDF.Settings.License = LicenseType.Community;

            using var stream = new MemoryStream();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);

                    page.Header().Column(col =>
                    {
                        col.Item().Text("LAPORAN DATA TIM KARYAWAN").FontSize(18).Bold().AlignCenter(); 
                    });

                    page.Content().PaddingTop(20).Column(col =>
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); // No
                                columns.RelativeColumn(3); // Nama Lengkap
                                columns.RelativeColumn(2); // NIK
                                columns.RelativeColumn(2); // Posisi/Jabatan
                                columns.RelativeColumn(2); // Departemen
                                //columns.RelativeColumn(2); // Status
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("No").Bold();
                                header.Cell().Element(CellStyle).Text("Nama Lengkap").Bold();
                                header.Cell().Element(CellStyle).Text("NIK").Bold();
                                header.Cell().Element(CellStyle).Text("Posisi").Bold();
                                header.Cell().Element(CellStyle).Text("Departemen").Bold();
                                //header.Cell().Element(CellStyle).Text("Status").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container
                                        .Border(1)
                                        .Background(Colors.Grey.Lighten3)
                                        .Padding(6)
                                        .AlignCenter();
                                }
                            });

                            for (int i = 0; i < teamData.Count; i++)
                            {
                                var item = teamData[i];
                                var isEven = i % 2 == 0;

                                table.Cell().Element(c => RowStyle(c, isEven)).Text((i + 1).ToString()).AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text((item.FirstName + item.LastName) ?? "-").AlignLeft();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item.Code ?? "-").AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item?.Position?.Name ?? "-").AlignCenter();
                                table.Cell().Element(c => RowStyle(c, isEven)).Text(item?.Organization?.Name ?? "-").AlignCenter();
                                //table.Cell().Element(c => RowStyle(c, isEven)).Text(item.IsPresent == true ? "Aktif" : "Tidak Aktif").AlignCenter();
                            }

                            static IContainer RowStyle(IContainer container, bool isEven)
                            {
                                var bg = isEven ? Colors.White : Colors.Grey.Lighten4;
                                return container.Border(1).Background(bg).Padding(6);
                            }
                        });

                        col.Item().PaddingTop(20).Text($"Total Anggota Tim: {teamData.Count} Orang").Bold();
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Dicetak pada: ");
                        text.Span($"{DateTime.Now:dd MMM yyyy HH:mm}").Bold();
                    });
                });
            });

            document.GeneratePdf(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"LaporanTim_{employee.FullName?.Replace(" ", "")}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(stream.ToArray(), "application/pdf", fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat PDF: {ex.Message}");
        }
    }

    [HttpPost("export-team-excel")]
    public async Task<IActionResult> ExportEmployeeTeamExcel([FromBody] ExportRequest request)
    {
        try
        {
            // Validasi input
            if (request == null || request.EmployeeKey == Guid.Empty)
                return BadRequest("Request tidak valid atau EmployeeKey kosong.");

            var employee = await _repositoryService.GetEmployee(request.EmployeeKey);
            if (employee == null)
                return BadRequest("Data karyawan tidak ditemukan.");

            var teamData = await _repositoryService.GetListEmployeeTeam(employee);
            if (teamData == null || !teamData.Any())
                return BadRequest("Data tim tidak ditemukan untuk karyawan ini.");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add($"Tim {employee.FullName}");

            // Styling header
            var headerRange = worksheet.Range("A1:F1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Header
            worksheet.Cell(1, 1).Value = "No";
            worksheet.Cell(1, 2).Value = "Nama Lengkap";
            worksheet.Cell(1, 3).Value = "NIK";
            worksheet.Cell(1, 4).Value = "Posisi";
            worksheet.Cell(1, 5).Value = "Departemen";
            //worksheet.Cell(1, 6).Value = "Status";

            // Isi Data
            for (int i = 0; i < teamData.Count; i++)
            {
                var row = i + 2;
                var item = teamData[i];

                worksheet.Cell(row, 1).Value = i + 1;
                worksheet.Cell(row, 2).Value = (item.FirstName + item.LastName) ?? "-";
                worksheet.Cell(row, 3).Value = item.Code ?? "-";
                worksheet.Cell(row, 4).Value = item?.Position?.Name ?? "-";
                worksheet.Cell(row, 5).Value = item?.Organization?.Name ?? "-";
                //worksheet.Cell(row, 6).Value = item.IsPresent == true ? "Aktif" : "Tidak Aktif";

                // Alternating row colors
                if (i % 2 == 1)
                {
                    worksheet.Range($"A{row}:F{row}").Style.Fill.BackgroundColor = XLColor.LightBlue;
                }
            }

            // AutoFit kolom
            worksheet.Columns().AdjustToContents();

            // Add border to all data
            var dataRange = worksheet.Range($"A1:F{teamData.Count + 1}");
            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // Center align untuk kolom No, NIK, Posisi, Status
            worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Column(4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
           // worksheet.Column(6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Simpan ke memory stream
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"DataTim_{employee.FullName?.Replace(" ", "")}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        catch (Exception ex)
        {
            return BadRequest($"Gagal membuat Excel: {ex.Message}");
        }
    }
    #endregion


}
