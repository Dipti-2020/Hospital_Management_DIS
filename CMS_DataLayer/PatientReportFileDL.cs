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
    public class PatientReportFileDL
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

        public DataSet GetTransactionDetails(int PatientId)
        {
            DataSet invoice = new DataSet();
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand("Generate_Consilated_TrasancationReceipt", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_patientId", PatientId);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(invoice);
                        }
                    }
                    return invoice;
                    
                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving invoice details: " + ex.Message);
                }
            }
        }

        public DataSet BindBackPatientNameDL(int PatientID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_PatientName_ConctByID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_id",PatientID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet type = new DataSet();
                    da.Fill(type);
                    return type;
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
