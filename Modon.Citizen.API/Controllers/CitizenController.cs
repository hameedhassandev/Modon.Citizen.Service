using Modon.Citizen.API.Utilities;
using Modon.Citizen.API.Validation;
using Modon.Citizen.DAL.Repositories;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Auth;
using Modon.Citizen.DTO.DTOs.Citizen;
using Modon.Citizen.Logic.Interfaces;
using Modon.Citizen.Logic.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Modon.Citizen.API.Controllers
{
    [Authorize]
    [RoutePrefix("api/citizens")]
    public class CitizenController : ApiController
    {
        private readonly CitizenDocRequestValidator _citizenRequestValidator = new CitizenDocRequestValidator();
        private readonly CitizenDocByPassportRequestValidator _citizenPassportRequestValidator = new CitizenDocByPassportRequestValidator();

        private readonly ICitizenService _citizenService;

        public CitizenController(ICitizenService citizenService)
        {
            _citizenService = citizenService;
        }


        [HttpGet]
        [Route("citizen-profile/{citizenId}")]
        public IHttpActionResult CitizenProfile(Guid citizenId)
        {
            if (citizenId == Guid.Empty)
                return Content(HttpStatusCode.BadRequest, ApiResponse<CitizenProfileDto>.Fail("CitizenId is required"));

            var result = _citizenService.GetCitizenProfile(citizenId);
            if (!result.IsSuccess)
                return Content(HttpStatusCode.BadRequest, ApiResponse<CitizenProfileDto>.Fail(result.Message));

            return Ok(ApiResponse<CitizenProfileDto>.Success(result.Data, "Profile retrieved successfully"));
        }

        [HttpPost]
        [Route("request-data")]
        public IHttpActionResult GetCitizenDataForRequest([FromBody] CitizenDocumentRequestDto dto)
        {
            var validationResponse = ValidationHelper.Validate(dto, _citizenRequestValidator, this);
            if (validationResponse != null) return validationResponse;

            var result = _citizenService.GetCitizenDataForRequest(dto);

            if (!result.IsSuccess)
                return Content(HttpStatusCode.BadRequest, ApiResponse<CitizenIdentityResponseDto>.Fail(result.Message));

            return Ok(ApiResponse<CitizenIdentityResponseDto>.Success(result.Data, "Citizen data retrieved successfully"));
        }

        [HttpPost]
        [Route("request-data-by-passport")]
        public IHttpActionResult GetCitizenDataByPassport([FromBody] CitizenPassportRequestDto dto)
        {
            var validationResponse = ValidationHelper.Validate(dto, _citizenPassportRequestValidator, this);
            if (validationResponse != null) return validationResponse;

            var result = _citizenService.GetCitizenDataForRequestByPassport(dto);

            if (!result.IsSuccess)
                return Content(HttpStatusCode.BadRequest, ApiResponse<CitizenIdentityResponseDto>.Fail(result.Message));

            return Ok(ApiResponse<CitizenIdentityResponseDto>.Success(result.Data, "Citizen data retrieved successfully"));
        }

    }
}
