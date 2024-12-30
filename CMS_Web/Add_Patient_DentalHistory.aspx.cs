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
    public partial class Add_Patient_DentalHistory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
             if (!IsPostBack)
             {
                string patientName = Request.QueryString["PatientName"];
                string patientContactNo = Request.QueryString["PatientContactNo"];
                string patientId = Request.QueryString["PatientID"];
                if (!string.IsNullOrEmpty(patientContactNo))
                {
                    txtSearch.Text = HttpUtility.UrlDecode(patientContactNo); 
                    txtSearch.ReadOnly = true; 
                } 
                if (!string.IsNullOrEmpty(patientName)) 
                {
                    ListItem patientItem = new ListItem(HttpUtility.UrlDecode(patientName), patientId); 
                    ddPName.Items.Add(patientItem); 
                    ddPName.SelectedValue = patientId; 
                    ddPName.Enabled = false; 
                } 
                if (int.TryParse(patientId, out int pId)) 
                { 
                    ViewState["PatientID"] = pId;
                    lblPatientId.Text = pId.ToString();
                    CheckAndFillDentalHistoryDetails(pId);
                } 
                else 
                { 
                    ViewState["PatientID"] = null; 
                }
                                                                                                                                                                                                 //string patientIdQueryString = Request.QueryString["PatientID"];
                                                                                                                                                                                                 //if (!string.IsNullOrEmpty(patientIdQueryString) && int.TryParse(patientIdQueryString, out int patientId))
                                                                                                                                                                                                 //{
                                                                                                                                                                                                 //    Add_Patient_DentalHistory_BL add_Patient = new Add_Patient_DentalHistory_BL();

                //    DataSet patientData = add_Patient.GetPatientNameBL(patientId);
                //    if (patientData.Tables.Count > 0 && patientData.Tables[0].Rows.Count > 0)
                //    {
                //        DataRow row = patientData.Tables[0].Rows[0];
                //        string patientName = row["PatientName"].ToString();
                //        lblPatientInfoValue.Text = $"{patientId} - {patientName}";
                //    }
                //    else
                //    {
                //        lblPatientInfoValue.Text = $"Patient not found";
                //    }
                //    DataSet dataSet = add_Patient.CheckPatientAvailabilityBL(patientId);
                //    if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                //    {
                //        ViewMedicalHistoryInfo(patientId); // Populate fields with existing data
                //        SetFieldsReadOnly();
                //        btnSubmit.Enabled = false; // Disable Save button
                //        btnEdit.Enabled = true;    // Enable Edit button
                //        btnCancel.Enabled = false;
                //    }
                //    else
                //    {
                //        btnSubmit.Text = "Save";
                //        btnSubmit.Enabled = true;   // Enable Save button
                //        btnEdit.Enabled = false;    // Disable Edit button
                //        btnCancel.Enabled = true;
                //    }
                //}
                //else
                //{

                //    lblPatientInfoValue.Text = "No patient ID provided.";
                //}
            }
        }

        private void CheckAndFillDentalHistoryDetails(int patientId)
        {
            try
            {
                Add_Patient_DentalHistory_BL add_Patient = new Add_Patient_DentalHistory_BL(); 
                DataSet ds = add_Patient.GetPatientDentalHistoryDetailsByPatientIDBL(patientId); 
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                { 
                    DataRow row = ds.Tables[0].Rows[0]; 
                    rbtnVisitYes.Checked = Convert.ToBoolean(row["VisitedDentistBefore"]);
                    txtYes.Text = row["DentistVisitDetails"].ToString();
                    chkDiabetes.Checked = Convert.ToBoolean(row["Diabetes"]); 
                    chkAlleries.Checked = Convert.ToBoolean(row["Allergies"]); 
                    chkAsthma.Checked = Convert.ToBoolean(row["Asthma"]); 
                    chkHypertension.Checked = Convert.ToBoolean(row["Hypertension"]); 
                    chkPregnancy.Checked = Convert.ToBoolean(row["Pregnancy"]);
                    chkOthers.Checked = Convert.ToBoolean(row["Others"]); 
                    chkCardiac.Checked = Convert.ToBoolean(row["CardiacProblem"]); 
                    chkThyroid.Checked = Convert.ToBoolean(row["Thyroid"]); 
                    rbtnYes.Checked = Convert.ToBoolean(row["Hospitalized"]); 
                    txtIfYes.Text = row["HospitalizationDetails"].ToString(); 
                    rbtnAbnormalYes.Checked = Convert.ToBoolean(row["AbnormalBleeding"]);
                    txtIfYesAbnormal.Text = row["AbnormalBleedingDetails"].ToString();
                    rbtnMedicationYes.Checked = Convert.ToBoolean(row["OnMedication"]); 
                    txtIfYesMedication.Text = row["MedicationDetails"].ToString(); 
                    txtFollowing.Text = row["AdditionalDetails"].ToString(); 
                    SetFieldsReadOnly();
                    btnSubmit.Enabled = false; 
                    btnEdit.Enabled = true; 
                } 
                else 
                { 
                    ClearFormFields(); 
                    //MakeFieldsEditable();
                    btnSubmit.Enabled = true; 
                    btnEdit.Enabled = false; 
                } 
            }
            catch (Exception ex) 
            { 
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true); 
            } 
        }
        public void BindPatientDetailsDropdown(string contactNo, string firstName, string middleName, string lastName)
        {
            DataSet ds_Details = new DataSet();
            Add_Patient_DentalHistory_BL fileBL = new Add_Patient_DentalHistory_BL();
            try
            {
                ds_Details = fileBL.BindPatientDetailsBL(contactNo, firstName, middleName, lastName);

                ddPName.DataSource = ds_Details;
                ddPName.DataTextField = "FullNameContact";
                ddPName.DataValueField = "PatientID";
                ddPName.DataBind();
                ddPName.Items.Insert(0, new ListItem("Select Patient Name", ""));
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
            }
            finally
            {
                ds_Details.Dispose();
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add_Patient_DentalHistory_BL add_Patient=new Add_Patient_DentalHistory_BL();
            Add_Patient_dentalHistory_Entity add_Patient_Dental=new Add_Patient_dentalHistory_Entity();
            try 
            {
                if (lblPatientId.Text == null)
                {
                    Response.Write("<script>alert('Patient ID not found. Please search for a patient first.');</script>");
                    return;
                }
                //string patientIdQueryString = Request.QueryString["PatientID"];
                //if (!string.IsNullOrEmpty(patientIdQueryString) && int.TryParse(patientIdQueryString, out int patientId))
                //{
                //    add_Patient_Dental.PatientID = patientId;
                //}
                //else
                //{
                //    throw new ApplicationException("Patient ID is missing or invalid.");
                //}
                add_Patient_Dental.PatientID= Convert.ToInt32(ddPName.SelectedValue);
                add_Patient_Dental.VisitedDentistBefore = rbtnVisitYes.Checked;
                add_Patient_Dental.DentistVisitDetails = txtYes.Text;
                add_Patient_Dental.Diabetes = chkDiabetes.Checked;
                add_Patient_Dental.Allergies = chkAlleries.Checked;
                add_Patient_Dental.Asthma = chkAsthma.Checked;
                add_Patient_Dental.Hypertension = chkHypertension.Checked;
                add_Patient_Dental.Pregnancy = chkPregnancy.Checked;
                add_Patient_Dental.Others = chkOthers.Checked;
                add_Patient_Dental.CardiacProblem = chkCardiac.Checked;
                add_Patient_Dental.Thyroid = chkThyroid.Checked;
                add_Patient_Dental.Hospitalized = rbtnYes.Checked;
                add_Patient_Dental.HospitalizationDetails = txtIfYes.Text;
                add_Patient_Dental.AbnormalBleeding = rbtnAbnormalYes.Checked;
                add_Patient_Dental.AbnormalBleedingDetails = txtIfYesAbnormal.Text;
                add_Patient_Dental.OnMedication = rbtnMedicationYes.Checked;
                add_Patient_Dental.MedicationDetails = txtIfYesMedication.Text;
                add_Patient_Dental.AdditionalDetails = txtFollowing.Text;
                
               
                if (btnSubmit.Text == "Save")
                {
                    add_Patient_Dental.CreatedAt = DateTime.Now;
                    add_Patient.SavePatientDentalHistoryBL(add_Patient_Dental);
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Dental history saved successfully.');", true);
                    //ClearFormFields();
                    SetFieldsReadOnly();
                    btnSubmit.Text = "Save";
                    btnSubmit.Enabled = false; // Disable Save button
                    btnEdit.Enabled = true;
                }
                else if(btnSubmit.Text == "Update")
                {
                    add_Patient_Dental.HistoryID= Convert.ToInt32(ViewState["ID"]);
                    add_Patient_Dental.UpdatedAt = DateTime.Now;
                    add_Patient.UpdatePatientDentalHistoryBL(add_Patient_Dental);
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Dental history updated successfully!');", true);
                    //ClearFormFields();
                    SetFieldsReadOnly();
                    btnSubmit.Text = "Save";
                    btnSubmit.Enabled = false; // Enable Save button
                    btnEdit.Enabled = false;
                }



            }
            catch (ApplicationException ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
            }
        }
        private void SetFieldsReadOnly()
        {
            // Set all relevant fields to read-only
            txtYes.ReadOnly = true;
            txtIfYes.ReadOnly = true;
            txtIfYesAbnormal.ReadOnly = true;
            txtIfYesMedication.ReadOnly = true;
            txtFollowing.ReadOnly = true;

            // Set checkboxes and radio buttons to disabled
            rbtnVisitYes.Enabled = false;
            rbtnVisitNo.Enabled = false;
            chkDiabetes.Enabled = false;
            chkAlleries.Enabled = false;
            chkAsthma.Enabled = false;
            chkHypertension.Enabled = false;
            chkPregnancy.Enabled = false;
            chkOthers.Enabled = false;
            chkCardiac.Enabled = false;
            chkThyroid.Enabled = false;
            rbtnYes.Enabled = false;
            rbtnNo.Enabled = false;
            rbtnAbnormalYes.Enabled = false;
            rbtnAbnormalNo.Enabled = false;
            rbtnMedicationYes.Enabled = false;
            rbtnMedicationNo.Enabled = false;
        }
        private void ClearFormFields()
        {
            rbtnVisitYes.Checked = false;
            rbtnVisitNo.Checked = false;
            txtYes.Text = string.Empty;
            rbtnYes.Checked=false;
            rbtnNo.Checked=false;
            chkDiabetes.Checked = false;
            chkAlleries.Checked = false;
            chkAsthma.Checked = false;
            chkHypertension.Checked = false;
            chkPregnancy.Checked = false;
            chkOthers.Checked = false;
            chkCardiac.Checked = false;
            chkThyroid.Checked = false;
            rbtnYes.Checked = false;
            rbtnNo.Checked = false;
            txtIfYes.Text = string.Empty;
            rbtnAbnormalYes.Checked = false;
            rbtnAbnormalNo.Checked = false;
            txtIfYesAbnormal.Text = string.Empty;
            rbtnMedicationYes.Checked = false;
            rbtnMedicationNo.Checked = false;
            txtIfYesMedication.Text = string.Empty;
            txtFollowing.Text = string.Empty;
            int patientId = Convert.ToInt32(Session["PatientID"]);
            ViewMedicalHistoryInfo(patientId);
        }
        private void ViewMedicalHistoryInfo(int PatientId)
        {
            try
            {
                Add_Patient_DentalHistory_BL add_Patient = new Add_Patient_DentalHistory_BL();
                DataSet ds = add_Patient.GetDentalHistoryBL(PatientId);
                if (ds.Tables.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    rbtnVisitYes.Checked = Convert.ToBoolean(row["VisitedDentistBefore"]);
                    rbtnVisitNo.Checked = !rbtnVisitYes.Checked;

                    txtYes.Visible = rbtnVisitYes.Checked;
                    txtYes.Text = row["DentistVisitDetails"].ToString();

                    chkDiabetes.Checked = Convert.ToBoolean(row["Diabetes"]);
                    chkAlleries.Checked = Convert.ToBoolean(row["Allergies"]);
                    chkAsthma.Checked = Convert.ToBoolean(row["Asthma"]);
                    chkHypertension.Checked = Convert.ToBoolean(row["Hypertension"]);
                    chkPregnancy.Checked = Convert.ToBoolean(row["Pregnancy"]);
                    chkOthers.Checked = Convert.ToBoolean(row["Others"]);
                    chkCardiac.Checked = Convert.ToBoolean(row["CardiacProblem"]);
                    chkThyroid.Checked = Convert.ToBoolean(row["Thyroid"]);
                    rbtnYes.Checked = Convert.ToBoolean(row["Hospitalized"]);
                    rbtnNo.Checked = !rbtnYes.Checked;

                    txtIfYes.Visible = rbtnYes.Checked;
                    txtIfYes.Text = row["HospitalizationDetails"].ToString();

                    rbtnAbnormalYes.Checked = Convert.ToBoolean(row["AbnormalBleeding"]);
                    rbtnAbnormalNo.Checked = !rbtnAbnormalYes.Checked;

                    txtIfYesAbnormal.Visible = rbtnAbnormalYes.Checked;
                    txtIfYesAbnormal.Text = row["AbnormalBleedingDetails"].ToString();

                    rbtnMedicationYes.Checked = Convert.ToBoolean(row["OnMedication"]);
                    rbtnMedicationNo.Checked = !rbtnMedicationYes.Checked;

                    txtIfYesMedication.Visible = rbtnMedicationYes.Checked;
                    txtIfYesMedication.Text = row["MedicationDetails"].ToString();

                    txtFollowing.Text = row["AdditionalDetails"].ToString();
                }
            }
            catch (Exception ex)
            {

            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFormFields();
        }

        
        protected void rbtnVisitYes_CheckedChanged(object sender, EventArgs e)
        {
            txtYes.Visible = true;
        }

        protected void rbtnVisitNo_CheckedChanged(object sender, EventArgs e)
        {
            txtYes.Visible = false;
        }

        protected void rbtnYes_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYes.Visible = true;
        }

        protected void rbtnNo_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYes.Visible = false;
        }

        protected void rbtnAbnormalYes_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYesAbnormal.Visible = true;
        }

        protected void rbtnAbnormalNo_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYesAbnormal.Visible = false;
        }

        protected void rbtnMedicationYes_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYesMedication.Visible = true;
        }

        protected void rbtnMedicationNo_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYesMedication.Visible = false;
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            btnSubmit.Text = "Update";  // Change the button text to "Update"
            btnSubmit.Enabled = true;   // Enable Save button for updates
            btnEdit.Enabled = false;    // Disable Edit button
            SetFieldsEditable();
            // Optionally, make fields editable if they are not already
            txtYes.Visible = true;
            txtIfYes.Visible = true;
            txtIfYesAbnormal.Visible = true;
            txtIfYesMedication.Visible = true;
            if (rbtnMedicationNo.Checked == true)
            {
                txtIfYesMedication.Visible = false;
            }
            if (rbtnAbnormalNo.Checked == true)
            {
                txtIfYesAbnormal.Visible = false;
            }
            if (rbtnNo.Checked == true)
            {
                txtIfYes.Visible = false;
            }
            if (rbtnVisitNo.Checked == true)
            {
                txtYes.Visible = false;
            }
        }
        private void SetFieldsEditable()
        {
            txtYes.ReadOnly = false;
            txtIfYes.ReadOnly = false;
            txtIfYesAbnormal.ReadOnly = false;
            txtIfYesMedication.ReadOnly = false;
            txtFollowing.ReadOnly = false;

            // Enable checkboxes and radio buttons
            rbtnVisitYes.Enabled = true;
            rbtnVisitNo.Enabled = true;
            chkDiabetes.Enabled = true;
            chkAlleries.Enabled = true;
            chkAsthma.Enabled = true;
            chkHypertension.Enabled = true;
            chkPregnancy.Enabled = true;
            chkOthers.Enabled = true;
            chkCardiac.Enabled = true;
            chkThyroid.Enabled = true;
            rbtnYes.Enabled = true;
            rbtnNo.Enabled = true;
            rbtnAbnormalYes.Enabled = true;
            rbtnAbnormalNo.Enabled = true;
            rbtnMedicationYes.Enabled = true;
            rbtnMedicationNo.Enabled = true;
        }
        protected void btnAppointment_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddAppointment.aspx");
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                Response.Write("<script>alert('Please enter a search term.');</script>");
                return;
            }

            try
            {
                Add_Patient_DentalHistory_BL fileBL = new Add_Patient_DentalHistory_BL();

                bool patientExists = false;
                if (IsValidContactNumber(searchText))
                {
                    patientExists = fileBL.CheckPatientExistenceBL(searchText, null, null, null);
                }
                else
                {
                    string[] nameParts = searchText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string firstName = nameParts.Length > 0 ? nameParts[0] : null;
                    string middleName = nameParts.Length > 1 ? nameParts[1] : null;
                    string lastName = nameParts.Length > 2 ? nameParts[2] : null;
                    patientExists = fileBL.CheckPatientExistenceBL(null, firstName, middleName, lastName);
                }
                if (!patientExists)
                {
                    lblShow.Text = "Patient doesn't exist.";
                    lblShow.Visible = true;
                    ddPName.SelectedIndex = -1;
                    ddPName.Enabled = false;
                    //DisableControls();
                }
                else
                {
                    //lblShow.Visible = false;
                    ddPName.Enabled = true;
                    if (IsValidContactNumber(searchText))
                    {
                        BindPatientDetailsDropdown(searchText, null, null, null);
                    }

                    else
                    {
                        string[] nameParts = searchText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        string firstName = nameParts.Length > 0 ? nameParts[0] : null;
                        string middleName = nameParts.Length > 1 ? nameParts[1] : null;
                        string lastName = nameParts.Length > 2 ? nameParts[2] : null;
                        BindPatientDetailsDropdown(null, firstName, middleName, lastName);
                    }
                    //DisableControls();
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
            }
        }
        private bool IsValidContactNumber(string searchText)
        {
            return searchText.All(char.IsDigit);
        }
        protected void ddPName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try 
            { 
                string selectedValue = ddPName.SelectedValue;
                if (string.IsNullOrEmpty(selectedValue) || selectedValue == "0") 
                { 
                    ClearFormFields(); 
                    SetFieldsReadOnly();
                    btnSubmit.Enabled = true; 
                    btnEdit.Enabled = false;
                } 
                else 
                { 
                    int patientId; 
                    if (int.TryParse(selectedValue, out patientId)) 
                    { 
                        CheckAndFillDentalHistoryDetails(patientId);
                    }
                } 
            } 
            catch (Exception ex) 
            { 
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
            }
        }

        protected void btnPatientReport_Click(object sender, EventArgs e)
        {
            //Add_Patient_DentalHistory_BL add_Patient =new Add_Patient_DentalHistory_BL();
            //LinkButton btn = (LinkButton)sender;
            //int PatientID = Convert.ToInt32(btn.CommandArgument);
            //var patientDetails = add_Patient.GetPatientInfoBL(PatientID);
            //if (patientDetails != null && patientDetails.Tables.Count > 0 && patientDetails.Tables[0].Rows.Count > 0)
            //{
            //    DataRow row = patientDetails.Tables[0].Rows[0];
            //    string patientName = row.Table.Columns.Contains("FullName") ? row["FullName"].ToString() : "N/A";
            //    string patientId = row.Table.Columns.Contains("PatientID") ? row["PatientID"].ToString() : "0";
            //    string contactNo = row.Table.Columns.Contains("ContactNumber") ? row["ContactNumber"].ToString() : "N/A";
            //    string url = $"Patient_Examination_Details.aspx?PatientID={HttpUtility.UrlEncode(patientId)}&PatientName={HttpUtility.UrlEncode(patientName)}&PatientContactNo={HttpUtility.UrlEncode(contactNo)}";
            //    Response.Redirect(url);
            //}
            //else
            //{
            //    Response.Write("<script>alert('No details found for the selected patient.');</script>");
            //}

            string patientName = Request.QueryString["PatientName"];
            string patientContactNo = Request.QueryString["PatientContactNo"];
            string patientId = Request.QueryString["PatientID"];
            if (!string.IsNullOrEmpty(patientName) && !string.IsNullOrEmpty(patientContactNo) && !string.IsNullOrEmpty(patientId))
            {
                string url = $"Patient_Examination_Details.aspx?PatientID={HttpUtility.UrlEncode(patientId)}&PatientName={HttpUtility.UrlEncode(patientName)}&PatientContactNo={HttpUtility.UrlEncode(patientContactNo)}";
                Response.Redirect(url);
            }
            else
            {
                Response.Redirect("Patient_Examination_Details.aspx");
            }
        }

        protected void btnPatient_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddPatients.aspx");
        }
    }
}