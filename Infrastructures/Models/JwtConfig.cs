namespace Saga.WebApi.Infrastructures.Models;

public class JwtConfig
{
    public string Key { get; set; } = null!;
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public int ExpireMinutes { get; set; } = 30;
}