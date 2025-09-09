using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Auth;
using Modon.Citizen.DTO.DTOs.Citizen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.Logic.Interfaces
{
    public interface ICitizenService
    {
        Result<CitizenProfileDto> GetCitizenProfile(Guid citizenId);
        Result<Guid> RegisterCitizen(CreateCitizenDto dto);
        Result<CitizenAuthDto> Authenticate(LoginRequestDto dto);
        Result<CitizenIdentityResponseDto> GetCitizenDataForRequest(CitizenDocumentRequestDto dto);
        Result<CitizenIdentityResponseDto> GetCitizenDataForRequestByPassport(CitizenPassportRequestDto dto);
    }
}
