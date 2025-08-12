using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Saga.Domain.Entities.Attendance;
using Saga.Domain.Entities.Employees;
using Saga.Domain.Entities.Organizations;
using Saga.DomainShared.Interfaces;
using Saga.WebApi.Infrastructures.Attributes;
using Saga.WebApi.Infrastructures.Services;
using SidoAgung.WebApi.Common.Model;
using System.Diagnostics.Metrics;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Saga.WebApi.Controllers;

[Route("wongnormal/[controller]/[action]")]
[ApiController]
[ApiLoggedIn]
public class CommonController(IRepositoryService _repositoryService, ICurrentUser _currentUser) : ControllerBase
{
    [HttpGet("{companykey}")]
    public async Task<ApiResponse<Company>> GetMasterCompany(Guid companykey)
    {
        try
        {
            var company = await _repositoryService.GetCompany(companykey)
                ?? throw new Exception("Master Perusahaan tidak ditemukan");
            return new ApiResponse<Company>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = company
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Company>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }

    }

    [HttpGet("{organizationkey}")]
    public async Task<ApiResponse<Organization>> GetMasterOrganization(Guid organizationkey)
    {
        try
        {
            var organization = await _repositoryService.GetOrganization(organizationkey)
                ?? throw new Exception("Master Organization tidak ditemukan");
            return new ApiResponse<Organization>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = organization
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Organization>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }
    [HttpGet("{positionkey}")]
    public async Task<ApiResponse<Position>> GetMasterPosition(Guid positionkey)
    {
        try
        {
            var position = await _repositoryService.GetPosition(positionkey)
                ?? throw new Exception("Master Position tidak ditemukan");
            return new ApiResponse<Position>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = position
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Position>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{titlekey}")]
    public async Task<ApiResponse<Title>> GetMasterTitle(Guid titlekey)
    {
        try
        {
            var title = await _repositoryService.GetTitle(titlekey)
                ?? throw new Exception("Master Title tidak ditemukan");
            return new ApiResponse<Title>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = title
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Title>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{branchkey}")]
    public async Task<ApiResponse<Branch>> GetMasterBranch(Guid branchkey)
    {
        try
        {
            var branch = await _repositoryService.GetBranch(branchkey)
                ?? throw new Exception("Master Branch tidak ditemukan");
            return new ApiResponse<Branch>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = branch
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Branch>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{gradekey}")]
    public async Task<ApiResponse<Grade>> GetMasterGrade(Guid gradekey)
    {
        try
        {
            var grade = await _repositoryService.GetGrade(gradekey)
                ?? throw new Exception("Master Grade tidak ditemukan");
            return new ApiResponse<Grade>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = grade
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Grade>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{ethnickey}")]
    public async Task<ApiResponse<Ethnic>> GetMasterEthnic(Guid ethnickey)
    {
        try
        {
            var ethnic = await _repositoryService.GetEthnic(ethnickey)
                 ?? throw new Exception("Master Etnik tidak ditemukan");
            return new ApiResponse<Ethnic>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = ethnic
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Ethnic>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{nationalitykey}")]
    public async Task<ApiResponse<Nationality>> GetMasterNationality(Guid nationalitykey)
    {
        try
        {
            var nasionality = await _repositoryService.GetNationality(nationalitykey)
                ?? throw new Exception("Master Kewarganegaraan tidak ditemukan");
            return new ApiResponse<Nationality>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = nasionality
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Nationality>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{religionkey}")]
    public async Task<ApiResponse<Religion>> GetMasterReligion(Guid religionkey)
    {
        try
        {
            var religion = await _repositoryService.GetReligion(religionkey)
                ?? throw new Exception("Master Agama tidak ditemukan");
            return new ApiResponse<Religion>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = religion
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Religion>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{countryKey}")]
    public async Task<ApiResponse<Country>> GetMasterCountry(Guid countryKey)
    {
        try
        {
            var country = await _repositoryService.GetCountry(countryKey)
                ?? throw new Exception("Master Negara tidak ditemukan");
            return new ApiResponse<Country>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = country
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Country>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{provinceKey}")]
    public async Task<ApiResponse<Province>> GetMasterProvince(Guid provinceKey)
    {
        try
        {
            var province = await _repositoryService.GetProvince(provinceKey)
                ?? throw new Exception("Master Provinsi tidak ditemukan");
            return new ApiResponse<Province>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = province
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Province>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{cityKey}")]
    public async Task<ApiResponse<City>> GetMasterCity(Guid cityKey)
    {
        var city = await _repositoryService.GetCity(cityKey);
        if (city == null)
        {
            return new ApiResponse<City>
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = String.Empty,
                Data = null
            };
        }
        return new ApiResponse<City>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Success",
            Data = city
        };
    }

    [HttpGet("{bankkey}")]
    public async Task<ApiResponse<Bank>> GetMasterBank(Guid bankkey)
    {
        try
        {
            var bank = await _repositoryService.GetBank(bankkey)
                ?? throw new Exception("Master Bank tidak ditemukan");
            return new ApiResponse<Bank>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = bank
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Bank>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }
    [HttpGet("{educationkey}")]
    public async Task<ApiResponse<Education>> GetMasterEducation(Guid educationkey)
    {
        try
        {
            var education = await _repositoryService.GetEducation(educationkey)
                ?? throw new Exception("Master Pendidikan tidak ditemukan");
            return new ApiResponse<Education>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = education
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Education>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{companykey}")]
    public async Task<ApiResponse<List<AttendancePoint>>> GetListAttendancePoints(Guid companykey)
    {
        try
        {
            var attPoint = await _repositoryService.GetAttendancePoint(companykey)
                ?? throw new Exception("Master Attendant Point tidak ditemukan");
            return new ApiResponse<List<AttendancePoint>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = attPoint.ToList()
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<List<AttendancePoint>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{attendantPointKey}")]
    public async Task<ApiResponse<AttendancePoint>> GetAttendancePointByKey(Guid attendantPointKey)
    {
        try
        {
            var attPoint = await _repositoryService.GetAttendancePointByKey(attendantPointKey)
                ?? throw new Exception("Master Attendant Point tidak ditemukan");
            return new ApiResponse<AttendancePoint>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = attPoint
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<AttendancePoint>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }

    [HttpGet("{companyKey}")]
    public async Task<ApiResponse<List<Leave>>> GetMasterLeave(Guid companyKey)
    {
        try
        {
            var leave = await _repositoryService.GetMasterLeaves(companyKey)
                ?? throw new Exception("Master Cuti tidak ditemukan");
            return new ApiResponse<List<Leave>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Success",
                Data = leave
        };
        }
        catch (Exception ex)
        {
            return new ApiResponse<List<Leave>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = ex.Message,
                Data = null
            };
        }
    }
}
