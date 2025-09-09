using Modon.Citizen.API.Utilities;
using Modon.Citizen.API.Validation;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Auth;
using Modon.Citizen.DTO.DTOs.Citizen;
using Modon.Citizen.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Results;

namespace Modon.Citizen.API.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private readonly RegisterCitizenValidator _registerValidator = new RegisterCitizenValidator();
        private readonly LoginValidator _loginValidator = new LoginValidator();
        private readonly ICitizenService _citizenService;
        public AuthController(ICitizenService citizenService)
        {
            _citizenService = citizenService;
        }


        [HttpPost]
        [Route("register")]
        public IHttpActionResult Register([FromBody] CreateCitizenDto dto)
        {
            var validationResponse = ValidationHelper.Validate(dto, _registerValidator, this);
            if (validationResponse != null) return validationResponse;

            var result = _citizenService.RegisterCitizen(dto);

            if (!result.IsSuccess)
                return Content(HttpStatusCode.BadRequest, ApiResponse<CitizenDto>.Fail(result.Message));

            return Ok(ApiResponse<Guid>.Success(result.Data, "Registration successful"));
        }

        [HttpPost]
        [Route("login")]
        public IHttpActionResult login([FromBody] LoginRequestDto dto)
        {
            var validationResponse = ValidationHelper.Validate(dto, _loginValidator, this);
            if (validationResponse != null) return validationResponse;

            var result = _citizenService.Authenticate(dto);

            if (!result.IsSuccess)
                return Content(HttpStatusCode.BadRequest, ApiResponse<LoginResponseDto>.Fail(result.Message));


            var token = JwtHelper.GenerateToken(result.Data, 60);
            var expiry = DateTime.UtcNow.AddMinutes(60);

            var response = new LoginResponseDto
            {
                CitizenId = result.Data.CitizenId,
                NationalId = result.Data.NationalId,
                Token = token,
                ExpiresAt = expiry
            };

            return Ok(ApiResponse<LoginResponseDto>.Success(response, "Login successful"));
        }
    }
}