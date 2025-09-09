using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.DTOs.Annotation
{
    public class AnnotationFileDto
    {
        public string FileName { get; set; }
        public string MimeType { get; set; }
        public byte[] FileBytes { get; set; }
        public string Subject { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string NoteText { get; set; }
    }

}
