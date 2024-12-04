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
    public class Upload_Patient_Document_BL
    {
        //public DataSet GetPatientByContactNumberBL(string ContactNo)
        //{
        //    DataSet patient = new DataSet();
        //    Upload_Patient_Document_DL upload_Patient=new Upload_Patient_Document_DL();
        //    try
        //    {
        //        patient = upload_Patient.GetPatientByContactNumber(ContactNo);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return patient;
        //}
        public DataSet GetPatientDetailsBL(string contactNumber, string firstName = null, string middleName = null, string lastName = null)
        {
            DataSet dropdown = new DataSet();
            Upload_Patient_Document_DL upload_Patient = new Upload_Patient_Document_DL();
            try
            {
                dropdown = upload_Patient.GetPatientByContactNumber(contactNumber, firstName, middleName, lastName);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public void SaveMedicalHistoryBL(Upload_Patient_Documents_Entity entity)
        {
            Upload_Patient_Document_DL upload_Patient = new Upload_Patient_Document_DL();
            try
            {
                upload_Patient.SaveMedicalHistoryDL(entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        public int InsertNewFolderBL(string newfolderName, int documenttypeid)
        {
            Upload_Patient_Document_DL upload_Patient = new Upload_Patient_Document_DL();
            try
            {
                return upload_Patient.InsertNewFolderDL(newfolderName, documenttypeid);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while inserting a new folder.", ex);
            }
        }
        public DataSet BindDocumentTypeBL()
        {
            DataSet dropdown = new DataSet();
            Upload_Patient_Document_DL upload = new Upload_Patient_Document_DL();
            try
            {
                dropdown = upload.BindDocumentTypeDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        /// <summary>
        /// This function is sued to bind the folder dropdown
        /// </summary>
        /// <returns></returns>
        //public DataSet BindExistingFolderBL()
        //{
        //    DataSet dropdown = new DataSet();
        //    Upload_Patient_Document_DL upload = new Upload_Patient_Document_DL();
        //    try
        //    {
        //        dropdown = upload.BindExistingFolderDL();
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return dropdown;
        //}
        /// <summary>
        /// This function used to bind the existing folder anme dropdown based on the document type
        /// </summary>
        /// <param name="patientId"></param>
        /// <param name="documentTypeId"></param>
        /// <returns></returns>
        public DataSet GetFoldersByPatientAndDocumentTypeBL(int patientId, int documentTypeId)
        {
            DataSet ds = new DataSet();
            Upload_Patient_Document_DL upload = new Upload_Patient_Document_DL();
            try
            {
                ds = upload.GetFoldersByPatientAndDocumentType(patientId, documentTypeId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return ds;
        }
        //public (bool exists, int? patientId) CheckPatientExistenceBL(string contactNumber)
        //{
        //    Upload_Patient_Document_DL upload_Patient = new Upload_Patient_Document_DL();
        //    try
        //    {
        //        return upload_Patient.CheckPatientExistence(contactNumber);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log exception
        //        throw new Exception("Error checking patient's existence: " + ex.Message);
        //    }
        //}

        //public (bool exists, List<int> patientIds) CheckPatientExistenceBL(string contactNumber)
        //{
        //    Upload_Patient_Document_DL upload_Patient = new Upload_Patient_Document_DL();

        //    try
        //    {
        //        return upload_Patient.CheckPatientExistence(contactNumber);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception (you can implement logging here)
        //        throw new Exception("Error checking patient's existence: " + ex.Message);
        //    }
        //}
        public bool CheckPatientExistenceBL(string contactNumber, string firstName = null, string middleName = null, string lastName = null)
        {
            bool patientExists = false;
            Upload_Patient_Document_DL upload_Patient = new Upload_Patient_Document_DL();
            try
            {
                patientExists = upload_Patient.CheckPatientExistence(contactNumber, firstName, middleName, lastName);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking patient existence.", ex);
            }
            return patientExists;
        }

        /// <summary>
        /// This function used to get the file details
        /// </summary>
        /// <param name="patientId"></param>
        /// <param name="documentTypeId"></param>
        /// <returns></returns>
        public DataSet GetFileDetailsByFolderNameBL(int patientId, int documentTypeId, int folderNameId)
        {
            DataSet ds = new DataSet();
            Upload_Patient_Document_DL upload = new Upload_Patient_Document_DL();
            try
            {
                ds = upload.GetFileDetailsByFolderNameDL(patientId,documentTypeId,folderNameId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return ds;
        }
        public DataSet GetPatientNameByIDBL(int patientId)
        {
            DataSet ds = new DataSet();
            Upload_Patient_Document_DL upload = new Upload_Patient_Document_DL();
            try
            {
                ds = upload.GetPatientNameByPatientIDDL(patientId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return ds;
        }

        public int CheckFolderExistsBL(string folderName,int documentTypeId)
        {
            Upload_Patient_Document_DL uploadPatient = new Upload_Patient_Document_DL();
            try
            {
                return uploadPatient.CheckFolderExistsDL(folderName,documentTypeId);
            }
            catch (Exception ex)
            {
                // Log the exception (you can implement logging here)
                throw new Exception("Error checking folder existence: " + ex.Message);
            }
        }
        

    }
}
