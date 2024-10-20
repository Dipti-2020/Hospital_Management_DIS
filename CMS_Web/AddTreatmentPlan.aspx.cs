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
              ShowGridViewDetails();
            }
        }
        /// <summary>
        /// This function used to save the tratment plan details
        /// Created By:Diptimayee
        /// Created On:27/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add_Treatment_Plan_Entity add_entity=new Add_Treatment_Plan_Entity();
            Add_Treatment_Plan_BL plan_BL=new Add_Treatment_Plan_BL();
            try
            {
                add_entity.TreatmentPlanName = txtTName.Text;
                add_entity.TreatmentPlanDescription = TxtDesc.Text;
                add_entity.CreatedBy = "admin";
                add_entity.CreatedDate = DateTime.Now;
                string message = plan_BL.CheckPlanExistenceBL(add_entity.TreatmentPlanName);
                if (message.Contains("Treatment Plan already exists"))
                {

                    lblError.Text = message;
                    lblError.Visible = true;
                    return;
                }
                plan_BL.SaveTreatmentPlanBL(add_entity);
                clearForm();
                ShowGridViewDetails();
                Response.Write("<script>alert('Plan added succsessfully !!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }
        /// <summary>
        /// This function is used to cancel the data
        /// Created By:Diptimayee
        /// Created On:27/07/2024
        //// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();
        }
        private void clearForm()
        {
            txtTName.Text = "";
            TxtDesc.Text = "";
        }
            /// <summary>
            /// This function used to edit the row
            /// Created By:Diptimayee
            /// Created On:27/07/2024
            /// </summary>
            /// <param name="sender"></param>
            /// <param name="e"></param>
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
        /// <summary>
        /// This function used to cancel the edit row
        /// Created By:Diptimayee
        /// Created On:27/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
        /// Created On:27/07/2024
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
                add_entity.TreatmentPlanName= ((TextBox)TreatmentPlanGridView.Rows[rowIndex].FindControl("txtGridTName")).Text;
                add_entity.TreatmentPlanDescription = ((TextBox)TreatmentPlanGridView.Rows[rowIndex].FindControl("txtGridTDesc")).Text;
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
            TreatmentPlanGridView.DataSource = ds_grid;
            TreatmentPlanGridView.DataBind();
            TreatmentPlanGridView.UseAccessibleHeader = true;
        }

       
    }
}