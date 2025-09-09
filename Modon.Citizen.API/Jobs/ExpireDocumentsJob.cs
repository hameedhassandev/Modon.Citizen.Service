using Modon.Citizen.Logic.Services;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Modon.Citizen.API.Jobs
{
    public class ExpireDocumentsJob : IJob
    {
        private readonly DocumentService _documentService;

        public ExpireDocumentsJob(DocumentService documentService)
        {
            _documentService = documentService;
        }

        public Task Execute(IJobExecutionContext context)
        {
            var result = _documentService.ExpireDocuments();

            if (result.IsSuccess)
                Console.WriteLine($"[{DateTime.Now}] {result.Message}");
            else
                Console.WriteLine($"[{DateTime.Now}] Failed: {result.Message}");

            return Task.CompletedTask;
        }
    }
}