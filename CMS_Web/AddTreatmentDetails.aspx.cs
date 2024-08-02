using CMS_BusinessLogic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CMS_Web
{
    public partial class AddTreatmentDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string appointmentIDString = Request.QueryString["AppointmentID"];

                if (int.TryParse(appointmentIDString, out int appointmentID))
                {
                    LoadTreatmentDetails(appointmentID);
                }
                else
                {
                    lblTreatment.Text = "Invalid Appointment ID.";
                }
            }
        }
        private void LoadTreatmentDetails(int appointmentID)
        {
            Add_Treatment_Details_BL add_Treatment = new Add_Treatment_Details_BL();
            DataSet ds = add_Treatment.GetTreatmentDetailsByAppointmentID(appointmentID);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                txtAId.Text = row["AppointmentID"].ToString();
                txtPName.Text = row["PatientName"].ToString();
                txtTPlan.Text = row["TreatmentDetails"].ToString();

                txtAId.ReadOnly = true;
                txtPName.ReadOnly = true;
                txtTPlan.ReadOnly = true;
            }
            else
            {
                txtAId.Text = "";
                txtPName.Text = "";
                txtTPlan.Text = "";
            }
        }
    }
}