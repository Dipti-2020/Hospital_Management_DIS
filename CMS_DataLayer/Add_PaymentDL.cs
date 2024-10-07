using CMS_EntityLayer;
using CMS_Repository;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataLayer
{
    public class Add_PaymentDL
    {
        /// <summary>
        /// This function is used to save the patient payment appointment 
        /// Created By:Diptimayee
        /// Created Date:06/08/2024
        /// </summary>
        /// <param name="entity"></param>
        public void SavePaymentDetailsDL(Add_Payment_Entity entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    //entity.BalanceAmountToPay = entity.TotalAmountToPay - (entity.AmountPaid ?? 0);
                    using (MySqlCommand cmd = new MySqlCommand("Add_Payment", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_TreatmentDetailsID", entity.TreatmentDetailslID);
                        cmd.Parameters.AddWithValue("@p_AppointmentId", entity.AppointmentID);
                        cmd.Parameters.AddWithValue("@p_PatientId", entity.PatientID);
                        cmd.Parameters.AddWithValue("@p_DoctorId", entity.DoctorID);
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanID", entity.TreatmentPlanID);
                        cmd.Parameters.AddWithValue("@p_TotalAmountToPay", entity.TotalAmountToPay);
                        cmd.Parameters.AddWithValue("@p_AmountPaid", entity.AmountPaid); 
                        cmd.Parameters.AddWithValue("@p_BalanceAmount", entity.BalanceAmountToPay);
                        cmd.Parameters.AddWithValue("@p_PaymentType", entity.PaymentType);
                        //cmd.Parameters.AddWithValue("@p_TaxPercent", entity.TaxParcent);
                        //cmd.Parameters.AddWithValue("@p_TaxAmt", entity.TaxAmount);
                        cmd.Parameters.AddWithValue("@p_InstallmentPlanID", entity.InstallmentPlanID);
                        cmd.Parameters.AddWithValue("@p_PaymentMethodID", entity.PaymentMethodID);
                        cmd.Parameters.AddWithValue("@p_TransactionNumber", entity.TransactionNumber);
                        cmd.Parameters.AddWithValue("@p_Remarks", entity.Remark);
                        cmd.Parameters.AddWithValue("@p_PaymentDate", entity.PaymentDate);
                        cmd.Parameters.AddWithValue("@p_CreatedBy", entity.CreatedBy);
                        cmd.Parameters.AddWithValue("@p_CreatedDate", entity.CreatedOn);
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
        public void UpdatePaymentDetailsDL(Add_Payment_Entity entity)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Update_Patient_Payment_Details", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_PaymentID", entity.PaymentID);
                        cmd.Parameters.AddWithValue("p_PaymentType", entity.PaymentType);
                        cmd.Parameters.AddWithValue("p_PaymentMethodID", entity.PaymentMethodID);
                        cmd.Parameters.AddWithValue("p_TransactionNumber", entity.TransactionNumber);
                        cmd.Parameters.AddWithValue("p_Amountpaid", entity.AmountPaid); 
                        cmd.Parameters.AddWithValue("p_balanceAmount", entity.BalanceAmountToPay);
                        //cmd.Parameters.AddWithValue("p_TaxPercentage", entity.TaxParcent);
                        //cmd.Parameters.AddWithValue("p_TaxAmount", entity.TaxAmount);
                        cmd.Parameters.AddWithValue("p_PaymentDate", entity.PaymentDate);
                        cmd.Parameters.AddWithValue("p_Remarks", entity.Remark);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw; 
                }
                finally
                {
                    connection.Close(); 
                }
            }
        }
            public DataSet ViewPaymentDetailsDL(int PaymentID)
            {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("View_Patient_PaymentDetails", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_paymentId", PaymentID);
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
        /// <summary>
        /// This function is used to bind the Payment Method dropdown
        /// Created By:Diptimayee
        /// Created On:06/08/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindPaymentMethodDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Payment_Methods", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet Method = new DataSet();
                    da.Fill(Method);
                    return Method;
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
        /// This function is used to bind the Installment Plan dropdown
        /// Created By:Diptimayee
        /// Created On:06/08/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindInstallmentPlanDropdownDL()
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Installment_Plan", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet Installment = new DataSet();
                    da.Fill(Installment);
                    return Installment;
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
        public DataSet GetGenerateReceiptDL(int PaymentID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Generate_Receipt", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_PaymentID", PaymentID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet receipt = new DataSet();
                    da.Fill(receipt);
                    return receipt;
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
        public DataSet GetCalculateTotalAmountDL(int treatmentDetailsID, int patientID, int treatmentPlanID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_TotalAmountTo_Pay", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_treatmentDetailsID", treatmentDetailsID);
                    cmd.Parameters.AddWithValue("p_PatientID", patientID);
                    cmd.Parameters.AddWithValue("p_TreatmentPlanID", treatmentPlanID);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet receipt = new DataSet();
                    da.Fill(receipt);
                    return receipt;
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
        public DataSet GetAppointmentDate(int appointmentID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_AppointmentDate", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_AppontmentId", appointmentID);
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
        //public decimal CalculateTotalAmountDL(decimal Charges, int treatmentDetailsID)
        //{
        //    BaseRepository baserepo = new BaseRepository();
        //    decimal T_Amt = 0;
        //    using (var connection = baserepo.GetDBConnection())
        //    {
        //        try
        //        {
        //            connection.Open();
        //            MySqlCommand cmd = new MySqlCommand("calculate_total_with_previous_balance", connection);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("T_Charges", Charges);
        //            cmd.Parameters.AddWithValue("p_TreatmentID", treatmentDetailsID);
        //            using (MySqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    T_Amt = reader.GetInt32(0);
        //                }
        //            }
        //            return T_Amt;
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
        public decimal GetTotalPaymentAmountDL(int patientId, int Treatmentid, int TreatmentPlanId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Get_TotalPayment_Amount", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PatientID", patientId);
                        cmd.Parameters.AddWithValue("@p_TreatmentDetailsID", Treatmentid);
                        cmd.Parameters.AddWithValue("@p_TreatmentPlanID", TreatmentPlanId);
                        var result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            return Convert.ToDecimal(result);
                        }
                        else
                        {
                            return 0.00m;
                        }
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
        public void DeletePaymentDetailsDL(int PaymentId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand("Delete_Payment_Details", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_paymentId", PaymentId);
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
        /// This function is used to show the grid view details
        /// Created By:Diptimayee
        /// Created date:06/08/2024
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
                    MySqlCommand cmd = new MySqlCommand("Show_Payment_Details", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("p_TreatmentDetailsId", TreatmentdetailsId);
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
