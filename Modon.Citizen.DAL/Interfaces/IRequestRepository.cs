using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DAL.Interfaces
{
    public interface IRequestRepository
    {
        Result<PagedResult<CitizenRequestDto>> GetRequestsByCitizen(Guid citizenId, int pageNumber, int pageSize);
        Result<RequestDetailsDto> GetRequestDetails(Guid citizenId, Guid requestId);
        Result<Guid> CreateRequest(CreateRequestDto dto);
        Result<bool> HasActiveRequest(CreateRequestDto dto);
        Result<bool> CanRenewId(CreateRequestDto dto);
        Result<bool> CanCreateNewPassport(CreateRequestDto dto);
        Result<bool> CanRenewPassport(CreateRequestDto dto);
        Result<Guid> EditReqeust(Guid requestId, string citizenName, string comments);
    }
}
