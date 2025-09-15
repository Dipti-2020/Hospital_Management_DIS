using System;

namespace CMS_EntityLayer
{
    public class DoctorEntity
    {
        public int DoctorID { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }

        // Match MySQL DECIMAL(4,1)
        public decimal ExperienceYears { get; set; }

        // Match ConsultationFee DECIMAL(10,2)
        public decimal ConsultationFee { get; set; }

        public string LicenseNo { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        public string Shift { get; set; }
        public string WorkingDays { get; set; }
        public string PhotoFilePath { get; set; }

        // Optional: if you plan to keep a Description field in DB
        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
