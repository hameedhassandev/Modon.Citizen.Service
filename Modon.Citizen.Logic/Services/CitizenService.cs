using Modon.Citizen.DAL.Interfaces;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Auth;
using Modon.Citizen.DTO.DTOs.Citizen;
using Modon.Citizen.DTO.Enumerations;
using Modon.Citizen.Logic.Helpers;
using Modon.Citizen.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.Logic.Services
{
    public class CitizenService : ICitizenService
    {
        private readonly ICitizenRepository _citizenRepository;
        private readonly IDocumentRepository _documentRepository;
        public CitizenService(ICitizenRepository citizenRepository, IDocumentRepository documentRepository)
        {
            _citizenRepository = citizenRepository;
            _documentRepository = documentRepository;
        }

        public Result<CitizenProfileDto> GetCitizenProfile(Guid citizenId)
        {
            var citizenProfileResult = _citizenRepository.GetCitizenProfile(citizenId);

            if (!citizenProfileResult.IsSuccess)
                return Result<CitizenProfileDto>.Fail(citizenProfileResult.Message);

            var citizenDocumentsResult = _documentRepository.GetCitizenDocuments(citizenId);

            if (!citizenDocumentsResult.IsSuccess)
                return Result<CitizenProfileDto>.Fail(citizenDocumentsResult.Message);

            var data = new CitizenProfileDto
            {
                Citizen = citizenProfileResult.Data,
                Documents = citizenDocumentsResult.Data
            };

            return Result<CitizenProfileDto>.Success(data);
        }

        public Result<Guid> RegisterCitizen(CreateCitizenDto dto)
        {
            var isCitizenExists = _citizenRepository.CitizenNationalIdExists(dto.NationalIdNumber);
            if (isCitizenExists)
                return Result<Guid>.Fail("A citizen with this National ID already exists.");

            dto.Password = PasswordHelper.HashPassword(dto.Password);

            return _citizenRepository.Create(dto);
        }

        public Result<CitizenAuthDto> Authenticate(LoginRequestDto dto)
        {
            var citizenResult = _citizenRepository.GetCitizenForAuth(dto.NationalIdNumber);
            if(!citizenResult.IsSuccess || citizenResult.Data == null)
                return Result<CitizenAuthDto>.Fail("Something went wrong");

            if(citizenResult.Data.Status == (int)CitizenStatus.Suspended)
                return Result<CitizenAuthDto>.Fail("Account is suspended. Please contact support");

            var isVerified = PasswordHelper.VerifyPassword(dto.Password, citizenResult.Data.PasswordHash);
            if (!isVerified)
                return Result<CitizenAuthDto>.Fail("Invalid Nationa Id or Password");

            var data = new CitizenAuthDto
            {
                CitizenId = citizenResult.Data.CitizenId,
                NationalId = citizenResult.Data.NationalId,
            };
            return Result<CitizenAuthDto>.Success(data, "Citizen is authenticated");
        }

        public Result<CitizenIdentityResponseDto> GetCitizenDataForRequest(CitizenDocumentRequestDto dto)
        {
            var isCitizenExists = _citizenRepository.CitizenNationalIdExists(dto.NationalId);
            if (!isCitizenExists)
                return Result<CitizenIdentityResponseDto>.Fail("Citizen with the provided National ID was not found");

            var citizenResult = _citizenRepository.GetCitizenDataForRequest(dto.CitizenId, dto.NationalId);

            if (citizenResult.Data.CitizenStatus == (int)CitizenStatus.Suspended)
                return Result<CitizenIdentityResponseDto>.Fail("Your account is suspended. Please contact support");

            return citizenResult;
        }

        public Result<CitizenIdentityResponseDto> GetCitizenDataForRequestByPassport(CitizenPassportRequestDto dto)
        {
            var isCitizenExists = _citizenRepository.CitizenPassportExists(dto.CitizenId, dto.PassportNumber);
            if (!isCitizenExists)
                return Result<CitizenIdentityResponseDto>.Fail("Citizen with the provided Passport Number was not found");

            var citizenResult = _citizenRepository.GetCitizenDataForRequest(dto.CitizenId);

            if (citizenResult.Data.CitizenStatus == (int)CitizenStatus.Suspended)
                return Result<CitizenIdentityResponseDto>.Fail("Your account is suspended. Please contact support");

            return citizenResult;
        }
    }
}
