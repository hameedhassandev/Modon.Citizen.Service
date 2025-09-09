using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using Modon.Citizen.DAL.Interfaces;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Document;
using Modon.Citizen.DTO.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Services.Description;

namespace Modon.Citizen.DAL.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {

        private readonly IOrganizationService _Service;

        public DocumentRepository(IOrganizationService service)
        {
            _Service = service;
        }

        public Result<CitizenDocumentsDto> GetCitizenDocuments(Guid citizenId)
        {
            try
            {

                var query = new QueryExpression("ldv_document")
                {
                    ColumnSet = new ColumnSet("ldv_documenttype", "ldv_idnumber", "ldv_passportnumber", "ldv_issuancedate", "ldv_expirydate", "statuscode"),
                    Orders =
                    {
                        new OrderExpression("ldv_issuancedate", OrderType.Descending)
                    },
                    Criteria =
                    {
                        Conditions =
                        {
                            new ConditionExpression("ldv_citizen", ConditionOperator.Equal, citizenId)
                        }
                    }
                };

                var documents = _Service.RetrieveMultiple(query).Entities;

                var nationalIdEntity = documents
                    .FirstOrDefault(d => d.GetAttributeValue<OptionSetValue>("ldv_documenttype")?.Value == (int)DocumentType.ID);

                var nationalIdDto = nationalIdEntity != null ? new NationalIdDto
                {
                    DocumentType = (int)DocumentType.ID,
                    DocumentNumber = nationalIdEntity.GetAttributeValue<string>("ldv_idnumber"),
                    IssuanceDate = nationalIdEntity.GetAttributeValue<DateTime?>("ldv_issuancedate"),
                    ExpiryDate = nationalIdEntity.GetAttributeValue<DateTime?>("ldv_expirydate"),
                    Status = nationalIdEntity.GetAttributeValue<OptionSetValue>("statuscode") != null
                    ? (int)nationalIdEntity.GetAttributeValue<OptionSetValue>("statuscode").Value : -1,

                } : null;


                var passportEntity = documents
                    .FirstOrDefault(d => d.GetAttributeValue<OptionSetValue>("ldv_documenttype")?.Value == (int)DocumentType.Passport);

                var passportDto = passportEntity != null ? new PassportDto
                {
                    DocumentType = (int)DocumentType.Passport,
                    DocumentNumber = passportEntity.GetAttributeValue<string>("ldv_passportnumber"),
                    IssuanceDate = passportEntity.GetAttributeValue<DateTime?>("ldv_issuancedate"),
                    ExpiryDate = passportEntity.GetAttributeValue<DateTime?>("ldv_expirydate"),
                    Status = nationalIdEntity.GetAttributeValue<OptionSetValue>("statuscode") != null
                    ? (int)nationalIdEntity.GetAttributeValue<OptionSetValue>("statuscode").Value : -1,

                } : null;

                var resultDto = new CitizenDocumentsDto
                {
                    NationalId = nationalIdDto,
                    Passport = passportDto
                };

                return Result<CitizenDocumentsDto>.Success(resultDto, "Citizen documents retrieved successfully");
            }
            catch (Exception ex)
            {
                return Result<CitizenDocumentsDto>.Fail("Error retrieving citizen documents");
            }
        }



        public Result<List<Guid>> GetExpiredActiveDocumentIds()
        {
            try
            {
                var query = new QueryExpression("ldv_document")
                {
                    ColumnSet = new ColumnSet(false),
                    Criteria =
                    {
                        Conditions =
                        {
                            new ConditionExpression("statecode", ConditionOperator.Equal, 0), // Active
                            new ConditionExpression("ldv_expirydate", ConditionOperator.LessEqual, DateTime.UtcNow)
                        }
                    }
                };

                var results = _Service.RetrieveMultiple(query);

                if (results == null || results.Entities == null || results.Entities.Count == 0)
                    return Result<List<Guid>>.Fail("No expired active documents found.");


                var docIds = results.Entities
                                    .Where(e => e != null)
                                    .Select(e => e.Id)
                                    .ToList();

                return Result<List<Guid>>.Success(docIds, $"{docIds.Count} expired document(s) retrieved successfully.");
            }
            catch (Exception ex)
            {
                return Result<List<Guid>>.Fail("Error while retrieving expired documents");
            }
        }



        public Result<int> ExpireDocuments(List<Guid> documentIds)
        {
            if (documentIds == null || documentIds.Count == 0)
                return Result<int>.Fail("No document IDs provided.");

            try
            {
                var multipleRequest = new ExecuteMultipleRequest
                {
                    Settings = new ExecuteMultipleSettings
                    {
                        ContinueOnError = true,
                        ReturnResponses = true
                    },
                    Requests = new OrganizationRequestCollection()
                };

                foreach (var documentId in documentIds)
                {
                    var doc = new Entity("ldv_document", documentId)
                    {
                        ["statecode"] = new OptionSetValue(1),   // Inactive
                        ["statuscode"] = new OptionSetValue(2),  // Expired
                    };

                    var updateRequest = new UpdateRequest { Target = doc };
                    multipleRequest.Requests.Add(updateRequest);
                }

                var response = (ExecuteMultipleResponse)_Service.Execute(multipleRequest);

                int successCount = response.Responses.Count(r => r.Fault == null);
                int failCount = response.Responses.Count(r => r.Fault != null);

                string message = $"{successCount} document(s) expired successfully. {failCount} failed.";

                return successCount > 0
                    ? Result<int>.Success(successCount, message)
                    : Result<int>.Fail(message);
            }
            catch (Exception ex)
            {
                return Result<int>.Fail("Error while expiring documents");
            }
        }


    }
}
