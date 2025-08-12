using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Saga.Domain.Entities.Employees;
using Saga.Domain.Entities.Organizations;
using Saga.WebApi.Infrastructures.Attributes;
using Saga.WebApi.Infrastructures.Services;
using SidoAgung.WebApi.Common.Model;
using System.Net;

namespace Saga.WebApi.Controllers;

[Route("wongnormal/[controller]/[action]")]
[ApiController]
[ApiLoggedIn]
public class PayrollController(IRepositoryService _repositoryService) : ControllerBase
{
    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetEmployeePayroll(Guid employeeKey)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(employeeKey)
               ?? throw new Exception("Data karyawan tidak ditemukan!");
            var payroll = await _repositoryService.GetEmployeePayroll(employee)
                ?? throw new Exception("Data payroll tidak ditemukan!");
            return Ok(new ApiResponse<EmployeePayroll>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = payroll
            });
        }
        catch (Exception ex)
        {
            return StatusCode(400, new ApiResponse<EmployeePayroll>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }
}
