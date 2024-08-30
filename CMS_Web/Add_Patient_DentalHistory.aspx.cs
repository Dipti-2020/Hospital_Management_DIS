using CMS_BusinessLogic;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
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
                    throw new ApplicationException("PatientID not found in session.");
                }
                add_Patient_Dental.VisitedDentistBefore = txtvisited.Text;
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
                add_Patient_Dental.CreatedAt = DateTime.Now;
                add_Patient_Dental.UpdatedAt = DateTime.Now;

                add_Patient.SavePatientDentalHistoryBL(add_Patient_Dental);

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Dental history saved successfully.');", true);
                ClearFormFields();
            }
            catch (ApplicationException ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
            }
        }
        private void ClearFormFields()
        {
            txtvisited.Text = string.Empty;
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

        }
    }
}