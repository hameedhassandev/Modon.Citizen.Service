using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.DTO.DTOs.Document;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DAL.Interfaces
{
    public interface IDocumentRepository
    {
        Result<CitizenDocumentsDto> GetCitizenDocuments(Guid citizenId);
        Result<List<Guid>> GetExpiredActiveDocumentIds();
        Result<int> ExpireDocuments(List<Guid> documentIds);
    }
}
