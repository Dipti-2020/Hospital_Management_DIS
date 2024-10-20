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
    public class Add_Treatment_Plan_DL
    {
        /// <summary>
        /// This function used to save the treatment plan
        /// 
        /// </summary>
        /// <param name="Treatment"></param>
        public void SaveTreatmentPlanDL(Add_Treatment_Plan_Entity Treatment)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Add_Treatment_Plan", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanName", Treatment.TreatmentPlanName);
                        cmd.Parameters.AddWithValue("@p_TreatmentDescription", Treatment.TreatmentPlanDescription);
                        cmd.Parameters.AddWithValue("@p_CreatedBy", Treatment.CreatedBy);
                        cmd.Parameters.AddWithValue("@p_CreatedDate", Treatment.CreatedDate);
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
        public void DeleteTreatmentPlanDL(int Plan_ID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Delete_Treatment_Plan", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_TreatmentID", Plan_ID);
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
        /// Thia function is used to update the Treatment Plan details
        /// Created By:Diptimayee
        /// Created On:26/07/2024
        /// </summary>
        /// <param name="entity"></param>
        public void UpdateTreatmentPlanDL(Add_Treatment_Plan_Entity entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Update_Treatment_Plan", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_TreatmentID", entity.TreatmentPlanID);
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanName", entity.TreatmentPlanName);
                        cmd.Parameters.AddWithValue("@p_TreatmentDescription", entity.TreatmentPlanDescription);
                        cmd.Parameters.AddWithValue("@p_UpdatedDate", entity.Updateddate);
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
        /// This function is used to show the grid view details
        /// Created By:Diptimayee
        /// Created date:26/07/2024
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
                    MySqlCommand cmd = new MySqlCommand("Show_Treatment_Plans", connection);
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
