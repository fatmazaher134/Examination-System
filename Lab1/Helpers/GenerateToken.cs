using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace ExaminationSystem.Helpers
{
    public class GenerateToken
    {
        public static string Generate(int userID, string Name, Role Role, IConfiguration config)
        {
            var key = Encoding.ASCII.GetBytes(config["JWT:Key"]);
            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = config["JWT:Issuer"],    
                Audience = config["JWT:Audience"],
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("ID", userID.ToString()),
                    new Claim(ClaimTypes.Name, Name),
                    new Claim(ClaimTypes.Role, Role.ToString())
                }),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
