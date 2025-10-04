public class AuthConfigModel
{
    public string Secret { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public DateTime Expires { get; set; }
}