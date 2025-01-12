using CMS_EntityLayer;
using CMS_Repository;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataLayer
{
    public class Add_AppointmentDL
    {
        /// <summary>
        /// This function is used to save the patient appointment 
        /// Created By:Diptimayee
        /// Created Date:23/07/2024
        /// </summary>
        /// <param name="appointment_Entity"></param>
        public void SaveAppointmentDetailsDL(Add_Appointment_Entity appointment_Entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Add_Appointment", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@pBranchLocation", appointment_Entity.BranchLocation);
                        cmd.Parameters.AddWithValue("@pPatientID", appointment_Entity.patientID);
                        //cmd.Parameters.AddWithValue("@pGender", appointment_Entity.Gender);
                        cmd.Parameters.AddWithValue("@pContactNumber", appointment_Entity.ContactNumber);
                        cmd.Parameters.AddWithValue("@pAppointmentDate", appointment_Entity.AppointmentDate);
                        cmd.Parameters.AddWithValue("@pStartTime", appointment_Entity.StartTime);
                        cmd.Parameters.AddWithValue("@pEndTime", appointment_Entity.EndTime);
                        cmd.Parameters.AddWithValue("@pTreatmentStatus", appointment_Entity.TreatmentStatus);
                        cmd.Parameters.AddWithValue("@pTreatmentNameID", appointment_Entity.TreatmentNameID);
                        cmd.Parameters.AddWithValue("@pDoctorID", appointment_Entity.DoctorInChargeID);
                        cmd.Parameters.AddWithValue("@pCreatedBy", appointment_Entity.CreatedBy);
                        cmd.Parameters.AddWithValue("@pCreatedDate", appointment_Entity.CreatedDate);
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
        /// <summary>
        /// This function is used to delete the Appointment
        /// Created By:Diptimayee
        /// Created Date:23/07/2024
        /// </summary>
        /// <param name="Appointment_ID"></param>
        public void DeleteAppointmentDetailsDL(int Appointment_ID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Delete_Appointment", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@pAppointmentID", Appointment_ID);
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
        /// <summary>
        /// This function is used to update the appointment details
        /// Created By:Diptimayee
        /// Created Date:23/07/2024
        /// </summary>
        /// <param name="appointment_Entity"></param>
        public void UpdateAppointmentDetailsDL(Add_Appointment_Entity appointment_Entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Update_Appointment", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_AppointmentID", appointment_Entity.AppointmentID);
                        cmd.Parameters.AddWithValue("@p_PatientID", appointment_Entity.patientID);
                        cmd.Parameters.AddWithValue("@p_BranchLocation", appointment_Entity.BranchLocation);
                        cmd.Parameters.AddWithValue("@p_AppointmentDate", appointment_Entity.AppointmentDate);
                        cmd.Parameters.AddWithValue("@p_StartTime", appointment_Entity.StartTime);
                        cmd.Parameters.AddWithValue("@p_EndTime", appointment_Entity.EndTime);
                        cmd.Parameters.AddWithValue("@p_TreatmentNameID", appointment_Entity.TreatmentNameID);
                        cmd.Parameters.AddWithValue("@p_DoctorId", appointment_Entity.DoctorInChargeID);
                        cmd.Parameters.AddWithValue("@p_UpdatedDate", appointment_Entity.UpdatedDate);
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
        /// <summary>
        /// This function is used to fetch the patient details from treatment screen to payment screen
        /// Craeted By:Diptimayee
        /// </summary>
        /// <param name="contactNumber"></param>
        /// <returns></returns>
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

        /// <summary>
        /// This function is used to bind the Dentist dropdown
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindDentistDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Doctor_Details", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet dentist = new DataSet();
                    da.Fill(dentist);
                    return dentist;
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
        public DataSet BindDurationDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Time_Duration", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet dentist = new DataSet();
                    da.Fill(dentist);
                    return dentist;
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
        /// <summary>
        /// This function used to bind the branch name
        /// Craeted By:Diptimayee
        /// Created On:29/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindBranchDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Clinic_BranchLocation", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet Branch = new DataSet();
                    da.Fill(Branch);
                    return Branch;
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
        /// <summary>
        /// This function used to bind the treatmentdetails
        /// Craeted By:Diptimayee
        /// </summary>
        /// <returns></returns>
        public DataSet BindTreatmentDetailsDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Treatment_Details", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet TreatmentDetails = new DataSet();
                    da.Fill(TreatmentDetails);
                    return TreatmentDetails;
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
        public DataSet GetAppointmentDetails(int appointmentID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_TreatmentDetails_By_AppointmentID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_AppointmentId", appointmentID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet appointmentDetails = new DataSet();
                    da.Fill(appointmentDetails);
                    return appointmentDetails;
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
        public DataSet ViewAppointmentinfoDL(int AppointmentId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("View_Appointment_Info", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_appointmentID", AppointmentId);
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
        public int CheckDoctorAvailability(int doctorId, DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime, int currentappointmentId)
        {
            BaseRepository baserepo = new BaseRepository();
            int count = 0;
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("IsDoctorAvailable", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_doctorId", doctorId);
                    cmd.Parameters.AddWithValue("@p_appointmentDate", appointmentDate);
                    cmd.Parameters.AddWithValue("@p_st", startTime);
                    cmd.Parameters.AddWithValue("@p_et", endTime);
                    cmd.Parameters.AddWithValue("@p_currentAppointmentId", currentappointmentId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            count = reader.GetInt32(0);
                        }
                    }
                    //using (var reader = cmd.ExecuteReader())
                    //{
                    //    if (reader.Read())
                    //    {
                    //        string availabilityMessage = reader.GetString(0);
                    //        return availabilityMessage == "Doctor is available"; // Return true if the message indicates availability
                    //    }
                    //}
                    return count;
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
                //finally
                //{
                //    connection.Dispose();
                //}
            }
            //return false;
        }



        //public bool CheckPatientExistence(string contactNumber)
        //{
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
        //                if (reader.Read())
        //                {
        //                    int patientExists = reader.GetInt32(0);
        //                    return patientExists > 0; // Return true if the count is greater than 0
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex; // Optionally log the exception or handle it accordingly
        //        }
        //    }
        //    return false;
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
        //                    // Read the data from the result set
        //                    int patientId = reader.GetInt32("PatientID");
        //                    string patientFirstName = reader.GetString("FirstName");
        //                    string patientMiddleName = reader.GetString("MiddleName");
        //                    string patientLastName = reader.GetString("LastName");
        //                    string patientContactNumber = reader.GetString("ContactNumber");

        //                    // You can log or process the patient data here if needed
        //                    // For now, just mark that a patient exists
        //                    patientExists = true;

        //                    // Optionally, display the patient info (debugging purpose or processing)
        //                    Console.WriteLine($"PatientID: {patientId}, Name: {patientFirstName} {patientMiddleName} {patientLastName}, Contact: {patientContactNumber}");
        //                }

        //                // Return true if any patient exists, otherwise false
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

        /// <summary>
        /// This function is used to show the grid view details
        /// Created By:Diptimayee
        /// Created date:23/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet ShowGridViewDetailsDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Show_Appointment_Details", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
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
