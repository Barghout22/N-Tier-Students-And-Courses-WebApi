using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WebApi.BLL.JwtHandler
{
    public class JwtHandlerClass
    {
        private readonly IConfiguration configuration;
        public JwtHandlerClass(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string GetToken(string role)
        {
            var JwtSection = configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSection["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Role,role)
            };
            var token = new JwtSecurityToken(
             issuer: JwtSection["Issuer"],
             audience: JwtSection["Audience"],
             claims: claims,
             expires: DateTime.Now.AddMinutes(5),
             signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
