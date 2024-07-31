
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
    }
}
