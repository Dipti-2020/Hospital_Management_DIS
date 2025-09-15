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
        string email;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //string email = Session["useremail"].ToString(); 
                if (Session["Useremail"] != null)
                {
                    email = Session["Useremail"].ToString();
                }
                //show_Doctorprofile_data(email);
                //lblSelectedDate.Text = "";
                //lblSelectedDate.Text = $"Appointment Today - {DateTime.Now.ToString("MMMM d, yyyy")}";
                //BindDentistDropdown();
                //ShowGridViewDetails(DateTime.Now);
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
                    ddDoctor.DataValueField = "DoctorID";
                    ddDoctor.DataBind();
                    ddDoctor.Items.Insert(0, new ListItem("Select Doctor", ""));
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
        public void ShowGridViewDetails(DateTime Appointmentdate)
        {
            DataSet ds_grid = new DataSet();
            My_Profile_BL profile_BL=new My_Profile_BL();
            ds_grid = profile_BL.GetAppointmentsForDateBL(Appointmentdate);
            if (ds_grid.Tables.Count > 0)
            {
                ProfileGridView.DataSource = ds_grid.Tables[0]; 
                ProfileGridView.DataBind();
                ProfileGridView.UseAccessibleHeader = true;
            }
        }

        protected void ddDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(ddDoctor.SelectedValue, out int doctorID) && doctorID > 0)
            {
                //BindAppointmentsGridView(doctorID);
            }
            else
            {
                ProfileGridView.DataSource = null;
                ProfileGridView.DataBind();
            }
        }

        protected void btnAddPatient_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddPatients.aspx");
        }

        protected void btnAddAppointment_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddAppointment.aspx");
        }

       private void BindAppointmentsGridView(int doctorID)
        {
            My_Profile_BL my_Profile_BL = new My_Profile_BL();  
            try
            {
                DataSet ds = my_Profile_BL.GetAppointmentsByDoctorBL(doctorID);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    ProfileGridView.DataSource = ds.Tables[0];
                    ProfileGridView.DataBind();
                    lblMessage.Visible = false;
                }
                else
                {
                    
                    ProfileGridView.DataSource = null;
                    ProfileGridView.DataBind();

                    lblMessage.Text = "No appointments available for today.";
                    lblMessage.Visible = true;
                }
            }
            catch (Exception ex)
            {
            }
        }
        protected void btnTreatmentDetails_Click(object sender, EventArgs e)
        {
            //My_Profile_BL my_Profile_BL = new My_Profile_BL();
            //LinkButton btn = (LinkButton)sender;
            //int appointmentID = Convert.ToInt32(btn.CommandArgument);
            //var appointmentDetails = my_Profile_BL.GetAppointmentDetailsBL(appointmentID);
            //if (appointmentDetails != null && appointmentDetails.Tables.Count > 0 && appointmentDetails.Tables[0].Rows.Count > 0)
            //{
            //    DataRow row = appointmentDetails.Tables[0].Rows[0];
            //    string patientName = row["PatientName"].ToString();
            //    string doctorName = row["DoctorName"].ToString();
            //    string patientId = row["PatientId"].ToString();
            //    string doctorId = row["DoctorId"].ToString();

            //    string url = $"AddTreatmentDetails.aspx?AppointmentID={appointmentID}&PatientName={HttpUtility.UrlEncode(patientName)}&DoctorName={HttpUtility.UrlEncode(doctorName)}&PatientId={HttpUtility.UrlEncode(patientId)}&DoctorId={HttpUtility.UrlEncode(doctorId)}";
            //    Response.Redirect(url);
            //}
            //else
            //{
            //    Response.Write("<script>alert('No details found for the selected appointment.');</script>");
            //}
        }

        protected void btnPendingAppointments_Click(object sender, EventArgs e)
        {
            My_Profile_BL my_Profile = new My_Profile_BL();
            try
            {
                DataSet ds = my_Profile.GetPendingAppointmentBL();

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    ProfileGridView.DataSource = ds.Tables[0];
                    ProfileGridView.DataBind();
                    lblMessage.Visible = false;
                }
                else
                {

                    ProfileGridView.DataSource = null;
                    ProfileGridView.DataBind();

                    lblMessage.Text = "No appointments available for today.";
                    lblMessage.Visible = true;
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        protected void btnAllAppointments_Click(object sender, EventArgs e)
        {
            ShowGridViewDetails(DateTime.Now);
        }

        protected void imgCalendar_Click(object sender, ImageClickEventArgs e)
        {
            lblSelectedDate.Text = "";
            // Toggle the calendar's visibility
            Calendar1.Visible = !Calendar1.Visible;
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            // Display the selected date in the label
            lblSelectedDate.Text = "Appointment Date: " + Calendar1.SelectedDate.ToString("dd/MM/yyyy");

            // Hide the calendar after selection
            Calendar1.Visible = false;
            ShowGridViewDetails(Calendar1.SelectedDate);
        }


        //protected void AppointmentCalendar_SelectionChanged(object sender, EventArgs e)
        //{
        //    DateTime selectedDate = AppointmentCalendar.SelectedDate; 
        //    lblGridView.Text = $"Appointments for {selectedDate.ToString("MMMM d, yyyy")}"; 
        //    ShowGridViewDetails(selectedDate);
        //}
    }
}