using CMS_DataLayer;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_BusinessLogic
{
    public class Patients_Examination_DetailsBL
    {
        public DataSet BindPatientDetailsBL(string contactNumber, string namePart)
        {
            DataSet dropdown = new DataSet();
            Patient_Examination_DetailsDL add_Patient = new Patient_Examination_DetailsDL();
            try
            {
                dropdown = add_Patient.GetPatientByContactNumberOrNamePart(contactNumber, namePart);
            }
            catch (Exception ex)
            {
                
                throw new Exception("Error while binding patient details", ex);
            }
            return dropdown;
        }
        public bool CheckPatientExistenceBL(string contactNumber, string namePart)
        {
            bool patientExists = false;
            Patient_Examination_DetailsDL add_Patient = new Patient_Examination_DetailsDL();
            try
            {
                patientExists = add_Patient.CheckPatientExistence(contactNumber, namePart);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking patient existence.", ex);
            }
            return patientExists;
        }
        public void SavePatientExaminationDetailsBL(Patient_Examination_Details_Entity details_Entity)
        {
            Patient_Examination_DetailsDL add_Patient = new Patient_Examination_DetailsDL();
            try
            {
                add_Patient.SavePatientExaminationDetailsDL(details_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        public void UpdatePatientDentalHistoryBL(Patient_Examination_Details_Entity details_Entity)
        {
            Patient_Examination_DetailsDL details = new Patient_Examination_DetailsDL();
            try
            {
                details.UpdatePatientExaminationDetailsDL(details_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        public DataSet GetPatientExaminationDetailsByPatientIDBL(int PatientId)
        {
            DataSet ds= new DataSet();
            Patient_Examination_DetailsDL details = new Patient_Examination_DetailsDL();
            try
            {
                ds=details.GetPatientExaminationDetailsByPatientIDDL(PatientId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return ds;
        }
        
    }
}
