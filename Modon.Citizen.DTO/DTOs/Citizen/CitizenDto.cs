using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs
{
    public class CitizenDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalId { get; set; }
        public string Birthdate { get; set; }
        public string JoinedAt { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int CitizenStatus { get; set; }
        public string CitizenStatusName { get; set; }
    }
}
