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
        public long ContactNo { get; set; }
        public string Address { get; set; }
        public string Country { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
