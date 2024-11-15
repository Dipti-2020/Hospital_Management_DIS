using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Patient_Examination_Details_Entity
    {
        public int PId { get; set; }
        public string PName { get; set; }
        public string ContactNumber { get; set; }  
        public string ChiefComplaint { get; set; }  
        public string OnExamination { get; set; }
        public string SoftTissueExamination { get; set; }   
        public string HardTissueExamination { get; set; }   
        public string Caries { get; set; }                 
        public string CervicalAbrasions { get; set; }       
        public string Attrition { get; set; }             
        public string TMJ { get; set; }              
        public string MusclesOfMastication { get; set; }   
        public string MouthOpening { get; set; }         
        public string Diagnosis { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
