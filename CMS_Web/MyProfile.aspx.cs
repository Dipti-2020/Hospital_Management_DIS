using CMS_BusinessLogic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Google.Protobuf.Reflection.SourceCodeInfo.Types;

namespace CMS_Web
{
    public partial class MyProfile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string email = "dipti@gmail.com"; 
                show_Doctorprofile_data(email);
            }
        }
        public void show_Doctorprofile_data(string MailID)
        {
            DataSet ds_data = new DataSet();
            My_Profile_BL profile_BL = new My_Profile_BL();
            try
            {
                ds_data = profile_BL.show_Doctorprofile_data(MailID);
                if ((ds_data.Tables.Count > 0) && (ds_data.Tables[0].Rows.Count > 0))
                {
                    DataRow row = ds_data.Tables[0].Rows[0];
                    DocId.Text = row["DoctorID"].ToString();
                    CName.Text = row["ClinicName"].ToString();
                    emailid.Text = row["Email"].ToString();
                    BLocation.Text = row["BranchLocation"].ToString();
                    DocFName.Text = row["FirstName"].ToString();
                    DocLName.Text = row["LastName"].ToString();
                    DocLicense.Text = row["LicenseNo"].ToString();
                    DocDegree.Text = row["Degree"].ToString();
                    DocContact.Text = row["ContactNumber"].ToString();
                    
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
            finally
            {
                ds_data.Dispose();
            }
        }

    }
}