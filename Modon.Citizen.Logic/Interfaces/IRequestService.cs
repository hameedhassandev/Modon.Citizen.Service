using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.Logic.Interfaces
{
    public interface IRequestService
    {
        Result<Guid> CreateNewIdRequest(NewIdAndPassportRequestDto dto);
        Result<Guid> CreateNewPassportRequest(NewIdAndPassportRequestDto dto);
        Result<Guid> CreateRenewIdRequest(RenewIdRequestDto dto);
        Result<Guid> CreateRenewPassportRequest(RenewPassportRequestDto dto);
        Result<PagedResult<CitizenRequestDto>> GetRequestsByCitizen(Guid citizenId, int pageNumber, int pageSize);
        Result<RequestDetailsDto> GetRequestDetails(Guid citizenId, Guid requestId);
        Result<Guid> EditRequest(EditReqeustDto dto);
    }
}
