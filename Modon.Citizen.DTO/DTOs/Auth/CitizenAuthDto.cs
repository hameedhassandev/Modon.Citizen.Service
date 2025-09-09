using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Auth
{
    public class CitizenAuthDto
    {
        public Guid CitizenId { get; set; }
        public string NationalId { get; set; }
    }
}
