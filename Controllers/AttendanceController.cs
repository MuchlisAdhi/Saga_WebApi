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

namespace Saga.WebApi.Controllers;

[Route("wongnormal/[controller]/[action]")]
[ApiController]
[ApiLoggedIn]
public class AttendanceController(IRepositoryService _repositoryService) : ControllerBase
{
    [HttpGet("{employeekey}")]
    public async Task<IActionResult> GetEmployeeAttendance(Guid employeekey)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(employeekey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var attendance = await _repositoryService.GetAttendance(employee)
                ?? throw new Exception("Data kehadiran tidak ditemukan!");

            return Ok(attendance);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetScheduleEmployee(Guid employeekey)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(employeekey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var data = await _repositoryService.GetScheduleEmployee(employee)
                ?? throw new Exception("Data jadwal tidak ditemukan!");

            return Ok(new ApiResponse<ShiftDetail>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<ShiftDetail>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{attendantKey}")]
    public async Task<IActionResult> GetEmployeeAttendanceDetail(Guid attendantKey)
    {
        try
        {
            var data = await _repositoryService.GetAttendanceDetail(attendantKey)
                ?? throw new Exception("Data kehadiran tidak ditemukan!");

            return Ok(new ApiResponse<List<EmployeeAttendanceDetail>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EmployeeAttendanceDetail>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{employeekey}")]
    public async Task<IActionResult> GetListAttendanceTransactions(Guid employeekey)
    {
        try
        {
            var data = await _repositoryService.GetAttendanceTransactions(employeekey)
                ?? throw new Exception("Data kehadiran tidak ditemukan!");
            return Ok(new ApiResponse<List<AttendancePointApp>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        } 
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<AttendancePointApp>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }


    [HttpGet("{employeeKey}/{pageNumber:int}/{pageSize:int}")]
    public async Task<IActionResult> GetListAttendanceTransactionsPaging(Guid employeeKey, int pageNumber, int pageSize)
    {
        try
        {
            var data = await _repositoryService.GetAttendanceTransactionsPaging(employeeKey, pageNumber, pageSize)
                ?? throw new Exception("Data kehadiran tidak ditemukan!");

            return Ok(new ApiResponse<List<AttendancePointApp>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<AttendancePointApp>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{employeekey}")]
    public async Task<IActionResult> GetCheckListAttendances(Guid employeekey)
    {
        try
        {
            var data = await _repositoryService.GetCheckListAttendances(employeekey)
                ?? throw new Exception("Data kehadiran tidak ditemukan!");
            return Ok(new ApiResponse<List<AttendancePointApp>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<AttendancePointApp>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{attendantpointkey}")]
    public async Task<IActionResult> GetDetailAttendanceTransaction(Guid attendantpointkey)
    {
        try
        {
            var data = await _repositoryService.GetDetailAttendanceTransaction(attendantpointkey)
                ?? throw new Exception("Data detail kehadiran tidak ditemukan!");
            return Ok(new ApiResponse<AttendancePointAppForm>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<AttendancePointAppForm>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
         
    }



    [HttpGet("{employeekey}")]
    public async Task<IActionResult> GetEarlyOuts(Guid employeekey)
    {
        try
        {
            var data = await _repositoryService.GetEarlyOuts(employeekey)
                ?? throw new Exception("Data ijin tidak ditemukan!");

            return Ok(new ApiResponse<List<EarlyOutPermit>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EarlyOutPermit>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }
    [HttpGet("{earlyoutkey}")]
    public async Task<IActionResult> GetEarlyOutPermitDetail(Guid earlyoutkey)
    {
        try
        {
            var data = await _repositoryService.GetEarlyOutPermitForm(earlyoutkey);
            if (data == null)
            {
                return NotFound(new ApiResponse<EarlyOutPermit>
                {
                    StatusCode = HttpStatusCode.NotFound,
                    Message = string.Empty,
                    Data = null
                });
            }

            return Ok(new ApiResponse<EarlyOutPermit>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        } 
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EarlyOutPermit>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    } 

    [HttpGet("{employeekey}")]
    public async Task<IActionResult> GetLatePermits(Guid employeekey)
    {
        var data = await _repositoryService.GetLatePermits(employeekey);
        if (data == null)
        {
            return NotFound(new ApiResponse<List<LatePermit>>
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = string.Empty,
                Data = null
            });
        }

        return Ok(new ApiResponse<List<LatePermit>>
        {
            StatusCode = HttpStatusCode.OK,
            Message = string.Empty,
            Data = data
        });
    }
    [HttpGet("{latepermitkey}")]
    public async Task<IActionResult> GetLatePermitDetail(Guid latepermitkey)
    {
        try
        {
            var data = await _repositoryService.GetLatePermitForm(latepermitkey)
                ?? throw new Exception("Data ijin terlambat tidak ditemukan!");
            return Ok(new ApiResponse<LatePermit>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<LatePermit>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        } 
    }


    [HttpGet("{employeekey}")]
    public async Task<IActionResult> GetLeaves(Guid employeekey)
    {
        try
        {
            var data = await _repositoryService.GetLeaves(employeekey)
                ?? throw new Exception("Data cuti tidak ditemukan!");

            return Ok(new ApiResponse<List<LeaveSubmission>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<LeaveSubmission>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }   
    }

    [HttpGet("{leavesubmissionkey}")]
    public async Task<IActionResult> GetLeaveDetail(Guid leavesubmissionkey)
    {
        try
        {
            var data = await _repositoryService.GetLeaveForm(leavesubmissionkey)
                ?? throw new Exception("Data cuti tidak ditemukan!");
            return Ok(new ApiResponse<LeaveSubmission>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<LeaveSubmission>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        } 
    }


    [HttpGet("{employeekey}")]
    public async Task<IActionResult> GetOvertimeLetters(Guid employeekey)
    {
        var data = await _repositoryService.GetOvertimeLetters(employeekey);
        if (data == null)
        {
            return NotFound(new ApiResponse<List<OvertimeLetter>>
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = string.Empty,
                Data = null
            });
        }

        return Ok(new ApiResponse<List<OvertimeLetter>>
        {
            StatusCode = HttpStatusCode.OK,
            Message = string.Empty,
            Data = data
        });
    }

    [HttpGet("{approvalkey}")]
    public async Task<IActionResult> GetApprovalTransaction(Guid approvalkey)
    {
        try
        {
            var data = await _repositoryService.GetApprovalTransaction(approvalkey)
                ?? throw new Exception("Data Approval tidak ditemukan!");
            return Ok(new ApiResponse<ApprovalTransaction>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<ApprovalTransaction>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        } 
    }


    [HttpGet("{approvalkey}")]
    public async Task<IActionResult> GetListApprovalStamp(Guid approvalkey)
    {
        try
        {
            var data = await _repositoryService.GetListApprovalStamp(approvalkey)
                ?? throw new Exception("Data Approval tidak ditemukan!");
            return Ok(new ApiResponse<List<ApprovalStamp>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<OvertimeLetter>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{overtimekey}")]
    public async Task<IActionResult> GetOvertimeLetterDetail(Guid overtimekey)
    {
        try
        { 
            var data = await _repositoryService.GetOvertimeLetterForm(overtimekey)
                ?? throw new Exception("Data lembur tidak ditemukan!");
            return Ok(new ApiResponse<OvertimeLetter>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<OvertimeLetter>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        } 
    }


    [HttpGet("{employeekey}")]
    public async Task<IActionResult> GetOutPermits(Guid employeekey)
    {
        try
        {
            var data = await _repositoryService.GetOutPermits(employeekey)
                ?? throw new Exception("Data ijin tidak ditemukan!");
            return Ok(new ApiResponse<List<OutPermit>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<OutPermit>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }
    [HttpGet("{outpermitkey}")]
    public async Task<IActionResult> GetOutPermitDetail(Guid outpermitkey)
    {
        try
        {
            var data = await _repositoryService.GetOutPermitForm(outpermitkey)
                ?? throw new Exception("Data ijin tidak ditemukan!");

            return Ok(new ApiResponse<OutPermit>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<OutPermit>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpPost]
    public async Task<ApiResponse<AttendancePointAppDto>> SaveAttendanceTransaction([FromBody] AttendancePointAppDto attendance)
    {
        if (attendance == null)
        {
            return new ApiResponse<AttendancePointAppDto>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Data tidak valid!",
                Data = null
            };
        }

        var result = await _repositoryService.SaveAttendancePoint(attendance);
        if (result == null)
        {
            return new ApiResponse<AttendancePointAppDto>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = "Gagal menambahkan data!",
                Data = null
            };
        }

        return new ApiResponse<AttendancePointAppDto>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Data berhasil ditambahkan!",
            Data = attendance
        };
    }



    [HttpPost]
    public async Task<ApiResponse<EarlyOutPermitDto>> SaveEarlyOutPermit([FromBody] EarlyOutPermitDto form)
    {
        try
        {
            if (form == null)
                throw new Exception("Data tidak valid!");

            var employeeKey = Guid.Parse(form.EmployeeKey.ToString());
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var approvalConfig = await _repositoryService.GetApprovalConfig(employee.Key)
                ?? throw new Exception("Data Approval belum di konfirgurasi!");

            var approvers = await _repositoryService.GetApprovers(approvalConfig.Key, employeeKey);
            if (!approvers.Any())
                throw new Exception("Data approver tidak ditemukan!");

            var approvalTransactionDto = new ApprovalTransactionDto
            {
                Key = form.ApprovalTransactionKey ?? Guid.Empty,
                EmployeeKey = form.EmployeeKey ?? Guid.Empty,
                ApprovalTransactionDate = DateTime.Now,
                Category = ApprovalCategory.EarlyOutPermit,
                ApprovalStatus = ApprovalStatus.New,
                RejectReason = string.Empty,
                Description = form.Description ?? string.Empty,
                ApprovalStamps = await _repositoryService.CreateApprovalStamps(approvers.ToArray())
            };

            var approvalResult = await _repositoryService.SaveApprovalTransaction(approvalTransactionDto);
            if (!approvalResult.Succeeded)
                throw new Exception("Gagal menyimpan approval request!");
            form.ApprovalTransactionKey = approvalResult?.Value?.Key;
            form.Number = DocumentNumberGenerator.GenerateDocumentNumber(DocumentNumberType.EarlyOutPermit, DateTime.Now);

            var result = await _repositoryService.SaveEarlyOutPermit(form);
            if (!result.Succeeded)
                throw new Exception(result.Errors.FirstOrDefault());

            return new ApiResponse<EarlyOutPermitDto>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Data berhasil ditambahkan",
                Data = form
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<EarlyOutPermitDto>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpPost]
    public async Task<ApiResponse<LatePermitDto>> SaveLatePermit([FromBody] LatePermitDto form)
    {
        try
        {
            if (form == null)
                throw new Exception("Data tidak valid!");

            var employeeKey = Guid.Parse(form.EmployeeKey.ToString());
            var employee = await _repositoryService.GetEmployee(employeeKey)
               ?? throw new Exception("Data karyawan tidak ditemukan!");

            var approvalConfig = await _repositoryService.GetApprovalConfig(employee.Key)
               ?? throw new Exception("Data Approval belum di konfirgurasi!");

            var approvers = await _repositoryService.GetApprovers(approvalConfig.Key, employeeKey);
            if (!approvers.Any())
                throw new Exception("Data approver tidak ditemukan!");
            var approvalTransactionDto = new ApprovalTransactionDto
            {
                Key = form.ApprovalTransactionKey ?? Guid.Empty,
                EmployeeKey = form.EmployeeKey ?? Guid.Empty,
                ApprovalTransactionDate = DateTime.Now,
                Category = ApprovalCategory.LatePermit,
                ApprovalStatus = ApprovalStatus.New,
                RejectReason = string.Empty,
                Description = form.Description ?? string.Empty,
                ApprovalStamps = await _repositoryService.CreateApprovalStamps(approvers.ToArray())
            };

            var approvalResult = await _repositoryService.SaveApprovalTransaction(approvalTransactionDto);
            if (!approvalResult.Succeeded)
            {
                return new ApiResponse<LatePermitDto>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Gagal menyimpan approval request!",
                    Data = null
                };
            }

            form.ApprovalTransactionKey = approvalResult?.Value?.Key;
            form.Number = DocumentNumberGenerator.GenerateDocumentNumber(DocumentNumberType.LatePermit, DateTime.Now);

            var result = await _repositoryService.SaveLatePermit(form);
            if (!result.Succeeded)
                throw new Exception(result.Errors.FirstOrDefault());

            return new ApiResponse<LatePermitDto>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Data berhasil ditambahkan",
                Data = form
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<LatePermitDto>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpPost]
    public async Task<ApiResponse<LeaveSubmissionDto>> SaveLeaveSubmission([FromBody] LeaveSubmissionDto form)
    {
        try
        {
            if (form == null)
                throw new Exception("Data tidak valid!");

            //var leave = await _repositoryService.GetMasterLeaveForm(form.LeaveKey ?? Guid.Empty)
            //    ?? throw new Exception("Data Master Cuti tidak ditemukan!");

            //form.Leave = leave;
            //form.LeaveCode = leave.Code;

            var employeeKey = Guid.Parse(form.EmployeeKey.ToString());
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");
            var approvalConfig = await _repositoryService.GetApprovalConfig(employee.Key)
                ?? throw new Exception("Data Approval belum di konfirgurasi!");

            var approvers = await _repositoryService.GetApprovers(approvalConfig.Key, employeeKey);
            if (!approvers.Any())
                throw new Exception("Data approver tidak ditemukan!");
            var approvalTransactionDto = new ApprovalTransactionDto
            {
                Key = form.ApprovalTransactionKey ?? Guid.Empty,
                EmployeeKey = form.EmployeeKey ?? Guid.Empty,
                ApprovalTransactionDate = DateTime.Now,
                Category = ApprovalCategory.LeavePermit,
                ApprovalStatus = ApprovalStatus.New,
                RejectReason = string.Empty,
                Description = form.Description ?? string.Empty,
                ApprovalStamps = await _repositoryService.CreateApprovalStamps(approvers.ToArray())
            };

            var approvalResult = await _repositoryService.SaveApprovalTransaction(approvalTransactionDto);
            if (!approvalResult.Succeeded)
                throw new Exception("Gagal menyimpan approval request!");

            form.ApprovalTransactionKey = approvalResult?.Value?.Key;

            form.Number = DocumentNumberGenerator.GenerateDocumentNumber(DocumentNumberType.LeavePermit, DateTime.Now);

            var result = await _repositoryService.SaveLeaveSubmission(form);
            if (!result.Succeeded)
                throw new Exception(result.Errors.FirstOrDefault());

            return new ApiResponse<LeaveSubmissionDto>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Data berhasil ditambahkan",
                Data = form
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<LeaveSubmissionDto>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }


    [HttpPost]
    public async Task<ApiResponse<OutPermitDto>> SaveOutPermit([FromBody] OutPermitDto form)
    {
        try
        {
            if (form == null)
                throw new Exception("Data tidak valid!");

            var employeeKey = Guid.Parse(form.EmployeeKey.ToString());
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var approvalConfig = await _repositoryService.GetApprovalConfig(employee.Key)
                ?? throw new Exception("Data Approval belum di konfirgurasi!");

            var approvers = await _repositoryService.GetApprovers(approvalConfig.Key, employeeKey);
            if (!approvers.Any())
                throw new Exception("Data approver tidak ditemukan!");
            var approvalTransactionDto = new ApprovalTransactionDto
            {
                Key = form.ApprovalTransactionKey ?? Guid.Empty,
                EmployeeKey = form.EmployeeKey ?? Guid.Empty,
                ApprovalTransactionDate = DateTime.Now,
                Category = ApprovalCategory.OutPermit,
                ApprovalStatus = ApprovalStatus.New,
                RejectReason = string.Empty,
                Description = form.Description ?? string.Empty,
                ApprovalStamps = await _repositoryService.CreateApprovalStamps(approvers.ToArray())
            };

            var approvalResult = await _repositoryService.SaveApprovalTransaction(approvalTransactionDto);
            if (!approvalResult.Succeeded)
                throw new Exception("Gagal menyimpan approval request!");


            form.ApprovalTransactionKey = approvalResult?.Value?.Key;


            form.Number = DocumentNumberGenerator.GenerateDocumentNumber(DocumentNumberType.OutPermit, DateTime.Now);

            var result = await _repositoryService.SaveOutPermit(form);
            if (!result.Succeeded)
                throw new Exception(result.Errors.FirstOrDefault());


            return new ApiResponse<OutPermitDto>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Data berhasil ditambahkan",
                Data = form
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<OutPermitDto>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpPost]
    public async Task<ApiResponse<OvertimeLetterDto>> SaveOvertime([FromBody] OvertimeLetterDto form)
    {
        try
        {
            if (form == null)
                throw new Exception("Data tidak valid!");
            var employeeKey = Guid.Parse(form.EmployeeKey.ToString());
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var employeeAttendance = await _repositoryService.GetAttendance(employee);
            if (employeeAttendance != null && employeeAttendance.OvertimeMode == OvertimeMode.No)
            {
                return new ApiResponse<OvertimeLetterDto>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Karyawan ini tidak diperbolehkan mengajukan lembur!",
                    Data = null
                };
            }

            var approvalConfig = await _repositoryService.GetApprovalConfig(employee.Key)
                ?? throw new Exception("Data Approval belum di konfirgurasi!");

            var approvers = await _repositoryService.GetApprovers(approvalConfig.Key, employeeKey);
            if (!approvers.Any())
                throw new Exception("Data approver tidak ditemukan!");
            var approvalTransactionDto = new ApprovalTransactionDto
            {
                Key = form.ApprovalTransactionKey ?? Guid.Empty,
                EmployeeKey = form.EmployeeKey ?? Guid.Empty,
                ApprovalTransactionDate = DateTime.Now,
                Category = ApprovalCategory.OutPermit,
                ApprovalStatus = ApprovalStatus.New,
                RejectReason = string.Empty,
                Description = form.Description ?? string.Empty,
                ApprovalStamps = await _repositoryService.CreateApprovalStamps(approvers.ToArray())
            };

            var approvalResult = await _repositoryService.SaveApprovalTransaction(approvalTransactionDto);
            if (!approvalResult.Succeeded)
                throw new Exception("Gagal menyimpan approval request!");

            form.ApprovalTransactionKey = approvalResult.Value.Key;

            form.Number = DocumentNumberGenerator.GenerateDocumentNumber(DocumentNumberType.OvertimeLetter, DateTime.Now);

            var result = await _repositoryService.SaveOvertimeLetter(form);
            if (!result.Succeeded)
                throw new Exception(result.Errors.FirstOrDefault());

            return new ApiResponse<OvertimeLetterDto>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Data berhasil ditambahkan",
                Data = form
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<OvertimeLetterDto>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }
}
