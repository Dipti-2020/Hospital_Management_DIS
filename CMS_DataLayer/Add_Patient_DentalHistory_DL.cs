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
    public class Add_Patient_DentalHistory_DL
    {
        public void SavePatientDentalHistoryDL(Add_Patient_dentalHistory_Entity dentalHistoryEntity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Add_PatientDentalHistory", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@p_PatientID", dentalHistoryEntity.PatientID);
                        cmd.Parameters.AddWithValue("@p_VisitedDentistBefore", dentalHistoryEntity.VisitedDentistBefore);
                        cmd.Parameters.AddWithValue("@p_DentistVisitDetails", dentalHistoryEntity.DentistVisitDetails);
                        cmd.Parameters.AddWithValue("@p_Diabetes", dentalHistoryEntity.Diabetes);
                        cmd.Parameters.AddWithValue("@p_Allergies", dentalHistoryEntity.Allergies);
                        cmd.Parameters.AddWithValue("@p_Asthma", dentalHistoryEntity.Asthma);
                        cmd.Parameters.AddWithValue("@p_Hypertension", dentalHistoryEntity.Hypertension);
                        cmd.Parameters.AddWithValue("@p_Pregnancy", dentalHistoryEntity.Pregnancy);
                        cmd.Parameters.AddWithValue("@p_Others", dentalHistoryEntity.Others);
                        cmd.Parameters.AddWithValue("@p_CardiacProblem", dentalHistoryEntity.CardiacProblem);
                        cmd.Parameters.AddWithValue("@p_Thyroid", dentalHistoryEntity.Thyroid);
                        cmd.Parameters.AddWithValue("@p_Hospitalized", dentalHistoryEntity.Hospitalized);
                        cmd.Parameters.AddWithValue("@p_HospitalizationDetails", dentalHistoryEntity.HospitalizationDetails);
                        cmd.Parameters.AddWithValue("@p_AbnormalBleeding", dentalHistoryEntity.AbnormalBleeding);
                        cmd.Parameters.AddWithValue("@p_AbnormalBleedingDetails", dentalHistoryEntity.AbnormalBleedingDetails);
                        cmd.Parameters.AddWithValue("@p_OnMedication", dentalHistoryEntity.OnMedication);
                        cmd.Parameters.AddWithValue("@p_MedicationDetails", dentalHistoryEntity.MedicationDetails);
                        cmd.Parameters.AddWithValue("@p_AdditionalDetails", dentalHistoryEntity.AdditionalDetails);
                        cmd.Parameters.AddWithValue("@p_CreatedAt", dentalHistoryEntity.CreatedAt);
                        cmd.Parameters.AddWithValue("@p_UpdatedAt", dentalHistoryEntity.UpdatedAt);

                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while saving patient dental history details.", ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        public void UpdatePatientDentalHistoryDL(Add_Patient_dentalHistory_Entity dentalHistoryEntity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Update_PatientDentalHistory", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_HistoryID", dentalHistoryEntity.HistoryID);
                        cmd.Parameters.AddWithValue("@p_PatientID", dentalHistoryEntity.PatientID);
                        cmd.Parameters.AddWithValue("@p_VisitedDentistBefore", dentalHistoryEntity.VisitedDentistBefore);
                        cmd.Parameters.AddWithValue("@p_DentistVisitDetails", dentalHistoryEntity.DentistVisitDetails);
                        cmd.Parameters.AddWithValue("@p_Diabetes", dentalHistoryEntity.Diabetes);
                        cmd.Parameters.AddWithValue("@p_Allergies", dentalHistoryEntity.Allergies);
                        cmd.Parameters.AddWithValue("@p_Asthma", dentalHistoryEntity.Asthma);
                        cmd.Parameters.AddWithValue("@p_Hypertension", dentalHistoryEntity.Hypertension);
                        cmd.Parameters.AddWithValue("@p_Pregnancy", dentalHistoryEntity.Pregnancy);
                        cmd.Parameters.AddWithValue("@p_Others", dentalHistoryEntity.Others);
                        cmd.Parameters.AddWithValue("@p_CardiacProblem", dentalHistoryEntity.CardiacProblem);
                        cmd.Parameters.AddWithValue("@p_Thyroid", dentalHistoryEntity.Thyroid);
                        cmd.Parameters.AddWithValue("@p_Hospitalized", dentalHistoryEntity.Hospitalized);
                        cmd.Parameters.AddWithValue("@p_HospitalizationDetails", dentalHistoryEntity.HospitalizationDetails);
                        cmd.Parameters.AddWithValue("@p_AbnormalBleeding", dentalHistoryEntity.AbnormalBleeding);
                        cmd.Parameters.AddWithValue("@p_AbnormalBleedingDetails", dentalHistoryEntity.AbnormalBleedingDetails);
                        cmd.Parameters.AddWithValue("@p_OnMedication", dentalHistoryEntity.OnMedication);
                        cmd.Parameters.AddWithValue("@p_MedicationDetails", dentalHistoryEntity.MedicationDetails);
                        cmd.Parameters.AddWithValue("@p_AdditionalDetails", dentalHistoryEntity.AdditionalDetails);
                        cmd.Parameters.AddWithValue("@p_UpdatedAt", dentalHistoryEntity.UpdatedAt);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while updating patient dental history details.", ex);
                }
                finally
                {

                    connection.Dispose();
                }
            }
        }

        public DataSet GetPatientNameD(int PatientID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("GetPatientName_By_ID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientId", PatientID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet patientDetails = new DataSet();
                    da.Fill(patientDetails);
                    return patientDetails;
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
        public DataSet GetDentalHistoryDL(int PatientID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("View_PatientDentalHistory", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientId", PatientID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet patientDetails = new DataSet();
                    da.Fill(patientDetails);
                    return patientDetails;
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
        public DataSet CheckPatientAvailabilityDL(int PatientID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Check_PatientId_Available", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_Patientid", PatientID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet patientDetails = new DataSet();
                    da.Fill(patientDetails);
                    return patientDetails;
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
