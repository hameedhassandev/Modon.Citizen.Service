using Modon.Citizen.DAL.Interfaces;
using Modon.Citizen.DTO.DTOs;
using Modon.Citizen.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.Logic.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository;

        public DocumentService(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        public Result<int> ExpireDocuments()
        {
            var expiredDocsResult = _documentRepository.GetExpiredActiveDocumentIds();

            if (!expiredDocsResult.IsSuccess || expiredDocsResult.Data == null || !expiredDocsResult.Data.Any())
                return Result<int>.Fail(expiredDocsResult.Message);

            var expireResult = _documentRepository.ExpireDocuments(expiredDocsResult.Data);

            if (!expireResult.IsSuccess)
                return Result<int>.Fail(expireResult.Message);
           
            return Result<int>.Success(expireResult.Data,
                $"Successfully expired {expireResult.Data} document(s).");
        }
    }
}
