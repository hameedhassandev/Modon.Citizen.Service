using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Annotation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DAL.Interfaces
{
    public interface IAnnotationRepository
    {
        Result<Guid> UploadAnnotation(Guid objectid, string entityLogicalName, string subject, string filePath);
        Result<List<AnnotationFileDto>> GetAnnotations(Guid objectid, string entityLogicalName);
    }
}
