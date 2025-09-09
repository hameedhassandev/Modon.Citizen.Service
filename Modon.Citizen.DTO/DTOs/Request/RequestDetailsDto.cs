using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Request
{
    public class RequestDetailsDto
    {
        public Guid Id { get; set; }
        public string RequestNumber { get; set; }
        public DateTime SubmissionOn { get; set; }
        public int StatusValue { get; set; }
        public string StatusName { get; set; }
        public string DocumentNumber { get; set; }
        public string DocumentType { get; set; }
        public string RequestType { get; set; }
        public string RequestDetails { get; set; }
        public string CitizenFullName { get; set; }
        public DateTime? Birthdate { get; set; }
        public List<RequestLogDto> RequestLogs { get; set; } = new List<RequestLogDto>();
    }

    public class RequestLogDto
    {
        public DateTime CreatedOn { get; set; }
        public string StatusName { get; set; }
        public string ChangedBy { get; set; }
        public string Comments { get; set; }
    }
}
