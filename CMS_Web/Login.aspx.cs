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
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            LoginEntity login = new LoginEntity();
            LoginBL objLogin = new LoginBL();
            try
            {
                login.UserEmail = txtEmailID.Text;
                Session["useremail"] = txtEmailID.Text;
                login.Password = txtPassword.Text;
                string userEmail=txtEmailID.Text;

                DataSet ds = objLogin.getMyLogin(login);
                
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        // Access the first DataTable
                        DataTable dt = ds.Tables[0];

                        // Access the first DataRow
                        DataRow row = dt.Rows[0];
                       
                        userEmail = row["user_email"].ToString();
                        string userName = row["first_name"].ToString();
                        Session["username"]=userName;
                        Response.Write("<script>alert('Login Successfull !!');</script>");
                        LoginBL objLoginBL = new LoginBL();
                        string imagePath = objLoginBL.GetUserImagePath(userEmail);
                        Session["UserImagePath"] = imagePath;
                        Response.Redirect("MyProfile.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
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
    }
}