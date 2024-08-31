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
             if (!this.IsPostBack)
             {
                if (Session["PatientID"] != null)
                {
                    int patientId = Convert.ToInt32(Session["PatientID"]);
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
                }
                else
                {
                    lblPatientInfoValue.Text = "No patient ID provided.";
                }

            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add_Patient_DentalHistory_BL add_Patient=new Add_Patient_DentalHistory_BL();
            Add_Patient_dentalHistory_Entity add_Patient_Dental=new Add_Patient_dentalHistory_Entity();
            try 
            {
                if (Session["PatientID"] != null)
                {
                    int patientId = Convert.ToInt32(Session["PatientID"]);
                    add_Patient_Dental.PatientID = patientId;
                }
                else
                {
                    throw new ApplicationException("Patient not found.");
                }
                add_Patient_Dental.VisitedDentistBefore = chkVisitYes.Checked;
                add_Patient_Dental.DentistVisitDetails = txtYes.Text;
                add_Patient_Dental.Diabetes = chkDiabetes.Checked;
                add_Patient_Dental.Allergies = chkAlleries.Checked;
                add_Patient_Dental.Asthma = chkAsthma.Checked;
                add_Patient_Dental.Hypertension = chkHypertension.Checked;
                add_Patient_Dental.Pregnancy = chkPregnancy.Checked;
                add_Patient_Dental.Others = chkOthers.Checked;
                add_Patient_Dental.CardiacProblem = chkCardiac.Checked;
                add_Patient_Dental.Thyroid = chkThyroid.Checked;
                add_Patient_Dental.Hospitalized = chkYes.Checked;
                add_Patient_Dental.HospitalizationDetails = txtIfYes.Text;
                add_Patient_Dental.AbnormalBleeding = chkAbnormalYes.Checked;
                add_Patient_Dental.AbnormalBleedingDetails = txtIfYesAbnormal.Text;
                add_Patient_Dental.OnMedication = chkMedicationYes.Checked;
                add_Patient_Dental.MedicationDetails = txtIfYesMedication.Text;
                add_Patient_Dental.AdditionalDetails = txtFollowing.Text;
                
               
                if (btnSubmit.Text == "Save")
                {
                    add_Patient_Dental.CreatedAt = DateTime.Now;
                    add_Patient.SavePatientDentalHistoryBL(add_Patient_Dental);
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Dental history saved successfully.');", true);
                    ClearFormFields();
                }
                else
                {
                    add_Patient_Dental.HistoryID= Convert.ToInt32(ViewState["ID"]);
                    add_Patient_Dental.UpdatedAt = DateTime.Now;
                    add_Patient.UpdatePatientDentalHistoryBL(add_Patient_Dental);
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Dental history updated successfully!');", true);
                    btnSubmit.Text = "Save";
                }



            }
            catch (ApplicationException ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
            }
        }
        private void ClearFormFields()
        {
            //txtvisited.Text = string.Empty;
            txtYes.Text = string.Empty;
            chkDiabetes.Checked = false;
            chkAlleries.Checked = false;
            chkAsthma.Checked = false;
            chkHypertension.Checked = false;
            chkPregnancy.Checked = false;
            chkOthers.Checked = false;
            chkCardiac.Checked = false;
            chkThyroid.Checked = false;
            chkYes.Checked = false;
            txtIfYes.Text = string.Empty;
            chkAbnormalYes.Checked = false;
            txtIfYesAbnormal.Text = string.Empty;
            chkMedicationYes.Checked = false;
            txtIfYesMedication.Text = string.Empty;
            txtFollowing.Text = string.Empty;
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFormFields();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            btnSubmit.Text = "Update";
            int patientId;
            Add_Patient_dentalHistory_Entity add_Patient_Dental = new Add_Patient_dentalHistory_Entity();
            Add_Patient_DentalHistory_BL add_Patient = new Add_Patient_DentalHistory_BL();
            try 
            {
                if (Session["PatientID"] != null)
                {
                    patientId = Convert.ToInt32(Session["PatientID"]);
                    //add_Patient_Dental.PatientID = patientId;
                }
                else
                {
                    throw new ApplicationException("Patient not found.");
                }

                DataSet ds = add_Patient.GetDentalHistoryBL(patientId);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {

                    DataRow row = ds.Tables[0].Rows[0];
                    int id = Convert.ToInt32(row["ID"]);
                    ViewState["ID"] = id;
                    chkVisitYes.Checked = Convert.ToBoolean(row["VisitedDentistBefore"]);
                    chkVisitNo.Checked = !chkVisitYes.Checked; 

                    txtYes.Visible = chkVisitYes.Checked; 
                    txtYes.Text = row["DentistVisitDetails"].ToString(); 

                    chkDiabetes.Checked = Convert.ToBoolean(row["Diabetes"]);
                    chkAlleries.Checked = Convert.ToBoolean(row["Allergies"]);
                    chkAsthma.Checked = Convert.ToBoolean(row["Asthma"]);
                    chkHypertension.Checked = Convert.ToBoolean(row["Hypertension"]);
                    chkPregnancy.Checked = Convert.ToBoolean(row["Pregnancy"]);
                    chkOthers.Checked = Convert.ToBoolean(row["Others"]);
                    chkCardiac.Checked = Convert.ToBoolean(row["CardiacProblem"]);
                    chkThyroid.Checked = Convert.ToBoolean(row["Thyroid"]);
                    chkYes.Checked = Convert.ToBoolean(row["Hospitalized"]);
                    chkNo.Checked = !chkYes.Checked; 

                    txtIfYes.Visible = chkYes.Checked; 
                    txtIfYes.Text = row["HospitalizationDetails"].ToString(); 

                    chkAbnormalYes.Checked = Convert.ToBoolean(row["AbnormalBleeding"]);
                    chkAbnormalNo.Checked = !chkAbnormalYes.Checked; 

                    txtIfYesAbnormal.Visible = chkAbnormalYes.Checked; 
                    txtIfYesAbnormal.Text = row["AbnormalBleedingDetails"].ToString(); 

                    chkMedicationYes.Checked = Convert.ToBoolean(row["OnMedication"]);
                    chkMedicationNo.Checked = !chkMedicationYes.Checked; 

                    txtIfYesMedication.Visible = chkMedicationYes.Checked; 
                    txtIfYesMedication.Text = row["MedicationDetails"].ToString(); 

                    txtFollowing.Text = row["AdditionalDetails"].ToString();

                }

            }
            catch (ApplicationException ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
            }

        }

        protected void chkVisitYes_CheckedChanged(object sender, EventArgs e)
        {
            txtYes.Visible = true;
        }

        protected void chkMedicationYes_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYesMedication.Visible = true;
        }

        protected void chkAbnormalYes_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYesAbnormal.Visible = true;
        }

        protected void chkYes_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYes.Visible = true;
        }

        protected void chkVisitNo_CheckedChanged(object sender, EventArgs e)
        {
            txtYes.Visible = false;
        }

        protected void chkNo_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYes.Visible= false;
        }

        protected void chkAbnormalNo_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYesAbnormal.Visible= false;
        }

        protected void chkMedicationNo_CheckedChanged(object sender, EventArgs e)
        {
            txtIfYesMedication.Visible= false;
        }
    }
}