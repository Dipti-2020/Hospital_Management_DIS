using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_EntityLayer;
using CMS_Repository;
using MySql.Data.MySqlClient;

namespace CMS_DataLayer
{
    public class Patient_Treatement_DescDL
    {
        public void SaveTreatmentDescDL(Patient_Treatment_DescEntity patient_Treatment)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("AddTreatmentDescription", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PatientId",patient_Treatment.PatientID);
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanId", patient_Treatment.TreatmentPlanID);
                        cmd.Parameters.AddWithValue("@p_TreatmentDetailsId", patient_Treatment.TreatmentDetailslID);
                        cmd.Parameters.AddWithValue("@p_Date", patient_Treatment.Date);
                        cmd.Parameters.AddWithValue("@p_TreatmentDescription", patient_Treatment.TreatmentDesc);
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
