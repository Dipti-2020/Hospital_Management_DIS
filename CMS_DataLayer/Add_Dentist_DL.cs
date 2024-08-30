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
                    using (MySqlCommand cmd = new MySqlCommand("Add_Doctor", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_ClinicName", dentist_Entity.ClinicName);
                        cmd.Parameters.AddWithValue("@p_BranchLocation", dentist_Entity.BranchLocation);
                        cmd.Parameters.AddWithValue("@p_FirstName", dentist_Entity.FirstName);
                        cmd.Parameters.AddWithValue("@p_LastName", dentist_Entity.LastName);
                        cmd.Parameters.AddWithValue("@p_Email", dentist_Entity.Email);
                        cmd.Parameters.AddWithValue("@p_password", dentist_Entity.Password);
                        cmd.Parameters.AddWithValue("@p_ContactNumber", dentist_Entity.ContactNumber);
                        cmd.Parameters.AddWithValue("@p_PhotoFilePath", dentist_Entity.PhotoFilePath);
                        cmd.Parameters.AddWithValue("@p_RoleID", dentist_Entity.RoleID);
                        cmd.Parameters.AddWithValue("@p_NameInPrescription", dentist_Entity.NameInPrescription);
                        cmd.Parameters.AddWithValue("@p_LicenseNo", dentist_Entity.LicenseNo);
                        cmd.Parameters.AddWithValue("@p_Degree", dentist_Entity.Degree);
                        cmd.Parameters.AddWithValue("@p_CreatedBy", dentist_Entity.CreatedBy);
                        cmd.Parameters.AddWithValue("@p_CreatedDate", dentist_Entity.CreatedDate);
                        //cmd.Parameters.AddWithValue("@p_RoleID", roleID);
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
        //public void DeleteDentistDetailsDL(int Doctor_ID)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            using (MySqlCommand cmd = new MySqlCommand("Delete_Doctor", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@p_DoctorID", Doctor_ID);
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
                    using (MySqlCommand cmd = new MySqlCommand("Update_Doctor", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@pDoctorID", dentist_Entity.DentistID);
                        cmd.Parameters.AddWithValue("@pRoleID", dentist_Entity.RoleID);  
                        cmd.Parameters.AddWithValue("@pBranchLoc", dentist_Entity.BranchLocation);
                        cmd.Parameters.AddWithValue("@pFirstName", dentist_Entity.FirstName);
                        cmd.Parameters.AddWithValue("@pLastName", dentist_Entity.LastName);
                        cmd.Parameters.AddWithValue("@pEmail", dentist_Entity.Email);
                        cmd.Parameters.AddWithValue("@pPassword", dentist_Entity.Password);  
                        cmd.Parameters.AddWithValue("@pContactNumber", dentist_Entity.ContactNumber);
                        cmd.Parameters.AddWithValue("@pPhotoFilePath", dentist_Entity.PhotoFilePath);
                        cmd.Parameters.AddWithValue("@pNameInPrescription", dentist_Entity.NameInPrescription);
                        cmd.Parameters.AddWithValue("@pLicenseNo", dentist_Entity.LicenseNo);
                        cmd.Parameters.AddWithValue("@pDegree", dentist_Entity.Degree);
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
        /// This function is used to bind the branch location in the dropdown
        /// Craeted By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindBranchDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Clinic_BranchLocation", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet Branch = new DataSet();
                    da.Fill(Branch);
                    return Branch;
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
        /// This function used to get the clinic name dropdown
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet GetClinicNameDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Clinic_Name", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet Name = new DataSet();
                    da.Fill(Name);
                    return Name;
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
        /// This function used to get the role details dropdown
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet GetRoleDetailsDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Role_Details", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet Role = new DataSet();
                    da.Fill(Role);
                    return Role;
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
        public DataSet ViewDoctornfoDL(int DoctorId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("View_Doctor_Info", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_DoctorId", DoctorId);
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
                    MySqlCommand cmd = new MySqlCommand("Show_Doctor_Details", connection);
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
