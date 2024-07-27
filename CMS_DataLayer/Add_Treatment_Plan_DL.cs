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
                        cmd.Parameters.AddWithValue("@p_PatientId", Treatment.PatientID);
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanDate", Treatment.TreatmentDate);
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanDescription", Treatment.TreatmentPlanDescription);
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
        
    }
}
