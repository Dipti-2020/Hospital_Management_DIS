using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Add_Patient_dentalHistory_Entity
    {
        public int HistoryID { get; set; }
        public int PatientID { get; set; }
        public string VisitedDentistBefore { get; set; }
        public string DentistVisitDetails { get; set; }
        public bool Diabetes { get; set; }
        public bool Allergies { get; set; }
        public bool Asthma { get; set; }
        public bool Hypertension { get; set; }
        public bool Pregnancy { get; set; }
        public bool Others { get; set; }
        public bool CardiacProblem { get; set; }
        public bool Thyroid { get; set; }
        public bool Hospitalized { get; set; }
        public string HospitalizationDetails { get; set; }
        public bool AbnormalBleeding { get; set; }
        public string AbnormalBleedingDetails { get; set; }
        public bool OnMedication { get; set; }
        public string MedicationDetails { get; set; }
        public string AdditionalDetails { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
