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
        public DataSet GetPatientByContactNumberOrNamePart(string contactNumber, string namePart)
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

                    // Add parameters to the command with values
                    cmd.Parameters.AddWithValue("@p_ContactNo", string.IsNullOrEmpty(contactNumber) ? (object)DBNull.Value : contactNumber);
                    cmd.Parameters.AddWithValue("@p_NamePart", string.IsNullOrEmpty(namePart) ? (object)DBNull.Value : namePart);

                    // Create data adapter to fill the dataset
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet patient = new DataSet();

                    // Fill the dataset with the result of the query
                    da.Fill(patient);
                    return patient;
                }
                catch (Exception ex)
                {
                    throw ex; // Handle or log the exception as needed
                }
                finally
                {
                    // Dispose connection object
                    connection.Dispose();
                }
            }
        }

        public bool CheckPatientExistence(string contactNumber, string namePart)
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
                    cmd.Parameters.AddWithValue("@p_NamePart", string.IsNullOrEmpty(namePart) ? DBNull.Value : (object)namePart);

                    // Execute the query and process the results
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

                            // You can log or process the patient data here if needed
                            // For now, just mark that a patient exists
                            patientExists = true;

                            // Optionally, display the patient info (debugging purpose or processing)
                            Console.WriteLine($"PatientID: {patientId}, Name: {patientFirstName} {patientMiddleName} {patientLastName}, Contact: {patientContactNumber}");
                        }

                        // Return true if any patient exists, otherwise false
                        return patientExists;
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception or handle it as necessary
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
