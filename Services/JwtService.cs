using System.Security.Claims;
using TrufBooking.DTO;
using TrufBooking.Models;
using TrufBooking.ServiceContract;



using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;


namespace TrufBooking.Services
{
    public class JwtService : IJwtService
    {
        readonly public IConfiguration configuration;
        public JwtService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public AuthenticationResponse CreateJwtToken(AuthUser authUser)
        {
            DateTime expire = DateTime.UtcNow.AddMinutes(Convert.ToDouble(configuration["JWT:EXPIRATION_MINUTE"]));
            Claim[] claims = new Claim[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,authUser.Id.ToString() ),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat,DateTime.UtcNow.ToString()),
                new Claim(ClaimTypes.NameIdentifier,authUser.Email),
                new Claim(ClaimTypes.Name,authUser.Person)
            };

            SymmetricSecurityKey symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]));

            SigningCredentials signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(
                configuration["JWT:Issuer"],
                configuration["JWT:Audience"],
                claims,
                expires: expire,
                signingCredentials: signingCredentials

                );
            string tokken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            return new AuthenticationResponse()
            {
                Email = authUser.Email,
                Person = authUser.Person,
                Expiration = expire,
                Tokken = tokken
            };

        }
    }
}
