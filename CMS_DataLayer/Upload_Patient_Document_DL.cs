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
    public class Upload_Patient_Document_DL
    {
        //public DataSet GetPatientByContactNumber(string contactNumber)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            MySqlCommand cmd = new MySqlCommand("Get_PatientDetails_By_ContactNo", connection);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@ContactNo", contactNumber);
        //            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        //            DataSet patient = new DataSet();
        //            da.Fill(patient);
        //            return patient;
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
        public void SaveMedicalHistoryDL(Upload_Patient_Documents_Entity entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Add_Patient_Medical_Document", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@p_DoctorId", entity.DoctorId);
                        cmd.Parameters.AddWithValue("@p_PatientId", entity.PatientId);
                        cmd.Parameters.AddWithValue("@p_DocumentTypeID", entity.DocumentId);
                        cmd.Parameters.AddWithValue("@p_MedicalDocumentName", entity.MedicalDocName);
                        cmd.Parameters.AddWithValue("@p_FolderNameID", entity.FolderNameId);
                        cmd.Parameters.AddWithValue("@p_DocumentDate", entity.DocDate);
                        cmd.Parameters.AddWithValue("@p_AttachDocumentLink", entity.AttachedLink);
                        cmd.Parameters.AddWithValue("@p_CreatedBy", entity.CreatedBy);
                        cmd.Parameters.AddWithValue("@p_CreatedDate", entity.CreatedDate);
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
        public DataSet BindDocumentTypeDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Get_Document_Type_name", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        return ds;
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
        //public DataSet BindExistingFolderDL()
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            using (MySqlCommand cmd = new MySqlCommand("Get_Document_Folder_Name", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
        //                DataSet ds = new DataSet();
        //                da.Fill(ds);
        //                return ds;
        //            }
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
        public DataSet GetFoldersByPatientAndDocumentType(int patientId, int documentTypeId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Get_FolderName_By_PatientAndDocumentType", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_patientId", patientId);
                        cmd.Parameters.AddWithValue("@p_documentTypeId", documentTypeId);

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        return ds;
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
        public int InsertNewFolderDL(string newfolderName, int documentTypeId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Insert_New_FolderName_Into_FolderMaster", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_FolderName", newfolderName);
                        cmd.Parameters.AddWithValue("@p_DocumentTypeId", documentTypeId);
                        MySqlParameter outputIdParam = new MySqlParameter("@p_FolderId", MySqlDbType.Int32)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputIdParam);

                        cmd.ExecuteNonQuery();
                        return Convert.ToInt32(outputIdParam.Value);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while inserting the new folder.", ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }
        //public (bool exists, int? patientId) CheckPatientExistence(string contactNumber)
        //{
        //    int? patientId = null;
        //    int existingCount = 0;

        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            MySqlCommand cmd = new MySqlCommand("Check_ContactNo_Exist", connection);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@p_ConatctNo", contactNumber);

        //            //using (var reader = cmd.ExecuteReader())
        //            //{
        //            //    if (reader.Read())
        //            //    {
        //            //        int patientExists = reader.GetInt32(0);
        //            //        return patientExists > 0; // Return true if the count is greater than 0
        //            //    }
        //            //}
        //            using (var reader = cmd.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    existingCount = reader.GetInt32(0); // PatientExists
        //                    if (!reader.IsDBNull(1))
        //                    {
        //                        patientId = reader.GetInt32(1); // PatientIdenti
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex; // Optionally log the exception or handle it accordingly
        //        }
        //    }
        //    //return false;
        //    return (existingCount > 0, patientId);
        //}

        //public (bool exists, List<int> patientIds) CheckPatientExistence(string contactNumber)
        //{
        //    List<int> patientIds = new List<int>();
        //    int existingCount = 0;

        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            MySqlCommand cmd = new MySqlCommand("Check_ContactNo_Exist", connection);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@p_ConatctNo", contactNumber);

        //            using (var reader = cmd.ExecuteReader())
        //            {
        //                while (reader.Read()) // Read all rows
        //                {
        //                    existingCount = reader.GetInt32(0); // Get the count
        //                    if (!reader.IsDBNull(1))
        //                    {
        //                        patientIds.Add(reader.GetInt32(1)); // Add each PatientID to the list
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex; // Optionally log the exception or handle it accordingly
        //        }
        //    }

        //    return (existingCount > 0, patientIds);
        //}

        //public bool CheckPatientExistence(string contactNumber, string firstName = null, string middleName = null, string lastName = null)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            MySqlCommand cmd = new MySqlCommand("Check_ContactNo_Exist", connection);
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            cmd.Parameters.AddWithValue("@p_ContactNo", string.IsNullOrEmpty(contactNumber) ? DBNull.Value : (object)contactNumber);
        //            cmd.Parameters.AddWithValue("@p_FirstName", string.IsNullOrEmpty(firstName) ? DBNull.Value : (object)firstName);
        //            cmd.Parameters.AddWithValue("@p_MiddleName", string.IsNullOrEmpty(middleName) ? DBNull.Value : (object)middleName);
        //            cmd.Parameters.AddWithValue("@p_LastName", string.IsNullOrEmpty(lastName) ? DBNull.Value : (object)lastName);
        //            // Execute the query and process the results
        //            using (var reader = cmd.ExecuteReader())
        //            {
        //                bool patientExists = false;
        //                while (reader.Read())
        //                {
        //                    int patientId = reader.GetInt32("PatientID");
        //                    string patientFirstName = reader.GetString("FirstName");
        //                    string patientMiddleName = reader.GetString("MiddleName");
        //                    string patientLastName = reader.GetString("LastName");
        //                    string patientContactNumber = reader.GetString("ContactNumber");
        //                    patientExists = true;

        //                    Console.WriteLine($"PatientID: {patientId}, Name: {patientFirstName} {patientMiddleName} {patientLastName}, Contact: {patientContactNumber}");
        //                }
        //                return patientExists;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            // Log the exception or handle it as necessary
        //            throw new Exception("Error while checking patient existence", ex);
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

        public DataSet GetFileDetailsByFolderNameDL(int patientId, int documentTypeId, int folderNameId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Get_ReportDetails_By_FolderName", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PatientID", patientId);
                        cmd.Parameters.AddWithValue("@p_DocumentTypeID", documentTypeId);
                        cmd.Parameters.AddWithValue("@p_FolderNameID", folderNameId);
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        return ds;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while retrieving file details.", ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }

        public DataSet GetPatientNameByPatientIDDL(int patientId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("GetPatientName_By_ID", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PatientId", patientId);
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        return ds;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while retrieving Patient name.", ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }

        public int CheckFolderExistsDL(string folderName, int documentTypeId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("check_Folder_Existance", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_FolderName", folderName);
                        cmd.Parameters.AddWithValue("@p_DocumentTypeId", documentTypeId);

                        // Execute the command and read the result
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Return the FolderId if it exists
                                return reader.GetInt32(0);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error checking folder existence.", ex);
                }
                finally
                {
                    connection.Dispose();
                }
            }

            // Return 0 if no folder was found
            return 0;
        }


    }
}
