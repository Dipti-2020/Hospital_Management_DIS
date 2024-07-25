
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
    public class Add_Patient_DL
    {
        /// <summary>
        /// This function is used to save the patients details
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="patient_Entity"></param>
        public void SavePatientDetailsDL(Add_Patient_Entity patient_Entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Add_Patients", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_FirstName", patient_Entity.FirstName);
                        cmd.Parameters.AddWithValue("@p_MiddleName", patient_Entity.MiddleName);
                        cmd.Parameters.AddWithValue("@p_LastName", patient_Entity.LastName);
                        cmd.Parameters.AddWithValue("@p_DOB", patient_Entity.DOB);
                        cmd.Parameters.AddWithValue("@p_Age", patient_Entity.Age);
                        cmd.Parameters.AddWithValue("@p_Email", patient_Entity.Email);
                        cmd.Parameters.AddWithValue("@p_ContactNumber", patient_Entity.ContactNumber);
                        cmd.Parameters.AddWithValue("@p_Profession", patient_Entity.Profession);
                        cmd.Parameters.AddWithValue("@p_Notes", patient_Entity.Notes);
                        cmd.Parameters.AddWithValue("@p_Gender", patient_Entity.Gender);
                        cmd.Parameters.AddWithValue("@p_IdentificationNumber", patient_Entity.IdentificationNumber);
                        cmd.Parameters.AddWithValue("@p_Address", patient_Entity.Address);
                        cmd.Parameters.AddWithValue("@p_Allergies", patient_Entity.Allergies);
                        cmd.Parameters.AddWithValue("@p_EmergencyContactName", patient_Entity.EmerContactName);
                        cmd.Parameters.AddWithValue("@p_EmergencyContactNumber", patient_Entity.EmerContactNo);
                        cmd.Parameters.AddWithValue("@p_HowYouKnowAboutUsID", patient_Entity.KnowAboutUsID);
                        cmd.Parameters.AddWithValue("@p_CreatedBy", patient_Entity.CreatedBy);
                        cmd.Parameters.AddWithValue("@p_CreatedDate", patient_Entity.CreatedDate);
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
        /// This function is used to delete the patients details
        /// Craeted By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="Patient_ID"></param>
        public void DeletePatientDetailsDL(int Patient_ID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Delete_Patient", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PatientID", Patient_ID);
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
        /// This function is used to update the patient details
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="patient_Entity"></param>
        public void UpdatePatientDetailsDL(Add_Patient_Entity patient_Entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Update_Patient", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PatientID", patient_Entity.PatientID);
                        cmd.Parameters.AddWithValue("@p_FirstName", patient_Entity.FirstName);
                        cmd.Parameters.AddWithValue("@p_LastName", patient_Entity.LastName);
                        cmd.Parameters.AddWithValue("@p_Email", patient_Entity.Email);
                        cmd.Parameters.AddWithValue("@p_ContactNumber", patient_Entity.ContactNumber);
                        cmd.Parameters.AddWithValue("@p_UpdatedDate", patient_Entity.UpdatedDate);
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
        /// This function is used to bind the about us dropdown
        /// Created By:Diptimayee
        /// Created On:25/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindKnowAboutUsDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_About_Us", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet About = new DataSet();
                    da.Fill(About);
                    return About;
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
        /// Created date:24/07/2024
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
                    MySqlCommand cmd = new MySqlCommand("Show_Patient_Details", connection);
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
