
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
                        cmd.Parameters.AddWithValue("@p_GenderId", patient_Entity.GenderId);
                        cmd.Parameters.AddWithValue("@p_IdentificationNumber", patient_Entity.IdentificationNumber);
                        cmd.Parameters.AddWithValue("@p_Address", patient_Entity.Address);
                        cmd.Parameters.AddWithValue("@p_City", patient_Entity.CityName);
                        cmd.Parameters.AddWithValue("@p_CountryID", patient_Entity.CountryID);
                        cmd.Parameters.AddWithValue("@p_StateID", patient_Entity.StateID);
                        cmd.Parameters.AddWithValue("@p_MaritalId", patient_Entity.Marital);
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
        //public void DeletePatientDetailsDL(int Patient_ID)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            using (MySqlCommand cmd = new MySqlCommand("Delete_Patient", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@p_PatientID", Patient_ID);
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
                        cmd.Parameters.AddWithValue("@p_MiddleName", patient_Entity.MiddleName);
                        cmd.Parameters.AddWithValue("@p_LastName", patient_Entity.LastName);
                        cmd.Parameters.AddWithValue("@p_DOB", patient_Entity.DOB); 
                        cmd.Parameters.AddWithValue("@p_Age", patient_Entity.Age);
                        cmd.Parameters.AddWithValue("@p_Email", patient_Entity.Email);
                        cmd.Parameters.AddWithValue("@p_ContactNumber", patient_Entity.ContactNumber);
                        cmd.Parameters.AddWithValue("@p_Profession", patient_Entity.Profession);
                        cmd.Parameters.AddWithValue("@p_Notes", patient_Entity.Notes);
                        cmd.Parameters.AddWithValue("@p_GenderId", patient_Entity.GenderId);
                        cmd.Parameters.AddWithValue("@p_IdentificationNumber", patient_Entity.IdentificationNumber);
                        cmd.Parameters.AddWithValue("@p_EmergencyContactName", patient_Entity.EmerContactName);
                        cmd.Parameters.AddWithValue("@p_EmergencyContactNumber", patient_Entity.EmerContactNo);
                        cmd.Parameters.AddWithValue("@p_Address", patient_Entity.Address);
                        cmd.Parameters.AddWithValue("@p_CityName", patient_Entity.CityName);
                        cmd.Parameters.AddWithValue("@p_CountryID", patient_Entity.CountryID);
                        cmd.Parameters.AddWithValue("@p_StateID", patient_Entity.StateID);
                        cmd.Parameters.AddWithValue("@p_MaritalId", patient_Entity.Marital);
                        cmd.Parameters.AddWithValue("@p_HowYouKnowAboutUsID", patient_Entity.KnowAboutUsID);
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
        public DataSet BindGenderDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Gender_Details", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet gender = new DataSet();
                    da.Fill(gender);
                    return gender;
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
        public DataSet BindMaritalDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Marital_Status", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet marital = new DataSet();
                    da.Fill(marital);
                    return marital;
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
        public DataSet BindCountryDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Country_DropDown", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet country = new DataSet();
                    da.Fill(country);
                    return country;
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
        public DataSet BindStateDropDownDL(int countryid)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_State_By_Country", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@countryid", countryid);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                    DataSet ds_states = new DataSet();
                    da.Fill(ds_states);

                    return ds_states;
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
        /// This function will get the citi dropdown based on the state id
        /// Creted BY:Diptimayee
        /// Created On:30/047/2024
        /// </summary>
        /// <param name="StateId"></param>
        /// <returns></returns>
        public DataSet BindCityDropDownDL(int StateId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_CitiName_By_State", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@state_id", StateId);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                    DataSet ds_cities = new DataSet();
                    da.Fill(ds_cities);

                    return ds_cities;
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
        public DataSet showCountryDL(int CId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Country_Name", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@countryId", CId);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                    DataSet ds_country = new DataSet();
                    da.Fill(ds_country);

                    return ds_country;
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
        public DataSet showStateDL(int StateId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_State_Name", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@state_Id", StateId);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                    DataSet ds_state = new DataSet();
                    da.Fill(ds_state);

                    return ds_state;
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
        public DataSet showCitiDL(int CitiId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Citi_Name", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@citi_Id", CitiId);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                    DataSet ds_citi = new DataSet();
                    da.Fill(ds_citi);

                    return ds_citi;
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
        public DataSet ViewPatientInfoDL(int PatientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("View_Patient_Info", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientId", PatientId);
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
        public string CheckPatientExistence(string firstName, string contactNumber)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();

                    using (var cmd = new MySqlCommand("CheckPatientExistence", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_FirstName", firstName);
                        cmd.Parameters.AddWithValue("p_ContactNumber", contactNumber);
                        MySqlParameter messageParam = new MySqlParameter("p_Message", MySqlDbType.VarChar, 255)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(messageParam);
                        cmd.ExecuteNonQuery();
                        string message = messageParam.Value.ToString();
                        return message;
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

        public DataSet GetPatientInfoDL(int PatientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("GetPatientFullNameAndContact", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientID", PatientId);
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
