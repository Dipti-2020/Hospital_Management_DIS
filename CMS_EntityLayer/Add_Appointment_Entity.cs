using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Add_Appointment_Entity
    {
        public int AppointmentID { get; set; }
        public string BranchLocation { get; set; }
      
        public int patientID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PatientName { get; set; }
        public string Gender { get; set; }
        public string ContactNumber { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string TreatmentName { get; set; }
        public int DoctorInChargeID { get; set; }
        public string DoctorInChargeName { get; set; }
        public int TreatmentNameID { get; set; }
        public string TreatmentStatus { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
