using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Auth
{
    public class CitizenAuthInternalDto
    {
        public Guid CitizenId { get; set; }
        public string NationalId { get; set; }
        public string PasswordHash { get; set; }
        public int Status { get; set; }
    }
}
