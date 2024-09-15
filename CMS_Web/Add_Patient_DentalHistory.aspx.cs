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
                string patientIdQueryString = Request.QueryString["PatientID"];
                if (!string.IsNullOrEmpty(patientIdQueryString) && int.TryParse(patientIdQueryString, out int patientId))
                {
                    Add_Patient_DentalHistory_BL add_Patient = new Add_Patient_DentalHistory_BL();

                    DataSet patientData = add_Patient.GetPatientNameBL(patientId);
                    if (patientData.Tables.Count > 0 && patientData.Tables[0].Rows.Count > 0)
                    {
                        DataRow row = patientData.Tables[0].Rows[0];
                        string patientName = row["PatientName"].ToString();
                        lblPatientInfoValue.Text = $"{patientId} - {patientName}";
                    }
                    else
                    {
                        lblPatientInfoValue.Text = $"Patient not found";
                    }
                    DataSet dataSet = add_Patient.CheckPatientAvailabilityBL(patientId);
                    if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                    {
                        ViewMedicalHistoryInfo(patientId); // Populate fields with existing data

                        // Disable Save button and enable Edit and Cancel buttons
                        btnSubmit.Enabled = false; // Disable Save button
                        btnEdit.Enabled = true;    // Enable Edit button
                        btnCancel.Enabled = false;
                    }
                    else
                    {
                        ////lblPatientInfoValue.Text = $"Patient not found";
                        btnSubmit.Text = "Save";
                        btnSubmit.Enabled = true;   // Enable Save button
                        btnEdit.Enabled = false;    // Disable Edit button
                        btnCancel.Enabled = true;
                    }
                }
                else
                {
                    //int id;
                    //string value = lblPatientInfoValue.Text;
                    //id = GetPatientId(value);
                    //Add_Patient_DentalHistory_BL add_Patient = new Add_Patient_DentalHistory_BL();
                    //DataSet dataSet = add_Patient.CheckPatientAvailabilityBL(id);
                    //if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                    //{
                    //    ViewMedicalHistoryInfo(id); // Populate fields with existing data

                    //    // Disable Save button and enable Edit and Cancel buttons
                    //    btnSubmit.Enabled = false; // Disable Save button
                    //    btnEdit.Enabled = true;    // Enable Edit button
                    //    btnCancel.Enabled = false;
                    //}
                    //else
                    //{
                    //    ////lblPatientInfoValue.Text = $"Patient not found";
                    //    btnSubmit.Text = "Save";
                    //    btnSubmit.Enabled = true;   // Enable Save button
                    //    btnEdit.Enabled = false;    // Disable Edit button
                    //    btnCancel.Enabled = true;
                    //}
                    lblPatientInfoValue.Text = "No patient ID provided.";
                }
            }
        }
        //static int GetPatientId(string input)
        //{
        //    // Find the index of the separator " - "
        //    int separatorIndex = input.IndexOf(" - ");

        //    if (separatorIndex > 0)
        //    {
        //        // Extract the patientId part
        //        string patientId = input.Substring(0, separatorIndex);
        //        int pId=Convert.ToInt32(patientId);
        //        return pId;
        //    }

        //    // Return empty string if separator not found
        //    return 0;
        //}
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add_Patient_DentalHistory_BL add_Patient=new Add_Patient_DentalHistory_BL();
            Add_Patient_dentalHistory_Entity add_Patient_Dental=new Add_Patient_dentalHistory_Entity();
            try 
            {
                string patientIdQueryString = Request.QueryString["PatientID"];
                if (!string.IsNullOrEmpty(patientIdQueryString) && int.TryParse(patientIdQueryString, out int patientId))
                {
                    add_Patient_Dental.PatientID = patientId;
                }
                else
                {
                    throw new ApplicationException("Patient ID is missing or invalid.");
                }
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
                    ClearFormFields();
                    btnSubmit.Text = "Edit";
                    btnSubmit.Enabled = false; // Disable Save button
                    btnEdit.Enabled = true;
                }
                else if(btnSubmit.Text == "Update")
                {
                    add_Patient_Dental.HistoryID= Convert.ToInt32(ViewState["ID"]);
                    add_Patient_Dental.UpdatedAt = DateTime.Now;
                    add_Patient.UpdatePatientDentalHistoryBL(add_Patient_Dental);
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Dental history updated successfully!');", true);
                    ClearFormFields();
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

            // Optionally, make fields editable if they are not already
            txtYes.Visible = true;
            txtIfYes.Visible = true;
            txtIfYesAbnormal.Visible = true;
            txtIfYesMedication.Visible = true;
        }
    }
}