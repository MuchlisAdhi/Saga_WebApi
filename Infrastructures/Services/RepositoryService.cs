using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using Saga.Domain.Dtos.Attendances;
using Saga.Domain.Dtos.Systems;
using Saga.Domain.Dtos.Transactions;
using Saga.Domain.Entities.Attendance;
using Saga.Domain.Entities.Employees;
using Saga.Domain.Entities.Organizations;
using Saga.Domain.Entities.Systems;
using Saga.Domain.Enums;
using Saga.Domain.ViewModels.Attendances;
using Saga.Domain.ViewModels.Employees;
using Saga.DomainShared;
using Saga.DomainShared.Constants;
using Saga.DomainShared.Extensions;
using Saga.DomainShared.Models;
using Saga.Persistence.Context;
using SidoAgung.Saga.Common.Model;

using SidoAgung.WebApi.Common.Model;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net;
using System.Reflection.Metadata;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Position = Saga.Domain.Entities.Organizations.Position;
using Result = SidoAgung.Saga.Common.Model.Result;

namespace Saga.WebApi.Infrastructures.Services;

public interface IRepositoryService
{
    /// Employee
    Task<Employee> GetEmployee(Guid key);
    Task<EmployeePersonal> GetEmployeePersonal(Employee employee);
    Task<EmployeeAttendance> GetEmployeeAttendance(Employee employee);
    Task<List<EmployeeEducation>> GetEmployeeEducations(Employee employee);
    Task<List<EmployeeExperience>> GetEmployeeExperiences(Employee employee);
    Task<List<EmployeeFamily>> GetEmployeeFamilys(Employee employee);
    Task<List<EmployeeHobby>> GetEmployeeHobbys(Employee employee);
    Task<List<EmployeeSkill>> GetEmployeeSkills(Employee employee);
    Task<List<EmployeeLanguage>> GetEmployeeLanguages(Employee employee);
    Task<List<EmployeeTeam>> GetLiveEmployeeTeam(Employee employee);
    Task<List<EmployeeTeam>> GetListEmployeeTeam(Employee employee);

    /// Employee Payroll
    Task<EmployeePayroll> GetEmployeePayroll(Employee employee);

    /// EmployeeAttendance
    Task<EmployeeAttendance> GetAttendance(Employee employee);
    Task<List<EmployeeAttendanceDetail>> GetAttendanceDetail(Guid attendantKey);

    //Master Leave
    Task<List<Leave>> GetMasterLeaves(Guid companyKey);
    Task<Leave> GetMasterLeaveForm(Guid leaveKey);

    /// Asset
    Task<Stream> GetFileStream(Guid assetKey);
    Task<Stream> GetFileStreamDocument(Guid assetKey);
    Task<Employee> ChangeEmployeePhotoProfile(Guid employeeKey, IFormFile photoFile);
    Task<UploadDocumentResponse> UploadDocument(IFormFile documentFile, string? description = null);
    Task<DocumentInfo?> GetDocumentInfo(Guid assetKey);
    Task<List<DocumentInfo>> GetDocuments(int page = 1, int pageSize = 10, string? fileType = null);


    ///Common
    Task<Company> GetCompany(Guid companyKey);
    Task<Organization> GetOrganization(Guid organizationKey);
    Task<Position> GetPosition(Guid positionKey);
    Task<Title> GetTitle(Guid titleKey);
    Task<Grade> GetGrade(Guid gradeKey);
    Task<Branch> GetBranch(Guid branchKey);
    Task<Bank> GetBank(Guid bankKey);

    Task<Education> GetEducation(Guid educationKey);

    Task<Ethnic> GetEthnic(Guid ethnicKey);
    Task<Nationality> GetNationality(Guid nationalityKey);
    Task<Religion> GetReligion(Guid religionKey);

    Task<Country> GetCountry(Guid countryKey);
    Task<Province> GetProvince(Guid provinceKey);
    Task<City> GetCity(Guid cityKey);
    Task<List<AttendancePoint>> GetAttendancePoint(Guid companyKey);
    Task<AttendancePoint> GetAttendancePointByKey(Guid companyKey);

    //Attendance Transaction
    Task<List<AttendancePointApp>> GetAttendanceTransactions(Guid employeeKey);
    Task<List<AttendancePointApp>> GetAttendanceTransactionsPaging(Guid employeeKey,int pageNumber, int pageSize);
    Task<AttendancePointAppForm> GetDetailAttendanceTransaction(Guid attendantpointkey);
    Task<List<AttendancePointApp>> GetCheckListAttendances(Guid employeeKey);
    Task<Result> SaveAttendancePoint(AttendancePointAppDto form);

    //Approval Transaction 
    Task<ShiftDetail> GetScheduleEmployee (Employee employee); //Jadwal Karyawan
    Task<ApprovalTransaction> GetApprovalTransaction(Guid approvalKey);
    Task<List<ApprovalStamp>> GetListApprovalStamp(Guid approvalKey);

    //Attendance Permit
    Task<List<EarlyOutPermit>> GetEarlyOuts(Guid employeeKey);
    Task<EarlyOutPermit> GetEarlyOutPermitForm(Guid earlyoutkey);
    Task<Result> SaveEarlyOutPermit(EarlyOutPermitDto form);
    Task<List<LatePermit>> GetLatePermits(Guid employeeKey);
    Task<LatePermit> GetLatePermitForm(Guid latepermitkey);
    Task<Result> SaveLatePermit(LatePermitDto form);
    Task<List<LeaveSubmission>> GetLeaves(Guid employeeKey);
    Task<Result> SaveLeaveSubmission(LeaveSubmissionDto form);
    Task<LeaveSubmission> GetLeaveForm(Guid leaveKey);
    Task<List<OutPermit>> GetOutPermits(Guid employeeKey);
    Task<OutPermit> GetOutPermitForm(Guid outpermitkey);
    Task<Result> SaveOutPermit(OutPermitDto form);
    Task<List<OvertimeLetter>> GetOvertimeLetters(Guid employeeKey);
    Task<OvertimeLetter> GetOvertimeLetterForm(Guid overtimeletterkey);
    Task<Result> SaveOvertimeLetter(OvertimeLetterDto form);

    //Approval Config
    Task<ApprovalConfig> GetApprovalConfig(Guid employeeKey);
    Task<List<Approver>> GetApprovers(Guid approvalConfigKey, Guid employeeKey);

    //Approval Transaction
    Task<Result<ApprovalTransaction>> SaveApprovalTransaction(ApprovalTransactionDto form);
    Task<List<ApprovalStampDto>> CreateApprovalStamps(Approver[] approvers);
}
public class RepositoryService(DataContext dataContext, IWebHostEnvironment webHostEnvironment, IOptions<AssetConfigModel> assetConfigOptions,
                               IEmailService _emailService, IUrlService _urlService) : IRepositoryService
{
    // Employee
    public async Task<Employee> GetEmployee(Guid key)
    {
        var employee = await dataContext.Employees.FindAsync(key);
        if (employee == null)
        {
            throw new KeyNotFoundException($"Employee with key {key} not found.");
        }
        return employee;
    }
    public async Task<EmployeePersonal> GetEmployeePersonal(Employee employee)
    {
        var employeePersonal = await dataContext.EmployeePersonals.FirstOrDefaultAsync(x => x.EmployeeKey == employee.Key);
        if (employeePersonal == null)
        {
            throw new KeyNotFoundException($"Employee with key {employee.Key} not found.");
        }
        return employeePersonal;
    }

    public async Task<EmployeeAttendance> GetEmployeeAttendance(Employee employee)
    {
        var employeeAttendance = await dataContext.EmployeesAttendances.FirstOrDefaultAsync(x => x.EmployeeKey == employee.Key);
        if (employeeAttendance == null)
        {
            throw new KeyNotFoundException($"Employee Attendance with key {employee.Key} not found.");
        }
        return employeeAttendance;
    }

    public async Task<List<EmployeeEducation>> GetEmployeeEducations(Employee employee)
    {
        var masterEducation = await dataContext.Educations.ToListAsync();
        var education = await dataContext.EmployeeEducations
           .Where(x => x.EmployeeKey == employee.Key)
           .ToListAsync();
        if (education == null || education.Count == 0)
        {
            throw new KeyNotFoundException($"Education with Employee key {employee.Key} not found.");
        }
        foreach (var item in education)
        {
            var educationItem = masterEducation.FirstOrDefault(x => x.Key == item.EducationKey);
            if (educationItem != null)
            {
                item.Education = educationItem;
            }
        }
        return education;
    }
    public async Task<List<EmployeeExperience>> GetEmployeeExperiences(Employee employee)
    {
        var experience = await dataContext.EmployeeExperiences
          .Where(x => x.EmployeeKey == employee.Key)
          .ToListAsync();
        if (experience == null || experience.Count == 0)
        {
            throw new KeyNotFoundException($"Experience with Employee key {employee.Key} not found.");
        }
        return experience;
    }
    public async Task<List<EmployeeFamily>> GetEmployeeFamilys(Employee employee)
    {
        var family = await dataContext.EmployeeFamilies
            .Where(x => x.EmployeeKey == employee.Key)
            .ToListAsync();

        if (family == null || family.Count == 0)
        {
            throw new KeyNotFoundException($"Family with Employee key {employee.Key} not found.");
        }

        return family;
    }
    public async Task<List<EmployeeHobby>> GetEmployeeHobbys(Employee employee)
    {
        var hobby = await dataContext.EmployeeHobbies
         .Where(x => x.EmployeeKey == employee.Key)
          .ToListAsync();
        if (hobby == null || hobby.Count == 0)
        {
            throw new KeyNotFoundException($"Hobby with Employee key {employee.Key} not found.");
        }
        return hobby;
    }
    public async Task<List<EmployeeSkill>> GetEmployeeSkills(Employee employee)
    {
        var skills = await dataContext.EmployeeSkills
            .Where(x => x.EmployeeKey == employee.Key)
            .ToListAsync();

        if (skills == null || skills.Count == 0)
        {
            throw new KeyNotFoundException($"No skills found for Employee key {employee.Key}.");
        }

        return skills;
    }

    public async Task<List<EmployeeLanguage>> GetEmployeeLanguages(Employee employee)
    {
        var language = await dataContext.EmployeeLanguages
           .Where(x => x.EmployeeKey == employee.Key)
           .ToListAsync();
        if (language == null || language.Count == 0)
        {
            throw new KeyNotFoundException($"Language with Employee key {employee.Key} not found.");
        }
        return language;
    }
    public async Task<List<EmployeeTeam>> GetLiveEmployeeTeam(Employee employee)
    { 
        var isSupervisor = employee.DirectSupervisorKey == Guid.Empty;
        var supervisorKey = isSupervisor ? employee.Key : employee.DirectSupervisorKey;

        var employees = await (from emp in dataContext.Employees
                               where 
                                       emp.ResignDate == null
                                     && emp.DeletedAt == null
                                     && (
                                          isSupervisor
                                            ? emp.DirectSupervisorKey == supervisorKey || emp.Key == supervisorKey // tampilkan anggota dan supervisor itu sendiri
                                            : emp.DirectSupervisorKey == supervisorKey // tampilkan hanya anggota satu tim
                                        )
                               select new EmployeeTeam
                               {
                                   Key = emp.Key,
                                   Code = emp.Code,
                                   FirstName = emp.FirstName,
                                   LastName = emp.LastName,
                                   AssetKey = emp.AssetKey,
                                   Employee = emp,
                                   IsPresent = dataContext.AttendancePointApps.Any(att =>
                                        att.EmployeeKey == emp.Key &&
                                        att.AbsenceTime.Date == DateTime.Now.Date &&
                                        att.InOutMode == InOutMode.CheckIn
                                    )
                                    && !dataContext.AttendancePointApps.Any(att =>
                                        att.EmployeeKey == emp.Key &&
                                        att.AbsenceTime.Date == DateTime.Now.Date &&
                                        att.InOutMode == InOutMode.CheckOut
                                    )
                               }).ToListAsync();

        if (employees == null || employees.Count == 0)
        {
            throw new KeyNotFoundException($"Tidak ditemukan tim untuk employee dengan key {employee.Key}.");
        }

        return employees;
    }



    public async Task<List<EmployeeTeam>> GetListEmployeeTeam(Employee employee)
    {
        if (employee == null)
        {
            throw new ArgumentNullException(nameof(employee), "Employee parameter cannot be null.");
        }


        var isSupervisor = employee.DirectSupervisorKey == Guid.Empty;
        var supervisorKey = isSupervisor ? employee.Key : employee.DirectSupervisorKey;

        var employees = await (from emp in dataContext.Employees
                               join pos in dataContext.Positions on emp.PositionKey equals pos.Key
                               join org in dataContext.Organizations on emp.OrganizationKey equals org.Key
                               join comp in dataContext.Companies on emp.CompanyKey equals comp.Key
                               join ttl in dataContext.Titles on emp.TitleKey equals ttl.Key
                               join brn in dataContext.Branches on emp.BranchKey equals brn.Key
                               join prn in dataContext.EmployeePersonals on emp.Key equals prn.EmployeeKey into empPersonal
                               where emp.ResignDate == null
                                     && emp.DeletedAt == null
                                     && (
                                          isSupervisor
                                            ? emp.DirectSupervisorKey == supervisorKey || emp.Key == supervisorKey // tampilkan anggota dan supervisor itu sendiri
                                            : emp.DirectSupervisorKey == supervisorKey // tampilkan hanya anggota satu tim
                                        )
                               select new EmployeeTeam
                               {
                                   Key = emp.Key,
                                   Code = emp.Code,
                                   FirstName = emp.FirstName,
                                   LastName = emp.LastName,
                                   AssetKey = emp.AssetKey,
                                   Employee = emp,
                                   Position = pos,
                                   Organization = org,
                                   Company = comp,
                                   Title = ttl,
                                   Branch = brn,
                                   EmployeePersonal = empPersonal.FirstOrDefault(),
                                   IsPresent = dataContext.AttendancePointApps.Any(att =>
                                        att.EmployeeKey == emp.Key &&
                                        att.AbsenceTime.Date == DateTime.Now.Date &&
                                        att.InOutMode == InOutMode.CheckIn
                                    )
                                    && !dataContext.AttendancePointApps.Any(att =>
                                        att.EmployeeKey == emp.Key &&
                                        att.AbsenceTime.Date == DateTime.Now.Date &&
                                        att.InOutMode == InOutMode.CheckOut
                                    )
                               }).ToListAsync();

        if (!employees.Any())
        {
            throw new KeyNotFoundException($"No employees found for Employee key {employee.Key}.");
        }

        return employees;
    }


    public async Task<ShiftDetail> GetScheduleEmployee(Employee employee)
    {
        if (employee == null)
        {
            throw new ArgumentNullException(nameof(employee), "Employee parameter cannot be null.");
        }
        var today = DateOnly.FromDateTime(DateTime.Today);
        var shiftEmployee = await (from emp in dataContext.Employees
                                   where emp.Key == employee.Key
                                   join empAtt in dataContext.EmployeesAttendances on emp.Key equals empAtt.EmployeeKey
                                   //join schDtl in dataContext.ShiftScheduleDetails on empAtt.ShiftScheduleKey equals schDtl.ShiftScheduleKey //Shift Schedule Detail Harus ada untuk Today pada Employee
                                   join shfdtl in dataContext.ShiftDetails on empAtt.ShiftKey equals shfdtl.ShiftKey
                                   where emp.ResignDate == null
                                        && emp.DeletedAt == null
                                   // && schDtl.Date == today
                                   select shfdtl).FirstOrDefaultAsync();
        if (shiftEmployee == null)
        {
            throw new KeyNotFoundException($"No Schedule found for Employee key {employee.Key}.");
        }
        return shiftEmployee;
    }

    public async Task<ApprovalTransaction> GetApprovalTransaction(Guid approvalKey)
    {
        var approvalTransaction = await dataContext.ApprovalTransactions 
            .FirstOrDefaultAsync(x => x.Key == approvalKey);

        if (approvalTransaction == null)
        {
            throw new KeyNotFoundException($"Approval transaction with key {approvalKey} not found.");
        }

        return approvalTransaction;
    }

    public async Task<List<ApprovalStamp>> GetListApprovalStamp(Guid approvalKey)
    { 
        var approvalStamps = await (from apr in dataContext.ApprovalStamps 
                                    join emp in dataContext.Employees on apr.EmployeeKey equals emp.Key 
                                    join pst in dataContext.Positions on emp.PositionKey equals pst.Key 
                                    where apr.DeletedAt == null && apr.ApprovalTransactionKey == approvalKey
                                    select new ApprovalStamp
                                    {
                                        Key = apr.Key,
                                        EmployeeKey = emp.Key,
                                        Approver = new Employee
                                        {
                                            FirstName = emp.FirstName,
                                            LastName = emp.LastName,
                                            Position = pst
                                        },  
                                        DateStamp = apr.DateStamp,
                                        Status = apr.Status, 
                                        ApprovalTransactionKey = apr.ApprovalTransactionKey,
                                        ApprovalTransaction = apr.ApprovalTransaction,
                                    }).ToListAsync();

        if (approvalStamps == null )
        {
            throw new KeyNotFoundException($"No approval stamps found for Approval key {approvalKey}.");
        }

        return approvalStamps;
    }


    /// Employee Payroll
    public async Task<EmployeePayroll> GetEmployeePayroll(Employee employee)
    {
        var payroll = await dataContext.EmployeePayrolls.FirstOrDefaultAsync(x => x.EmployeeKey == employee.Key);
        if (payroll == null)
        {
            throw new KeyNotFoundException($"Payroll with Employee key {employee.Key} not found.");
        }
        return payroll;
    }



    /// Employee Attendance
    public async Task<EmployeeAttendance> GetAttendance(Employee employee)
    {
        var attendance = await dataContext.EmployeesAttendances.FirstOrDefaultAsync(x => x.EmployeeKey == employee.Key);
        if (attendance == null)
        {
            throw new KeyNotFoundException($"Attendance with Employee key {employee.Key} not found.");
        }
        return attendance;
    }
    public async Task<List<EmployeeAttendanceDetail>> GetAttendanceDetail(Guid attendantKey)
    {
        var attendanceDetail = await dataContext.EmployeeAttendanceDetails
            .Where(x => x.EmployeeAttendanceKey == attendantKey)
            .ToListAsync();
        if (attendanceDetail == null)
        {
            throw new KeyNotFoundException($"Attendance Detail with Employee Attendance key {attendantKey} not found.");
        }
        return attendanceDetail;
    }

    

    /// Asset File
     private AssetConfigModel assetConfig; 
    public async Task<Stream> GetFileStream(Guid assetKey)
    {
        if (assetConfigOptions == null)
        {
            throw new InvalidOperationException("AssetConfigOptions belum diinisialisasi.");
        }

        assetConfig = assetConfigOptions.Value; // Mengakses konfigurasi 
        var asset = await dataContext.Assets.FindAsync(assetKey);
        if (asset == null)
        {
            throw new KeyNotFoundException($"Asset dengan key {assetKey} tidak ditemukan.");
        }

        List<string> directories = [.. assetConfig.Directory.Split("^_^")];
        directories.Add(asset.FileName);

        var filePath = Path.Combine([.. directories]);

        if (!System.IO.File.Exists(filePath))
        {
            throw new FileNotFoundException($"File tidak ditemukan di {filePath}");
        }

        //var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        var bytes = File.ReadAllBytes(filePath);
        return new MemoryStream(bytes);
    }

    public async Task<Stream?> GetFileStreamDocument(Guid assetKey)
    {
        try
        {
            if (assetConfigOptions == null)
            {
                throw new InvalidOperationException("AssetConfigOptions belum diinisialisasi.");
            }

            assetConfig = assetConfigOptions.Value;

            var asset = await dataContext.Assets.FindAsync(assetKey);
            if (asset == null)
            {
                return null;
            }

            List<string> directories = [.. assetConfig.Directory.Split("^_^")];

            directories.Add("documents");
            var directoryPath = Path.Combine([.. directories]);

            var filePath = Path.Combine(directoryPath, asset.FileName);

            if (!File.Exists(filePath))
            {
                return null;
            }

            return new FileStream(filePath, FileMode.Open, FileAccess.Read);
        }
        catch
        {
            return null;
        }
    }




    ///Common 
    public async Task<Company> GetCompany(Guid companyKey)
    {
        var company = await dataContext.Companies.FindAsync(companyKey);
        if (company == null)
        {
            throw new KeyNotFoundException($"Company with key {companyKey} not found.");
        }
        return company;
    }
    public async Task<List<AttendancePoint>> GetAttendancePoint(Guid companyKey)
    {
        var attendancePoint = await dataContext.AttendancePoints
            .Where(x => x.CompanyKey == companyKey)
            .ToListAsync();
        if (attendancePoint == null)
        {
            throw new KeyNotFoundException($"Attendance Point with key {companyKey} not found.");
        }
        return attendancePoint;
    }

    public async Task<AttendancePoint> GetAttendancePointByKey(Guid attendantPointKey)
    {
        var attendancePoint = await dataContext.AttendancePoints
        .FirstOrDefaultAsync(x => x.Key == attendantPointKey)
        ?? throw new KeyNotFoundException($"Attendance Point with key {attendantPointKey} not found.");

         return attendancePoint;

    }

    public async Task<Position> GetPosition(Guid positionKey)
    {
        var position = await dataContext.Positions.FindAsync(positionKey);
        if (position == null)
        {
            throw new KeyNotFoundException($"Position with key {positionKey} not found.");
        }
        return position;
    }

    public async Task<Title> GetTitle(Guid titleKey)
    {
        var title = await dataContext.Titles.FindAsync(titleKey);
        if (title == null)
        {
            throw new KeyNotFoundException($"Title with key {titleKey} not found.");
        }
        return title;
    }
    public async Task<Branch> GetBranch(Guid branchKey)
    {
        var branch = await dataContext.Branches.FindAsync(branchKey);
        if (branch == null)
        {
            throw new KeyNotFoundException($"Branch with key {branchKey} not found.");
        }
        return branch;
    }
    public async Task<Grade> GetGrade(Guid gradeKey)
    {
        var grade = await dataContext.Grades.FindAsync(gradeKey);
        if (grade == null)
        {
            throw new KeyNotFoundException($"Grade with key {gradeKey} not found.");
        }
        return grade;
    }
    public async Task<Organization> GetOrganization(Guid organizationCode)
    {
        var organization = await dataContext.Organizations.FirstOrDefaultAsync(x => x.Key == organizationCode);
        if (organization == null)
        {
            throw new KeyNotFoundException($"Organization with code {organizationCode} not found.");
        }
        return organization;
    }

    public async Task<Ethnic> GetEthnic(Guid ethnicKey)
    {
        var ethnic = await dataContext.Ethnics.FindAsync(ethnicKey);
        if (ethnic == null)
        {
            throw new KeyNotFoundException($"Grade with key {ethnicKey} not found.");
        }
        return ethnic;
    }

    public async Task<Nationality> GetNationality(Guid nationalityKey)
    {
        var nasionality = await dataContext.Nationalities.FindAsync(nationalityKey);
        if (nasionality == null)
        {
            throw new KeyNotFoundException($"Nationality with key {nationalityKey} not found.");
        }
        return nasionality;
    }

    public async Task<Country> GetCountry(Guid countryKey)
    {
        var country = await dataContext.Countries.FindAsync(countryKey);
        if (country == null)
        {
            throw new KeyNotFoundException($"Country with key {countryKey} not found.");
        }
        return country;
    }

    public async Task<Province> GetProvince(Guid provinceKey)
    {
        var province = await dataContext.Provinces.FindAsync(provinceKey);
        if (province == null)
        {
            throw new KeyNotFoundException($"Province with key {provinceKey} not found.");
        }
        return province;
    }

    public async Task<City> GetCity(Guid cityKey)
    {
        var city = await dataContext.Cities.FindAsync(cityKey);
        if (city == null)
        {
            throw new KeyNotFoundException($"City with key {cityKey} not found.");
        }
        return city;
    }

    public async Task<Religion> GetReligion(Guid religionKey)
    {
        var religion = await dataContext.Religions.FindAsync(religionKey);
        if (religion == null)
        {
            throw new KeyNotFoundException($"Religion with key {religionKey} not found.");
        }
        return religion;
    }
    public async Task<Bank> GetBank(Guid bankKey)
    {
        var bank = await dataContext.Banks.FindAsync(bankKey);
        if (bank == null)
        {
            throw new KeyNotFoundException($"Bank with key {bankKey} not found.");
        }
        return bank;
    }

    public async Task<Education> GetEducation(Guid educationKey)
    {
        var education = await dataContext.Educations.FindAsync(educationKey);
        if (education == null)
        {
            throw new KeyNotFoundException($"Education with key {educationKey} not found.");
        }
        return education;
    }


    /// Attendance Transaction 
    public async Task<List<AttendancePointApp>> GetAttendanceTransactions(Guid employeeKey)
    {

        var attendancePointApp = await dataContext.AttendancePointApps
             .Where(x => x.EmployeeKey == employeeKey)
            .ToListAsync();
        var attendancePointApps = attendancePointApp.Select(x => new AttendancePointApp
        {
            Key = x.Key,
            EmployeeKey = x.EmployeeKey,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            InOutMode = x.InOutMode,
            AbsenceTime = DateTime.SpecifyKind(x.AbsenceTime, DateTimeKind.Utc).ToLocalTime(),
            Documents = x.Documents
        }).ToList();

        if (attendancePointApps == null)
        {
            throw new KeyNotFoundException($"Attendance with Employee key {employeeKey} not found.");
        }
        return attendancePointApps;
    }

    public async Task<List<AttendancePointApp>> GetAttendanceTransactionsPaging(Guid employeeKey, int pageNumber, int pageSize)
    {
        var skip = (pageNumber - 1) * pageSize;

        var attendancePointApp = await dataContext.AttendancePointApps
            .Where(x => x.EmployeeKey == employeeKey)
            .OrderByDescending(x => x.AbsenceTime)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();

        return attendancePointApp.Select(x => new AttendancePointApp
        {
            Key = x.Key,
            EmployeeKey = x.EmployeeKey,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            InOutMode = x.InOutMode,
            AbsenceTime = DateTime.SpecifyKind(x.AbsenceTime, DateTimeKind.Utc).ToLocalTime(),
            Documents = x.Documents
        }).ToList();


    }


    public async Task<List<AttendancePointApp>> GetCheckListAttendances(Guid employeeKey)
    {
        var attendancePointApp = await dataContext.AttendancePointApps
             .Where(x => x.EmployeeKey == employeeKey)
             .OrderByDescending(x => x.AbsenceTime) 
             .Skip(0)
             .Take(10)
             .ToListAsync();

        var attendancePointApps = attendancePointApp.Select(x => new AttendancePointApp
        {
            Key = x.Key,
            EmployeeKey = x.EmployeeKey,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            InOutMode = x.InOutMode,
            AbsenceTime = DateTime.SpecifyKind(x.AbsenceTime, DateTimeKind.Utc).ToLocalTime(),
            Documents = x.Documents
        }).ToList();

        if (attendancePointApps == null)
        {
            throw new KeyNotFoundException($"Attendance with Employee key {employeeKey} not found.");
        }
        return attendancePointApps;
    }

    public async Task<AttendancePointAppForm> GetDetailAttendanceTransaction(Guid attendantpointkey)
    {
        var attendance = await dataContext.AttendancePointApps.FirstOrDefaultAsync(x => x.Key == attendantpointkey);
        if (attendance == null)
        {
            throw new KeyNotFoundException($"Attendance with Employee key {attendantpointkey} not found.");
        }
        var attendanceDetail = new AttendancePointAppForm
        {
            Key = attendance.Key,
            EmployeeKey = attendance.EmployeeKey,
            Latitude = attendance.Latitude,
            Longitude = attendance.Longitude,
            InOutMode = attendance.InOutMode,
            AbsenceTime = attendance.AbsenceTime,
            EmployeeFullName = (attendance.Employee.FirstName ?? String.Empty) + " " + (attendance.Employee.LastName ?? String.Empty)
        };
        return attendanceDetail;
    }



    public async Task<Result> SaveAttendancePoint(AttendancePointAppDto form)
    {
        try
        {
            //var timeOfDay = TimeOnly.FromDateTime(form.AbsenceTime);
            //var timeCategory = timeOfDay.ToSayTime();
            //if (timeCategory == "Pagi")
            //    form.InOutMode = InOutMode.CheckIn;
            //else if (timeCategory == "Sore" || timeCategory == "Malam")
            //    form.InOutMode = InOutMode.CheckOut;
            //else
            //    form.InOutMode = InOutMode.CheckIn;

            var attendancePointApp = form.ConvertToEntity();

            if (form?.Documents?.Count > 0)
            {
                var documentKeys = new List<Guid>();
                foreach (var document in form.Documents)
                {
                    var assetResult = await SaveAsset(document);
                    documentKeys.Add(assetResult.Value.Key);
                    if (!assetResult.Succeeded)
                    {
                        return Result.Failure(new[] { "Gagal menyimpan dokumen asset." });
                    }
                }
                attendancePointApp.Documents = documentKeys.ToArray();
            }

            if (attendancePointApp.Key == Guid.Empty)
                attendancePointApp.Key = Guid.NewGuid();

            // Check if Attendance Point App exists
            var existingAttendancePointApp = await dataContext.AttendancePointApps.FirstOrDefaultAsync(x => x.Key == attendancePointApp.Key && x.DeletedAt == null);
            //var ExistingCheckIn= await dataContext.AttendancePointApps.FirstOrDefaultAsync(x => x.EmployeeKey == attendancePointApp.EmployeeKey && x.AbsenceTime.Date == attendancePointApp.AbsenceTime.Date && x.InOutMode == InOutMode.CheckIn && x.DeletedAt == null)
            //    ?? throw new KeyNotFoundException($"Sudah melakukan Absensi {attendancePointApp.InOutMode} {attendancePointApp.AbsenceTime.ToString("HH:mm")} sebelumnya.");
            //var ExistingCheckOut = await dataContext.AttendancePointApps.FirstOrDefaultAsync(x => x.EmployeeKey == attendancePointApp.EmployeeKey && x.AbsenceTime.Date == attendancePointApp.AbsenceTime.Date && x.InOutMode == InOutMode.CheckOut && x.DeletedAt == null)
            //    ?? throw new KeyNotFoundException($"Sudah melakukan Absensi {attendancePointApp.InOutMode} {attendancePointApp.AbsenceTime.ToString("HH:mm")} sebelumnya.");
            //var existingAttendancePointAppMode = await dataContext.AttendancePointApps.FirstOrDefaultAsync(x => x.InOutMode == attendancePointApp.InOutMode && x.EmployeeKey == attendancePointApp.EmployeeKey && x.AbsenceTime.Date == attendancePointApp.AbsenceTime.Date && x.DeletedAt == null)
            // ?? throw new KeyNotFoundException($"Sudah melakukan Absensi {attendancePointApp.InOutMode} {attendancePointApp.AbsenceTime.ToString("HH:mm")} sebelumnya.");
            if (existingAttendancePointApp == null)
            {
                // Add new Attendance Point App with AbsenceTime set to current time SERVER not MOBILE
                AttendancePointApp attendancePointAppNew = new AttendancePointApp
                {
                    Key = attendancePointApp.Key,
                    EmployeeKey = attendancePointApp.EmployeeKey,
                    Latitude = attendancePointApp.Latitude,
                    Longitude = attendancePointApp.Longitude,
                    InOutMode = attendancePointApp.InOutMode,
                    AbsenceTime = DateTime.Now, //DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                    Documents = attendancePointApp.Documents
                };
                dataContext.AttendancePointApps.Add(attendancePointAppNew);
            }
            //else
            //{
            //    attendancePointApp.CreatedAt = existingAttendancePointApp.CreatedAt;
            //    attendancePointApp.CreatedBy = existingAttendancePointApp.CreatedBy;
            //    dataContext.AttendancePointApps.Entry(existingAttendancePointApp).CurrentValues.SetValues(attendancePointApp);
            //}

            await dataContext.SaveChangesAsync();
            await Task.CompletedTask;
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new[] { ex.Message });
        }  
    }

    public async Task<List<EarlyOutPermit>> GetEarlyOuts(Guid employeeKey)
    {
        var earlyOuts = await dataContext.EarlyOutPermits
            .Where(x => x.EmployeeKey == employeeKey)
            .ToListAsync();

        if (earlyOuts == null || earlyOuts.Count == 0)
        {
            throw new KeyNotFoundException($"No early out permits found for Employee key {employeeKey}.");
        }

        return earlyOuts;
    }
    public async Task<EarlyOutPermit> GetEarlyOutPermitForm(Guid earlyoutkey)
    {
        var earlyOutPermit = await dataContext.EarlyOutPermits
            .FindAsync(earlyoutkey);
        if (earlyOutPermit == null)
        {
            throw new KeyNotFoundException($"Early out permit with key {earlyoutkey} not found.");
        }
        return earlyOutPermit;
    }
    public async Task<Result> SaveEarlyOutPermit(EarlyOutPermitDto form)
    {
        try
        {
            var earlyOutPermit = form.ConvertToEntity();

            if (form?.Documents?.Count > 0)
            {
                var documentKeys = new List<Guid>();
                foreach (var document in form.Documents)
                {
                    var assetResult = await SaveAsset(document);
                    documentKeys.Add(assetResult.Value.Key);
                    if (!assetResult.Succeeded)
                    {
                        return Result.Failure(new[] { "Gagal menyimpan dokumen asset." });
                    }
                }
                earlyOutPermit.Documents = documentKeys.ToArray();
            }

            if (earlyOutPermit.Key == Guid.Empty)
                earlyOutPermit.Key = Guid.NewGuid();

            var existingEarlyOutPermit = await dataContext.EarlyOutPermits.FirstOrDefaultAsync(x => x.Key == earlyOutPermit.Key && x.DeletedAt == null);

            if (existingEarlyOutPermit == null)
            {
                //Add new Early Out Permit
                dataContext.EarlyOutPermits.Add(earlyOutPermit);
            }
            else
            {
                //Update existing Early Out Permit
                earlyOutPermit.CreatedAt = existingEarlyOutPermit.CreatedAt;
                earlyOutPermit.CreatedBy = existingEarlyOutPermit.CreatedBy;
                dataContext.EarlyOutPermits.Entry(existingEarlyOutPermit).CurrentValues.SetValues(earlyOutPermit);
            }

            var result = await dataContext.SaveChangesAsync();

            //Send First Level Approver Email and Submitter Email Notification
            await SendFirstLevelApproverEmailNotif(ApprovalCategory.EarlyOutPermit, earlyOutPermit.Key);

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new[] { ex.Message });
        }
    }

    public async Task<List<LatePermit>> GetLatePermits(Guid employeeKey)
    {
        var latePermits = await dataContext.LatePermits
            .Where(x => x.EmployeeKey == employeeKey)
            .ToListAsync();

        if (latePermits == null || latePermits.Count == 0)
        {
            throw new KeyNotFoundException($"No late permits found for Employee key {employeeKey}.");
        }

        return latePermits;

    }

    public async Task<LatePermit> GetLatePermitForm(Guid latepermitkey)
    {
        var latePermit = await dataContext.LatePermits
            .FindAsync(latepermitkey);
        if (latePermit == null)
        {
            throw new KeyNotFoundException($"Late permit with key {latepermitkey} not found.");
        }
        return latePermit;
    }

    public async Task<Result> SaveLatePermit(LatePermitDto form)
    {
        try
        {
            var latePermit = form.ConvertToEntity();

            if (form?.Documents?.Count > 0)
            {
                var documentKeys = new List<Guid>();
                foreach (var document in form.Documents)
                {
                    var assetResult = await SaveAsset(document);
                    documentKeys.Add(assetResult.Value.Key);
                    if (!assetResult.Succeeded)
                    {
                        return Result.Failure(new[] { "Gagal menyimpan dokumen asset." });
                    }
                }
                latePermit.Documents = documentKeys.ToArray();
            }

            if (latePermit.Key == Guid.Empty)
                latePermit.Key = Guid.NewGuid();

            var existingLatePermit = await dataContext.LatePermits.FirstOrDefaultAsync(x => x.Key == latePermit.Key && x.DeletedAt == null);

            if (existingLatePermit == null)
            { 
                dataContext.LatePermits.Add(latePermit);
            }
            else
            { 
                latePermit.CreatedAt = existingLatePermit.CreatedAt;
                latePermit.CreatedBy = existingLatePermit.CreatedBy;
                dataContext.LatePermits.Entry(existingLatePermit).CurrentValues.SetValues(latePermit);
            }
            
            var result = await dataContext.SaveChangesAsync();

            //Send First Level Approver Email and Submitter Email Notification
            var resultEmailNotif = SendFirstLevelApproverEmailNotif(ApprovalCategory.LatePermit, latePermit.Key);
        }
        catch (Exception ex)
        {
            return Result.Failure(new[] { ex.Message });
        }

        return Result.Success();
    }

    public async Task<List<LeaveSubmission>> GetLeaves(Guid employeeKey)
    {
        var leaves = await dataContext.LeaveSubmissions
            .Where(x => x.EmployeeKey == employeeKey)
            .ToListAsync();

        if (leaves == null || leaves.Count == 0)
        {
            throw new KeyNotFoundException($"No leave submissions found for Employee key {employeeKey}.");
        }

        return leaves;
    }

    public async Task<LeaveSubmission> GetLeaveForm(Guid leaveKey)
    {
        var leave = await dataContext.LeaveSubmissions
            .FindAsync(leaveKey);
        if (leave == null)
        {
            throw new KeyNotFoundException($"Leave submission with key {leaveKey} not found.");
        }
        return leave;
    }

    public async Task<List<Leave>> GetMasterLeaves(Guid companyKey)
    {
        var masterLeaves = await dataContext.Leaves.Where(x => x.CompanyKey == companyKey && x.DeletedAt == null).ToListAsync();

        if (masterLeaves == null)
            throw new Exception("Leaves not found");

        return masterLeaves;
    }

    public async Task<Leave> GetMasterLeaveForm(Guid leaveKey)
    {
        var masterLeave = await dataContext.Leaves.FindAsync(leaveKey);

        if (masterLeave == null)
            throw new KeyNotFoundException($"Leave with key {leaveKey} not found.");

        return masterLeave;
    }

    public async Task<Result> SaveLeaveSubmission(LeaveSubmissionDto form)
    {
        try
        {
            var leaveSubmission = form.ConvertToEntity();

            if (form?.Documents?.Count > 0)
            {
                var documentKeys = new List<Guid>();
                foreach (var document in form.Documents)
                {
                    var assetResult = await SaveAsset(document);
                    documentKeys.Add(assetResult.Value.Key);
                    if (!assetResult.Succeeded)
                    {
                        return Result.Failure(new[] { "Gagal menyimpan dokumen asset." });
                    }
                }
                leaveSubmission.Documents = documentKeys.ToArray();
            }

            if (leaveSubmission.Key == Guid.Empty)
                leaveSubmission.Key = Guid.NewGuid();
             
            var existingLeaveSubmission = await dataContext.LeaveSubmissions.FirstOrDefaultAsync(x => x.Key == leaveSubmission.Key && x.DeletedAt == null);
            if (existingLeaveSubmission == null)
            { 
                dataContext.LeaveSubmissions.Add(leaveSubmission);
            }
            else
            { 
                leaveSubmission.CreatedAt = existingLeaveSubmission.CreatedAt;
                leaveSubmission.CreatedBy = existingLeaveSubmission.CreatedBy;
                dataContext.LeaveSubmissions.Entry(existingLeaveSubmission).CurrentValues.SetValues(leaveSubmission);
            }

            var result = await dataContext.SaveChangesAsync();

            //Send First Level Approver Email and Submitter Email Notification
            var resultEmailNotif = SendFirstLevelApproverEmailNotif(ApprovalCategory.LeavePermit, leaveSubmission.Key);
        }
        catch (Exception ex)
        {
            return Result.Failure(new[] { ex.Message });
        }

        return Result.Success();
    }

    public async Task<List<OutPermit>> GetOutPermits(Guid employeeKey)
    {
        var outPermits = await dataContext.OutPermits
            .Where(x => x.EmployeeKey == employeeKey)
            .ToListAsync();

        if (outPermits == null || outPermits.Count == 0)
        {
            throw new KeyNotFoundException($"No out permits found for Employee key {employeeKey}.");
        }

        return outPermits;
    }

    public async Task<OutPermit> GetOutPermitForm(Guid outpermitkey)
    {
        var outPermit = await dataContext.OutPermits
            .FindAsync(outpermitkey);
        if (outPermit == null)
        {
            throw new KeyNotFoundException($"Out permit with key {outpermitkey} not found.");
        }
        return outPermit;
    }

    public async Task<Result> SaveOutPermit(OutPermitDto form)
    {
        try
        {
            var outPermit = form.ConvertToEntity();

            if (form?.Documents?.Count > 0)
            {
                var documentKeys = new List<Guid>();
                foreach (var document in form.Documents)
                {
                    var assetResult = await SaveAsset(document);
                    documentKeys.Add(assetResult.Value.Key);
                    if (!assetResult.Succeeded)
                    {
                        return Result.Failure(new[] { "Gagal menyimpan dokumen asset." });
                    }
                }
                outPermit.Documents = documentKeys.ToArray();
            }

            if (outPermit.Key == Guid.Empty)
            {
                outPermit.Key = Guid.NewGuid();
            }


            var existingOutPermit = await dataContext.OutPermits.FirstOrDefaultAsync(x => x.Key == outPermit.Key && x.DeletedAt == null);

            if (existingOutPermit == null)
            { 
                dataContext.OutPermits.Add(outPermit);
            }
            else
            { 
                outPermit.CreatedAt = existingOutPermit.CreatedAt;
                outPermit.CreatedBy = existingOutPermit.CreatedBy;
                dataContext.OutPermits.Entry(existingOutPermit).CurrentValues.SetValues(outPermit);
            }

            var result = await dataContext.SaveChangesAsync();

            //Send First Level Approver Email and Submitter Email Notification
            var resultEmailNotif = SendFirstLevelApproverEmailNotif(ApprovalCategory.OutPermit, outPermit.Key);
        }
        catch (Exception ex)
        {
            return Result.Failure(new[] { ex.Message });
        }

        return Result.Success();
    }

    public async Task<List<OvertimeLetter>> GetOvertimeLetters(Guid employeeKey)
    {
        var overtimeLetters = await dataContext.OvertimeLetters
            .Where(x => x.EmployeeKey == employeeKey)
            .ToListAsync();

        if (overtimeLetters == null || overtimeLetters.Count == 0)
        {
            throw new KeyNotFoundException($"No overtime letters found for Employee key {employeeKey}.");
        }

        return overtimeLetters;
    }

    public async Task<OvertimeLetter> GetOvertimeLetterForm(Guid overtimeletterkey)
    {
        var overtimeLetter = await dataContext.OvertimeLetters
            .FindAsync(overtimeletterkey);

        if (overtimeLetter == null)
            throw new KeyNotFoundException($"Overtime letter with key {overtimeletterkey} not found.");

        return overtimeLetter;

    }
    public async Task<Result> SaveOvertimeLetter(OvertimeLetterDto form)
    {
        try
        {
            var overtimeLetter = form.ConvertToEntity();

            if (form?.Documents?.Count > 0)
            {
                var documentKeys = new List<Guid>();
                foreach (var document in form.Documents)
                {
                    var assetResult = await SaveAsset(document);
                    documentKeys.Add(assetResult.Value.Key);
                    if (!assetResult.Succeeded)
                    {
                        return Result.Failure(new[] { "Gagal menyimpan dokumen asset." });
                    }
                }
                overtimeLetter.Documents = documentKeys.ToArray();
            }

            if (overtimeLetter.Key == Guid.Empty)
                overtimeLetter.Key = Guid.NewGuid();

            //Check if overtime letter is exists
            var existingOvertimeLetter = await dataContext.OvertimeLetters.FirstOrDefaultAsync(x => x.Key == overtimeLetter.Key && x.DeletedAt == null);

            if (existingOvertimeLetter == null)
            { 
                dataContext.OvertimeLetters.Add(overtimeLetter);
            }
            else
            { 
                overtimeLetter.CreatedAt = existingOvertimeLetter.CreatedAt;
                overtimeLetter.CreatedBy = existingOvertimeLetter.CreatedBy;
                dataContext.OvertimeLetters.Entry(existingOvertimeLetter).CurrentValues.SetValues(overtimeLetter);
            }

            var result = await dataContext.SaveChangesAsync();

            //Send First Level Approver Email and Submitter Email Notification
            var resultEmailNotif = SendFirstLevelApproverEmailNotif(ApprovalCategory.OvertimeLetter, overtimeLetter.Key);
        }
        catch (Exception ex)
        {
            return Result.Failure(new[] { ex.Message });
        }

        return Result.Success();
    }

    public async Task<ApprovalConfig> GetApprovalConfig(Guid employeeKey) 
    {
        var approvalConfig = await (from ea in dataContext.EmployeesAttendances
                                    join apc in dataContext.ApprovalConfigs on ea.ApprovalConfigKey equals apc.Key
                                    where ea.EmployeeKey == employeeKey
                                    select new ApprovalConfig
                                    {
                                        Key = apc.Key,
                                        Name = apc.Name,
                                        Description = apc.Description
                                    })
                                    .FirstOrDefaultAsync();

        if (approvalConfig == null)
            throw new KeyNotFoundException($"No approval configs found for Employee Key {employeeKey}.");

        return approvalConfig;
    }

    public async Task<List<Approver>> GetApprovers(Guid approvalConfigKey, Guid employeeKey)
    {
        var approvers = new List<Approver>();

        //Get employee direct supervisor
        var directSupervisor = await (from emp in dataContext.Employees
                                      join spv in dataContext.Employees on emp.DirectSupervisorKey equals spv.Key into directSupervisorGroup
                                      from directSPV in directSupervisorGroup.DefaultIfEmpty()
                                      join psnl in dataContext.EmployeePersonals on directSPV.Key equals psnl.EmployeeKey into directPersonalGroup
                                      from directPersonal in directPersonalGroup.DefaultIfEmpty()
                                      join position in dataContext.Positions on directSPV.PositionKey equals position.Key into positionGroup
                                      from position in positionGroup.DefaultIfEmpty()
                                      where emp.Key == employeeKey
                                      select new
                                      {
                                          Employee = directSPV,
                                          EmployeePersonal = directPersonal,
                                          Position = position
                                      }).FirstOrDefaultAsync();

        //Add direct spv as the first approver if exist
        if (directSupervisor != null)
        {
            approvers.Add(new Approver
            {
                Key = Guid.Empty,
                ApprovalConfigKey = approvalConfigKey,
                EmployeeKey = directSupervisor.Employee.Key,
                Email = directSupervisor.EmployeePersonal.Email,
                Position = directSupervisor.Position.Name,
                Level = 1,
                Action = "Approver",
                ApproverCategory = ApproverCategory.DirectSupervisor,
                User = directSupervisor.Employee                
            });
        }

        var queries = await (from ea in dataContext.EmployeesAttendances
                             join ac in dataContext.ApprovalConfigs on ea.ApprovalConfigKey equals ac.Key
                             join apr in dataContext.Approvers on ac.Key equals apr.ApprovalConfigKey
                             join emp in dataContext.Employees on apr.EmployeeKey equals emp.Key
                             join pos in dataContext.Positions on emp.PositionKey equals pos.Key
                             where ea.EmployeeKey == employeeKey && ea.ApprovalConfigKey != Guid.Empty
                             select new
                             {
                                 ApprovalConfig = ac,
                                 EmployeeAttendance = ea,
                                 Employee = emp,
                                 Approver = apr,
                                 Position = pos
                             }).OrderBy(x => x.Approver.Level).ToListAsync();

        //Add other approvers from ApprovalConfig (start from Level 2)
        foreach (var approver in queries)
        {
            approvers.Add(new Approver
            {
                Key = approver.Approver.Key,
                ApprovalConfigKey = approver.ApprovalConfig.Key,
                EmployeeKey = approver.Employee.Key,
                Email = approver.Approver.Email,
                Position = approver.Position.Name,
                Level = approver.Approver.Level,
                Action = approver.Approver.Action,
                ApproverCategory = approver.Approver.ApproverCategory,
                ApprovalConfig = approver.ApprovalConfig,
                User = approver.Employee
            });
        }

        if (approvers == null || approvers.Count == 0)
        {
            throw new KeyNotFoundException($"Tidak ditemukan Approval Config {approvalConfigKey}.");
        }

        return approvers;
    }

    public async Task<Result<ApprovalTransaction>> SaveApprovalTransaction(ApprovalTransactionDto form)
    {
        var approvalTransaction = form.ConvertToEntity();

        try
        {
            if (approvalTransaction.Key == Guid.Empty)
            {
                approvalTransaction.Key = Guid.NewGuid();
                approvalTransaction.ApprovalStatus = ApprovalStatus.Waiting;
            } 

            var existingApprovalTransaction = await dataContext.ApprovalTransactions.FirstOrDefaultAsync(x => x.Key == approvalTransaction.Key);

            if (existingApprovalTransaction == null)
            { 
                dataContext.ApprovalTransactions.Add(approvalTransaction);
            }
            else
            {
                approvalTransaction.CreatedAt = existingApprovalTransaction.CreatedAt;
                approvalTransaction.CreatedBy = existingApprovalTransaction.CreatedBy;
                dataContext.ApprovalTransactions.Update(existingApprovalTransaction);
            }

            if (form.ApprovalStamps != null && form.ApprovalStamps.Any())
            {
                _ = await dataContext.ApprovalStamps
                          .Where(x => x.ApprovalTransactionKey == approvalTransaction.Key)
                .ExecuteDeleteAsync();

                var stampEntities = form.ApprovalStamps?.Select(x => x.ConvertToEntity());

                foreach (var detail in approvalTransaction.ApprovalStamps ?? Enumerable.Empty<ApprovalStamp>())
                {
                    detail.Key = Guid.NewGuid();
                    detail.ApprovalTransactionKey = approvalTransaction.Key;

                    dataContext.ApprovalStamps.Add(detail);
                }
            }

            await dataContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            return Result<ApprovalTransaction>.Failure(new[] { ex.Message });
        }

        return Result<ApprovalTransaction>.Success(approvalTransaction);
    }


    public async Task<List<ApprovalStampDto>> CreateApprovalStamps(Approver[] approvers)
    {
        var result = approvers
                       .Select((approver, index) => new ApprovalStampDto
                       {
                           Key = Guid.NewGuid(),
                           EmployeeKey = approver.EmployeeKey,
                           Level = approver.Level,
                           Status = ApprovalStatus.Waiting,
                           DateStamp = DateTime.Now.ToUniversalTime(),
                           RejectReason = String.Empty,
                           Email = approver.Email
                       }).ToList();
        return await Task.FromResult(result);
    }

    public async Task<string> SaveFileAsync(string fileName, byte[] fileBytes)
    {
        assetConfig = assetConfigOptions.Value; 
        var uploadPath = assetConfig.Directory;
        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        var uniqueFileName = $"{fileName}";
        var filePath = Path.Combine(uploadPath, uniqueFileName);

        await File.WriteAllBytesAsync(filePath, fileBytes);

        return Path.Combine(filePath, uniqueFileName).Replace("\\", "/");
    }
    public async Task<Result<Asset>> SaveAsset(AssetDto assetDto)
    {
        try
        { 
            var fileName = assetDto.FileName;
            var base64string = assetDto.Base64Data;
            var fileBytes = Convert.FromBase64String(base64string);
            var filePath = await SaveFileAsync(fileName, fileBytes);

            var asset = new Asset
            {
                Key = Guid.NewGuid(),
                FileName = fileName,
                OriginalFileName = assetDto.OriginalFileName,
                MimeType = assetDto.MimeType,
                UploadAt = DateTime.UtcNow 
            };

            dataContext.Assets.Add(asset);
            await dataContext.SaveChangesAsync();
            return Result<Asset>.Success(asset);
        }
        catch (Exception ex)
        {
            return Result<Asset>.Failure(new[] { ex.Message });
        } 
    }

    public async Task<Employee> ChangeEmployeePhotoProfile(Guid employeeKey, IFormFile photoFile)
    {
        using var transaction = await dataContext.Database.BeginTransactionAsync();
        try
        { 
            var employee = await dataContext.Employees.FindAsync(employeeKey);
            if (employee == null)
            {
                throw new KeyNotFoundException($"Karyawan dengan key {employeeKey} tidak ditemukan.");
            }

            var newAssetKey = await SavePhotoFile(photoFile);

            if (employee.AssetKey.HasValue)
            {
                await DeleteOldPhotoFile(employee.AssetKey.Value);
            }

            // Update AssetKey di employee
            employee.AssetKey = newAssetKey;
            employee.UpdatedAt = DateTime.Now; 

            dataContext.Employees.Update(employee);
            await dataContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return employee;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task<Guid> SavePhotoFile(IFormFile photoFile)
    {
        if (assetConfigOptions == null)
        {
            throw new InvalidOperationException("AssetConfigOptions belum diinisialisasi.");
        }

        assetConfig = assetConfigOptions.Value;

        var fileExtension = Path.GetExtension(photoFile.FileName);
        var newFileName = $"{Guid.NewGuid()}{fileExtension}";

        List<string> directories = [.. assetConfig.Directory.Split("^_^")];
        var directoryPath = Path.Combine([.. directories]);

        // Pastikan direktori ada
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        var filePath = Path.Combine(directoryPath, newFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await photoFile.CopyToAsync(stream);
        }

        var asset = new Asset
        {
            Key = Guid.NewGuid(),
            FileName = newFileName,
            OriginalFileName = photoFile.FileName,
            MimeType = photoFile.ContentType, 
            UploadAt = DateTime.Now
        };

        dataContext.Assets.Add(asset);
        await dataContext.SaveChangesAsync();

        return asset.Key;
    }

    private async Task DeleteOldPhotoFile(Guid oldAssetKey)
    {
        try
        {
            var oldAsset = await dataContext.Assets.FindAsync(oldAssetKey);
            if (oldAsset != null)
            { 
                List<string> directories = [.. assetConfig.Directory.Split("^_^")];
                directories.Add(oldAsset.FileName);
                var oldFilePath = Path.Combine([.. directories]);

                if (File.Exists(oldFilePath))
                {
                    File.Delete(oldFilePath);
                } 
                dataContext.Assets.Remove(oldAsset);
                await dataContext.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            // Log error tapi jangan throw, karena ini adalah cleanup
            // Logger.LogError($"Error menghapus file lama: {ex.Message}");
        }
    }


    public async Task<UploadDocumentResponse> UploadDocument(IFormFile documentFile, string? description = null)
    {
        using var transaction = await dataContext.Database.BeginTransactionAsync();
        try
        {
            if (assetConfigOptions == null)
            {
                throw new InvalidOperationException("AssetConfigOptions belum diinisialisasi.");
            }

            assetConfig = assetConfigOptions.Value; 

            var fileExtension = Path.GetExtension(documentFile.FileName);
            var newFileName = $"{Guid.NewGuid()}{fileExtension}";

 
            List<string> directories = [.. assetConfig.Directory.Split("^_^")];
 
            directories.Add("documents");
            var directoryPath = Path.Combine([.. directories]);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

 
            var filePath = Path.Combine(directoryPath, newFileName);

            // Simpan file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await documentFile.CopyToAsync(stream);
            }

            var asset = new Asset
            {
                Key = Guid.NewGuid(),
                FileName = newFileName,
                OriginalFileName = documentFile.FileName,
                MimeType = GetMimeType(documentFile.ContentType), // Sesuaikan dengan StringLength(10)
                UploadAt = DateTime.Now 
            };

            dataContext.Assets.Add(asset);
            await dataContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return new UploadDocumentResponse
            {
                AssetKey = asset.Key,
                FileName = asset.OriginalFileName,
                FileSize = documentFile.Length, // Ambil dari IFormFile karena tidak ada di Asset
                ContentType = documentFile.ContentType,
                AssetType = GetAssetType(Path.GetExtension(documentFile.FileName)),
                Description = description ?? string.Empty,
                UploadDate = asset.UploadAt
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private string GetMimeType(string contentType)
    {
        // Karena MimeType dibatasi 10 karakter
        return contentType switch
        {
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => "docx",
            "application/msword" => "doc",
            "application/pdf" => "pdf",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" => "xlsx",
            "application/vnd.ms-excel" => "xls",
            "text/plain" => "txt",
            "text/csv" => "csv",
            "application/vnd.ms-powerpoint" => "ppt",
            "application/vnd.openxmlformats-officedocument.presentationml.presentation" => "pptx",
            "application/zip" => "zip",
            "application/x-rar-compressed" => "rar",
            _ => "file"
        };
    }

    private string GetAssetType(string fileExtension)
    {
        return fileExtension.ToLowerInvariant() switch
        {
            ".doc" or ".docx" => "Word Document",
            ".pdf" => "PDF Document",
            ".xls" or ".xlsx" => "Excel Document",
            ".txt" => "Text Document",
            ".csv" => "CSV Document",
            ".ppt" or ".pptx" => "PowerPoint Presentation",
            ".zip" => "ZIP Archive",
            ".rar" => "RAR Archive",
            _ => "Document"
        };
    }

    public async Task<DocumentInfo?> GetDocumentInfo(Guid assetKey)
    {
        var asset = await dataContext.Assets.FindAsync(assetKey);
        if (asset == null)
        {
            return null;
        }

        return new DocumentInfo
        {
            AssetKey = asset.Key,
            FileName = asset.FileName,
            OriginalFileName = asset.OriginalFileName,
            ContentType = GetContentTypeFromMimeType(asset.MimeType), // Convert kembali ke ContentType
            Size = 0, // Tidak ada di Asset, bisa dikosongkan atau hitung dari file
            AssetType = GetAssetTypeFromMimeType(asset.MimeType),
            Description = string.Empty, // Tidak ada di Asset
            UploadDate = asset.UploadAt
        };
    }
    private string GetContentTypeFromMimeType(string mimeType)
    {
        return mimeType switch
        {
            "docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "doc" => "application/msword",
            "pdf" => "application/pdf",
            "xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "xls" => "application/vnd.ms-excel",
            "txt" => "text/plain",
            "csv" => "text/csv",
            "ppt" => "application/vnd.ms-powerpoint",
            "pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            "zip" => "application/zip",
            "rar" => "application/x-rar-compressed",
            _ => "application/octet-stream"
        };
    }

    private string GetAssetTypeFromMimeType(string mimeType)
    {
        return mimeType switch
        {
            "docx" or "doc" => "Word Document",
            "pdf" => "PDF Document",
            "xlsx" or "xls" => "Excel Document",
            "txt" => "Text Document",
            "csv" => "CSV Document",
            "ppt" or "pptx" => "PowerPoint Presentation",
            "zip" => "ZIP Archive",
            "rar" => "RAR Archive",
            _ => "Document"
        };
    }

    public async Task<List<DocumentInfo>> GetDocuments(int page = 1, int pageSize = 10, string? fileType = null)
    {
        var query = dataContext.Assets.AsQueryable();

        if (!string.IsNullOrEmpty(fileType))
        {
            var mimeType = GetMimeTypeFromFileType(fileType);
            query = query.Where(a => a.MimeType == mimeType);
        }

        var documentMimeTypes = new[] { "doc", "docx", "pdf", "xls", "xlsx", "txt", "csv", ".ppt", ".pptx", ".zip", ".rar" };
        query = query.Where(a => documentMimeTypes.Contains(a.MimeType));

        var documents = await query
            .OrderByDescending(a => a.UploadAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new DocumentInfo
            {
                AssetKey = a.Key,
                FileName = a.FileName,
                OriginalFileName = a.OriginalFileName,
                ContentType = GetContentTypeFromMimeType(a.MimeType), 
                AssetType = GetAssetTypeFromMimeType(a.MimeType), 
                UploadDate = a.UploadAt
            })
            .ToListAsync();

        return documents;
    }

    private string GetMimeTypeFromFileType(string fileType)
    {
        return fileType.ToLowerInvariant() switch
        {
            "word" => "docx",
            "pdf" => "pdf",
            "excel" => "xlsx",
            "text" => "txt",
            "csv" => "csv",
            "ppt" => "ppt",
            "pptx" => "pptx",
            "zip" => "zip",
            "rar" => "rar",
            _ => "file"
        };
    }

    private async Task SendFirstLevelApproverEmailNotif(ApprovalCategory approvalCategory, Guid Key)
    {
        try
        {
            switch(approvalCategory)
            {
                case ApprovalCategory.EarlyOutPermit:
                    var earlyOutPermit = dataContext.EarlyOutPermits.FirstOrDefault(x => x.Key == Key);
                    if (earlyOutPermit != null)
                    {
                        var employeeDetail = await dataContext.EmployeeDetails.FirstOrDefaultAsync(x => x.EmployeeKey == earlyOutPermit.EmployeeKey);
                        if (employeeDetail?.EmployeeInfo == null)
                            throw new Exception("Employee not found");

                        var employee = employeeDetail.EmployeeInfo.ConvertToEntity();

                        var emailConfig = await dataContext.EmailConfigs.FirstOrDefaultAsync(x => x.IsActive);
                        if (emailConfig != null)
                        {
                            var emailModel = new EmailNotifModel
                            {
                                ApprovalCategory = ApprovalCategory.EarlyOutPermit,
                                EmployeeName = employee.FullName,
                                Number = earlyOutPermit.Number,
                                DateSubmission = earlyOutPermit.DateSubmission,
                                EarlyOutTimeOut = earlyOutPermit.TimeOut,
                                Description = earlyOutPermit.Description,
                                ApprovalStatus = earlyOutPermit.ApprovalStatus,
                                CompanyName = employee.Company?.Name ?? String.Empty,
                                CompanyAddress = employee.Company?.Address ?? String.Empty,
                                CompanyPostalCode = employee.Company?.PostalCode ?? String.Empty,
                                CompanyPhoneNumber = employee.Company?.PhoneNumber ?? String.Empty,
                                CompanyEmail = employee.Company?.Email ?? String.Empty
                            };

                            var htmlTemplate = await _emailService.GetPermitDetailHtml(emailModel);

                            //Create email log for employee
                            var employeeMail = new LogMailSenderDto
                            {
                                SenderEmail = emailConfig.Username,
                                SenderName = emailConfig.SenderName,
                                ReceiverEmail = employee.EmployeePersonal?.Email,
                                ReceiverName = employee.FullName,
                                Subject = AppGlobalization.SubjectEarlyOutPermitConfirmation,
                                Body = htmlTemplate,
                                QueueDate = DateTime.Now
                            };

                            await SaveLogMailSender(employeeMail);
                        }

                        var approvalTransaction = await GetApprovalRequestByTransactionKey(earlyOutPermit.ApprovalTransactionKey);
                        var approvalStamps = approvalTransaction.ApprovalStamps;
                        if (approvalStamps != null && approvalStamps.Any())
                        {
                            var firstLevelApprover = approvalStamps.FirstOrDefault(x => x.Level == 1);
                            if (firstLevelApprover != null)
                            {
                                var permitApproverUrl = _urlService.GetPermitApproverUrl(earlyOutPermit.ApprovalTransactionKey);

                                var emailModel = new EmailNotifModel
                                {
                                    ApprovalCategory = ApprovalCategory.EarlyOutPermit,
                                    EmployeeName = employee.FullName,
                                    ApproverName = firstLevelApprover.Approver.FullName,
                                    Number = earlyOutPermit.Number,
                                    DateSubmission = earlyOutPermit.DateSubmission,
                                    EarlyOutTimeOut = earlyOutPermit.TimeOut,
                                    Description = earlyOutPermit.Description,
                                    ApprovalStatus = earlyOutPermit.ApprovalStatus,
                                    CompanyName = employee.Company?.Name ?? String.Empty,
                                    CompanyAddress = employee.Company?.Address ?? String.Empty,
                                    CompanyPostalCode = employee.Company?.PostalCode ?? String.Empty,
                                    CompanyPhoneNumber = employee.Company?.PhoneNumber ?? String.Empty,
                                    CompanyEmail = employee.Company?.Email ?? String.Empty,
                                    ApproveLink = _urlService.GetLoginRedirectUrl(permitApproverUrl)
                                };

                                var htmlTemplate = await _emailService.GetPermitApproverDetailHtml(emailModel);

                                var approverEmail = new LogMailSenderDto
                                {
                                    Key = Guid.NewGuid(),
                                    SenderEmail = emailConfig.Username,
                                    SenderName = emailConfig.SenderName,
                                    ReceiverEmail = firstLevelApprover.Email,
                                    ReceiverName = firstLevelApprover.Approver.FullName ?? String.Empty,
                                    Subject = AppGlobalization.SubjectEarlyOutApproval,
                                    Body = htmlTemplate,
                                    QueueDate = DateTime.Now
                                };

                                await SaveLogMailSender(approverEmail);
                            }
                        }
                    }
                    break;
                case ApprovalCategory.LatePermit:
                    var latePermit = dataContext.LatePermits.FirstOrDefault(x => x.Key == Key);
                    if (latePermit != null)
                    {
                        var employeeDetail = await dataContext.EmployeeDetails.FirstOrDefaultAsync(x => x.EmployeeKey == latePermit.EmployeeKey);
                        if (employeeDetail?.EmployeeInfo == null)
                            throw new Exception("Employee not found");

                        var employee = employeeDetail.EmployeeInfo.ConvertToEntity();

                        var emailConfig = await dataContext.EmailConfigs.FirstOrDefaultAsync(x => x.IsActive);
                        if (emailConfig != null)
                        {
                            var emailModel = new EmailNotifModel
                            {
                                ApprovalCategory = ApprovalCategory.LatePermit,
                                EmployeeName = employee.FullName,
                                Number = latePermit.Number,
                                DateSubmission = latePermit.DateSubmission,
                                LatePermitTimeIn = latePermit.TimeIn,
                                Description = latePermit.Description,
                                ApprovalStatus = latePermit.ApprovalStatus,
                                CompanyName = employee.Company?.Name ?? String.Empty,
                                CompanyAddress = employee.Company?.Address ?? String.Empty,
                                CompanyPostalCode = employee.Company?.PostalCode ?? String.Empty,
                                CompanyPhoneNumber = employee.Company?.PhoneNumber ?? String.Empty,
                                CompanyEmail = employee.Company?.Email ?? String.Empty
                            };

                            var htmlTemplate = await _emailService.GetPermitDetailHtml(emailModel);

                            //Create email log for employee
                            var employeeMail = new LogMailSenderDto
                            {
                                SenderEmail = emailConfig.Username,
                                SenderName = emailConfig.SenderName,
                                ReceiverEmail = employee.EmployeePersonal?.Email,
                                ReceiverName = employee.FullName,
                                Subject = AppGlobalization.SubjectLatePermitConfirmation,
                                Body = htmlTemplate,
                                QueueDate = DateTime.Now
                            };

                            await SaveLogMailSender(employeeMail);
                        }

                        var approvalTransaction = await GetApprovalRequestByTransactionKey(latePermit.ApprovalTransactionKey);
                        var approvalStamps = approvalTransaction.ApprovalStamps;
                        if (approvalStamps != null && approvalStamps.Any())
                        {
                            var firstLevelApprover = approvalStamps.FirstOrDefault(x => x.Level == 1);
                            if (firstLevelApprover != null)
                            {
                                var permitApproverUrl = _urlService.GetPermitApproverUrl(latePermit.ApprovalTransactionKey);

                                var emailModel = new EmailNotifModel
                                {
                                    ApprovalCategory = ApprovalCategory.LatePermit,
                                    EmployeeName = employee.FullName,
                                    ApproverName = firstLevelApprover.Approver.FullName,
                                    Number = latePermit.Number,
                                    DateSubmission = latePermit.DateSubmission,
                                    LatePermitTimeIn = latePermit.TimeIn,
                                    Description = latePermit.Description,
                                    ApprovalStatus = latePermit.ApprovalStatus,
                                    CompanyName = employee.Company?.Name ?? String.Empty,
                                    CompanyAddress = employee.Company?.Address ?? String.Empty,
                                    CompanyPostalCode = employee.Company?.PostalCode ?? String.Empty,
                                    CompanyPhoneNumber = employee.Company?.PhoneNumber ?? String.Empty,
                                    CompanyEmail = employee.Company?.Email ?? String.Empty,
                                    ApproveLink = _urlService.GetLoginRedirectUrl(permitApproverUrl)
                                };

                                var htmlTemplate = await _emailService.GetPermitApproverDetailHtml(emailModel);

                                var approverEmail = new LogMailSenderDto
                                {
                                    Key = Guid.NewGuid(),
                                    SenderEmail = emailConfig.Username,
                                    SenderName = emailConfig.SenderName,
                                    ReceiverEmail = firstLevelApprover.Email,
                                    ReceiverName = firstLevelApprover.Approver.FullName ?? String.Empty,
                                    Subject = AppGlobalization.SubjectLatePermitApproval,
                                    Body = htmlTemplate,
                                    QueueDate = DateTime.Now
                                };

                                await SaveLogMailSender(approverEmail);
                            }
                        }
                    }
                    break;
                case ApprovalCategory.LeavePermit:
                    var leaveSubmission = await (from lv in dataContext.Leaves
                                                 join ls in dataContext.LeaveSubmissions on lv.Key equals ls.LeaveKey
                                                 where ls.Key == Key
                                                 select new LeaveSubmission
                                                 {
                                                     Key = ls.Key,
                                                     EmployeeKey = ls.EmployeeKey,
                                                     LeaveKey = ls.LeaveKey,
                                                     DateStart = ls.DateStart,
                                                     DateEnd = ls.DateEnd,
                                                     Duration = ls.Duration,
                                                     ApprovalStatus = ls.ApprovalStatus,
                                                     Documents = ls.Documents,
                                                     Description = ls.Description,
                                                     LeaveCode = ls.LeaveCode,
                                                     Number = ls.Number,
                                                     ApprovalTransactionKey = ls.ApprovalTransactionKey,
                                                     LeaveQuotaKey = ls.LeaveQuotaKey,
                                                     Leave = lv
                                                 }).FirstOrDefaultAsync();
                    if (leaveSubmission != null)
                    {
                        var employeeDetail = await dataContext.EmployeeDetails.FirstOrDefaultAsync(x => x.EmployeeKey == leaveSubmission.EmployeeKey);
                        if (employeeDetail?.EmployeeInfo == null)
                            throw new Exception("Employee not found");

                        var employee = employeeDetail.EmployeeInfo.ConvertToEntity();

                        var emailConfig = await dataContext.EmailConfigs.FirstOrDefaultAsync(x => x.IsActive);
                        if (emailConfig != null)
                        {
                            var emailModel = new EmailNotifModel
                            {
                                ApprovalCategory = ApprovalCategory.LeavePermit,
                                EmployeeName = employee.FullName,
                                Number = leaveSubmission.Number,
                                LeaveCategory = leaveSubmission.Leave?.Name,
                                LeaveFromDate = leaveSubmission.DateStart,
                                LeaveEndDate = leaveSubmission.DateEnd,
                                LeaveDuration = leaveSubmission.Duration,
                                Description = leaveSubmission.Description,
                                ApprovalStatus = leaveSubmission.ApprovalStatus,
                                CompanyName = employee.Company?.Name ?? String.Empty,
                                CompanyAddress = employee.Company?.Address ?? String.Empty,
                                CompanyPostalCode = employee.Company?.PostalCode ?? String.Empty,
                                CompanyPhoneNumber = employee.Company?.PhoneNumber ?? String.Empty,
                                CompanyEmail = employee.Company?.Email ?? String.Empty
                            };

                            var htmlTemplate = await _emailService.GetPermitDetailHtml(emailModel);

                            //Create email log for employee
                            var employeeMail = new LogMailSenderDto
                            {
                                SenderEmail = emailConfig.Username,
                                SenderName = emailConfig.SenderName,
                                ReceiverEmail = employee.EmployeePersonal?.Email,
                                ReceiverName = employee.FullName,
                                Subject = AppGlobalization.SubjectLeaveSubmissionConfirmation,
                                Body = htmlTemplate,
                                QueueDate = DateTime.Now
                            };

                            await SaveLogMailSender(employeeMail);
                        }

                        var approvalTransaction = await GetApprovalRequestByTransactionKey(leaveSubmission.ApprovalTransactionKey);
                        var approvalStamps = approvalTransaction.ApprovalStamps;
                        if (approvalStamps != null && approvalStamps.Any())
                        {
                            var firstLevelApprover = approvalStamps.FirstOrDefault(x => x.Level == 1);
                            if (firstLevelApprover != null)
                            {
                                var permitApproverUrl = _urlService.GetPermitApproverUrl(leaveSubmission.ApprovalTransactionKey);
                                var emailModel = new EmailNotifModel
                                {
                                    ApprovalCategory = ApprovalCategory.LeavePermit,
                                    EmployeeName = employee.FullName,
                                    ApproverName = firstLevelApprover.Approver.FullName,
                                    Number = leaveSubmission.Number,
                                    LeaveCategory = leaveSubmission.Leave?.Name,
                                    LeaveFromDate = leaveSubmission.DateStart,
                                    LeaveEndDate = leaveSubmission.DateEnd,
                                    LeaveDuration = leaveSubmission.Duration,
                                    Description = leaveSubmission.Description,
                                    ApprovalStatus = leaveSubmission.ApprovalStatus,
                                    CompanyName = employee.Company?.Name ?? String.Empty,
                                    CompanyAddress = employee.Company?.Address ?? String.Empty,
                                    CompanyPostalCode = employee.Company?.PostalCode ?? String.Empty,
                                    CompanyPhoneNumber = employee.Company?.PhoneNumber ?? String.Empty,
                                    CompanyEmail = employee.Company?.Email ?? String.Empty,
                                    ApproveLink = _urlService.GetLoginRedirectUrl(permitApproverUrl)
                                };

                                var htmlTemplate = await _emailService.GetPermitApproverDetailHtml(emailModel);

                                var approverEmail = new LogMailSenderDto
                                {
                                    Key = Guid.NewGuid(),
                                    SenderEmail = emailConfig.Username,
                                    SenderName = emailConfig.SenderName,
                                    ReceiverEmail = firstLevelApprover.Email,
                                    ReceiverName = firstLevelApprover.Approver.FullName ?? String.Empty,
                                    Subject = AppGlobalization.SubjectLeaveSubmissionApproval,
                                    Body = htmlTemplate,
                                    QueueDate = DateTime.Now
                                };

                                await SaveLogMailSender(approverEmail);
                            }
                        }
                    }
                    break;
                case ApprovalCategory.OutPermit:
                    var outPermit = await dataContext.OutPermits.FirstOrDefaultAsync(x => x.Key == Key);
                    if (outPermit != null)
                    {
                        var employeeDetail = await dataContext.EmployeeDetails.FirstOrDefaultAsync(x => x.EmployeeKey == outPermit.EmployeeKey);
                        if (employeeDetail?.EmployeeInfo == null)
                            throw new Exception("Employee not found");

                        var employee = employeeDetail.EmployeeInfo.ConvertToEntity();

                        var emailConfig = await dataContext.EmailConfigs.FirstOrDefaultAsync(x => x.IsActive);
                        if (emailConfig != null)
                        {
                            var emailModel = new EmailNotifModel
                            {
                                ApprovalCategory = ApprovalCategory.OutPermit,
                                EmployeeName = employee.FullName,
                                Number = outPermit.Number,
                                DateSubmission = outPermit.DateSubmission,
                                OutPermit = outPermit.OutPermitSubmission,
                                BackToWork = outPermit.BackToWork,
                                Description = outPermit.Description,
                                ApprovalStatus = outPermit.ApprovalStatus,
                                CompanyName = employee.Company?.Name ?? String.Empty,
                                CompanyAddress = employee.Company?.Address ?? String.Empty,
                                CompanyPostalCode = employee.Company?.PostalCode ?? String.Empty,
                                CompanyPhoneNumber = employee.Company?.PhoneNumber ?? String.Empty,
                                CompanyEmail = employee.Company?.Email ?? String.Empty
                            };

                            var htmlTemplate = await _emailService.GetPermitDetailHtml(emailModel);

                            //Create email log for employee
                            var employeeMail = new LogMailSenderDto
                            {
                                SenderEmail = emailConfig.Username,
                                SenderName = emailConfig.SenderName,
                                ReceiverEmail = employee.EmployeePersonal?.Email,
                                ReceiverName = employee.FullName,
                                Subject = AppGlobalization.SubjectOutPermitConfirmation,
                                Body = htmlTemplate,
                                QueueDate = DateTime.Now
                            };

                            await SaveLogMailSender(employeeMail);
                        }

                        var approvalTransaction = await GetApprovalRequestByTransactionKey(outPermit.ApprovalTransactionKey);
                        var approvalStamps = approvalTransaction.ApprovalStamps;
                        if (approvalStamps != null && approvalStamps.Any())
                        {
                            var firstLevelApprover = approvalStamps.FirstOrDefault(x => x.Level == 1);
                            if (firstLevelApprover != null)
                            {
                                var permitApproverUrl = _urlService.GetPermitApproverUrl(outPermit.ApprovalTransactionKey);

                                var emailModel = new EmailNotifModel
                                {
                                    ApprovalCategory = ApprovalCategory.OutPermit,
                                    EmployeeName = employee.FullName,
                                    ApproverName = firstLevelApprover.Approver.FullName,
                                    Number = outPermit.Number,
                                    DateSubmission = outPermit.DateSubmission,
                                    OutPermit = outPermit.OutPermitSubmission,
                                    BackToWork = outPermit.BackToWork,
                                    Description = outPermit.Description,
                                    ApprovalStatus = outPermit.ApprovalStatus,
                                    CompanyName = employee.Company?.Name ?? String.Empty,
                                    CompanyAddress = employee.Company?.Address ?? String.Empty,
                                    CompanyPostalCode = employee.Company?.PostalCode ?? String.Empty,
                                    CompanyPhoneNumber = employee.Company?.PhoneNumber ?? String.Empty,
                                    CompanyEmail = employee.Company?.Email ?? String.Empty,
                                    ApproveLink = _urlService.GetLoginRedirectUrl(permitApproverUrl)
                                };

                                var htmlTemplate = await _emailService.GetPermitApproverDetailHtml(emailModel);

                                var approverEmail = new LogMailSenderDto
                                {
                                    Key = Guid.NewGuid(),
                                    SenderEmail = emailConfig.Username,
                                    SenderName = emailConfig.SenderName,
                                    ReceiverEmail = firstLevelApprover.Email,
                                    ReceiverName = firstLevelApprover.Approver.FullName ?? String.Empty,
                                    Subject = AppGlobalization.SubjectOutPermitApproval,
                                    Body = htmlTemplate,
                                    QueueDate = DateTime.Now
                                };

                                await SaveLogMailSender(approverEmail);
                            }
                        }
                    }
                    break;
                case ApprovalCategory.OvertimeLetter:
                    var overtimeLetter = await dataContext.OvertimeLetters.FirstOrDefaultAsync(x => x.Key == Key);
                    if (overtimeLetter != null)
                    {
                        var employeeDetail = await dataContext.EmployeeDetails.FirstOrDefaultAsync(x => x.EmployeeKey == overtimeLetter.EmployeeKey);
                        if (employeeDetail?.EmployeeInfo == null)
                            throw new Exception("Employee not found");

                        var employee = employeeDetail.EmployeeInfo.ConvertToEntity();

                        var emailConfig = await dataContext.EmailConfigs.FirstOrDefaultAsync(x => x.IsActive);
                        if (emailConfig != null)
                        {
                            var emailModel = new EmailNotifModel
                            {
                                ApprovalCategory = ApprovalCategory.OvertimeLetter,
                                EmployeeName = employee.FullName,
                                Number = overtimeLetter.Number,
                                DateSubmission = overtimeLetter.DateSubmission,
                                OvertimeIn = overtimeLetter.OvertimeIn,
                                OvertimeOut = overtimeLetter.OvertimeOut,
                                Description = overtimeLetter.Description,
                                ApprovalStatus = overtimeLetter.ApprovalStatus,
                                CompanyName = employee.Company?.Name ?? String.Empty,
                                CompanyAddress = employee.Company?.Address ?? String.Empty,
                                CompanyPostalCode = employee.Company?.PostalCode ?? String.Empty,
                                CompanyPhoneNumber = employee.Company?.PhoneNumber ?? String.Empty,
                                CompanyEmail = employee.Company?.Email ?? String.Empty
                            };

                            var htmlTemplate = await _emailService.GetPermitDetailHtml(emailModel);

                            //Create email log for employee
                            var employeeMail = new LogMailSenderDto
                            {
                                SenderEmail = emailConfig.Username,
                                SenderName = emailConfig.SenderName,
                                ReceiverEmail = employee.EmployeePersonal?.Email,
                                ReceiverName = employee.FullName,
                                Subject = AppGlobalization.SubjectOvertimeSubmissionConfirmation,
                                Body = htmlTemplate,
                                QueueDate = DateTime.Now
                            };

                            await SaveLogMailSender(employeeMail);
                        }

                        var approvalTransaction = await GetApprovalRequestByTransactionKey(overtimeLetter.ApprovalTransactionKey);
                        var approvalStamps = approvalTransaction.ApprovalStamps;
                        if (approvalStamps != null && approvalStamps.Any())
                        {
                            var firstLevelApprover = approvalStamps.FirstOrDefault(x => x.Level == 1);
                            if (firstLevelApprover != null)
                            {
                                var permitApproverUrl = _urlService.GetPermitApproverUrl(overtimeLetter.ApprovalTransactionKey);
                                var emailModel = new EmailNotifModel
                                {
                                    ApprovalCategory = ApprovalCategory.OvertimeLetter,
                                    EmployeeName = employee.FullName,
                                    ApproverName = firstLevelApprover.Approver.FullName,
                                    Number = overtimeLetter.Number,
                                    DateSubmission = overtimeLetter.DateSubmission,
                                    OvertimeIn = overtimeLetter.OvertimeIn,
                                    OvertimeOut = overtimeLetter.OvertimeOut,
                                    Description = overtimeLetter.Description,
                                    ApprovalStatus = overtimeLetter.ApprovalStatus,
                                    CompanyName = employee.Company?.Name ?? String.Empty,
                                    CompanyAddress = employee.Company?.Address ?? String.Empty,
                                    CompanyPostalCode = employee.Company?.PostalCode ?? String.Empty,
                                    CompanyPhoneNumber = employee.Company?.PhoneNumber ?? String.Empty,
                                    CompanyEmail = employee.Company?.Email ?? String.Empty,
                                    ApproveLink = _urlService.GetLoginRedirectUrl(permitApproverUrl)
                                };

                                var htmlTemplate = await _emailService.GetPermitApproverDetailHtml(emailModel);

                                var approverEmail = new LogMailSenderDto
                                {
                                    Key = Guid.NewGuid(),
                                    SenderEmail = emailConfig.Username,
                                    SenderName = emailConfig.SenderName,
                                    ReceiverEmail = firstLevelApprover.Email,
                                    ReceiverName = firstLevelApprover.Approver.FullName ?? String.Empty,
                                    Subject = AppGlobalization.SubjectOvertimeSubmissionApproval,
                                    Body = htmlTemplate,
                                    QueueDate = DateTime.Now
                                };

                                await SaveLogMailSender(approverEmail);
                            }
                        }
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending first level approver email notification: {ex.Message}");
        }
    }

    private async Task SaveLogMailSender(LogMailSenderDto logMail)
    {
        try
        {
            var logMailSender = logMail.ConvertToEntity();
            if (logMailSender.Key == Guid.Empty)
            {
                logMailSender.Key = Guid.NewGuid();
            }

            dataContext.LogMailSenders.Add(logMailSender);

            var result = await dataContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving log mail sender: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
        }
    }

    private async Task<ApprovalTransactionForm> GetApprovalRequestByTransactionKey(Guid ApprovalTransactionKey)
    {
        var query = await dataContext.ApprovalRequests.FirstOrDefaultAsync(x => x.TransactionKey == ApprovalTransactionKey);

        if (query == null)
            throw new Exception("Approval Request not found");

        var approvalTransactionForm = query.ApprovalTransaction.ConvertToForm();

        return approvalTransactionForm;
    }
}


