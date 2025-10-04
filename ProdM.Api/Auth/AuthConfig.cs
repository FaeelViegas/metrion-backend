namespace ProdM.Api.Auth;

public class AuthConfig
{
    public static AuthConfigModel getAuthConfig()
    {
        AuthConfigModel authConfig = new AuthConfigModel();
        authConfig.Secret = "76F50C015B91073F66DBAFE75D0B71BF";
        authConfig.Audience = "http://localhost";
        authConfig.Issuer = "Victor";
        authConfig.Expires = DateTime.UtcNow.AddHours(3);

        return authConfig;
    }
}