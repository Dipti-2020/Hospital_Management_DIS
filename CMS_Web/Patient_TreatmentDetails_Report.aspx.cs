using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CMS_BusinessLogic;

namespace CMS_Web
{
    public partial class Patient_TreatmentDetails_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int patientId = GetPatientIdFromQueryString();
            if (patientId > 0)
            {
                lblId.Text = $"S.No: {patientId}";
                lblHDateValue.Text = $"Date: {DateTime.Now.ToShortDateString()}";
                LoadPatientInformation(patientId);
                LoadTreatmentDoneData(patientId); 
                LoadTreatmentPlan(patientId);
            }
            else
            {
                lblPnameValue.Text = "Invalid Patient ID.";
            }

        }
        private int GetPatientIdFromQueryString()
        {
            if (Request.QueryString["PatientID"] != null)
            {
                return Convert.ToInt32(Request.QueryString["PatientID"]);
            }
            return 0;
        }
        private void LoadPatientInformation(int patientId)
        {
            try
            {
                Patient_TreatementDetails_ReportBL details_ReportBL = new Patient_TreatementDetails_ReportBL();
                DataSet ds = details_ReportBL.GetPatientDetailsBL(patientId);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable patientInfo = ds.Tables[0];
                    if (patientInfo.Rows.Count > 0)
                    {
                        DataRow row = patientInfo.Rows[0];
                        lblPnameValue.Text = row["PatientName"] != DBNull.Value ? row["PatientName"].ToString() : "N/A";
                        string age = row["Age"] != DBNull.Value ? row["Age"].ToString() : "N/A";
                        string sex = row["Sex"] != DBNull.Value ? row["Sex"].ToString() : "N/A";
                        lblAgeValue.Text = $"{age}/{sex}";
                        lblOccupationValue.Text = row["Occupation"] != DBNull.Value ? row["Occupation"].ToString() : "N/A";
                        lblMaritalValue.Text = row["MaritalStatus"] != DBNull.Value ? row["MaritalStatus"].ToString() : "N/A";
                        lblAddressValue.Text = row["Address"] != DBNull.Value ? row["Address"].ToString() : "N/A";
                        lblPhoneNumberValue.Text = row["PhoneNumber"] != DBNull.Value ? row["PhoneNumber"].ToString() : "N/A";
                        lblEmailValue.Text = row["Email"] != DBNull.Value ? row["Email"].ToString() : "N/A";
                    }
                    else
                    {
                        lblPnameValue.Text = "No record found.";
                        lblAgeValue.Text = "N/A";
                        lblMaritalValue.Text = "N/A";
                        lblOccupationValue.Text = "N/A";
                        lblAddressValue.Text = "N/A";
                        lblPhoneNumberValue.Text = "N/A";
                        lblEmailValue.Text = "N/A";
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception by displaying an error message or logging the error
                Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
            }
        }

        private void LoadTreatmentPlan(int patientId)
        {
            try
            {
                Patient_TreatementDetails_ReportBL details_ReportBL=new Patient_TreatementDetails_ReportBL();
                DataSet plan=details_ReportBL.GetTreatmentPlanBL(patientId);
                if (plan != null && plan.Tables.Count > 0)
                {
                    DataTable dt_treatment = plan.Tables[0];
                    rptTreatmentplan.DataSource = dt_treatment;
                    rptTreatmentplan.DataBind();
                }
                else
                {
                    rptTreatmentplan.DataSource = null;
                    rptTreatmentplan.DataBind();
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
            }

        }
        private void LoadTreatmentDoneData(int patientId)
        {
            try
            {
                Patient_TreatementDetails_ReportBL details_ReportBL = new Patient_TreatementDetails_ReportBL();
                DataSet done = details_ReportBL.GetPatientTreatmentDoneBL(patientId);

                if (done != null && done.Tables.Count > 0)
                {
                    DataTable dt_treatment = done.Tables[0];
                    rptTreatmentDone.DataSource = dt_treatment;
                    rptTreatmentDone.DataBind();
                }
                else
                {
                    rptTreatmentDone.DataSource = null;
                    rptTreatmentDone.DataBind();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            if (Session["SelectedPatientID"] != null && Session["SelectedReportTypeID"] != null && Session["SearchText"] != null)
            {
                Response.Redirect("PatientReportFile.aspx");
            }
            else
            {
                Response.Write("<script>alert('Session has expired or missing. Please search again.');</script>");
            }
        }
    }
}