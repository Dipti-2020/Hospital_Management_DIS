using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Add_Clinic_Entity
    {
        public string ClinicName { get; set; }
        public int ClinicID { get; set; }
        public string ContactNo { get; set; }
        public string BranchLocation { get; set; }
        public string Address { get; set; }
        public string CityName { get; set; }
        public int CityID { get; set; }
        public string Country { get; set; }
        public int CountryID { get; set; }
        public string State { get; set; }
        public int  StateID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
