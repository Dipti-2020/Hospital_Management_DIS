using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_DataLayer;
using CMS_EntityLayer;

namespace CMS_BusinessLogic
{
    public class Patient_Treatment_DescriptionBL
    {
        public void SaveTreatmentDescBL(Patient_Treatment_DescEntity descEntity)
        {
            Patient_Treatement_DescDL patient_Treatement=new Patient_Treatement_DescDL();
            try
            {
                patient_Treatement.SaveTreatmentDescDL(descEntity);   
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
    }
}
