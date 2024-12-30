using CMS_DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_BusinessLogic
{
    public class Patient_Report_DetailsBL
    {
        public DataSet GetPatientDetailsBL(int PatientID)
        {
            DataSet Details = new DataSet();
            Patient_Report_DetailsDL details_DL = new Patient_Report_DetailsDL();
            try
            {
                Details = details_DL.GetPatientDetailsDL(PatientID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return Details;
        }
        //public DataSet GetPatientTreatmentDoneBL(int PatientID)
        //{
        //    DataSet TreatmentDone = new DataSet();
        //    Patient_Report_DetailsDL details_DL = new Patient_Report_DetailsDL();
        //    try
        //    {
        //        TreatmentDone = details_DL.GetPatientTreatmentDoneDL(PatientID);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return TreatmentDone;
        //}
        public DataSet GetPatientExaminationDetailsBL(int PatientID)
        {
            DataSet TreatmentDone = new DataSet();
            Patient_Report_DetailsDL details_DL = new Patient_Report_DetailsDL();
            try
            {
                TreatmentDone = details_DL.GetPatientExaminationDetailsByPatientIDDL(PatientID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return TreatmentDone;
        }
    }
}
