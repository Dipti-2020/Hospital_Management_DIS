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
    public partial class PatientRecord : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //if (Session["PatientID"] != null)
                //{
                //    int patientId = Convert.ToInt32(Session["PatientID"]);
                //if (Request.QueryString["PatientID"] != null)
                //{
                //    int patientId;
                //    if (int.TryParse(Request.QueryString["PatientID"], out patientId))
                //    {
                //        lblId.Text = $"S.No: {patientId}";
                //        lblHDateValue.Text = $"Date: {DateTime.Now.ToShortDateString()}";
                //        LoadPatientInformation(patientId);
                //        LoadPatientData(patientId);
                //        //LoadTreatmentDoneData(patientId);

                //    }
                //}
                //else
                //{
                //    lblPnameValue.Text = "Invalid Patient ID.";
                //}

                int patientId = GetPatientIdFromQueryString();
                if (patientId > 0)
                {
                    lblId.Text = $"S.No: {patientId}";
                    lblHDateValue.Text = $"Date: {DateTime.Now.ToShortDateString()}";
                    LoadPatientInformation(patientId);
                    LoadPatientData(patientId);

                }
                else
                {
                    lblPnameValue.Text = "Invalid Patient ID.";
                }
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
        private void LoadPatientData(int patientId)
        {
            PatientRecord_BL record_BL = new PatientRecord_BL();
            DataSet ds = record_BL.GetPatientRecordBL(patientId);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataTable patientDetailsTable = ds.Tables[0];
                if (patientDetailsTable.Rows.Count > 0)
                {
                    DataRow row = patientDetailsTable.Rows[0];
                    lblDentistBeforeValue.Text = row["VisitedDentistBefore"] != DBNull.Value ?
                        (Convert.ToBoolean(row["VisitedDentistBefore"]) ? "Yes" : "No") : "N/A";
                    lblIfYesValue.Text = row["IfYes"] != DBNull.Value ? row["IfYes"].ToString() : "N/A";
                    lblDibetesValue.Text = row["Diabetes"] != DBNull.Value ?
                        (Convert.ToBoolean(row["Diabetes"]) ? "Yes" : "No") : "N/A";
                    lblAllergiesValue.Text = row["DentalAllergies"] != DBNull.Value ?
                        (Convert.ToBoolean(row["DentalAllergies"]) ? "Yes" : "No") : "N/A";
                    lblAsthmaValue.Text = row["Asthma"] != DBNull.Value ?
                        (Convert.ToBoolean(row["Asthma"]) ? "Yes" : "No") : "N/A";
                    lblHypertensionValue.Text = row["Hypertension"] != DBNull.Value ?
                        (Convert.ToBoolean(row["Hypertension"]) ? "Yes" : "No") : "N/A";
                    lblPregnancyValue.Text = row["Pregnancy"] != DBNull.Value ?
                        (Convert.ToBoolean(row["Pregnancy"]) ? "Yes" : "No") : "N/A";
                    lblOthersValue.Text = row["Others"] != DBNull.Value ?
                        (Convert.ToBoolean(row["Others"]) ? "Yes" : "No") : "N/A";
                    lblCardiacValue.Text = row["CardiacProblem"] != DBNull.Value ?
                        (Convert.ToBoolean(row["CardiacProblem"]) ? "Yes" : "No") : "N/A";
                    lblThyroidValue.Text = row["Thyroid"] != DBNull.Value ?
                        (Convert.ToBoolean(row["Thyroid"]) ? "Yes" : "No") : "N/A";
                    lblHospitalValue.Text = row["Hospitalized"] != DBNull.Value ?
                        (Convert.ToBoolean(row["Hospitalized"]) ? "Yes" : "No") : "N/A";
                    lblYesValue.Text = row["YesDetails"] != DBNull.Value ? row["YesDetails"].ToString() : "N/A";
                    lblTraumaValue.Text = row["AbnormallyBleedingWithTrauma"] != DBNull.Value ?
                        (Convert.ToBoolean(row["AbnormallyBleedingWithTrauma"]) ? "Yes" : "No") : "N/A";
                    lblTraumaYesValue.Text = row["TraumaDetails"] != DBNull.Value ? row["TraumaDetails"].ToString() : "N/A";
                    lblMedicationValue.Text = row["OnMedication"] != DBNull.Value ?
                        (Convert.ToBoolean(row["OnMedication"]) ? "Yes" : "No") : "N/A";
                    lblMedicationYesValue.Text = row["MedicationDetails"] != DBNull.Value ? row["MedicationDetails"].ToString() : "N/A";
                    lblfollowingValue.Text = row["AdditionalInfo"] != DBNull.Value ? row["AdditionalInfo"].ToString() : "N/A";
                    //lblTreatmentValue.Text = row["TreatmentPlanName"] != DBNull.Value ? row["TreatmentPlanName"].ToString() : "N/A";
                }

                else
                {
                    //lblPnameValue.Text = "No record found.";
                    lblDibetesValue.Text = "N/A";
                    lblAllergiesValue.Text = "N/A";
                    lblAsthmaValue.Text = "N/A";
                    lblHypertensionValue.Text = "N/A";
                    lblPregnancyValue.Text = "N/A";
                    lblOthersValue.Text = "N/A";
                    lblCardiacValue.Text = "N/A";
                    lblThyroidValue.Text = "N/A";
                    lblHospitalValue.Text = "N/A";
                    lblYesValue.Text = "N/A";
                    lblTraumaValue.Text = "N/A";
                    lblTraumaYesValue.Text = "N/A";
                    lblMedicationValue.Text = "N/A";
                    lblMedicationYesValue.Text = "N/A";
                    lblfollowingValue.Text = "N/A";
                }
            }
            else
            {
                //lblPnameValue.Text = "No record found.";
                //lblAgeValue.Text = "N/A";
                //lblMaritalValue.Text = "N/A";
                //lblOccupationValue.Text = "N/A";
                //lblAddressValue.Text = "N/A";
                //lblPhoneNumberValue.Text = "N/A";
                //lblEmailValue.Text = "N/A";

                lblDentistBeforeValue.Text = "N/A";
                lblIfYesValue.Text = "N/A";

                lblDibetesValue.Text = "N/A";
                lblAllergiesValue.Text = "N/A";
                lblAsthmaValue.Text = "N/A";
                lblHypertensionValue.Text = "N/A";
                lblPregnancyValue.Text = "N/A";
                lblOthersValue.Text = "N/A";
                lblCardiacValue.Text = "N/A";
                lblThyroidValue.Text = "N/A";
                lblHospitalValue.Text = "N/A";
                lblYesValue.Text = "N/A";
                lblTraumaValue.Text = "N/A";
                lblTraumaYesValue.Text = "N/A";
                lblMedicationValue.Text = "N/A";
                lblMedicationYesValue.Text = "N/A";
                lblfollowingValue.Text = "N/A";
            }
        }
        private void LoadPatientInformation(int patientId)
        {
            PatientRecord_BL record_BL = new PatientRecord_BL();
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
        //private void LoadTreatmentDoneData(int patientId)
        //{
        //    try
        //    { 
        //    PatientRecord_BL record_BL = new PatientRecord_BL();
        //    DataSet done = record_BL.GetPatientTreatmentDoneBL(patientId);

        //    if (done != null && done.Tables.Count > 0)
        //    {
        //        DataTable dt_treatment = done.Tables[0];
        //        rptTreatmentDetails.DataSource = dt_treatment;
        //        rptTreatmentDetails.DataBind();
        //    }
        //    else
        //    {
        //        rptTreatmentDetails.DataSource = null;
        //        rptTreatmentDetails.DataBind();
        //    }
        //}
        //catch (Exception ex)
        //{
        //        ex.ToString();
        //}
    //}

        protected void btnPrintReport_Click(object sender, EventArgs e)
        {
            PrintHelper.PrintWebControl(PrintPanel);
        }

        protected void btnAppointment_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddAppointment.aspx");
        }
    }
}
