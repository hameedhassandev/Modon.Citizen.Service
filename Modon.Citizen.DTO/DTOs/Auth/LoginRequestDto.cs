using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Auth
{
    public class LoginRequestDto
    {
        public string NationalIdNumber { get; set; }
        public string Password { get; set; }

    }
}
