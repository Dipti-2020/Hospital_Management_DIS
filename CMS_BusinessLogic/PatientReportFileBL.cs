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
    public class PatientReportFileBL
    {
        public DataSet BindReportTypeBL()
        {
            DataSet dropdown = new DataSet();
            PatientReportFileDL  fileDL= new PatientReportFileDL(); 
            try
            {
                dropdown = fileDL.BindReportTypeDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public bool CheckPatientExistenceBL(string contactNumber, string firstName = null, string middleName = null, string lastName = null)
        {
            bool patientExists = false;
            PatientReportFileDL fileDL = new PatientReportFileDL(); 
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

        public DataSet BindPatientDetailsBL(string contactNumber, string firstName = null, string middleName = null, string lastName = null)
        {
            DataSet dropdown = new DataSet();
            PatientReportFileDL fileDL = new PatientReportFileDL();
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
    }
}
    


