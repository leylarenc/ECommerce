using Application.Commons.Interfaces;
using Application.Customer.CQRS.Dto.CustomerUser;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Persistance.Token
{
    public class TokenHandler : IToken
    {
        readonly IConfiguration _configuration;
        public TokenHandler(IConfiguration configuration) => _configuration = configuration;


        public TokenDto CreateAccessToken(int minute, string userEmail)
        {
            TokenDto token = new();

            //Security Key'in simetirğini alıyoruz
            SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(_configuration["Token:SecurityKey"]));

            //şifrelenmiş kimliği oluşturuyoruz
            SigningCredentials signingCredentials = new(securityKey, SecurityAlgorithms.HmacSha256);
            var userCliam = new List<Claim>();
            userCliam.Add(new Claim(ClaimTypes.Email, userEmail));
            //oluşturalacak token ayarlarını veriyoruz
            token.Expiration = DateTime.UtcNow.AddMinutes(minute);
            JwtSecurityToken securityToken = new(
                claims:userCliam,
                audience: _configuration["Token:Audience"],
                issuer: _configuration["Token:Issuer"],
                expires: token.Expiration,
                notBefore: DateTime.UtcNow,
                signingCredentials: signingCredentials
                );
            //token oluşturucu sınıfından bir örnek alalım
            JwtSecurityTokenHandler tokenHandler = new();
            token.AccessToken = tokenHandler.WriteToken( securityToken );
            return token;
        }

        public TokenDto CreateIdAccessToken(int minute, int userId)
        {
            TokenDto token = new();

            //Security Key'in simetirğini alıyoruz
            SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(_configuration["Token:SecurityKey"]));

            //şifrelenmiş kimliği oluşturuyoruz
            SigningCredentials signingCredentials = new(securityKey, SecurityAlgorithms.HmacSha256);
            var userClaim = new List<Claim>();
            userClaim.Add(new Claim(ClaimTypes.NameIdentifier, userId.ToString()));
            //oluşturalacak token ayarlarını veriyoruz
            token.Expiration = DateTime.UtcNow.AddMinutes(minute);
            JwtSecurityToken securityToken = new(
                claims: userClaim,
                audience: _configuration["Token:Audience"],
                issuer: _configuration["Token:Issuer"],
                expires: token.Expiration,
                notBefore: DateTime.UtcNow,
                signingCredentials: signingCredentials
                );
            //token oluşturucu sınıfından bir örnek alalım
            JwtSecurityTokenHandler tokenHandler = new();
            token.AccessToken = tokenHandler.WriteToken(securityToken);
            return token;
        }
    }
}
