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
        //public DataSet BindReportTypeBL()
        //{
        //    DataSet dropdown = new DataSet();
        //    PatientReportFileDL  fileDL= new PatientReportFileDL(); 
        //    try
        //    {
        //        dropdown = fileDL.BindReportTypeDL();
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return dropdown;
        //}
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

        public DataSet GetTransactionDetailsBL(int PatientId)
        {
            PatientReportFileDL fileDL = new PatientReportFileDL();
            try
            {
                // Get the transaction details from the data layer
                DataSet ds = fileDL.GetTransactionDetails(PatientId);

                // Check if the DataSet is empty or contains no rows
                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    // Return an empty DataSet or null instead of throwing an exception
                    return null;  // No transaction data found
                }

                return ds;
            }
            catch (Exception ex)
            {
                // Log the exception and return null (or handle it as appropriate)
                // You can use logging here if necessary (e.g., log the exception to a file or database)
                // Return null to avoid throwing exceptions to the UI
                return null;
            }
        }

        public DataSet BindBackPatientNameBL(int PatientID)
        {
            DataSet dropdown = new DataSet();
            PatientReportFileDL fileDL = new PatientReportFileDL();
            try
            {
                dropdown = fileDL.BindBackPatientNameDL(PatientID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
    }
}
    


