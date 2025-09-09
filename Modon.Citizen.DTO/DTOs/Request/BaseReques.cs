using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Request
{
    public abstract class BaseReques
    {
        public Guid CitizenId { get; set; }
        public string NationalId { get; set; }
    }
}
