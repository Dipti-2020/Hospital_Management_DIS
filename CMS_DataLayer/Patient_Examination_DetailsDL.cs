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
    public class Patient_Examination_DetailsDL
    {
        public DataSet GetPatientByContactNumber(string contactNumber, string firstName, string middleName, string lastName)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();

                    // Define the stored procedure to call
                    MySqlCommand cmd = new MySqlCommand("Get_PatientDetails_By_ContactNo", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@p_ContactNo", string.IsNullOrEmpty(contactNumber) ? (object)DBNull.Value : contactNumber);
                    cmd.Parameters.AddWithValue("@p_FirstName", string.IsNullOrEmpty(firstName) ? (object)DBNull.Value : firstName);
                    cmd.Parameters.AddWithValue("@p_MiddleName", string.IsNullOrEmpty(middleName) ? (object)DBNull.Value : middleName);
                    cmd.Parameters.AddWithValue("@p_LastName", string.IsNullOrEmpty(lastName) ? (object)DBNull.Value : lastName);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet patient = new DataSet();
                    da.Fill(patient);
                    return patient;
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

        public bool CheckPatientExistence(string contactNumber, string firstName = null, string middleName = null, string lastName = null)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Check_ContactNo_Exist", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@p_ContactNo", string.IsNullOrEmpty(contactNumber) ? DBNull.Value : (object)contactNumber);
                    cmd.Parameters.AddWithValue("@p_FirstName", string.IsNullOrEmpty(firstName) ? DBNull.Value : (object)firstName);
                    cmd.Parameters.AddWithValue("@p_MiddleName", string.IsNullOrEmpty(middleName) ? DBNull.Value : (object)middleName);
                    cmd.Parameters.AddWithValue("@p_LastName", string.IsNullOrEmpty(lastName) ? DBNull.Value : (object)lastName);
                    using (var reader = cmd.ExecuteReader())
                    {
                        bool patientExists = false;
                        while (reader.Read())
                        {
                            // Read the data from the result set
                            int patientId = reader.GetInt32("PatientID");
                            string patientFirstName = reader.GetString("FirstName");
                            string patientMiddleName = reader.GetString("MiddleName");
                            string patientLastName = reader.GetString("LastName");
                            string patientContactNumber = reader.GetString("ContactNumber");
                            patientExists = true;

                            Console.WriteLine($"PatientID: {patientId}, Name: {patientFirstName} {patientMiddleName} {patientLastName}, Contact: {patientContactNumber}");
                        }
                        return patientExists;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error while checking patient existence", ex);
                }
            }
        }

        public void SavePatientExaminationDetailsDL(Patient_Examination_Details_Entity DetailsEntity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("AddPatientExaminationDetails", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@p_PatientID", DetailsEntity.PId);
                        cmd.Parameters.AddWithValue("@p_ChiefComplaint", DetailsEntity.ChiefComplaint);
                        cmd.Parameters.AddWithValue("@p_OnExamination", DetailsEntity.OnExamination);
                        cmd.Parameters.AddWithValue("@p_SoftTissueExamination", DetailsEntity.SoftTissueExamination);
                        cmd.Parameters.AddWithValue("@p_HardTissueExamination", DetailsEntity.HardTissueExamination);
                        cmd.Parameters.AddWithValue("@p_Caries", DetailsEntity.Caries);
                        cmd.Parameters.AddWithValue("@p_CervicalAbrasions", DetailsEntity.CervicalAbrasions);
                        cmd.Parameters.AddWithValue("@p_Attrition", DetailsEntity.Attrition);
                        cmd.Parameters.AddWithValue("@p_TMJ", DetailsEntity.TMJ);
                        cmd.Parameters.AddWithValue("@p_MusclesOfMastication", DetailsEntity.MusclesOfMastication);
                        cmd.Parameters.AddWithValue("@p_MouthOpening", DetailsEntity.MouthOpening);
                        cmd.Parameters.AddWithValue("@p_Diagnosis", DetailsEntity.Diagnosis);
                        cmd.Parameters.AddWithValue("@p_CreatedDate", DateTime.Now.Date);

                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while saving patient examination details.", ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }

        public void UpdatePatientExaminationDetailsDL(Patient_Examination_Details_Entity DetailsEntity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("UpdatePatientExaminationDetails", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PatientID", DetailsEntity.PId);
                        cmd.Parameters.AddWithValue("@p_ChiefComplaint", DetailsEntity.ChiefComplaint); 
                        cmd.Parameters.AddWithValue("@p_OnExamination", DetailsEntity.OnExamination);
                        cmd.Parameters.AddWithValue("@p_SoftTissueExamination", DetailsEntity.SoftTissueExamination);
                        cmd.Parameters.AddWithValue("@p_HardTissueExamination", DetailsEntity.HardTissueExamination);
                        cmd.Parameters.AddWithValue("@p_Caries", DetailsEntity.Caries);
                        cmd.Parameters.AddWithValue("@p_CervicalAbrasions", DetailsEntity.CervicalAbrasions);
                        cmd.Parameters.AddWithValue("@p_Attrition", DetailsEntity.Attrition);
                        cmd.Parameters.AddWithValue("@p_TMJ", DetailsEntity.TMJ);
                        cmd.Parameters.AddWithValue("@p_MusclesOfMastication", DetailsEntity.MusclesOfMastication);
                        cmd.Parameters.AddWithValue("@p_MouthOpening", DetailsEntity.MouthOpening);
                        cmd.Parameters.AddWithValue("@p_Diagnosis", DetailsEntity.Diagnosis);

                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while updating patient examination details.", ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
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
