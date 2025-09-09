using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Auth;
using Modon.Citizen.DTO.DTOs.Citizen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DAL.Interfaces
{
    public interface ICitizenRepository
    {
        Result<Guid> Create(CreateCitizenDto dto);
        Result<CitizenAuthInternalDto> GetCitizenForAuth(string nationalId);
        Result<CitizenDto> GetCitizenProfile(Guid citizenId);
        Result<CitizenIdentityResponseDto> GetCitizenDataForRequest(Guid citizenId, string nationalId = null);
        Result<string> GetCitizenNameById(Guid citizenId);
        bool CitizenExists(Guid citizenId);
        bool CitizenNationalIdExists(string nationalId);
        bool CitizenPassportExists(Guid citizenId, string passportNumber);

    }
}
