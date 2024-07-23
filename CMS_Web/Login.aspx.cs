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

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtEmailID.Text = string.Empty;
            txtPassword.Text = string.Empty;
        }
    }
}