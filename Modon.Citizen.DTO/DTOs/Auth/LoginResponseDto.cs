using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Auth
{
    public class LoginResponseDto
    {
        public Guid CitizenId { get; set; }
        public string NationalId { get; set; }
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
