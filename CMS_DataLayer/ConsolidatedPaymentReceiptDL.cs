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
    public class ConsolidatedPaymentReceiptDL
    {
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
                    if (invoice.Tables.Count > 0 && invoice.Tables[0].Rows.Count > 0)
                    {
                        return invoice;
                    }
                    else
                    {
                        throw new Exception("No transaction data found.");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving invoice details: " + ex.Message);
                }
            }
        }

        public DataSet GetPatientDetailsDL(int PatientId)
        {
            DataSet invoiceDataSet = new DataSet();
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand("Generate_Consoliated_PatientDetails", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PatientID", PatientId);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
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
        public DataSet GetTreatmentDetails(int PatientId)
        {
            DataSet treatmentDetailsDataSet = new DataSet();
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand("Generate_Consoliated_TreatmentDetails", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PatientID", PatientId); 

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(treatmentDetailsDataSet);
                        }
                    }

                    if (treatmentDetailsDataSet.Tables.Count > 0 && treatmentDetailsDataSet.Tables[0].Rows.Count > 0)
                    {
                        return treatmentDetailsDataSet;
                    }
                    else
                    {
                        throw new Exception("No treatment details found for the specified patient.");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving treatment details: " + ex.Message);
                }
            }
        }
    }
}
