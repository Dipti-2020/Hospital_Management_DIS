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
        public DataSet GetInvoiceDetails(int invoiceId)
        {
            DataSet invoiceDataSet = new DataSet();
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand("Get_Invoice_Details", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_PaymentID", invoiceId);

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
    
}
}
