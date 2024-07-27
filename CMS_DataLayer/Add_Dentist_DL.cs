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
    public class Add_Dentist_DL
    {
        /// <summary>
        /// This function is used to save the dentist details
        /// Created By:Diptimayee
        /// Created date:22/07/2024
        /// </summary>
        /// <param name="dentist_Entity"></param>
        public void SaveDentistDetailsDL(Add_Dentist_Entity dentist_Entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Add_Dentist", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_FirstName", dentist_Entity.FirstName);
                        cmd.Parameters.AddWithValue("@p_LastName", dentist_Entity.LastName);
                        cmd.Parameters.AddWithValue("@p_Email", dentist_Entity.Email);
                        cmd.Parameters.AddWithValue("@p_ContactNumber", dentist_Entity.ContactNumber);
                        cmd.Parameters.AddWithValue("@p_PhotoFilePath", dentist_Entity.PhotoFilePath);
                        cmd.Parameters.AddWithValue("@p_NameInPrescription", dentist_Entity.NameInPrescription);
                        cmd.Parameters.AddWithValue("@p_LicenseNo", dentist_Entity.LicenseNo);
                        cmd.Parameters.AddWithValue("@p_Degree", dentist_Entity.Degree);
                        cmd.Parameters.AddWithValue("@p_CreatedBy", dentist_Entity.CreatedBy);
                        cmd.Parameters.AddWithValue("@p_CreatedDate", dentist_Entity.CreatedDate);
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
        /// <summary>
        /// This function is used to delete the dentist details
        /// Created By:Diptimayee
        /// Created Date:22/07/2024
        /// </summary>
        /// <param name="Dentist_ID"></param>
        public void DeleteDentistDetailsDL(int Dentist_ID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Delete_Dentist", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_DentistID", Dentist_ID);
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
        /// <summary>
        /// Thia function is used to update the dentist details
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="dentist_Entity"></param>
        public void UpdateDentistDetailsDL(Add_Dentist_Entity dentist_Entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Update_Dentist", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@pDentistID", dentist_Entity.DentistID);
                        cmd.Parameters.AddWithValue("@pFirstName", dentist_Entity.FirstName);
                        cmd.Parameters.AddWithValue("@pLastName", dentist_Entity.LastName);
                        cmd.Parameters.AddWithValue("@pEmail", dentist_Entity.Email);
                        cmd.Parameters.AddWithValue("@pContactNumber", dentist_Entity.ContactNumber);
                        cmd.Parameters.AddWithValue("@pLicenseNo", dentist_Entity.LicenseNo);
                        cmd.Parameters.AddWithValue("@pUpdatedDate", dentist_Entity.UpdatedDate);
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
        /// This function is used to show the grid view details
        /// Created By:Diptimayee
        /// Created date:22/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet ShowGridViewDetailsDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Show_Dentist_Details", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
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
