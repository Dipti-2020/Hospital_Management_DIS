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
        public void UpdatePatientDentalHistoryBL(Add_Patient_dentalHistory_Entity add_Patient_Dental)
        {
            Add_Patient_DentalHistory_DL add_Patient = new Add_Patient_DentalHistory_DL();
            try
            {
                add_Patient.UpdatePatientDentalHistoryDL(add_Patient_Dental);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        //public DataSet GetPatientNameBL(int PatientID)
        //{
        //    DataSet Patient = new DataSet();
        //    Add_Patient_DentalHistory_DL add_Patient = new Add_Patient_DentalHistory_DL();
        //    try
        //    {
        //        Patient = add_Patient.GetPatientNameD(PatientID);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return Patient;
        //}
        public DataSet BindPatientDetailsBL(string contactNumber, string firstName = null, string middleName = null, string lastName = null)
        {
            DataSet dropdown = new DataSet();
            Add_Patient_DentalHistory_DL fileDL = new Add_Patient_DentalHistory_DL();
            try
            {
                dropdown = fileDL.GetPatientByContactNumber(contactNumber, firstName, middleName, lastName);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        //public DataSet CheckPatientAvailabilityBL(int PatientID)
        //{
        //    DataSet Patient = new DataSet();
        //    Add_Patient_DentalHistory_DL add_Patient = new Add_Patient_DentalHistory_DL();
        //    try
        //    {
        //        Patient = add_Patient.CheckPatientAvailabilityDL(PatientID);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return Patient;
        //}

        public bool CheckPatientExistenceBL(string contactNumber, string firstName = null, string middleName = null, string lastName = null)
        {
            bool patientExists = false;
            Add_Patient_DentalHistory_DL fileDL = new Add_Patient_DentalHistory_DL();
            try
            {
                patientExists = fileDL.CheckPatientExistence(contactNumber, firstName, middleName, lastName);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking patient existence.", ex);
            }
            return patientExists;
        }
        public DataSet GetDentalHistoryBL(int PatientID)
        {
            DataSet Patient = new DataSet();
            Add_Patient_DentalHistory_DL add_Patient = new Add_Patient_DentalHistory_DL();
            try
            {
                Patient = add_Patient.GetDentalHistoryDL(PatientID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return Patient;
        }

        public DataSet GetPatientDentalHistoryDetailsByPatientIDBL(int PatientId)
        {
            DataSet ds = new DataSet();
            Add_Patient_DentalHistory_DL add_Patient = new Add_Patient_DentalHistory_DL();
            try
            {
                ds =add_Patient.GetPatientDentalHistoryByPatientIDDL(PatientId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return ds;
        }
        public DataSet GetPatientInfoBL(int PatientId)
        {
            DataSet ds_grid = new DataSet();
            Add_Patient_DentalHistory_DL history_DL = new Add_Patient_DentalHistory_DL();
            ds_grid = history_DL.GetPatientInfoDL(PatientId);
            return ds_grid;
        }
    }
}
