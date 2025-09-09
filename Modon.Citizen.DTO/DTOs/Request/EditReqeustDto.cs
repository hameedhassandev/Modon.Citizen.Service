using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Request
{
    public class EditReqeustDto
    {
        public Guid RequestId { get; set; }
        public Guid CitizenId { get; set; }
        public string Comments { get; set; }
    }
}
