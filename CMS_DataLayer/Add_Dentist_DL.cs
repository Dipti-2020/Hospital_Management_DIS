using CMS_EntityLayer;
using CMS_Repository;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Numerics;

namespace CMS_DataLayer
{
    public class Add_Dentist_DL
    {
        /// <summary>
        /// Save Doctor Details
        /// </summary>
        public void SaveDentistDetailsDL(DoctorEntity doctor)
        {
            var baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();

                    using (var cmd = new MySqlCommand("Add_Doctor", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Map all parameters from the DoctorEntity to your Add_Doctor procedure
                        cmd.Parameters.AddWithValue("@p_FullName", doctor.FullName);
                        cmd.Parameters.AddWithValue("@p_Specialization", doctor.Specialization);
                        cmd.Parameters.AddWithValue("@p_ExperienceYears", doctor.ExperienceYears);
                        cmd.Parameters.AddWithValue("@p_ConsultationFee", doctor.ConsultationFee);
                        cmd.Parameters.AddWithValue("@p_LicenseNo", doctor.LicenseNo);
                        cmd.Parameters.AddWithValue("@p_Email", doctor.Email);
                        cmd.Parameters.AddWithValue("@p_ContactNumber", doctor.ContactNumber);
                        cmd.Parameters.AddWithValue("@p_Shift", doctor.Shift);
                        cmd.Parameters.AddWithValue("@p_WorkingDays", doctor.WorkingDays);
                        cmd.Parameters.AddWithValue("@p_PhotoFilePath", doctor.PhotoFilePath);
                        cmd.Parameters.AddWithValue("@p_CreatedBy", doctor.CreatedBy);
                        cmd.Parameters.AddWithValue("@p_CreatedDate", doctor.CreatedDate);

                        // Only include Description if the column exists in DB and procedure supports it
                        if (!string.IsNullOrEmpty(doctor.Description))
                            cmd.Parameters.AddWithValue("@p_Description", doctor.Description);

                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    // Log exception or rethrow with message
                    throw new ApplicationException("Error saving doctor details.", ex);
                }
            }
        }



        /// <summary>
        /// Update Doctor Details
        /// </summary>
        public void UpdateDentistDetailsDL(DoctorEntity doctor)
        {
            var baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();

                    using (var cmd = new MySqlCommand("Update_Doctor", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Map exactly to the SP parameters
                        cmd.Parameters.AddWithValue("@p_DoctorID", doctor.DoctorID);
                        cmd.Parameters.AddWithValue("@p_FullName", doctor.FullName);
                        cmd.Parameters.AddWithValue("@p_Specialization", doctor.Specialization);
                        cmd.Parameters.AddWithValue("@p_ExperienceYears", doctor.ExperienceYears);
                        cmd.Parameters.AddWithValue("@p_ConsultationFee", doctor.ConsultationFee);
                        cmd.Parameters.AddWithValue("@p_WorkingDays", doctor.WorkingDays);
                        cmd.Parameters.AddWithValue("@p_Shift", doctor.Shift);
                        cmd.Parameters.AddWithValue("@p_Email", doctor.Email);
                        cmd.Parameters.AddWithValue("@p_ContactNumber", doctor.ContactNumber);
                        cmd.Parameters.AddWithValue("@p_PhotoFilePath", doctor.PhotoFilePath);
                        cmd.Parameters.AddWithValue("@p_LicenseNo", doctor.LicenseNo);
                        cmd.Parameters.AddWithValue("@p_UpdatedDate", doctor.UpdatedDate);

                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new ApplicationException("Error updating doctor details.", ex);
                }
            }
        }

        /// <summary>
        /// Show All Doctors (for Grid)
        /// </summary>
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
    }
}
