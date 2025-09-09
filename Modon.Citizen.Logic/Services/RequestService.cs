using Modon.Citizen.DAL.Interfaces;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Request;
using Modon.Citizen.DTO.Enumerations;
using Modon.Citizen.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.Logic.Services
{
    public class RequestService : IRequestService
    {
        private readonly IRequestRepository _requestRepository;
        private readonly ICitizenRepository _citizenRepository;
        public RequestService(IRequestRepository requestRepository, ICitizenRepository citizenRepository)
        {
            _requestRepository = requestRepository;
            _citizenRepository = citizenRepository;
        }
        public Result<Guid> CreateNewIdRequest(NewIdAndPassportRequestDto dto)
        {
            var createRequestDto = new CreateRequestDto
            {
                RequestType = RequestType.New,
                DocumentType = DocumentType.ID,
                CitizenId = dto.CitizenId,
                NationalId = dto.NationalId,
                RequestDetails = dto.RequestDetails,
            };

            var hasActiveRequestResult = _requestRepository.HasActiveRequest(createRequestDto);

            if (hasActiveRequestResult.IsSuccess && hasActiveRequestResult.Data == true)
                return Result<Guid>.Fail(hasActiveRequestResult.Message);

            return _requestRepository.CreateRequest(createRequestDto);
        }

        public Result<Guid> CreateNewPassportRequest(NewIdAndPassportRequestDto dto)
        {
            var createRequestDto = new CreateRequestDto
            {
                RequestType = RequestType.New,
                DocumentType = DocumentType.Passport,
                CitizenId = dto.CitizenId,
                NationalId = dto.NationalId,
                RequestDetails = dto.RequestDetails,
            };

            var hasActiveRequestResult = _requestRepository.HasActiveRequest(createRequestDto);

            if (hasActiveRequestResult.IsSuccess && hasActiveRequestResult.Data == true)
                return Result<Guid>.Fail(hasActiveRequestResult.Message);

            var canCraeteNewResult = _requestRepository.CanCreateNewPassport(createRequestDto);
            if (canCraeteNewResult.IsSuccess && canCraeteNewResult.Data == false)
                return Result<Guid>.Fail(canCraeteNewResult.Message);

            return _requestRepository.CreateRequest(createRequestDto);
        }

        public Result<Guid> CreateRenewIdRequest(RenewIdRequestDto dto)
        {
            var createRequestDto = new CreateRequestDto
            {
                RequestType = RequestType.Renew,
                DocumentType = DocumentType.ID,
                CitizenId = dto.CitizenId,
                NationalId = dto.NationalId,
            };

            var hasActiveRequestResult = _requestRepository.HasActiveRequest(createRequestDto);

            if (hasActiveRequestResult.IsSuccess && hasActiveRequestResult.Data == true)
                return Result<Guid>.Fail(hasActiveRequestResult.Message);

            var canRenewResult = _requestRepository.CanRenewId(createRequestDto);
            if (canRenewResult.IsSuccess && canRenewResult.Data == false)
                return Result<Guid>.Fail(canRenewResult.Message);

            return _requestRepository.CreateRequest(createRequestDto);
        }

        public Result<Guid> CreateRenewPassportRequest(RenewPassportRequestDto dto)
        {
            var createRequestDto = new CreateRequestDto
            {
                RequestType = RequestType.Renew,
                DocumentType = DocumentType.Passport,
                CitizenId = dto.CitizenId,
                NationalId = dto.NationalId,
                PassportNumber = dto.PassportNumber,
            };

            var hasActiveRequestResult = _requestRepository.HasActiveRequest(createRequestDto);

            if (hasActiveRequestResult.IsSuccess && hasActiveRequestResult.Data == true)
                return Result<Guid>.Fail(hasActiveRequestResult.Message);

            var canRenewResult = _requestRepository.CanRenewPassport(createRequestDto);
            if (canRenewResult.IsSuccess && canRenewResult.Data == false)
                return Result<Guid>.Fail(canRenewResult.Message);

            return _requestRepository.CreateRequest(createRequestDto);
        }


        public Result<PagedResult<CitizenRequestDto>> GetRequestsByCitizen(Guid citizenId, int pageNumber, int pageSize)
        {
            var isCitizenExists = _citizenRepository.CitizenExists(citizenId);
            if (!isCitizenExists)
                return Result<PagedResult<CitizenRequestDto>>.Fail("Citizen not found");

            return _requestRepository.GetRequestsByCitizen(citizenId, pageNumber, pageSize);
        }

        public Result<RequestDetailsDto> GetRequestDetails(Guid citizenId, Guid requestId)
        {
            var isCitizenExists = _citizenRepository.CitizenExists(citizenId);
            if (!isCitizenExists)
                return Result<RequestDetailsDto>.Fail("Citizen not found");

            return _requestRepository.GetRequestDetails(citizenId, requestId);
        }

        public Result<Guid> EditRequest(EditReqeustDto dto)
        {
            var citizenNameResult = _citizenRepository.GetCitizenNameById(dto.CitizenId);

            if (!citizenNameResult.IsSuccess)
                return Result<Guid>.Fail(citizenNameResult.Message);

            var requestResult = _requestRepository.EditReqeust(dto.RequestId, citizenNameResult.Data, dto.Comments);

            return requestResult;
        }

    }
}
