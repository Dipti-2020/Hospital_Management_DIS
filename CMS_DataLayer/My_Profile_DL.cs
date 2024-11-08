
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
    public class My_Profile_DL
    {
        public DataSet show_Doctorprofile_data(string MailID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    string query = "select * from doctor_master where Email=@MailID;";
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@MailID", MailID);
                    MySqlDataAdapter da1 = new MySqlDataAdapter(cmd);
                    DataSet ds_data = new DataSet();
                    da1.Fill(ds_data);
                    return ds_data;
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
        public DataSet GetAppointmentsForDateDL(DateTime AppointmentDate)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_AppointmentDetails_By_Date", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_appointmentDate", AppointmentDate);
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
        public DataSet GetAppointmentsByDoctorDL(int doctorID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_AppointmentDetails_By_Doctor", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_DoctorId", doctorID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet doctor = new DataSet();
                    da.Fill(doctor);
                    return doctor;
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
        public DataSet GetPendingAppointmentDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Pending_Appointments", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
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
    }
}
