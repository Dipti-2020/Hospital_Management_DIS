using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Add_Dentist_Entity
    {
        public int DentistID { get; set; }
        public string ClinicName { get; set; }
        public string BranchLocation { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int RoleID { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ContactNumber { get; set; }
        public string PhotoFilePath { get; set; }
        public string NameInPrescription { get; set; }
        public string LicenseNo { get; set; }
        public string Degree { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

    }
}
