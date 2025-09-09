using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Citizen
{

    public class CitizenDocumentRequestDto
    {
        public Guid CitizenId { get; set; }
        public string NationalId { get; set; }
    }

    public class CitizenPassportRequestDto
    {
        public Guid CitizenId { get; set; }
        public string PassportNumber { get; set; }
    }

    public class CitizenIdentityResponseDto
    {
        public string NationalId { get; set; }
        public string FullName { get; set; }
        public DateTime? BirthDate { get; set; }
        public int CitizenStatus { get; set; }
    }

}
