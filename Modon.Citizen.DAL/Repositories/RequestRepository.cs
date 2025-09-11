using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Modon.Citizen.DAL.Interfaces;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Request;
using Modon.Citizen.DTO.Enumerations;
using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.IdentityModel.Protocols.WSTrust;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Services.Description;
using System.Xml.Linq;

namespace Modon.Citizen.DAL.Repositories
{
    public class RequestRepository : IRequestRepository
    {
        private readonly IOrganizationService _Service;

        public RequestRepository(IOrganizationService service)
        {
            _Service = service;
        }


        public Result<PagedResult<CitizenRequestDto>> GetRequestsByCitizen(Guid citizenId, int pageNumber = 1, int pageSize = 5)
        {
            try
            {
                string fetchXml = $@"<fetch returntotalrecordcount='true' page='{pageNumber}' count='{pageSize}'>
                                      <entity name='ldv_request'>
                                        <attribute name='ldv_name' />
                                        <attribute name='ldv_documenttype' />
                                        <attribute name='ldv_requesttype' />
                                        <attribute name='ldv_portalstatus' />
                                        <attribute name='ldv_passportnumber' />
                                        <attribute name='ldv_citizenidnumber' />
                                        <attribute name='createdon' />
                                        <filter>
                                          <condition attribute='ldv_citizen' operator='eq' value='{citizenId}' />
                                        </filter>
                                      </entity>
                                    </fetch>";


                var query = new FetchExpression(fetchXml);
                var result = _Service.RetrieveMultiple(query);

                var requests = new List<CitizenRequestDto>();

                foreach (var entity in result.Entities)
                {
                    var documentTypeValue = entity.GetAttributeValue<OptionSetValue>("ldv_documenttype");
                    var requestTypeValue = entity.GetAttributeValue<OptionSetValue>("ldv_requesttype");
                    var portalStatusValue = entity.GetAttributeValue<OptionSetValue>("ldv_portalstatus");

                    var dto = new CitizenRequestDto
                    {
                        RequestId = entity.Id,
                        RequestNumber = entity.GetAttributeValue<string>("ldv_name"),
                        DocumentType = documentTypeValue != null ? ((DocumentType)documentTypeValue.Value).ToString() : "Unknown",
                        RequestType = requestTypeValue != null ? ((RequestType)requestTypeValue.Value).ToString() : "Unknown",
                        PortalStatusValue = portalStatusValue != null ? portalStatusValue.Value : -1,

                        PortalStatusName = portalStatusValue != null
                        ? EnumHelper.GetDescription<RequestPortalStatus>(portalStatusValue.Value)
                        : "Unknown",

                        DocumentNumber = (documentTypeValue != null && documentTypeValue.Value == (int)DocumentType.Passport)
                                         ? entity.GetAttributeValue<string>("ldv_passportnumber") : (entity.GetAttributeValue<string>("ldv_citizenidnumber")),

                        SubmittedOn = entity.GetAttributeValue<DateTime>("createdon")
                    };

                    requests.Add(dto);
                }

                var pagedResult = new PagedResult<CitizenRequestDto>
                {
                    Items = requests,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalRecords = result.TotalRecordCount,
                    HasMoreRecords = result.MoreRecords
                };

                return Result<PagedResult<CitizenRequestDto>>.Success(pagedResult, "Requests retrieved successfully");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Result<PagedResult<CitizenRequestDto>>.Fail("Something went wrong");
            }

        }


        public Result<RequestDetailsDto> GetRequestDetails(Guid citizenId, Guid requestId)
        {
            try
            {
                string fetchXml = $@"<fetch>
                                        <entity name='ldv_request'>
                                        <attribute name='ldv_citizenidnumber' />
                                        <attribute name='ldv_citizen' />
                                        <attribute name='ldv_portalstatus' />
                                        <attribute name='ldv_documenttype' />
                                        <attribute name='ldv_requesttype' />
                                        <attribute name='ldv_name' />
                                        <attribute name='ldv_requestdetails' />
                                        <attribute name='ldv_passportnumber' />
                                        <attribute name='createdon' />
                                        <filter type='and'>
                                            <condition attribute='ldv_requestid' operator='eq' value='{requestId}'/>
                                            <condition attribute='ldv_citizen' operator='eq' value='{citizenId}' />
                                        </filter>
                                        <link-entity name='ldv_citizen' from='ldv_citizenid' to='ldv_citizen' link-type='inner' alias='citizen'>
                                            <attribute name='ldv_birthdate' />
                                            <attribute name='ldv_name' />
                                        </link-entity>
                                        </entity>
                                    </fetch>";


                var requestEntity = _Service.RetrieveMultiple(new FetchExpression(fetchXml)).Entities.FirstOrDefault();
                if (requestEntity == null)
                    return Result<RequestDetailsDto>.Fail("Request not found");

                var portalStatusValue = requestEntity.GetAttributeValue<OptionSetValue>("ldv_portalstatus");
                var documentTypeValue = requestEntity.GetAttributeValue<OptionSetValue>("ldv_documenttype");
                var requestTypeValue = requestEntity.GetAttributeValue<OptionSetValue>("ldv_requesttype");

                var dto = new RequestDetailsDto
                {
                    Id = requestEntity.Id,
                    RequestNumber = requestEntity.GetAttributeValue<string>("ldv_name"),
                    SubmissionOn = requestEntity.GetAttributeValue<DateTime>("createdon"),
                    StatusValue = portalStatusValue != null ? portalStatusValue.Value : -1,
                    StatusName = portalStatusValue != null
                        ? EnumHelper.GetDescription<RequestPortalStatus>(portalStatusValue.Value)
                        : "Unknown",
                    DocumentType = documentTypeValue != null ? ((DocumentType)documentTypeValue.Value).ToString() : "Unknown",
                    RequestType = requestTypeValue != null ? ((RequestType)requestTypeValue.Value).ToString() : "Unknown",

                    DocumentNumber = (documentTypeValue != null && documentTypeValue.Value == (int)DocumentType.Passport)
                                         ? requestEntity.GetAttributeValue<string>("ldv_passportnumber") : (requestEntity.GetAttributeValue<string>("ldv_citizenidnumber")),

                    RequestDetails = requestEntity.GetAttributeValue<string>("ldv_requestdetails"),
                    CitizenFullName = requestEntity.GetAttributeValue<AliasedValue>("citizen.ldv_name")?.Value?.ToString(),
                    Birthdate = requestEntity.GetAttributeValue<AliasedValue>("citizen.ldv_birthdate")?.Value as DateTime?,
                };


                string logFetch = $@"<fetch>
                                      <entity name='ldv_generallog'>
                                        <attribute name='subject' />
                                        <attribute name='regardingobjectid' />
                                        <attribute name='ldv_logtype' />
                                        <attribute name='ldv_visibility' />
                                        <attribute name='ldv_actionby' />
                                        <attribute name='description' />
                                        <attribute name='createdon' />
                                        <filter type='and'>
                                          <condition attribute='regardingobjectid' operator='eq' value='{requestId}' />
                                          <condition attribute='ldv_visibility' operator='eq' value='{(int)RequestLogVisibility.ExternalPortal}'>
                                          </condition>
                                        </filter>
                                      </entity>
                                    </fetch>";

                var logs = _Service.RetrieveMultiple(new FetchExpression(logFetch)).Entities;

                dto.RequestLogs = logs.Select(log => new RequestLogDto
                {
                    CreatedOn = log.GetAttributeValue<DateTime>("createdon"),
                    StatusName = log.GetAttributeValue<string>("subject"),
                    ChangedBy = log.GetAttributeValue<string>("ldv_actionby"),
                    Comments = log.GetAttributeValue<string>("description")

                }).OrderBy(x => x.CreatedOn).ToList();

                return Result<RequestDetailsDto>.Success(dto, "Request details retrieved successfully");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Result<RequestDetailsDto>.Fail("Something went wrong");
            }
        }

        public Result<Guid> CreateRequest(CreateRequestDto dto)
        {
            var entity = new Entity("ldv_request");

            entity["ldv_citizen"] = new EntityReference("ldv_citizen", dto.CitizenId);
            entity["ldv_requesttype"] = new OptionSetValue((int)dto.RequestType);
            entity["ldv_documenttype"] = new OptionSetValue((int)dto.DocumentType);
            entity["ldv_citizenidnumber"] = dto.NationalId;
            entity["ldv_passportnumber"] = dto.PassportNumber;
            entity["ldv_requestdetails"] = dto.RequestDetails;
            entity["ldv_issubmittedfromportal"] = true;

            try
            {
                var createResult = _Service.Create(entity);
                return Result<Guid>.Success(createResult, "Request has been submitted successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Result<Guid>.Fail("Something went wrong");
            }
        }


        public Result<bool> HasActiveRequest(CreateRequestDto dto)
        {
            try
            {
                var query = new QueryExpression("ldv_request")
                {
                    ColumnSet = new ColumnSet(false),
                    TopCount = 1
                };

                query.Criteria.AddCondition("ldv_citizen", ConditionOperator.Equal, dto.CitizenId);
                query.Criteria.AddCondition("ldv_requesttype", ConditionOperator.Equal, (int)dto.RequestType);
                query.Criteria.AddCondition("ldv_documenttype", ConditionOperator.Equal, (int)dto.DocumentType);
                query.Criteria.AddCondition("statuscode", ConditionOperator.NotEqual, (int)RequestHeaderStatus.Cancelled);

                var hasActive = _Service.RetrieveMultiple(query).Entities.Any();

                if (hasActive)
                    return Result<bool>.Success(true, "Citizen already has an active request of this type and document");

                return Result<bool>.Success(false, "Citizen has no active requests of this type and document");
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail("Something went wrong");
            }
        }

        public Result<bool> CanRenewId(CreateRequestDto dto)
        {
            try
            {
                var query = new QueryExpression("ldv_document")
                {
                    ColumnSet = new ColumnSet(false),
                    TopCount = 1,
                    Orders =
                    {
                        new OrderExpression("ldv_issuancedate", OrderType.Descending)
                    }
                };

                query.Criteria.AddCondition("ldv_citizen", ConditionOperator.Equal, dto.CitizenId);
                query.Criteria.AddCondition("ldv_documenttype", ConditionOperator.Equal, (int)DocumentType.ID);

                var hasIdDocument = _Service.RetrieveMultiple(query).Entities.Any();

                if (hasIdDocument)
                    return Result<bool>.Success(true, "Citizen can create a renew ID request");

                return Result<bool>.Success(false, "Citizen must have an ID document before creating a renew request");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Result<bool>.Fail("Something went wrong");
            }
        }


        public Result<bool> CanCreateNewPassport(CreateRequestDto dto)
        {
            try
            {
                var query = new QueryExpression("ldv_document")
                {
                    ColumnSet = new ColumnSet("ldv_expirydate"),
                    TopCount = 1,
                    Orders =
                    {
                        new OrderExpression("ldv_issuancedate", OrderType.Descending)
                    }
                };

                query.Criteria.AddCondition("ldv_citizen", ConditionOperator.Equal, dto.CitizenId);
                query.Criteria.AddCondition("ldv_documenttype", ConditionOperator.Equal, (int)DocumentType.ID);

                var entity = _Service.RetrieveMultiple(query).Entities.FirstOrDefault();

                if (entity == null)
                    return Result<bool>.Success(false, "Citizen must have a National ID document before creating a Passport request");

                if (entity.Contains("ldv_expirydate") && entity.GetAttributeValue<DateTime>("ldv_expirydate") >= DateTime.UtcNow)
                    return Result<bool>.Success(true, "Citizen can create a new Passport request");

                return Result<bool>.Success(false, "Citizen cannot create a Passport request because the National ID is expired");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Result<bool>.Fail("Something went wrong");
            }
        }

        public Result<bool> CanRenewPassport(CreateRequestDto dto)
        {
            try
            {
                var query = new QueryExpression("ldv_document")
                {
                    ColumnSet = new ColumnSet("ldv_expirydate"),
                    TopCount = 1,
                    Orders =
                    {
                        new OrderExpression("ldv_issuancedate", OrderType.Descending)
                    }
                };

                query.Criteria.AddCondition("ldv_citizen", ConditionOperator.Equal, dto.CitizenId);
                query.Criteria.AddCondition("ldv_documenttype", ConditionOperator.Equal, (int)DocumentType.Passport);

                var passport = _Service.RetrieveMultiple(query).Entities.FirstOrDefault();

                if (passport == null)
                    return Result<bool>.Success(false, "Citizen must have a Passport document before creating a renew request");

                return Result<bool>.Success(true, "Citizen can create a renew Passport request");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Result<bool>.Fail("Something went wrong");
            }
        }


        public Result<Guid> EditReqeust(Guid requestId, string citizenName, string comments)
        {
            try
            {
                var request = new Entity("ldv_request", requestId);

                request["ldv_portalstatus"] = new OptionSetValue((int)RequestPortalStatus.Resubmitted);
                request["ldv_crmstatus"] = new OptionSetValue((int)CrmStatus.InformationCompleted);
                request["ldv_issubmittedfromportal"] = true;

                //reset status of first approval
                request["ldv_firstapprovalstatus"] = null;
                request["ldv_firstapprovalcommentreason"] = null;

                _Service.Update(request);

                CreateLog(requestId,
                    "Resubmitted",
                    LogType.Audit,
                    LogVisibility.ExternalPortal,
                    citizenName,
                    comments);

                CreateLog(requestId,
                  "Information Completed from Citizen",
                  LogType.Audit,
                  LogVisibility.InternalCRM,
                  citizenName,
                  comments);

                return Result<Guid>.Success(request.Id, "Request has been resubmitted successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                CreateLog(requestId,
                        "Resubmission Failed",
                        LogType.Error,
                        LogVisibility.InternalCRM,
                        "System",
                        ex.ToString());

                return Result<Guid>.Fail("Something went wrong");
            }

        }


        private bool CreateLog(Guid requestId, string subject, LogType logType, LogVisibility visibility, string actionBy, string description)
        {
            try
            {
                var log = new Entity("ldv_generallog");
                log["subject"] = subject;
                log["regardingobjectid"] = new EntityReference("ldv_request", requestId);
                log["ldv_logtype"] = new OptionSetValue((int)logType);
                log["ldv_visibility"] = new OptionSetValue((int)visibility);
                log["ldv_actionby"] = actionBy;
                log["createdon"] = DateTime.UtcNow;
                log["description"] = description;

                // Create record
                var logId = _Service.Create(log);

                // Mark log as Completed (activity close)
                var close = new Entity("ldv_generallog")
                {
                    Id = logId
                };
                close["statecode"] = new OptionSetValue(1);   // Completed
                close["statuscode"] = new OptionSetValue(2);  // Completed = 2

                _Service.Update(close);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;

            }
        }

    }
}
