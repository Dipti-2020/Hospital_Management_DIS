using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CMS_EntityLayer;
using CMS_BusinessLogic;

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

                DataSet ds = objLogin.getMyLogin(login);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    Response.Write("<script>alert('Invalid Credentials !!');</script>");
                }
                else
                {
                    Response.Write("<script>alert('Login Successfull !!');</script>");
                    //Response.Redirect("AddClinic.aspx");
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