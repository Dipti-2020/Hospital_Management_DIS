using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_DataLayer;

namespace CMS_BusinessLogic
{
    public class Patient_TreatementDetails_ReportBL
    {
        public DataSet GetPatientDetailsBL(int PatientID)
        {
            DataSet Details = new DataSet();
           Patient_TreatmentDetails_ReportDL details_ReportDL=new Patient_TreatmentDetails_ReportDL();
            try
            {
                Details = details_ReportDL.GetPatientDetailsDL(PatientID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return Details;
        }
        public DataSet GetTreatmentPlanBL(int PatientID)
        {
            DataSet Details = new DataSet();
            Patient_TreatmentDetails_ReportDL details_ReportDL = new Patient_TreatmentDetails_ReportDL();
            try
            {
                Details = details_ReportDL.GetTreatmentPlanNameDL(PatientID);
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
            Patient_TreatmentDetails_ReportDL details_ReportDL = new Patient_TreatmentDetails_ReportDL();
            try
            {
                TreatmentDone = details_ReportDL.GetPatientTreatmentDoneDL(PatientID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return TreatmentDone;
        }
    }
}
