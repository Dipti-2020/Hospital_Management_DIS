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
                //lblCurrentDate.Text = DateTime.Now.ToString("MMMM d, yyyy");
                lblGridView.Text = $"Appointment Today - {DateTime.Now.ToString("MMMM d, yyyy")}";
                BindDentistDropdown();
                ShowGridViewDetails();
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
                    string firstName = row["FirstName"].ToString();
                    string lastName = row["LastName"].ToString();
                    DocName.Text = $"{firstName} {lastName}";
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
        public void BindDentistDropdown()
        {
            DataSet DentistDD = new DataSet();
            My_Profile_BL profile_BL = new My_Profile_BL();
            try
            {
                DentistDD = profile_BL.BindDentistDropdownBL();
                if (DentistDD != null && DentistDD.Tables.Count > 0 && DentistDD.Tables[0].Rows.Count > 0)
                {
                    ddDoctor.DataSource = DentistDD.Tables[0];
                    ddDoctor.DataTextField = "DoctorName";
                    ddDoctor.DataValueField = "DoctorName";
                    ddDoctor.DataBind();
                    ddDoctor.Items.Insert(0, new ListItem("Select Doctor Name", ""));
                }
                else
                {
                    ddDoctor.Items.Clear();
                    ddDoctor.Items.Insert(0, new ListItem("No Doctor found", ""));
                }

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error in Doctor name: " + ex.Message + "');</script>");
            }
            finally
            {
                DentistDD.Dispose();
            }
        }
        public void ShowGridViewDetails()
        {
            DataSet ds_grid = new DataSet();
            My_Profile_BL profile_BL=new My_Profile_BL();
            ds_grid = profile_BL.GetAppointmentsForDateBL(DateTime.Now.Date);
            if (ds_grid.Tables.Count > 0)
            {
                ProfileGridView.DataSource = ds_grid.Tables[0]; 
                ProfileGridView.DataBind();
                ProfileGridView.UseAccessibleHeader = true;
            }

        }

        protected void ddDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnAddPatient_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddPatients.aspx");
        }

        protected void btnAddAppointment_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddAppointment.aspx");
        }

        protected void btnAddPayment_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddPayment.aspx");
        }
    }
}