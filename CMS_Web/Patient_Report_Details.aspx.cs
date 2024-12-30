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
    public partial class Patient_Report_Details : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int patientId = GetPatientIdFromQueryString();
            if (patientId > 0)
            {
                lblId.Text = $"S.No: {patientId}";
                lblHDateValue.Text = $"Date: {DateTime.Now.ToShortDateString()}";
                LoadPatientInformation(patientId);
                //LoadTreatmentDoneData(patientId);
                LoadPatientExaminationDetails(patientId);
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
            Patient_Report_DetailsBL record_BL = new Patient_Report_DetailsBL();
            DataSet ds = record_BL.GetPatientDetailsBL(patientId);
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

        private void LoadPatientExaminationDetails(int patientId)
        {
            try
            {
                Patient_Report_DetailsBL record_BL = new Patient_Report_DetailsBL();
                DataSet dsTreatmentDetails = record_BL.GetPatientExaminationDetailsBL(patientId);

                if (dsTreatmentDetails != null && dsTreatmentDetails.Tables.Count > 0 && dsTreatmentDetails.Tables[0].Rows.Count > 0)
                {
                    DataTable dtTreatmentDetails = dsTreatmentDetails.Tables[0];
                    DataRow row = dtTreatmentDetails.Rows[0];

                    // Bind values to the respective labels from the DataRow
                    lblChiefComplaint.Text = row["ChiefComplaint"]?.ToString() ?? "N/A";
                    lblOnexamination.Text=row["OnExamination"]?.ToString() ?? "N/A";
                    lblSoftTissueExamination.Text = row["SoftTissueExamination"]?.ToString() ?? "N/A";
                    lblHardTissueExamination.Text = row["HardTissueExamination"]?.ToString() ?? "N/A";
                    lblCaries.Text = row["Caries"]?.ToString() ?? "N/A";
                    lblCervicalAbrasions.Text = row["CervicalAbrasions"]?.ToString() ?? "N/A";
                    lblAttrition.Text = row["Attrition"]?.ToString() ?? "N/A";
                    lblTMJ.Text = row["TMJ"]?.ToString() ?? "N/A";
                    lblMusclesOfMastication.Text = row["MusclesOfMastication"]?.ToString() ?? "N/A";
                    lblMouthOpening.Text = row["MouthOpening"]?.ToString() ?? "N/A";
                    lblDiagnosis.Text = row["Diagnosis"]?.ToString() ?? "N/A";
                }
                else
                {
                    // If no records found, display appropriate message
                        lblChiefComplaint.Text = lblSoftTissueExamination.Text = lblHardTissueExamination.Text =
                        lblCaries.Text = lblCervicalAbrasions.Text = lblAttrition.Text =
                        lblTMJ.Text = lblMusclesOfMastication.Text = lblMouthOpening.Text = lblDiagnosis.Text = "No data available.";
                }
            }
            catch (Exception ex)
            {
                // Handle exception (e.g., log it)
                lblChiefComplaint.Text = "Error loading treatment details.";
                // Log the exception (for example, to a file or logging service)
                // Log.Error(ex);
            }
        }
    //private void LoadTreatmentDoneData(int patientId)
    //    {
    //        try
    //        {
    //            Patient_Report_DetailsBL record_BL = new Patient_Report_DetailsBL();
    //            DataSet done = record_BL.GetPatientTreatmentDoneBL(patientId);

    //            if (done != null && done.Tables.Count > 0)
    //            {
    //                DataTable dt_treatment = done.Tables[0];
    //                rptTreatmentDetails.DataSource = dt_treatment;
    //                rptTreatmentDetails.DataBind();
    //            }
    //            else
    //            {
    //                rptTreatmentDetails.DataSource = null;
    //                rptTreatmentDetails.DataBind();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            ex.ToString();
    //        }
    //    }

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