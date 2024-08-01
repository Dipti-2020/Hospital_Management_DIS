using CMS_BusinessLogic;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CMS_Web
{
    public partial class My_DashBoard : System.Web.UI.Page
    {
        string MailID;
        private readonly My_DashBoard_BL _myDashBoardBL;

       protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Useremail"] != null)
                {
                    MailID = Session["Useremail"].ToString();
                }
            }
            //DisplayDoctorName(MailID);
        }
        public void DisplayDoctorName(string email)
        {
          try
            {
                string doctorName = _myDashBoardBL.GetDoctorNameByEmailBL(email);
                if (!string.IsNullOrEmpty(doctorName))
                {
                    lblDoctorName.Text = doctorName; 
                }
                else
                {
                    lblDoctorName.Text = "Doctor not found";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); // Replace with proper logging
                lblDoctorName.Text = "An error occurred while retrieving the doctor's name.";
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

        protected void btnAddPayment_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddPayment.aspx");
        }
    }
}