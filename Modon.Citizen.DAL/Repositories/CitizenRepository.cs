using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Modon.Citizen.DAL.Interfaces;
using Modon.Citizen.DAL.Services;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Auth;
using Modon.Citizen.DTO.DTOs.Citizen;
using Modon.Citizen.DTO.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Services.Description;

namespace Modon.Citizen.DAL.Repositories
{
    public class CitizenRepository : ICitizenRepository
    {

        private readonly IOrganizationService _Service;

        public CitizenRepository(IOrganizationService service)
        {
            _Service = service;
        }

        public Result<CitizenAuthInternalDto> GetCitizenForAuth(string nationalId)
        {
            try
            {
                var query = new QueryExpression("ldv_citizen")
                {
                    ColumnSet = new ColumnSet("ldv_citizenid", "ldv_nationalidnumber", "ldv_password", "statuscode")
                };

                query.Criteria.AddCondition("ldv_nationalidnumber", ConditionOperator.Equal, nationalId);

                var entity = _Service.RetrieveMultiple(query).Entities.FirstOrDefault();

                if (entity == null)
                    return Result<CitizenAuthInternalDto>.Fail("Citizen not found");

                var result = new CitizenAuthInternalDto
                {
                    CitizenId = entity.GetAttributeValue<Guid>("ldv_citizenid"),
                    NationalId = entity.GetAttributeValue<string>("ldv_nationalidnumber"),
                    PasswordHash = entity.GetAttributeValue<string>("ldv_password"),
                    Status = entity.GetAttributeValue<OptionSetValue>("statuscode")?.Value ?? 0
                };

                return Result<CitizenAuthInternalDto>.Success(result, "Citizen data returned");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Result<CitizenAuthInternalDto>.Fail("Something went wrong");
            }
        }

        public Result<Guid> Create(CreateCitizenDto dto)
        {
            try
            {
                var citizen = new Entity("ldv_citizen");

                citizen["ldv_firstname"] = dto.FirstName;
                citizen["ldv_lastname"] = dto.LastName;
                citizen["ldv_name"] = $"{dto.FirstName} {dto.LastName}";
                citizen["ldv_nationalidnumber"] = dto.NationalIdNumber;
                citizen["ldv_birthdate"] = dto.Birthdate;
                citizen["ldv_email"] = dto.Email;
                citizen["ldv_phonenumber"] = dto.PhoneNumber;
                citizen["ldv_password"] = dto.Password;
                citizen["statuscode"] = new OptionSetValue((int)CitizenStatus.Draft);

                var result = _Service.Create(citizen);

                return Result<Guid>.Success(result, "Citizen created successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Result<Guid>.Fail("Something went wrong");
            }
        }

        public bool CitizenExists(Guid citizenId)
        {
            try
            {
                if (citizenId == Guid.Empty)
                    return false;

                var entity = _Service.Retrieve("ldv_citizen", citizenId, new ColumnSet(false));
                return entity != null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }


        public bool CitizenNationalIdExists(string nationalId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nationalId))
                    return false;

                var query = new QueryExpression("ldv_citizen")
                {
                    ColumnSet = new ColumnSet("ldv_nationalidnumber"),
                    Criteria =
                    {
                        Conditions =
                        {
                            new ConditionExpression("ldv_nationalidnumber", ConditionOperator.Equal, nationalId)
                        }
                    },
                    TopCount = 1
                };

                var result = _Service.RetrieveMultiple(query);
                return result.Entities.Any();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }



        public bool CitizenPassportExists(Guid citizenId, string passportNumber)
        {
            try
            {
                if (citizenId == Guid.Empty || string.IsNullOrWhiteSpace(passportNumber))
                    return false;

                var documentQuery = new QueryExpression("ldv_document")
                {
                    ColumnSet = new ColumnSet(false),
                    Criteria =
                    {
                        Conditions =
                        {
                            new ConditionExpression("ldv_passportnumber", ConditionOperator.Equal, passportNumber),
                            new ConditionExpression("ldv_citizen", ConditionOperator.Equal, citizenId),
                            new ConditionExpression("ldv_documenttype", ConditionOperator.Equal, (int)DocumentType.Passport)
                        }
                    },
                    TopCount = 1
                };

                var documentResult = _Service.RetrieveMultiple(documentQuery);
                return documentResult.Entities.Any();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public Result<CitizenDto> GetCitizenProfile(Guid citizenId)
        {
            try
            {
                string query = $@"<fetch>
                                  <entity name='ldv_citizen'>
                                    <attribute name='ldv_nationalidnumber' />
                                    <attribute name='ldv_birthdate' />
                                    <attribute name='ldv_phonenumber' />
                                    <attribute name='statuscode' />
                                    <attribute name='ldv_lastname' />
                                    <attribute name='ldv_email' />
                                    <attribute name='ldv_name' />
                                    <attribute name='ldv_firstname' />
                                    <attribute name='ldv_citizenid' />
                                    <attribute name='createdon' />
                                    <filter>
                                      <condition attribute='ldv_citizenid' operator='eq' value='{citizenId}'/>
                                    </filter>
                                  </entity>
                                </fetch>";

                EntityCollection result = _Service.RetrieveMultiple(new FetchExpression(query));

                if (result.Entities.Count == 0)
                    return Result<CitizenDto>.Fail("Citizen not found");

                var entity = result.Entities.First();

                var status = entity.GetAttributeValue<OptionSetValue>("statuscode")?.Value ?? -1;

                var data = new CitizenDto
                {
                    Id = entity.Id,
                    FullName = entity.GetAttributeValue<string>("ldv_name"),
                    FirstName = entity.GetAttributeValue<string>("ldv_firstname"),
                    LastName = entity.GetAttributeValue<string>("ldv_lastname"),
                    NationalId = entity.GetAttributeValue<string>("ldv_nationalidnumber"),
                    Birthdate = entity.Contains("ldv_birthdate")
                        ? entity.GetAttributeValue<DateTime>("ldv_birthdate").ToString("MMM dd yyyy")
                        : "N/A",
                    JoinedAt = entity.Contains("createdon")
                        ? entity.GetAttributeValue<DateTime>("createdon").ToString("MMM dd yyyy")
                        : "N/A",
                    Email = entity.GetAttributeValue<string>("ldv_email"),
                    PhoneNumber = entity.GetAttributeValue<string>("ldv_phonenumber"),
                    CitizenStatus = status,
                    CitizenStatusName = status != -1 ? ((CitizenStatus)status).ToString() : "Unknown"
                };

                return Result<CitizenDto>.Success(data, $"Citizen retrieved successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Result<CitizenDto>.Fail("Something went wrong");
            }
        }

        public Result<CitizenIdentityResponseDto> GetCitizenDataForRequest(Guid citizenId, string nationalId = null)
        {
            try
            {

                var filterConditions = $"<condition attribute='ldv_citizenid' operator='eq' value='{citizenId}' />";

                if (!string.IsNullOrWhiteSpace(nationalId))
                    filterConditions += $"<condition attribute='ldv_nationalidnumber' operator='eq' value='{nationalId}' />";

                string query = $@"<fetch>
                                  <entity name='ldv_citizen'>
                                    <attribute name='ldv_nationalidnumber' />
                                    <attribute name='ldv_birthdate' />
                                    <attribute name='statuscode' />
                                    <attribute name='ldv_name' />
                                    <attribute name='ldv_citizenid' />
                                     <filter type='and'>
                                        {filterConditions}
                                    </filter>
                                  </entity>
                                </fetch>";

                EntityCollection result = _Service.RetrieveMultiple(new FetchExpression(query));

                if (result.Entities.Count == 0)
                    return Result<CitizenIdentityResponseDto>.Fail("Citizen not found");

                var entity = result.Entities.First();

                var status = entity.GetAttributeValue<OptionSetValue>("statuscode")?.Value ?? -1;

                var data = new CitizenIdentityResponseDto
                {
                    FullName = entity.GetAttributeValue<string>("ldv_name"),
                    NationalId = entity.GetAttributeValue<string>("ldv_nationalidnumber"),
                    BirthDate = entity.GetAttributeValue<DateTime>("ldv_birthdate"),
                    CitizenStatus = status,
                };

                return Result<CitizenIdentityResponseDto>.Success(data, $"Citizen data retrieved successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Result<CitizenIdentityResponseDto>.Fail("Something went wrong");
            }
        }


        public Result<string> GetCitizenNameById(Guid citizenId)
        {
            try
            {
                var citizen = _Service.Retrieve(
                    "ldv_citizen",
                    citizenId,
                    new ColumnSet("ldv_name")
                );

                var name = citizen.GetAttributeValue<string>("ldv_name");

                return Result<string>.Success(name, "Citizen name retrieved successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving citizen name: {ex.Message}");
                return Result<string>.Fail("Failed to retrieve citizen name");
            }
        }


    }
}
