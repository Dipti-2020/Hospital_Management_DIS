using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Add_Documents_Entity
    {
        public string Doctorname { get; set; }
        public string PatientName { get; set; }
        public string MedicalDocName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
