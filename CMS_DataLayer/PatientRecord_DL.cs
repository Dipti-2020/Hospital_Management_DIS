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
    public class PatientRecord_DL
    {
        public DataSet GetPatientRecordDL(int patientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Patient_Medical_Record", connection);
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
        public DataSet GetPatientTreatmentDoneDL(int patientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Treatment_Done", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientId", patientId);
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

        public DataSet GetTreatmentPlanDL(int patientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Patient_Treatment_Record", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientId", patientId);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds_Treatment = new DataSet();
                    da.Fill(ds_Treatment);
                    return ds_Treatment;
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
        public DataSet GetClinicalExaminationDL(int patientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Clinical_Record", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientId", patientId);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds_clinical = new DataSet();
                    da.Fill(ds_clinical);
                    return ds_clinical;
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
