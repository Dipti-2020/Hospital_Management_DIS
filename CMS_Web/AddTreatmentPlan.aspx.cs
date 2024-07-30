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
    public partial class AddTreatmentPlan : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                BindPatientDropdown();
                ShowGridViewDetails();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add_Treatment_Plan_Entity add_entity=new Add_Treatment_Plan_Entity();
            Add_Treatment_Plan_BL plan_BL=new Add_Treatment_Plan_BL();
            try
            {
                add_entity.PatientID = Convert.ToInt32(ddPName.SelectedValue);
                add_entity.TreatmentDate = DateTime.Parse(txtTPlanDate.Text);
                add_entity.TreatmentPlanDescription = TxtDesc.Text;
                add_entity.CreatedBy = "admin";
                add_entity.CreatedDate = DateTime.Now;
               plan_BL.SaveTreatmentPlanBL(add_entity);
                ShowGridViewDetails();
                Response.Write("<script>alert('Plan added succsessfully !!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        public void BindPatientDropdown()
        {
            DataSet PatientDD = new DataSet();
            Add_Treatment_Plan_BL plan_BL = new Add_Treatment_Plan_BL();
            try
            {
                PatientDD = plan_BL.BindPatientDrodownBL();
                if (PatientDD != null && PatientDD.Tables.Count > 0 && PatientDD.Tables[0].Rows.Count > 0)
                {
                    ddPName.DataSource = PatientDD.Tables[0];
                   ddPName.DataTextField = "PatientName";
                    ddPName.DataValueField = "PatientID";
                    ddPName.DataBind();
                   ddPName.Items.Insert(0, new ListItem("Select Patient name", ""));
                }
                else
                {
                    ddPName.Items.Clear();
                    ddPName.Items.Insert(0, new ListItem("No Patient found", ""));
                }

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error in Patient name: " + ex.Message + "');</script>");
            }
            finally
            {
                PatientDD.Dispose();
            }
        }
        protected void TreatmentPlanGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                TreatmentPlanGridView.EditIndex = e.NewEditIndex;
                ShowGridViewDetails();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        protected void TreatmentPlanGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                TreatmentPlanGridView.EditIndex = -1;
                ShowGridViewDetails();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to update the grid view details
        /// Created By:Diptimayee
        /// Created On:26/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void TreatmentPlanGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            Add_Treatment_Plan_BL plan_BL=new Add_Treatment_Plan_BL();
            Add_Treatment_Plan_Entity add_entity=new Add_Treatment_Plan_Entity();
            try
            {
                int rowIndex = e.RowIndex;
                add_entity.TreatmentPlanID= Convert.ToInt32(TreatmentPlanGridView.DataKeys[rowIndex].Value);
                add_entity.PatientID=   Convert.ToInt32(((TextBox)TreatmentPlanGridView.Rows[rowIndex].FindControl("txtGridPName")).Text);
                add_entity.TreatmentDate = Convert.ToDateTime(((TextBox)TreatmentPlanGridView.Rows[rowIndex].FindControl("txtGridPDate")).Text);
               add_entity.TreatmentPlanDescription = ((TextBox)TreatmentPlanGridView.Rows[rowIndex].FindControl("txtGridPDesc")).Text;
                add_entity.Updateddate = DateTime.Now;
                plan_BL.UpdateTreatmentPlanBL(add_entity);

                TreatmentPlanGridView.EditIndex = -1;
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
        /// <summary>
        /// This function is used to delete the row
        /// Created By:Diptimayee
        /// Created On:27/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void TreatmentPlanGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Add_Treatment_Plan_BL plan_BL = new Add_Treatment_Plan_BL();
            try
            {
                int rowIndex = e.RowIndex;
                int id = Convert.ToInt32(TreatmentPlanGridView.DataKeys[rowIndex].Value);
                plan_BL.DeleteTreatmentPlanBL(id);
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
        /// <summary>
        /// This function is used to show the grid view details
        /// Craeted By:Diptimayee
        /// Created On:27/07/2024
        /// </summary>
        public void ShowGridViewDetails()
        {
            DataSet ds_grid = new DataSet();
            Add_Treatment_Plan_BL plan_BL = new Add_Treatment_Plan_BL();
            ds_grid = plan_BL.ShowGridViewDetailsBL();
            //DataTable dt = ds_grid.Tables[0];
            //DataView dv = dt.DefaultView;
            //dv.Sort = "CreatedDate DESC";
            //DataTable sortedDT = dv.ToTable();
            TreatmentPlanGridView.DataSource = ds_grid;
            TreatmentPlanGridView.DataBind();
            TreatmentPlanGridView.UseAccessibleHeader = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}