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
	public partial class AddClinic : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
            if (!this.IsPostBack)
            {
                ShowGridViewDetails();
            }

        }
        /// <summary>
        /// This function used to save the clinic details
        /// Created By:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add_Clinic_Entity clinic_Entity = new Add_Clinic_Entity();
            Add_Clinic_BL clinic_BL = new Add_Clinic_BL();
            try
            {
                clinic_Entity.ClinicName = txtCName.Text;
                clinic_Entity.ContactNo = Convert.ToInt32(txtNumber.Text);
                clinic_Entity.Address = txtAddress.Text;
                clinic_Entity.Country = ddCountry.Text;
                clinic_Entity.CreatedBy = "admin";
                clinic_Entity.CreatedDate = DateTime.Now;
                clinic_BL.SaveClinicDetailsBL(clinic_Entity);
                ShowGridViewDetails();
                Response.Write("<script>alert('Clinic added succsessfully !!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }
        /// <summary>
        /// This function is used to delete the clinic details
        /// Created By:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtCName.Text = "";
            txtNumber.Text = "";
            txtAddress.Text = "";
            ddCountry.SelectedIndex = -1;
        }
        /// <summary>
        /// This function is used to show the grid view
        /// Created By:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        public void ShowGridViewDetails()
        {
            DataSet ds_grid = new DataSet();
            Add_Clinic_BL clinic_BL = new Add_Clinic_BL();
            ds_grid = clinic_BL.ShowGridViewDetailsBL();
            ClinicGridView.DataSource = ds_grid;
            ClinicGridView.DataBind();
            ClinicGridView.UseAccessibleHeader = true;
        }
    }
}