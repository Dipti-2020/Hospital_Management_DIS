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
    public class Add_Treatment_Details_DL
    {
        public void SaveTreatmentDetailsDL(Add_TreatmentDetails_Entity entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Add_Treatment_Details", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_AppointmentID", entity.AppointmentID);
                        cmd.Parameters.AddWithValue("@p_DoctorID", entity.DoctorID);
                        cmd.Parameters.AddWithValue("@p_PatientID", entity.PatientID);
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanID", entity.TreatmentPlanID);
                        cmd.Parameters.AddWithValue("@p_DoctorCharges", entity.DoctorCharges);
                        cmd.Parameters.AddWithValue("@p_TreatmentCharges", entity.TreatmentCost);
                        cmd.Parameters.AddWithValue("@p_Notes", entity.Notes);
                        cmd.Parameters.AddWithValue("@p_TreatmentStatusID", entity.TreatementStatusID);
                        cmd.Parameters.AddWithValue("@p_VisitDate", entity.VisitDate);
                        cmd.Parameters.AddWithValue("@p_MedicationNotes", entity.MedicationNotes);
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
        public DataSet BindTreatmentPlanDropdownDL()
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
                    DataSet Plan = new DataSet();
                    da.Fill(Plan);
                    return Plan;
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
        public DataSet BindTreatmentStatusDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Treatment_Status", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet Status = new DataSet();
                    da.Fill(Status);
                    return Status;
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
        public DataSet GetPaymentDetailsDL(int TreatmentID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_PaymentDetails_By_TreatmentID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_TreatmentId", TreatmentID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet payment = new DataSet();
                    da.Fill(payment);
                    return payment;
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
        public DataSet ViewTreatmentDetails(int treatmentDetailsID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("View_Patient_TreatmentDetails", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_treatmentDetailsid", treatmentDetailsID); 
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
        public DataSet ShowGridViewDetailsDL(int appointmentID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Show_GridView_TreatmentDetails", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_AppointmentID", appointmentID);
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
