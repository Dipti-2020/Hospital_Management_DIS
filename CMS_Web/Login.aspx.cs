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
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            LoginEntity login = new LoginEntity();
            LoginBL objLogin = new LoginBL();
            try
            {
                login.UserEmail = txtEmailID.Text;
                Session["useremail"] = txtEmailID.Text;
                string userEmail = txtEmailID.Text;

                string enteredPassword = txtPassword.Text;
                LoginBL lBL = new LoginBL();
                string dbpassword = lBL.GetPassword(userEmail);

                // Compare entered password directly with DB password
                if (enteredPassword == dbpassword)
                {
                    login.Password = dbpassword;
                    DataSet ds = objLogin.getMyLogin(login);

                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        DataTable dt = ds.Tables[0];
                        DataRow row = dt.Rows[0];

                        userEmail = row["user_email"].ToString();
                        string userName = row["first_name"].ToString();

                        Session["username"] = userName;
                        Response.Write("<script>alert('Login Successful !!');</script>");
                        //string imagePath = objLogin.GetUserImagePath(userEmail);
                        //Session["UserImagePath"] = imagePath;

                        Response.Redirect("MyProfile.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                    }
                    else
                    {
                        Response.Write("<script>alert('Invalid Credentials !!');</script>");
                    }
                }
                else
                {
                    Response.Write("<script>alert('Invalid Password !!');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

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
                string script = @"alert('Please enter a valid password.');
                            setTimeout(function() { window.location.href = '" + Request.RawUrl + "'; }, 50);";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
            }

            LoginBL loginBL = new LoginBL();
            // Store password directly (no encryption for now)
            string newPassword1 = newPassword;

            if (loginBL.UpdateUserPasswordBL(email, newPassword1))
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

        protected void btnResetLink_Click(object sender, EventArgs e)
        {
            try
            {
                string userEmail = Session["useremail"] as string;

                if (!string.IsNullOrEmpty(userEmail))
                {
                    LoginBL loginBL = new LoginBL();
                    bool isDeleted = loginBL.DeleteUserProfileBL(userEmail);

                    if (isDeleted)
                    {
                        Response.Write("<script>alert('Reset successfully.');</script>");
                    }
                    else
                    {
                        Response.Write("<script>alert('No user profile found for the provided email.');</script>");
                    }
                }
                else
                {
                    Response.Write("<script>alert('No user email found in session.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }
    }
}
