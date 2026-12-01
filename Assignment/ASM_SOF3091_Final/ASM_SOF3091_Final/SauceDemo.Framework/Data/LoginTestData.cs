namespace SauceDemo.Framework.Data;

public class LoginTestData
{
    public string CaseName { get; set; } = "";
    public string Category { get; set; } = "Normal";   // Normal | Boundary | Error
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public bool IsSuccess { get; set; }
    public string ExpectedMessage { get; set; } = "";

    public override string ToString() => CaseName;
}
