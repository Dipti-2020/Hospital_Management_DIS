using CMS_EntityLayer;
using CMS_Repository;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataLayer
{
    public class Add_Treatment_Details_DL
    {
        public void SaveTreatmentDetailsDL(Add_TreatmentDetails_Entity entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Add_Treatment_Details", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_AppointmentID", entity.AppointmentID);
                        cmd.Parameters.AddWithValue("@p_DoctorID", entity.DoctorID);
                        cmd.Parameters.AddWithValue("@p_PatientID", entity.PatientID);
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanID", entity.TreatmentPlanID);
                        cmd.Parameters.AddWithValue("@p_DoctorCharges", entity.DoctorCharges);
                        cmd.Parameters.AddWithValue("@p_TreatmentCharges", entity.TreatmentCost);
                        cmd.Parameters.AddWithValue("@p_TaxPercent", entity.TaxPercent); 
                        cmd.Parameters.AddWithValue("@p_TotalAmt", entity.TotalAmt);
                        cmd.Parameters.AddWithValue("@p_Notes", entity.Notes);
                        cmd.Parameters.AddWithValue("@p_TreatmentStatusID", entity.TreatementStatusID);
                        cmd.Parameters.AddWithValue("@p_VisitDate", entity.VisitDate);
                        cmd.Parameters.AddWithValue("@p_MedicationNotes", entity.MedicationNotes);
                        cmd.ExecuteNonQuery();
                    }

                }
                catch (Exception ex)
                {
                    throw (ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        
        public DataSet BindTreatmentPlanDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Treatment_Details", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet Plan = new DataSet();
                    da.Fill(Plan);
                    return Plan;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        public DataSet BindTreatmentStatusDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Treatment_Status", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet Status = new DataSet();
                    da.Fill(Status);
                    return Status;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        public DataSet GetPaymentDetailsDL(int TreatmentID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_PaymentDetails_By_TreatmentID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_TreatmentId", TreatmentID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet payment = new DataSet();
                    da.Fill(payment);
                    return payment;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        public DataSet ViewTreatmentDetails(int treatmentDetailsID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("View_Patient_TreatmentDetails", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_treatmentDetailsid", treatmentDetailsID); 
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        public DataSet GetAppointmentDate(int appointmentID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_AppointmentDate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_AppontmentId", appointmentID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        //public void SaveMedicalHistoryDL(Add_TreatmentDetails_Entity entity)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            using (MySqlCommand cmd = new MySqlCommand("Add_Patient_HistoryDocument", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@p_DoctorId", entity.DoctorID);
        //                cmd.Parameters.AddWithValue("@p_PatientId", entity.PatientID);
        //                cmd.Parameters.AddWithValue("@p_DocumentTypeID", entity.DocumentTypeID); 
        //                cmd.Parameters.AddWithValue("@p_MedicalDocumentName", entity.MedicalDocumentName);
        //                cmd.Parameters.AddWithValue("@p_FolderNameID", entity.FolderNameID);
        //                cmd.Parameters.AddWithValue("@p_DocumentDate", entity.DocumentDate);
        //                cmd.Parameters.AddWithValue("@p_AttachDocumentLink", entity.AttachedReport);
        //                cmd.Parameters.AddWithValue("@p_CreatedBy", entity.CreatedBy);
        //                cmd.Parameters.AddWithValue("@p_CreatedDate", entity.CreatedDate);
        //                cmd.ExecuteNonQuery();
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            throw (ex);
        //        }
        //        finally
        //        {
        //            connection.Dispose();
        //        }
        //    }
        //}
        ///// <summary>
        ///// This function is used to bind the docuemnt type inside the modal
        ///// </summary>
        ///// <returns></returns>
        //public DataSet BindDocumentTypeDL()
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            using (MySqlCommand cmd = new MySqlCommand("Get_Document_Type_name", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        //                DataSet ds = new DataSet();
        //                da.Fill(ds);
        //                return ds;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //        finally
        //        {
        //            connection.Dispose();
        //        }
        //    }
        //}
        ///// <summary>
        ///// This function used to bind the folder anme in dropdown
        ///// </summary>
        ///// <returns></returns>
        //public DataSet BindExistingFolderDL()
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            using (MySqlCommand cmd = new MySqlCommand("Get_Document_Folder_Name", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        //                DataSet ds = new DataSet();
        //                da.Fill(ds);
        //                return ds;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //        finally
        //        {
        //            connection.Dispose();
        //        }
        //    }
        //}
        ///// <summary>
        ///// This function used to bind the Existing-folder dropdown based on the docuemnt type and patientid
        ///// </summary>
        ///// <param name="patientId"></param>
        ///// <param name="documentTypeId"></param>
        ///// <returns></returns>
        //public DataSet GetFoldersByPatientAndDocumentType(int patientId, int documentTypeId)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            using (MySqlCommand cmd = new MySqlCommand("Get_FolderName_By_PatientAndDocumentType", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@p_patientId", patientId);
        //                cmd.Parameters.AddWithValue("@p_documentTypeId", documentTypeId);

        //                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        //                DataSet ds = new DataSet();
        //                da.Fill(ds);
        //                return ds;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //        finally
        //        {
        //            connection.Dispose();
        //        }
        //    }
        //}
        ///// <summary>
        ///// This function used to get the filesname for partcicular folder
        ///// </summary>
        ///// <param name="patientId"></param>
        ///// <param name="documentTypeId"></param>
        ///// <param name="folderNameId"></param>
        ///// <returns></returns>
        ///// <exception cref="Exception"></exception>
        //public DataSet GetFileDetailsByFolderNameDL(int patientId, int documentTypeId, int folderNameId)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            using (MySqlCommand cmd = new MySqlCommand("Get_ReportDetails_By_FolderName", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@p_PatientID", patientId);
        //                cmd.Parameters.AddWithValue("@p_DocumentTypeID", documentTypeId);
        //                cmd.Parameters.AddWithValue("@p_FolderNameID", folderNameId);
        //                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        //                DataSet ds = new DataSet();
        //                da.Fill(ds);
        //                return ds;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw new Exception("An error occurred while retrieving file details.", ex);
        //        }
        //        finally
        //        {
        //            connection.Dispose();
        //        }
        //    }
        //}

        //public int InsertNewFolderDL(string newfolderName)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            using (MySqlCommand cmd = new MySqlCommand("Insert_New_FolderName_Into_FolderMaster", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@p_FolderName", newfolderName);
        //                MySqlParameter outputIdParam = new MySqlParameter("@p_FolderId", MySqlDbType.Int32)
        //                {
        //                    Direction = ParameterDirection.Output
        //                };
        //                cmd.Parameters.Add(outputIdParam);

        //                cmd.ExecuteNonQuery();
        //                return Convert.ToInt32(outputIdParam.Value);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw new Exception("An error occurred while inserting the new folder.", ex);
        //        }
        //        finally
        //        {
        //            connection.Dispose();
        //        }
        //    }
        //}
        /// <summary>
        /// This function used to update teh gridview
        /// </summary>
        /// <param name="treatmentDetails_Entity"></param>
        public void UpdateTreatmentDetailsDL(Add_TreatmentDetails_Entity treatmentDetails_Entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Update_Treatment_Details", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_TreatmentDetailsID", treatmentDetails_Entity.TreatmentDetailsID);
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanID", treatmentDetails_Entity.TreatmentPlanID);
                        cmd.Parameters.AddWithValue("@p_DoctorCharges", treatmentDetails_Entity.DoctorCharges);
                        cmd.Parameters.AddWithValue("@p_TreatmentCharges", treatmentDetails_Entity.TreatmentCost);
                        cmd.Parameters.AddWithValue("@p_TaxPercent", treatmentDetails_Entity.TaxPercent); 
                        cmd.Parameters.AddWithValue("@p_TotalAmt", treatmentDetails_Entity.TotalAmt); 
                        cmd.Parameters.AddWithValue("@p_Notes", treatmentDetails_Entity.Notes);
                        cmd.Parameters.AddWithValue("@p_TreatmentStatusID", treatmentDetails_Entity.TreatementStatusID);
                        cmd.Parameters.AddWithValue("@p_MedicationNotes", treatmentDetails_Entity.MedicationNotes);
                        cmd.Parameters.AddWithValue("@p_VisitDate", treatmentDetails_Entity.VisitDate);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        /// <summary>
        /// This function used to delete the row
        /// </summary>
        /// <param name="Appointment_ID"></param>
        public void DeleteTreatmentDetailsDL(int treatmentId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Delete_Treatment_Details", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_treatmentdetailsid", treatmentId);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        public decimal GetTotalPaymentAmountDL(int patientId, int Treatmentid,int TreatmentPlanId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Get_TotalPayment_Amount", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PatientID", patientId);
                        cmd.Parameters.AddWithValue("@p_TreatmentDetailsID", Treatmentid); 
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanID", TreatmentPlanId);
                        var result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            return Convert.ToDecimal(result);
                        }
                        else
                        {
                            return 0.00m; 
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
            /// <summary>
            /// This function is used to show the grid view details
            /// </summary>
            /// <param name="appointmentID"></param>
            /// <returns></returns>
            public DataSet ShowGridViewDetailsDL(int appointmentID)
            {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Show_GridView_TreatmentDetails", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_AppointmentID", appointmentID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds_grid = new DataSet();
                    da.Fill(ds_grid);
                    return ds_grid;
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
    }
}
