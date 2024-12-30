using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CMS_BusinessLogic;
using CMS_EntityLayer;

namespace CMS_Web
{
    public partial class Patient_Treatment_Description : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string treatmentdetailsID = Request.QueryString["TreatmentDetailsID"];
                string patientName = Request.QueryString["PatientName"];
                string patientId = Request.QueryString["PatientId"];
                string treatmentname = Request.QueryString["TreatmentPlanName"];
                string treatmentnameId = Request.QueryString["TreatmentID"];
                txtTId.Text = string.IsNullOrEmpty(treatmentdetailsID) ? "N/A" : treatmentdetailsID;
                txtPName.Text = string.IsNullOrEmpty(patientName) ? "N/A" : patientName;
                txtPlan.Text = string.IsNullOrEmpty(treatmentname) ? "N/A" : treatmentname;
                txtPName.ReadOnly = true;
                txtPlan.ReadOnly = true;
                txtTId.ReadOnly = true;
                if (int.TryParse(patientId, out int pId))
                {
                    ViewState["PatientId"] = pId;
                }
                else
                {
                    ViewState["PatientId"] = null;
                }
                if (int.TryParse(treatmentdetailsID, out int tId))
                {
                    ViewState["TreatmentDetailsID"] = tId;
                }
                else
                {
                    ViewState["TreatmentDetailsID"] = null;
                }
                if (int.TryParse(treatmentnameId, out int tnameId))
                {
                    ViewState["TreatmentID"] = tnameId;
                }
                else
                {
                    ViewState["TreatmentID"] = null;
                }

            } 
            
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Patient_Treatment_DescriptionBL descriptionBL = new Patient_Treatment_DescriptionBL();
            Patient_Treatment_DescEntity descEntity = new Patient_Treatment_DescEntity();
            try
            {
                descEntity.TreatmentDetailslID = Convert.ToInt32(txtTId.Text);
                descEntity.PatientID = ViewState["PatientId"] != null ? (int)ViewState["PatientId"] : 0;
                descEntity.TreatmentPlanID = ViewState["TreatmentID"] != null ? (int)ViewState["TreatmentID"] : 0;
                descEntity.TreatmentDesc = txtDesc.Text;
                descEntity.Date = DateTime.Parse(txtDates.Text);
                descriptionBL.SaveTreatmentDescBL(descEntity);
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Treatment description added successfully!');", true);
                clearForm();
                txtPName.ReadOnly = false;
                txtPlan.ReadOnly = false;
                txtTId.ReadOnly = false;
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }
        private void clearForm()
        {
            txtDates.Text = "";
            txtDesc.Text = "";
            txtPlan.Text = "";
            txtPName.Text = "";
            txtTId.Text = "";
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();
        }
    }
}