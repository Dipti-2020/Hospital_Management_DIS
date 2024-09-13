using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Add_Patient_Entity
    {
        public int PatientID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public DateTime? DOB { get; set; }
        public int? Age { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        public string Profession { get; set; }
        public string Notes { get; set; }
        public string Gender { get; set; }
        public string IdentificationNumber { get; set; }
        public string Address { get; set; }
        public string CityName { get; set; }
        public int StateID { get; set; }
        public int CountryID { get; set; }
        public string EmerContactNo { get; set; }
        public string EmerContactName { get; set; }
        public string Allergies { get; set; }
        public int? KnowAboutUsID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
