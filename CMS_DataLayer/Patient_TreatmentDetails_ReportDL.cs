using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Repository;
using MySql.Data.MySqlClient;

namespace CMS_DataLayer
{
    public class Patient_TreatmentDetails_ReportDL
    {
        public DataSet GetPatientDetailsDL(int patientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Patient_Details_By_ID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientID", patientId);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds_patient = new DataSet();
                    da.Fill(ds_patient);
                    return ds_patient;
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
        public DataSet GetTreatmentPlanNameDL(int patientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("GetTreatmentPlanNamesByPatientID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientID", patientId);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds_Plan = new DataSet();
                    da.Fill(ds_Plan);
                    return ds_Plan;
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
        public DataSet GetPatientTreatmentDoneDL(int patientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("GetTreatmentDescriptionsByPatientID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientID", patientId);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds_Done = new DataSet();
                    da.Fill(ds_Done);
                    return ds_Done;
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
