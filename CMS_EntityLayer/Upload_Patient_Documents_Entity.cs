using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Upload_Patient_Documents_Entity
    {
        public string Doctorname { get; set; }
        public int DoctorId { get; set; }
        public string PatientName { get; set; }
        public int PatientId { get; set; }
        public int DocumentId { get; set; }
        public int FolderNameId { get; set; }
        public DateTime DocDate { get; set; }
        public string AttachedLink { get; set; }
        public string MedicalDocName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
