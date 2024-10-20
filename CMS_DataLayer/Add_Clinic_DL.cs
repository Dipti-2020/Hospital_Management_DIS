using CMS_EntityLayer;
using CMS_Repository;
using System;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataLayer
{
    public class Add_Clinic_DL
    {
        /// <summary>
        /// This function is used to Save the clinic information
        /// Created By:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        /// <param name="clinic_Entity"></param>
        public void SaveClinicDetailsDL(Add_Clinic_Entity clinic_Entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Add_Clinic", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@pClinicName", clinic_Entity.ClinicName);
                        cmd.Parameters.AddWithValue("@pContactNumber", clinic_Entity.ContactNo);
                        cmd.Parameters.AddWithValue("@pBranchName", clinic_Entity.BranchLocation);
                        cmd.Parameters.AddWithValue("@pAddress", clinic_Entity.Address);
                        cmd.Parameters.AddWithValue("@pCountryId", clinic_Entity.CountryID);
                        cmd.Parameters.AddWithValue("@pStateId", clinic_Entity.StateID); 
                        cmd.Parameters.AddWithValue("@pCityName", clinic_Entity.CityName);
                        cmd.Parameters.AddWithValue("@pCreatedBy", clinic_Entity.CreatedBy);
                        cmd.Parameters.AddWithValue("@pCreatedDate", clinic_Entity.CreatedDate);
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
        /// Thia function is used to update the clinic details
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="clinic_Entity"></param>

        public void UpdateClinicDetailsDL(Add_Clinic_Entity clinic_Entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Update_Clinic", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@pClinicID", clinic_Entity.ClinicID);
                        cmd.Parameters.AddWithValue("@pClinicName", clinic_Entity.ClinicName);
                        cmd.Parameters.AddWithValue("@pContactNumber", clinic_Entity.ContactNo);
                        cmd.Parameters.AddWithValue("@pAddress", clinic_Entity.Address);
                        cmd.Parameters.AddWithValue("@pBranchName", clinic_Entity.BranchLocation);
                        cmd.Parameters.AddWithValue("@pCountryId", clinic_Entity.CountryID);
                        cmd.Parameters.AddWithValue("@pStateId", clinic_Entity.StateID);
                        cmd.Parameters.AddWithValue("@pCityName", clinic_Entity.CityName);
                        cmd.Parameters.AddWithValue("@pUpdatedDate", clinic_Entity.UpdatedDate);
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
        /// This function is used to delete the clinic information
        /// Created By:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        /// <param name="Clinic_ID"></param>
        //public void DeleteClinicDetailsDL(int Clinic_ID)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            using (MySqlCommand cmd = new MySqlCommand("Delete_Clinic", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@clinic_Id", Clinic_ID);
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
        /// This function is used to bind the country dropdown
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <returns></returns>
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
        /// <summary>
        /// This method is used to get states from the database
        /// created by:Diptimayee
        /// created on:25/07/2024
        /// </summary>
        /// <param name="countryid"></param>
        /// <returns></returns>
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
                
        public DataSet ViewClinicinfoDL(int clinicId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("View_Clinic_Info", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_clinicId", clinicId);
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
        public string CheckPlanExistence(string PlanName)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();

                    using (var cmd = new MySqlCommand("Duplicate_TreatmentPlan", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_treatmentPlan", PlanName);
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
        /// This function is used to show the grid view
        /// Created On:Diptimayee
        /// Created On:22/07/2024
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
                    MySqlCommand cmd = new MySqlCommand("Show_Clinic_Details", connection);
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
