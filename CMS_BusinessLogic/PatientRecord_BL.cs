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
        public DataSet GetPatientDetailsBL(int PatientID)
        {
            DataSet Details = new DataSet();
            PatientRecord_DL details_DL = new PatientRecord_DL();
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
        public DataSet GetPatientTreatmentDoneBL(int PatientID)
        {
            DataSet TreatmentDone = new DataSet();
            PatientRecord_DL Done_DL = new PatientRecord_DL();
            try
            {
                TreatmentDone = Done_DL.GetPatientTreatmentDoneDL(PatientID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return TreatmentDone;
        }
        public DataSet GetTreatmentPlanBL(int PatientID)
        {
            DataSet Treatment = new DataSet();
            PatientRecord_DL Treat = new PatientRecord_DL();
            try
            {
                Treatment = Treat.GetTreatmentPlanDL(PatientID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return Treatment;
        }
        public DataSet GetClinicalExaminationBL(int PatientID)
        {
            DataSet Treatment = new DataSet();
            PatientRecord_DL Treat = new PatientRecord_DL();
            try
            {
                Treatment = Treat.GetClinicalExaminationDL(PatientID);  
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return Treatment;
        }
    }
}
