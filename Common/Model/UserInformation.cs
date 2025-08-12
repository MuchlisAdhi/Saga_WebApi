namespace SidoAgung.Common.Models;

public class UserInformation
{ 
    public string UserId { get; set; } = null!;
    public Guid EmployeeKey { get; set; } = Guid.Empty;
    public string Token { get; set; } = null!; 
}
