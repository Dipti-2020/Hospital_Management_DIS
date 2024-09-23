using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Add_TreatmentDetails_Entity
    {
        public int AppointmentID { get; set; }
        public int TreatmentDetailsID { get; set; }
        public int PatientID { get; set; }
        public string PatientName { get; set; }
        public int DoctorID { get; set; }
        public string DoctorName { get; set; }
        public string DocumentType { get; set; }
        public int DocumentTypeID { get; set; }
        public string FolderName { get; set; }
        public int FolderNameID { get; set; }  
        public string MedicalDocumentName { get; set; }
        public DateTime DocumentDate { get; set; }
        public int TreatmentPlanID { get; set; }
        public int TreatementStatusID { get; set; }
        public decimal TreatmentCost { get; set; }
        public decimal DoctorCharges { get; set; }
        public decimal? TaxPercent { get; set; }
        public decimal? TotalAmt { get; set; }

        public string AttachedReport { get; set; }
        public string MedicationNotes { get; set; }
        public string Notes { get; set; }
        public DateTime? VisitDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
