using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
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
                ShowGridViewDetails();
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
                if (btnSubmit.Text == "Save")
                {
                    descriptionBL.SaveTreatmentDescBL(descEntity);
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Treatment description added successfully!');", true);
                }
                else
                {
                    descEntity.TreatmentDescID = Convert.ToInt32(ViewState["treatmentDescId"]);
                    descriptionBL.UpdateTreatmentDescBL(descEntity);
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Treatment description updated successfully!');", true);
                    btnSubmit.Text = "Save";
                }
               
                clearForm();
                ShowGridViewDetails();
                //txtPName.ReadOnly = false;
                //txtPlan.ReadOnly = false;
                //txtTId.ReadOnly = false;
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
            //txtPlan.Text = "";
            //txtPName.Text = "";
            //txtTId.Text = "";
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            btnSubmit.Text = "Save";
            clearForm();
        }

        protected void TreatmentDescGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Patient_Treatment_DescriptionBL descriptionBL = new Patient_Treatment_DescriptionBL();
            try
            {
                int rowIndex = e.RowIndex;
                int id = Convert.ToInt32(TreatmentDescGridView.DataKeys[rowIndex].Value);
                descriptionBL.DeleteTreatmentDescBL(id);
                ShowGridViewDetails();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
            }
        }

        public void View_DescInfo(int treatmentDetailsId)
        {
            try
            {
                Patient_Treatment_DescriptionBL descriptionBL = new Patient_Treatment_DescriptionBL();
                DataSet ds = descriptionBL.ViewDescDetailsBL(treatmentDetailsId);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    txtTId.Text = row["treatmentDetailsId"].ToString();
                    txtPName.Text = row["patientName"].ToString();
                    txtPlan.Text = row["TreatmentPlanName"].ToString();
                    txtDates.Text = Convert.ToDateTime(row["date"]).ToString("yyyy-MM-dd");
                    txtDesc.Text = row["treatmentDescription"].ToString();
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void TreatmentDescGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "View")
            {
                int treatmentDetailsId = Convert.ToInt32(e.CommandArgument);
                View_DescInfo(treatmentDetailsId);
                SetFieldsReadOnly(true);
                btnSubmit.Enabled = false;
                btnCancel.Enabled = false;
            }
            else if (e.CommandName == "EditInfo")
            {
                int treatmentDetailsId = Convert.ToInt32(e.CommandArgument);
                ViewState["treatmentDescId"] = treatmentDetailsId;
                View_DescInfo(treatmentDetailsId);
           
                SetFieldsReadOnly(false);
                btnSubmit.Text = "Update";
                btnSubmit.Enabled = true;
                btnCancel.Enabled = true;
                txtPName.ReadOnly = true;
                txtPlan.ReadOnly = true;
                txtTId.ReadOnly = true;
               
            }
        }
        private void SetFieldsReadOnly(bool isReadOnly)
        {
            txtTId.ReadOnly = isReadOnly;
            txtPName.ReadOnly = isReadOnly;
            txtPlan.ReadOnly = isReadOnly;
            txtDesc.ReadOnly = isReadOnly;
            txtDates.ReadOnly = isReadOnly;
           
        }
        public void ShowGridViewDetails() 
        { 
            int patientId = ViewState["PatientId"] != null ? (int)ViewState["PatientId"] : 0;
            int treatmentPlanId = ViewState["TreatmentID"] != null ? (int)ViewState["TreatmentID"] : 0;
            DataSet ds_grid = new DataSet(); 
            Patient_Treatment_DescriptionBL descriptionBL = new Patient_Treatment_DescriptionBL(); 
            ds_grid = descriptionBL.ShowGridViewDetailsBL(patientId, treatmentPlanId);
            TreatmentDescGridView.DataSource = ds_grid;
            TreatmentDescGridView.DataBind();
            TreatmentDescGridView.UseAccessibleHeader = true; 
        }

        protected void TreatmentDescGridView_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow) 
            { 
                Label lblGridTDesc = (Label)e.Row.FindControl("lblGridTDesc");
                if (lblGridTDesc != null)
                { 
                    lblGridTDesc.Text = lblGridTDesc.Text.Replace("\n", "<br />").Replace("\r", "<br />");
                } 
            }
        }

    }
}