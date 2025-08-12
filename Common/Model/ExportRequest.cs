namespace Saga.WebApi.Common.Model;

public class ExportRequest
{
    public Guid EmployeeKey { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
