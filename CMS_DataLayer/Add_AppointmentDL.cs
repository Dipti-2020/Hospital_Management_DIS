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
                        cmd.Parameters.AddWithValue("@pFirstName", appointment_Entity.FirstName);
                        cmd.Parameters.AddWithValue("@pLastName", appointment_Entity.LastName);
                        cmd.Parameters.AddWithValue("@pGender", appointment_Entity.Gender);
                        cmd.Parameters.AddWithValue("@pContactNumber", appointment_Entity.ContactNumber);
                        cmd.Parameters.AddWithValue("@pAppointmentDate", appointment_Entity.AppointmentDate);
                        cmd.Parameters.AddWithValue("@pStartTime", appointment_Entity.StartTime);
                        cmd.Parameters.AddWithValue("@pEndTime", appointment_Entity.EndTime);
                        cmd.Parameters.AddWithValue("@pNotes", appointment_Entity.Notes);
                        cmd.Parameters.AddWithValue("@pDentistId", appointment_Entity.DentistInChargeID);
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
                        cmd.Parameters.AddWithValue("@pAppointmentID", appointment_Entity.AppointmentID);
                        cmd.Parameters.AddWithValue("@pFirstName", appointment_Entity.FirstName);
                        cmd.Parameters.AddWithValue("@pLastName", appointment_Entity.LastName);
                        cmd.Parameters.AddWithValue("@pContactNumber", appointment_Entity.ContactNumber);
                        cmd.Parameters.AddWithValue("@pAppointmentDate", appointment_Entity.AppointmentDate);
                        cmd.Parameters.AddWithValue("@pDentistId", appointment_Entity.DentistInChargeID);
                        cmd.Parameters.AddWithValue("@pUpdatedDate", appointment_Entity.UpdatedDate);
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
                    MySqlCommand cmd = new MySqlCommand("GetDentistDetails", connection);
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
