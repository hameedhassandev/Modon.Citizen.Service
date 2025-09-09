using Modon.Citizen.DTO.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Modon.Citizen.DTO.DTOs.Request
{
    public class CreateRequestDto
    {
        public RequestType RequestType { get; set; }
        public DocumentType DocumentType { get; set; }
        public Guid CitizenId { get; set; }
        public string NationalId { get; set; }
        public string PassportNumber { get; set; }
        public string RequestDetails { get; set; }
    }
}
