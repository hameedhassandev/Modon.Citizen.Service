using Modon.Citizen.DTO.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.Logic.Interfaces
{
    public interface IDocumentService
    {
        Result<int> ExpireDocuments();
    }
}
