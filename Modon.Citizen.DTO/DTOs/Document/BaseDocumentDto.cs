using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Document
{
    public  abstract class BaseDocumentDto
    {
        public int DocumentType { get; set; }  
        public string DocumentNumber { get; set; } 
        public DateTime? IssuanceDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int Status { get; set; }
    }
}
