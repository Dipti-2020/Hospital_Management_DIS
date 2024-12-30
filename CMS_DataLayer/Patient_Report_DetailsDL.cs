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
    public class Patient_Report_DetailsDL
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

        //public DataSet GetPatientTreatmentDoneDL(int patientId)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            MySqlCommand cmd = new MySqlCommand("GetTreatmentDescriptionsByPatientID", connection);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@p_PatientID", patientId);
        //            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        //            DataSet ds_Done = new DataSet();
        //            da.Fill(ds_Done);
        //            return ds_Done;
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //        finally
        //        {
        //            connection.Dispose();
        //        }
        //    }
        //}

        public DataSet GetPatientExaminationDetailsByPatientIDDL(int patientID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("GetPatientExaminationDetailsBy_PatientID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientID", patientID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    return ds;
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while fetching patient examination details.", ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }

        }
    }

}
