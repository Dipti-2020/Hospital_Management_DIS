using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CMS_Web
{
	public partial class CMS : System.Web.UI.MasterPage
	{
		protected void Page_Load(object sender, EventArgs e)
		{
            if (Session["username"] != null)
            {
                UserName.InnerText = "Dr." + Session["username"].ToString();
            }
            else
            {
                UserName.InnerText = "Welcome, User";
            }

            if (Session["UserImagePath"] != null)
            {
                if (!string.IsNullOrEmpty(Session["UserImagePath"].ToString()))
                {
                    UserImage.ImageUrl = Session["UserImagePath"].ToString();
                }
                else
                {
                    UserImage.ImageUrl = "~/Images/nature.jpg"; // Default image
                }
            }
            else 
            {
                UserImage.ImageUrl = "~/Images/nature.jpg"; // Default image
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }
    }
}