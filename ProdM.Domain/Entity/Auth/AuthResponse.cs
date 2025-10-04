namespace ProdM.Domain.Entity.Auth;

public class AuthResponse
{
    public int Authenticated { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; }
    public string Token { get; set; }
}