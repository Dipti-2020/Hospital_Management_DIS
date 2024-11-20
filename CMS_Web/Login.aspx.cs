using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CMS_EntityLayer;
using CMS_BusinessLogic;
using System.Data.SqlClient;
using System.Net.Sockets;
using System.Net;

namespace CMS_Web
{
    /// <summary>
    /// This class is to check login credentials
    /// Created by : Nilambari
    /// Created On : 23/7/24
    /// </summary>
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


        }
        /// <summary>
        /// Created by : Nilambari
        /// Created On : 23/7/24
        /// This method checks login credentials
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void btnLogin_Click(object sender, EventArgs e)
        //{
        //    LoginEntity login = new LoginEntity();
        //    LoginBL objLogin = new LoginBL();
        //    try
        //    {
        //        login.UserEmail = txtEmailID.Text;
        //        Session["useremail"] = txtEmailID.Text;
        //        login.Password = txtPassword.Text;
        //        string userEmail=txtEmailID.Text;

        //        DataSet ds = objLogin.getMyLogin(login);

        //            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        //            {
        //                // Access the first DataTable
        //                DataTable dt = ds.Tables[0];

        //                // Access the first DataRow
        //                DataRow row = dt.Rows[0];

        //                userEmail = row["user_email"].ToString();
        //                string userName = row["first_name"].ToString();

        //            int userId = Convert.ToInt32(row["user_id"]);
        //            string userIp = GetIpAddress();
        //            string storedIp = objLogin.GetStoredIpAddress(userId);
        //            if (string.IsNullOrEmpty(storedIp))
        //            {
        //                objLogin.StoreIpAddress(userId, userIp);
        //                storedIp = userIp;
        //            }
        //                if (storedIp == userIp) 
        //            {

        //                Session["username"]=userName;
        //                Response.Write("<script>alert('Login Successfull !!');</script>");
        //                LoginBL objLoginBL = new LoginBL();
        //                string imagePath = objLoginBL.GetUserImagePath(userEmail);
        //                Session["UserImagePath"] = imagePath;
        //                Response.Redirect("MyProfile.aspx", false);
        //                Context.ApplicationInstance.CompleteRequest();

        //            }
        //            else 
        //            {
        //                Response.Write("<script>alert('IP Address mismatch. Access Denied.');</script>"); 
        //            }
        //            }
        //            else
        //            {
        //                Response.Write("<script>alert('Invalid Credentials !!');</script>");
        //            }
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Write("<script>alert('" + ex.Message + "');</script>");
        //    }
        //}
        //private string GetIpAddress()
        //{ 
        //    string ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; 
        //    if (string.IsNullOrEmpty(ip)) 
        //    { 
        //        ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
        //    } 
        //    return ip; 
        //}

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            LoginEntity login = new LoginEntity();
            LoginBL objLogin = new LoginBL();
            try
            {
                login.UserEmail = txtEmailID.Text;
                Session["useremail"] = txtEmailID.Text;
                login.Password = txtPassword.Text;
                string userEmail = txtEmailID.Text;

                DataSet ds = objLogin.getMyLogin(login);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];
                    DataRow row = dt.Rows[0];

                    userEmail = row["user_email"].ToString();
                    string userName = row["first_name"].ToString();
                    int userId = Convert.ToInt32(row["user_id"]);

                    string userIp = GetIpAddress();
                    string storedIp = objLogin.GetStoredIpAddress(userId);

                    if (string.IsNullOrEmpty(storedIp))
                    {
                        if (!objLogin.UserProfileExists(userId))
                        {
                            objLogin.InsertUserProfile(userId, userEmail, userIp);
                            storedIp = userIp; 
                        }
                    }

                    if (storedIp == userIp)
                    {
                        Session["username"] = userName;
                        Response.Write("<script>alert('Login Successful !!');</script>");
                        string imagePath = objLogin.GetUserImagePath(userEmail);
                        Session["UserImagePath"] = imagePath;
                        Response.Redirect("MyProfile.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                    }
                    else
                    {
                        Response.Write("<script>alert('IP Address mismatch. Please connect to the technical team.');</script>");
                    }
                }
                else
                {
                    Response.Write("<script>alert('Invalid Credentials !!');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }
        /// <summary>
        /// This method to fetch the IP address of the local system
        /// </summary>
        /// <returns></returns>
        private string GetIpAddress()
        {
            string localIp = string.Empty; 
            try 
            { 
                var host = Dns.GetHostEntry(Dns.GetHostName()); 
                foreach (var ip in host.AddressList) 
                { 
                    if (ip.AddressFamily == AddressFamily.InterNetwork) 
                    { 
                        localIp = ip.ToString(); 
                        break;
                    } 
                } 
            }
            catch (Exception ex)
            { // Handle exceptions appropriately
              Console.WriteLine("An error occurred while fetching the IP address: " + ex.Message); 
            } 
            return localIp;
        }

        /// <summary>
        /// Created by : Nilambari
        /// Created On : 23/7/24
        /// This method resets all controls
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtEmailID.Text = string.Empty;
            txtPassword.Text = string.Empty;
        }

        protected void btnSave_Click1(object sender, EventArgs e)
        {
            string email = txtForgotEmail.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            if (string.IsNullOrEmpty(newPassword))
            {
                //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter a valid password.');", true);
                string script = @"alert('Please enter a valid password.');
                            setTimeout(function() { window.location.href = '" + Request.RawUrl + "'; }, 50);";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
            }
            LoginBL loginBL = new LoginBL();

            if (loginBL.UpdateUserPasswordBL(email, newPassword))
            {
                
                string script = @"alert('Password updated successfully.'); 
                      setTimeout(function() { window.location.href = '" + Request.RawUrl + "'; }, 500);"; 
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error updating password. Please check your email and contact number.');", true);
            }
        }

    }
}
    
