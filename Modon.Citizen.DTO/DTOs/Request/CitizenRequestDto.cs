using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Request
{
    public class CitizenRequestDto
    {
        public Guid RequestId { get; set; }
        public string RequestNumber { get; set; }
        public string DocumentNumber { get; set; }   
        public string DocumentType { get; set; }     
        public string RequestType { get; set; }  
        public int PortalStatusValue { get; set; }
        public string PortalStatusName { get; set; }
        public DateTime? SubmittedOn { get; set; }
    }


}
