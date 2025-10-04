using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using ProdM.Domain.Entity.User;

namespace ProdM.Api.Auth;

public class AuthToken
{
    public static string GetToken(Users? user)
    {
        if (user != null)
        {
            var claims = new[]
            {
                new Claim("AccountId", user.AccountId.ToString()),
                new Claim("UserId", user.UserId.ToString()),
                new Claim("Master", user.Master.ToString())
            };

            AuthConfigModel authConfigModel = AuthConfig.getAuthConfig();

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(authConfigModel.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = authConfigModel.Issuer,
                Audience = authConfigModel.Audience,
                Expires = authConfigModel.Expires,
                SigningCredentials =
                    new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256),
                Subject = new ClaimsIdentity(claims)
            };

            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }

        return "";
    }
}