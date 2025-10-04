using Microsoft.Extensions.Configuration;

namespace ProdM.Database;

public static class Configuration
{
    private static IConfiguration _configuration;

    public static void Initialize(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public static string GetConnectionString()
    {
        return _configuration?.GetConnectionString("DefaultConnection");
    }
}