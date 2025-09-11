using Microsoft.IdentityModel.Tokens;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;

namespace Modon.Citizen.API.Utilities
{
    public static class JwtHelper
    {
        public static string GenerateToken(CitizenAuthDto citizen, int expireMinutes = 60)
        {
            var secret = ConfigurationManager.AppSettings["JwtSecretKey"];
            var issuer = ConfigurationManager.AppSettings["Issuer"];
            var audience = ConfigurationManager.AppSettings["Audience"];

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secret);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, citizen.CitizenId.ToString()), 
                new Claim(ClaimTypes.NameIdentifier, citizen.CitizenId.ToString()),  
                new Claim("id", citizen.CitizenId.ToString()),
                new Claim("nationalId", citizen.NationalId)
            };


            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(expireMinutes),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);

        }
    }
}