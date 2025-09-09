using Modon.Citizen.DTO.DTOs.Document;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Citizen
{
    public class CitizenProfileDto
    {
        public CitizenDto Citizen { get; set; }
        public CitizenDocumentsDto Documents { get; set; }
    }
}
