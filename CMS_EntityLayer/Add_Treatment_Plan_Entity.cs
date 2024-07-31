using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Add_Treatment_Plan_Entity
    {
        public int TreatmentPlanID { get; set; } 
        public string TreatmentPlanDescription { get; set; }
        public string TreatmentPlanName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime Updateddate { get; set; }
    }
}
