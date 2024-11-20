using CMS_EntityLayer;
using CMS_Repository;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataLayer
{
    public class LoginDL
    {
        /// <summary>
        /// Created by : Nilambari
        /// Created On : 23/7/24
        /// This method is used to validate login credentials
        /// </summary>
        /// <param name="logent"></param>
        /// <returns></returns>
        public DataSet getMyLogin(LoginEntity logent)
        {
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("SELECT user_email,first_name FROM login_master where user_email = @useremail and password = @password", connection);
                    cmd.Parameters.AddWithValue("@useremail", logent.UserEmail);
                    cmd.Parameters.AddWithValue("@password", logent.Password);
                    MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    sda.Fill(ds);
                    return ds;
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
        public string GetPassword(string userEmail) 
        {
            string dbpass="";
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("SELECT password FROM login_master where user_email = @useremail", connection);
                    cmd.Parameters.AddWithValue("@useremail", userEmail);
                    
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dbpass = reader.GetString(0);
                        }
                    }
                    return dbpass;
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
        public string GetUserImagePath(string userEmail)
        {
            BaseRepository baserepo = new BaseRepository();
            string path="";

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_Profile_photo_path", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@userEmail", userEmail);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            path = reader.GetString(0);
                        }
                    }
                    return path;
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

        public bool UpdatePassword(string userEmail, string newPassword)
        {
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Update_Password", connection); 
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_Email", userEmail);
                    //cmd.Parameters.AddWithValue("@p_Contact", userContact);
                    cmd.Parameters.AddWithValue("@p_NewPassword", newPassword);
                    cmd.ExecuteNonQuery();
                    return true; 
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
