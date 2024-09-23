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
    public class Add_Treatment_Details_BL
    {
        
        public void SaveTreatmentDetailsBL(Add_TreatmentDetails_Entity entity)
        {
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            try
            {
                add_Treatment.SaveTreatmentDetailsDL(entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        public DataSet BindTreatmentPlanDropdownBL()
        {
            DataSet dropdown = new DataSet();
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            try
            {
                dropdown = add_Treatment.BindTreatmentPlanDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }

        public DataSet BindTreatmentStatusDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            try
            {
                dropdown = add_Treatment.BindTreatmentStatusDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet GetPaymentDetailsBL(int TreatmentID)
        {
            DataSet dropdown = new DataSet();
            Add_Treatment_Details_DL payment = new Add_Treatment_Details_DL();
            try
            {
                dropdown = payment.GetPaymentDetailsDL(TreatmentID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet GetAppointmentDateBL(int appointmentID)
        {
            DataSet dropdown = new DataSet();
            Add_Treatment_Details_DL payment = new Add_Treatment_Details_DL();
            try
            {
                dropdown = payment.GetAppointmentDate(appointmentID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet ViewTreatmentDetailsBL(int treatmentDetailsID)
        {
            DataSet ds_grid = new DataSet();
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            ds_grid = add_Treatment.ViewTreatmentDetails(treatmentDetailsID);
            return ds_grid;
        }
        //public void SaveMedicalHistoryBL(Add_TreatmentDetails_Entity entity)
        //{
        //    Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
        //    try
        //    {
        //        add_Treatment.SaveMedicalHistoryDL(entity);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //}
        //public DataSet BindDocumentTypeBL()
        //{
        //    DataSet dropdown = new DataSet();
        //    Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
        //    try
        //    {
        //        dropdown = add_Treatment.BindDocumentTypeDL();
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString ();
        //    }
        //    return dropdown;
        //}
        ///// <summary>
        ///// This function is sued to bind the folder dropdown
        ///// </summary>
        ///// <returns></returns>
        //public DataSet BindExistingFolderBL()
        //{
        //    DataSet dropdown = new DataSet();
        //    Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
        //    try
        //    {
        //        dropdown = add_Treatment.BindExistingFolderDL();
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return dropdown;
        //}
        ///// <summary>
        ///// This function used to bind the existing folder anme dropdown based on the document type
        ///// </summary>
        ///// <param name="patientId"></param>
        ///// <param name="documentTypeId"></param>
        ///// <returns></returns>
        //public DataSet GetFoldersByPatientAndDocumentTypeBL(int patientId, int documentTypeId)
        //{
        //    DataSet ds = new DataSet();
        //    Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
        //    try
        //    {
        //        ds = add_Treatment.GetFoldersByPatientAndDocumentType(patientId, documentTypeId);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return ds;
        //}
        ///// <summary>
        ///// This function used to get the file details
        ///// </summary>
        ///// <param name="patientId"></param>
        ///// <param name="documentTypeId"></param>
        ///// <returns></returns>
        //public DataSet GetFileDetailsByFolderNameBL(int patientId, int documentTypeId, int folderNameId)
        //{
        //    DataSet ds = new DataSet();
        //    Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
        //    try
        //    {
        //        ds = add_Treatment.GetFileDetailsByFolderNameDL(patientId, documentTypeId, folderNameId);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return ds;
        //}
        ///// <summary>
        ///// Thuis function used to insert the folder into folder master
        ///// </summary>
        ///// <param name="newfolderName"></param>
        ///// <returns></returns>
        ///// <exception cref="Exception"></exception>
        //public int InsertNewFolderBL(string newfolderName)
        //{
        //    Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
        //    try
        //    {
        //        return add_Treatment.InsertNewFolderDL(newfolderName);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("An error occurred while inserting a new folder.", ex);
        //    }
        //}
        /// <summary>
        /// This function used to get update the grid view
        /// </summary>
        /// <param name="appointment_Entity"></param>
        public void UpdateTreatmentDetailsBL(Add_TreatmentDetails_Entity treatmentDetails_Entity)
        {
            try
            {
                Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
                add_Treatment.UpdateTreatmentDetailsDL(treatmentDetails_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function used to delete the row
        /// </summary>
        /// <param name="Appointment_ID"></param>
        public void DeleteATreatmentDetailsBL(int treatmentId)
        {
            try
            {
                Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
                add_Treatment.DeleteTreatmentDetailsDL(treatmentId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function used to get the total amount
        /// </summary>
        /// <param name="patientId"></param>
        /// <param name="TreatmentdetailsId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public decimal GetTotalPaymentAmountBL(int patientId, int Treatmentid,int tretamentPlanId)
        {
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            try
            {
                return add_Treatment.GetTotalPaymentAmountDL(patientId, Treatmentid, tretamentPlanId);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving the total payment amount.", ex);
            }
 
        }
        /// <summary>
        /// This function used to show the grid view
        /// </summary>
        /// <param name="appointmentID"></param>
        /// <returns></returns>
        public DataSet ShowGridViewDetailsBL(int appointmentID)
        {
            DataSet ds_grid = new DataSet();
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            ds_grid = add_Treatment.ShowGridViewDetailsDL(appointmentID);
            return ds_grid;
        }
    }
}
