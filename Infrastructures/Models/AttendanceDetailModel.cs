using Saga.Domain.Enums;

namespace Saga.WebApi.Infrastructures.Models;

public class AttendanceDetailModel
{
    public Guid Key { get; set; }
    public Guid AttendanceKey { get; set; }
    public Guid EmployeeKey { get; set; }
    public string EmployeeCode { get; set; } = null!;
    public string EmployeeName { get; set; } = null!;
    public Guid CompanyKey { get; set; }
    public string CompanyName { get; set; } = null!;
    public Guid OrganizationKey { get; set; }
    public string OrganizationName { get; set; } = null!;
    public Guid PositionKey { get; set; }
    public string PositionName { get; set; } = null!;
    public Guid TitleKey { get; set; }
    public string TitleName { get; set; } = null!;
    public DateOnly AttendanceDate { get; set; }
    public string AttendanceDay { get; set; } = null!;
    public TimeOnly Time { get; set; }
    public InOutMode Type { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string ShiftName { get; set; } = null!;
    public TimeOnly ShiftInTime { get; set; }
    public TimeOnly ShiftOutTime { get; set; }
    public string? Description { get; set; }
}
