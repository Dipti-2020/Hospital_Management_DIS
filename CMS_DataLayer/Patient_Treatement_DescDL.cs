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
        public void DeleteTreatmentDescDL(int Desc_ID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DeletePatientTreatmentDescription", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_treatmentDescId", Desc_ID);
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
        public void UpdateTreatmentDescDL(Patient_Treatment_DescEntity patient_Treatment)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("UpdatePatientTreatmentDescription", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_treatmentDescId", patient_Treatment.TreatmentDescID);

                        cmd.Parameters.AddWithValue("@p_treatmentDescription", patient_Treatment.TreatmentDesc);
                        cmd.Parameters.AddWithValue("@p_date", patient_Treatment.Date);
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
        public DataSet ViewTreatmentDesc(int treatmentDetailsID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("View_TreatmentDesc_Info", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_treatmentDescId", treatmentDetailsID);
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
        public DataSet ShowGridViewDetailsDL(int PatientID, int TreatmentPlanID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("ShowTreatmentDescription", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_PatientID", PatientID); 
                    cmd.Parameters.AddWithValue("p_TreatmentPlanID", TreatmentPlanID);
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
