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

        //public DataSet GetPatientNameD(int PatientID)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            MySqlCommand cmd = new MySqlCommand("GetPatientName_By_ID", connection);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@p_PatientId", PatientID);
        //            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        //            DataSet patientDetails = new DataSet();
        //            da.Fill(patientDetails);
        //            return patientDetails;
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

        //public DataSet GetPatientByContactNumber(string contactNumber, string firstName, string middleName, string lastName)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();

        //            // Define the stored procedure to call
        //            MySqlCommand cmd = new MySqlCommand("Get_PatientDetails_By_ContactNo", connection);
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            // Add parameters to the command with values
        //            cmd.Parameters.AddWithValue("@p_ContactNo", string.IsNullOrEmpty(contactNumber) ? (object)DBNull.Value : contactNumber);
        //            cmd.Parameters.AddWithValue("@p_FirstName", string.IsNullOrEmpty(firstName) ? (object)DBNull.Value : firstName);
        //            cmd.Parameters.AddWithValue("@p_MiddleName", string.IsNullOrEmpty(middleName) ? (object)DBNull.Value : middleName);
        //            cmd.Parameters.AddWithValue("@p_LastName", string.IsNullOrEmpty(lastName) ? (object)DBNull.Value : lastName);

        //            // Create data adapter to fill the dataset
        //            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        //            DataSet patient = new DataSet();

        //            // Fill the dataset with the result of the query
        //            da.Fill(patient);
        //            return patient;
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex; // Handle or log the exception as needed
        //        }
        //        finally
        //        {
        //            // Dispose connection object
        //            connection.Dispose();
        //        }
        //    }
        //}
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
        //public DataSet CheckPatientAvailabilityDL(int PatientID)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            MySqlCommand cmd = new MySqlCommand("Check_PatientId_Available", connection);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@p_Patientid", PatientID);
        //            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        //            DataSet patientDetails = new DataSet();
        //            da.Fill(patientDetails);
        //            return patientDetails;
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
        public DataSet GetPatientDentalHistoryByPatientIDDL(int patientID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("GetPatientDentalHistoryByPatientID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientID", patientID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    return ds;
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while fetching patient dental history details.", ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        public DataSet GetPatientInfoDL(int PatientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("GetPatientFullNameAndContact", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PatientID", PatientId);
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
