using CMS_Repository;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace CMS_DataLayer
{
    public class Payment_Receipt_DL
    {
        public DataSet GetPatientDetailsDL(int paymentId)
        {
            DataSet invoiceDataSet = new DataSet();
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand("Generate_Receipt_PatientDetails", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PaymentID", paymentId);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            // Fill the DataSet with the result sets from the stored procedure
                            adapter.Fill(invoiceDataSet);
                        }
                    }
                    
                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving invoice details: " + ex.Message);
                }
            }

            return invoiceDataSet;
        }

        public DataSet GetTreatmentDetailsDL(int paymentId)
        {
            DataSet invoiceDataSet = new DataSet();
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand("Generate_Receipt_TreatmentDetails", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PaymentID", paymentId);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            // Fill the DataSet with the result sets from the stored procedure
                            adapter.Fill(invoiceDataSet);
                        }
                    }

                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving invoice details: " + ex.Message);
                }
            }

            return invoiceDataSet;
        }

        public DataSet GetInvoiceSecondDetails(int paymentId)
        {
            DataSet invoiceDataSetSecond = new DataSet();
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand("Generate_Transaction_Receipt", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_paymentId", paymentId);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            // Fill the DataSet with the result sets from the stored procedure
                            adapter.Fill(invoiceDataSetSecond);
                        }
                    }

                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving invoice details: " + ex.Message);
                }
            }

            return invoiceDataSetSecond;
        }
        public DataSet GetInvoiceLastDetails(int paymentId)
        {
            DataSet invoiceDataSetSecond = new DataSet();
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand("Generate_ReceiptPayment_Details", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PaymentID", paymentId);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(invoiceDataSetSecond);
                        }
                    }

                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving invoice details: " + ex.Message);
                }
            }

            return invoiceDataSetSecond;
        }

    }
}
