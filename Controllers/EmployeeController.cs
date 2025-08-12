using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Saga.Domain.Entities.Employees;
using Saga.Domain.ViewModels.Employees;
using Saga.WebApi.Infrastructures.Attributes;
using Saga.WebApi.Infrastructures.Services;
using SidoAgung.WebApi.Common.Model;
using System.Linq.Expressions;
using System.Net;

namespace Saga.WebApi.Controllers;

[Route("wongnormal/[controller]/[action]")]
[ApiController]
[ApiLoggedIn]
public class EmployeeController(IRepositoryService _repositoryService) : ControllerBase
{
    [HttpGet("{employeekey}")]
    public async Task<ApiResponse<Employee>> GetEmployee(Guid employeekey)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(employeekey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");
            return new ApiResponse<Employee>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = employee
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Employee>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetEmployeePersonal(Guid employeeKey)
    {
        try
        {
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");
            var personal = await _repositoryService.GetEmployeePersonal(employee)
                ?? throw new Exception("Data personal tidak ditemukan!");

            return Ok(new ApiResponse<EmployeePersonal>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = personal
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<EmployeePersonal>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }


    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetEmployeeAttendance(Guid employeeKey)
    {
        try
        {
            if (employeeKey == Guid.Empty)
                throw new Exception("Data tidak valid!");
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var empatt = await _repositoryService.GetEmployeeAttendance(employee)
                ?? throw new Exception("Data Employee Attendance tidak ditemukan!");

            return Ok(new ApiResponse<EmployeeAttendance>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = empatt
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<EmployeeAttendance>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }


    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetListEmployeeEducations(Guid employeeKey)
    {
        try
        {
            if (employeeKey == Guid.Empty)
                throw new Exception("Data tidak valid!");
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");
            var employeeEducationList = await _repositoryService.GetEmployeeEducations(employee)
                ?? throw new Exception("Data pendidikan tidak ditemukan!");

            return Ok(new ApiResponse<List<EmployeeEducation>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = employeeEducationList
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EmployeeEducation>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetListEmployeeExperiences(Guid employeeKey)
    {
        try
        {
            if (employeeKey == Guid.Empty)
                throw new Exception("Data tidak valid!");
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var xperince = await _repositoryService.GetEmployeeExperiences(employee)
                ?? throw new Exception("Data pengalaman tidak ditemukan!");

            return Ok(new ApiResponse<List<EmployeeExperience>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = xperince
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EmployeeExperience>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetListEmployeeFamilys(Guid employeeKey)
    {
        try
        {
            if (employeeKey == Guid.Empty)
                throw new Exception("Data tidak valid!");
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");
            var employeeFamilyList = await _repositoryService.GetEmployeeFamilys(employee)
                ?? throw new Exception("Data keluarga tidak ditemukan!");

            return Ok(new ApiResponse<List<EmployeeFamily>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = employeeFamilyList
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EmployeeFamily>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetListEmployeeHobbys(Guid employeeKey)
    {
        try
        {
            if (employeeKey == Guid.Empty)
                throw new Exception("Data tidak valid!");
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var hobby = await _repositoryService.GetEmployeeHobbys(employee)
                ?? throw new Exception("Data hobi tidak ditemukan!");

            return Ok(new ApiResponse<List<EmployeeHobby>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = hobby
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EmployeeHobby>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetListEmployeeSkills(Guid employeeKey)
    {
        try
        {
            if (employeeKey == Guid.Empty)
                throw new Exception("Data tidak valid!");
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var skill = await _repositoryService.GetEmployeeSkills(employee)
                    ?? throw new Exception("Data skill tidak ditemukan!");

            return Ok(new ApiResponse<List<EmployeeSkill>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = skill
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EmployeeSkill>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetListEmployeeLanguages(Guid employeeKey)
    {
        try
        {
            if (employeeKey == Guid.Empty)
                throw new Exception("Data tidak valid!");
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var language = await _repositoryService.GetEmployeeLanguages(employee)
                ?? throw new Exception("Data bahasa tidak ditemukan!");

            return Ok(new ApiResponse<List<EmployeeLanguage>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = language
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EmployeeLanguage>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }

    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetLiveEmployeeTeam(Guid employeeKey)
    {
        try
        {
            if (employeeKey == Guid.Empty)
                throw new Exception("Data tidak valid!");
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var teamlist = await _repositoryService.GetLiveEmployeeTeam(employee)
                ?? throw new Exception("Data Team tidak ditemukan!");

            return Ok(new ApiResponse<List<EmployeeTeam>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = teamlist
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EmployeeTeam>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }
    [HttpGet("{employeeKey}")]
    public async Task<IActionResult> GetListEmployeeTeam(Guid employeeKey)
    {
        try
        {
            if (employeeKey == Guid.Empty)
                throw new Exception("Data tidak valid!");
            var employee = await _repositoryService.GetEmployee(employeeKey)
                ?? throw new Exception("Data karyawan tidak ditemukan!");

            var teamlist = await _repositoryService.GetListEmployeeTeam(employee)
                ?? throw new Exception("Data Team tidak ditemukan!");

            return Ok(new ApiResponse<List<EmployeeTeam>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = string.Empty,
                Data = teamlist
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<List<EmployeeTeam>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            });
        }
    }
}
