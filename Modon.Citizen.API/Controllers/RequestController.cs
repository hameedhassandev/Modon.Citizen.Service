using Modon.Citizen.API.Utilities;
using Modon.Citizen.API.Validation;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Citizen;
using Modon.Citizen.DTO.DTOs.Request;
using Modon.Citizen.DTO.Enumerations;
using Modon.Citizen.Logic.Interfaces;
using Modon.Citizen.Logic.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Results;

namespace Modon.Citizen.API.Controllers
{
    [Authorize]
    [RoutePrefix("api/requests")]
    public class RequestController : ApiController
    {
        private readonly NewIdAndPassportRequestValidator _newIdAndPassportRequestValidator = new NewIdAndPassportRequestValidator();
        private readonly RenewIdRequestValidator _renewIdRequestValidator = new RenewIdRequestValidator();
        private readonly RenewPassportRequestValidator _renewPassportRequestValidator = new RenewPassportRequestValidator();
        private readonly EditRequestValidator _editRequestValidator = new EditRequestValidator();
        private readonly IRequestService _requestService;

        public RequestController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        [HttpPost]
        [Route("new-id")]
        public IHttpActionResult CreateNewIdRequest([FromBody] NewIdAndPassportRequestDto dto)
        {
            var validationResponse = ValidationHelper.Validate(dto, _newIdAndPassportRequestValidator, this);
            if (validationResponse != null) return validationResponse;

            var result = _requestService.CreateNewIdRequest(dto);

            if (!result.IsSuccess)
                return Content(HttpStatusCode.BadRequest, ApiResponse<Guid>.Fail(result.Message));

            return Ok(ApiResponse<Guid>.Success(result.Data, "Your new ID request has been submitted successfully"));
        }

        [HttpPost]
        [Route("new-passport")]
        public IHttpActionResult CreateNewPaasportRequest([FromBody] NewIdAndPassportRequestDto dto)
        {
            var validationResponse = ValidationHelper.Validate(dto, _newIdAndPassportRequestValidator, this);
            if (validationResponse != null) return validationResponse;

            var result = _requestService.CreateNewPassportRequest(dto);

            if (!result.IsSuccess)
                return Content(HttpStatusCode.BadRequest, ApiResponse<Guid>.Fail(result.Message));

            return Ok(ApiResponse<Guid>.Success(result.Data, "Your new Passport request has been submitted successfully"));
        }

        [HttpPost]
        [Route("renew-id")]
        public IHttpActionResult CreateRenewIdRequest([FromBody] RenewIdRequestDto dto)
        {
            var validationResponse = ValidationHelper.Validate(dto, _renewIdRequestValidator, this);
            if (validationResponse != null) return validationResponse;

            var result = _requestService.CreateRenewIdRequest(dto);

            if (!result.IsSuccess)
                return Content(HttpStatusCode.BadRequest, ApiResponse<Guid>.Fail(result.Message));

            return Ok(ApiResponse<Guid>.Success(result.Data, "Your renew Id request has been submitted successfully"));
        }

        [HttpPost]
        [Route("renew-passport")]
        public IHttpActionResult CreateRenewIdRequest([FromBody] RenewPassportRequestDto dto)
        {
            var validationResponse = ValidationHelper.Validate(dto, _renewPassportRequestValidator, this);
            if (validationResponse != null) return validationResponse;

            var result = _requestService.CreateRenewPassportRequest(dto);

            if (!result.IsSuccess)
                return Content(HttpStatusCode.BadRequest, ApiResponse<Guid>.Fail(result.Message));

            return Ok(ApiResponse<Guid>.Success(result.Data, "Your renew passport request has been submitted successfully"));
        }

        [HttpPost]
        [Route("edit")]
        public IHttpActionResult EditRequest([FromBody] EditReqeustDto dto)
        {
            var validationResponse = ValidationHelper.Validate(dto, _editRequestValidator, this);
            if (validationResponse != null) return validationResponse;

            var result = _requestService.EditRequest(dto);

            if (!result.IsSuccess)
                return Content(HttpStatusCode.BadRequest, ApiResponse<Guid>.Fail(result.Message));

            return Ok(ApiResponse<Guid>.Success(result.Data, result.Message));
        }

        [HttpGet]
        [Route("by-citizen/{citizenId:guid}")]
        public IHttpActionResult GetCitizenRequests(Guid citizenId, int pageNumber = 1, int pageSize = 5)
        {
            if (citizenId == Guid.Empty)
                return Content(HttpStatusCode.BadRequest, ApiResponse<PagedResult<CitizenRequestDto>>.Fail("CitizenId is required"));

            var requestsResult = _requestService.GetRequestsByCitizen(citizenId,pageNumber,pageSize);

            if (!requestsResult.IsSuccess || requestsResult.Data == null)
                return Content(HttpStatusCode.BadRequest, ApiResponse<List<CitizenRequestDto>>.Fail(requestsResult.Message));

        
            return Ok(ApiResponse<PagedResult<CitizenRequestDto>>.Success(requestsResult.Data, "Requests retrieved successfully"));
        }


        [HttpGet]
        [Route("{requestId:guid}/citizens/{citizenId:guid}")]
        public IHttpActionResult GetRequestDetails(Guid requestId, Guid citizenId)
        {
            if (citizenId == Guid.Empty)
                return Content(HttpStatusCode.BadRequest, ApiResponse<RequestDetailsDto>.Fail("CitizenId is required"));

            if (requestId == Guid.Empty)
                return Content(HttpStatusCode.BadRequest, ApiResponse<RequestDetailsDto>.Fail("RequestId is required"));

            var result = _requestService.GetRequestDetails(citizenId, requestId);

            if (!result.IsSuccess || result.Data == null)
                return Content(HttpStatusCode.BadRequest, ApiResponse<RequestDetailsDto>.Fail(result.Message));

            return Ok(ApiResponse<RequestDetailsDto>.Success(result.Data, "Request retrieved successfully"));

        }
    }
}
