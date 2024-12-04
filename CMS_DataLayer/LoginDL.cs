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
                    MySqlCommand cmd = new MySqlCommand("SELECT user_id, user_email, first_name FROM login_master WHERE user_email = @useremail AND password = @password", connection);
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
            string path = "";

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

        public string GetStoredIpAddress(int userId)
        {
            BaseRepository baserepo = new BaseRepository();
            string storedIp = "";
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("SELECT address FROM user_profile WHERE user_id = @userId", connection);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    storedIp = (string)cmd.ExecuteScalar();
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
            return storedIp;
        } // Method to store a new IP address for a user


        public bool StoreIpAddress(int userId, string ipAddress)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("UPDATE user_profile SET address = @ip_address WHERE user_id = @userId", connection);
                    cmd.Parameters.AddWithValue("@ip_address", ipAddress);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.ExecuteNonQuery(); return true;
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

        public bool UserProfileExists(int userId)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM user_profile WHERE user_id = @userId", connection);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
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
        public bool InsertUserProfile(int userId, string userEmail, string ipAddress)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("INSERT INTO user_profile (user_id, useremail, address) VALUES (@userId, @userEmail, @ipAddress)", connection);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@userEmail", userEmail);
                    cmd.Parameters.AddWithValue("@ipAddress", ipAddress);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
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

        public bool DeleteUserProfile(string userEmail)
        {
            BaseRepository baserepo = new BaseRepository();

            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    // Open connection
                    connection.Open();

                    // Prepare command to call stored procedure
                    MySqlCommand cmd = new MySqlCommand("DeleteAllUserProfiles", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add the parameter for user email
                    cmd.Parameters.AddWithValue("@p_Email", userEmail);

                    // Execute the command (assuming the stored procedure doesn't return anything)
                    int rowsAffected = cmd.ExecuteNonQuery();

                    // If rows affected is greater than 0, the delete operation was successful
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    // Log or handle exception as needed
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
