using CMS_DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_BusinessLogic
{
    public class PatientRecord_BL
    {
        public DataSet GetPatientRecordBL(int PatientID)
        {
            DataSet Details = new DataSet();
            PatientRecord_DL record_DL = new PatientRecord_DL();
            try
            {
                Details = record_DL.GetPatientRecordDL(PatientID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return Details;
        }
    }
}
