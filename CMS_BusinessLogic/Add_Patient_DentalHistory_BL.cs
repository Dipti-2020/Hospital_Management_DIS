using CMS_DataLayer;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_BusinessLogic
{
    public class Add_Patient_DentalHistory_BL
    {
        public void SavePatientDentalHistoryBL(Add_Patient_dentalHistory_Entity add_Patient_Dental)
        {
            Add_Patient_DentalHistory_DL add_Patient=new Add_Patient_DentalHistory_DL();
            try
            {
                add_Patient.SavePatientDentalHistoryDL(add_Patient_Dental);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
    }
}
