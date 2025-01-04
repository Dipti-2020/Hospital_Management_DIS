using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Patient_Treatment_DescEntity
    {
        public int PatientID { get; set; }
        public int TreatmentDescID { get; set; }    
        public int TreatmentDetailslID { get; set; }
        public int TreatmentPlanID { get; set; }
        public string TreatmentDesc { get; set; }
        public DateTime Date { get; set; }
    }
}
