using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Document
{
    public class NationalIdDto : BaseDocumentDto
    {
    }

    public class PassportDto : BaseDocumentDto
    {
    }

    public class CitizenDocumentsDto
    {
        public NationalIdDto NationalId { get; set; }
        public PassportDto Passport { get; set; }
    }

}
