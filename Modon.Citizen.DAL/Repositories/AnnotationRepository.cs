using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Modon.Citizen.DAL.Interfaces;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Annotation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DAL.Repositories
{
    public class AnnotationRepository : IAnnotationRepository
    {

        private readonly IOrganizationService _Service;

        public AnnotationRepository(IOrganizationService service)
        {
            _Service = service;
        }


        public Result<Guid> UploadAnnotation(Guid objectid, string entityLogicalName, string subject, string filePath)
        {
            try
            {
                string mimeType = GetMimeType(filePath);

                if (string.IsNullOrEmpty(mimeType))
                    return Result<Guid>.Fail("Unsupported file type");

                var fileName = Path.GetFileName(filePath);
                var fileBytes = File.ReadAllBytes(filePath);

                if (fileBytes.Length > 5 * 1024 * 1024) // 5 Mb
                    return Result<Guid>.Fail("File size exceeds the maximum allowed limit (5MB)");


                var note = new Entity("annotation");
                note["objectid"] = new EntityReference(entityLogicalName, objectid);
                note["subject"] = subject;
                note["filename"] = fileName;
                note["mimetype"] = mimeType;
                note["documentbody"] = Convert.ToBase64String(fileBytes);

                var createResult = _Service.Create(note);

                return Result<Guid>.Success(createResult, "File has been uploaded successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);  
                return Result<Guid>.Fail("Something went wrong while upload file");
            }

        }


        public Result<List<AnnotationFileDto>> GetAnnotations(Guid objectid, string entityLogicalName)
        {
            try
            {
                var query = new QueryExpression("annotation")
                {
                    ColumnSet = new ColumnSet("filename", "mimetype", "documentbody"),
                    Criteria = new FilterExpression
                    {
                        Conditions =
                        {
                            new ConditionExpression("objectid", ConditionOperator.Equal, objectid)
                        }
                    }
                };

                var notes = _Service.RetrieveMultiple(query).Entities;
                var result = new List<AnnotationFileDto>();

                foreach (var note in notes)
                {
                    var fileName = note.GetAttributeValue<string>("filename");
                    var mimeType = note.GetAttributeValue<string>("mimetype");
                    var base64Data = note.GetAttributeValue<string>("documentbody");

                    if (string.IsNullOrEmpty(base64Data)) continue;

                    var fileBytes = Convert.FromBase64String(base64Data);

                    result.Add(new AnnotationFileDto
                    {
                        FileName = fileName,
                        MimeType = mimeType,
                        FileBytes = fileBytes
                    });
                }

                return Result<List<AnnotationFileDto>>.Success(result, "Files has be retrieved successfully");
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
                return Result<List<AnnotationFileDto>>.Fail("Something went wrong while retrieve files");
            }
        }

        private string GetMimeType(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();

            var mimeTypes = new Dictionary<string, string>
            {
                {".pdf", "application/pdf"},
                {".doc", "application/msword"},
                {".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"},
                {".xls", "application/vnd.ms-excel"},
                {".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"},
                {".png", "image/png"},
                {".jpg", "image/jpeg"},
                {".jpeg", "image/jpeg"},
            };

            return mimeTypes.ContainsKey(ext) ? mimeTypes[ext] : null;
        }

    }
}
