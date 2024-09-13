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
                BindCountryDropdown();
                ShowGridViewDetails();
                
                if (ClinicGridView.Rows.Count > 0)
                {
                    GridViewRow row = ClinicGridView.Rows[0];
                    Label lblGridClinic = (Label)row.FindControl("lblGridClinic");
                    if (lblGridClinic != null)
                    {
                        txtCName.Text = lblGridClinic.Text;
                        txtCName.ReadOnly = true;
                    }
                }
                else
                {
                    txtCName.Text = string.Empty;
                    txtCName.ReadOnly = false;
                }
            }
        }
        /// <summary>
        /// This function will check if branchLocation is exist or not
        /// </summary>
        /// <param name="branchName"></param>
        /// <returns></returns>
        private bool BranchLocationExists(string branchName)
        {
            foreach (GridViewRow row in ClinicGridView.Rows)
            {
                Label lblGridBranch = (Label)row.FindControl("lblGridBLoc");
                if (lblGridBranch != null && lblGridBranch.Text.Equals(branchName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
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
            if (ValidateInput())
            {
                Add_Clinic_Entity clinic_Entity = new Add_Clinic_Entity();
                Add_Clinic_BL clinic_BL = new Add_Clinic_BL();
                try
                {
                    clinic_Entity.BranchLocation = txtBranchName.Text.Trim();
                    clinic_Entity.ClinicName = txtCName.Text.Trim();
                    clinic_Entity.ContactNo = txtNumber.Text.Trim();
                    clinic_Entity.BranchLocation = txtBranchName.Text.Trim();
                    clinic_Entity.Address = txtAddress.Text.Trim();
                    clinic_Entity.CountryID = Convert.ToInt32(ddCountry.SelectedValue);
                    clinic_Entity.StateID = Convert.ToInt32(ddState.SelectedValue);
                    clinic_Entity.CityName = ddCity.SelectedValue;
                    clinic_Entity.CreatedBy = "admin";
                    if (btnSubmit.Text=="Save") 
                    {
                        if (BranchLocationExists(clinic_Entity.BranchLocation))
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Branch name already exists. Please choose a different name.');", true);
                            return;
                        }
                        clinic_Entity.CreatedDate = DateTime.Now;
                        clinic_BL.SaveClinicDetailsBL(clinic_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Clinic added successfully!');", true);
                    } 
                    else 
                    {
                        clinic_Entity.ClinicID =Convert.ToInt32(ViewState["ClinicId"]);
                        clinic_Entity.UpdatedDate = DateTime.Now;
                        clinic_BL.UpdateClinicDetailsBL(clinic_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Clinic updated successfully!');", true);
                        btnSubmit.Text = "Save";
                    }
                    clearForm();
                    ShowGridViewDetails();
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Error: {ex.Message}');", true);
                }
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
            clearForm();
        }
        private void clearForm()
        {
            txtCName.Text = "";
            txtNumber.Text = "";
            txtAddress.Text = "";
            ddCountry.SelectedIndex = -1;
            txtBranchName.Text = "";
            ddState.SelectedIndex = -1;
            ddCity.SelectedIndex = -1;
            if (btnSubmit.Text == "Update")
            {
                btnSubmit.Text = "Save";
            }
            lblError.Text = "";
            lblError.Visible = false;
        }
            public bool ValidateInput() 
        {
            bool isValid = true;
            lblError.Text = ""; 

            if (string.IsNullOrWhiteSpace(txtCName.Text))
            {
                isValid = false;
                lblError.Text += "Please enter Clinic Name.<br/>";
            }

            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                isValid = false;
                lblError.Text += "Please enter Contact Number.<br/>";
            }

            if (string.IsNullOrWhiteSpace(txtBranchName.Text))
            {
                isValid = false;
                lblError.Text += "Please enter Branch Name.<br/>";
            }

            if (ddCountry.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select a Country.<br/>";
            }

            if (ddState.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select a State.<br/>";
            }

            if (ddCity.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select a City.<br/>";
            }

            lblError.Visible = !isValid;

            return isValid;
        }

        /// <summary>
        /// This function is used to get the Country Dropdown
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        public void BindCountryDropdown()
        {
            DataSet CountryDD = new DataSet();
            Add_Clinic_BL clinic_BL = new Add_Clinic_BL();
            try
            {
                CountryDD = clinic_BL.BindCountryDrodownBL();
                if (CountryDD != null && CountryDD.Tables.Count > 0 && CountryDD.Tables[0].Rows.Count > 0)
                {
                    ddCountry.DataSource = CountryDD.Tables[0];
                    ddCountry.DataTextField = "CountryName";
                    ddCountry.DataValueField = "CountryId";
                    ddCountry.DataBind();
                    ddCountry.Items.Insert(0, new ListItem("Select Country name", ""));
                }
                else
                {
                    ddCountry.Items.Clear();
                    ddCountry.Items.Insert(0, new ListItem("No countries found", ""));
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error in Country name: " + ex.Message + "');</script>");
            }
            finally
            {
                CountryDD.Dispose();
            }
        }
        /// <summary>
        /// This function is used to bind the state dropdown
        /// Created By:Diptimayee
        /// Created On:25/07/2024
        /// </summary>
        /// <param name="countryid"></param>
        public void BindStateDropdDown(int countryid)
        {
            DataSet ds_states = new DataSet();
            Add_Clinic_BL clinic_BL = new Add_Clinic_BL();
            try
            {
                ds_states = clinic_BL.BindStateDrodownBL(countryid);
                ddState.DataSource = ds_states;
                ddState.DataTextField = "StateName";
                ddState.DataValueField = "StateID";
                ddState.DataBind();
                ddState.Items.Insert(0, new ListItem("Select State", ""));
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_states.Dispose();
            }
        }
        /// <summary>
        /// This function used to bind the citi dropdown based on state
        /// Created By:Diptimayee
        /// Created On:30/07/2024
        /// </summary>
        /// <param name="StateId"></param>
        public void BindCitiesDropDown(int StateId)
        {
            DataSet ds_cities = new DataSet();
            Add_Clinic_BL clinic_BL = new Add_Clinic_BL();
            try
            {
                ds_cities = clinic_BL.BindCityDrodownBL(StateId);
                ddCity.DataSource = ds_cities;
                ddCity.DataTextField = "CityName";
                ddCity.DataValueField = "CityName";
                ddCity.DataBind();
                ddCity.Items.Insert(0, new ListItem("Select City Name", ""));
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_cities.Dispose();
            }
        }
        /// <summary>
        /// This function is used to edit the row
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void ClinicGridView_RowEditing(object sender, GridViewEditEventArgs e)
        //{
        //    try
        //    {
        //        ClinicGridView.EditIndex = e.NewEditIndex;
        //        ShowGridViewDetails();
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //}
        /// <summary>
        /// This function is used to cancel the edit row
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void ClinicGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        //{
        //    try
        //    {
        //        ClinicGridView.EditIndex = -1;
        //        ShowGridViewDetails();
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //}
        /// <summary>
        /// This function is used to update the grid view details
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void ClinicGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        //{
        //    Add_Clinic_BL clinic_BL = new Add_Clinic_BL();
        //    Add_Clinic_Entity entity = new Add_Clinic_Entity();
        //    try
        //    {
        //        int rowIndex = e.RowIndex;
        //        entity.ClinicID = Convert.ToInt32(ClinicGridView.DataKeys[rowIndex].Value);
        //        entity.ClinicName = ((TextBox)ClinicGridView.Rows[rowIndex].FindControl("txtGridClinic")).Text;
        //        entity.ContactNo = ((TextBox)ClinicGridView.Rows[rowIndex].FindControl("txtGridNumber")).Text;
        //        entity.Address = ((TextBox)ClinicGridView.Rows[rowIndex].FindControl("txtGridAddress")).Text;
        //        entity.UpdatedDate = DateTime.Now;
        //        clinic_BL.UpdateClinicDetailsBL(entity);

        //        ClinicGridView.EditIndex = -1;
        //        ShowGridViewDetails();
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    finally
        //    {
        //    }
        //}
        /// <summary>
        /// This function is used to delete the row
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void ClinicGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        //{
        //    Add_Clinic_BL clinic_BL = new Add_Clinic_BL();
        //    try
        //    {
        //        int rowIndex = e.RowIndex;
        //        int id = Convert.ToInt32(ClinicGridView.DataKeys[rowIndex].Value);
        //        clinic_BL.DeleteClinicDetailsBL(id);
        //        ShowGridViewDetails();
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    finally
        //    {
        //    }
        //}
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

        protected void ddCountry_SelectedIndexChanged1(object sender, EventArgs e)
        {
            int countryid;
            if (int.TryParse(ddCountry.SelectedValue, out countryid))
            {
                BindStateDropdDown(countryid);
            }
        }

        protected void ddState_SelectedIndexChanged(object sender, EventArgs e)
        {
            int stateid;
            if (int.TryParse(ddState.SelectedValue, out stateid))
            {
                BindCitiesDropDown(stateid);
            }
        }

        protected void ClinicGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "View")
            {
                int clinicId = Convert.ToInt32(e.CommandArgument);
                ViewClinicInfo(clinicId);
                SetFieldsReadOnly(true);
                btnSubmit.Enabled = false;
                btnCancel.Enabled = false;
            }
            if (e.CommandName == "EditInfo")
            {
                int clinicId = Convert.ToInt32(e.CommandArgument);
                ViewState["ClinicId"]= clinicId;
                ViewClinicInfo(clinicId);
                SetFieldsReadOnly(false);
                btnSubmit.Text = "Update";
                btnSubmit.Enabled = true;
                btnCancel.Enabled = true;
            }
        }
        private void ViewClinicInfo(int ClinicId)
        {
            try
            {
                Add_Clinic_BL add_Clinic = new Add_Clinic_BL();
                DataSet ds = add_Clinic.ViewClinicInfoBL(ClinicId);
                if (ds.Tables.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    txtCName.Text = row["ClinicName"].ToString();
                    txtNumber.Text = row["ContactNumber"].ToString();
                    txtBranchName.Text = row["BranchLocation"].ToString();
                    txtAddress.Text = row["Address"].ToString();
                    ddCountry.SelectedValue = row["CountryID"].ToString();
                    int countryid = Convert.ToInt32(ddCountry.SelectedValue);
                    BindStateDropdDown(countryid);
                    ddState.SelectedValue = row["StateID"].ToString();
                    int StateId = Convert.ToInt32(ddState.SelectedValue);
                    BindCitiesDropDown(StateId);
                    ddCity.Text = row["CityName"].ToString();
                    SetFieldsReadOnly(true);
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void SetFieldsReadOnly(bool isReadOnly)
        {
            txtCName.ReadOnly = isReadOnly;
            txtBranchName.ReadOnly = isReadOnly;
            txtAddress.ReadOnly = isReadOnly;
            txtNumber.ReadOnly = isReadOnly;
            ddCountry.Enabled = !isReadOnly;
            ddState.Enabled = !isReadOnly;
            ddCity.Enabled = !isReadOnly;
        }
        //private void PopulateFieldsForEditing(int PaymentId)
        //{
        //    Add_PaymentBL paymentBL = new Add_PaymentBL();
        //    DataSet ds = paymentBL.ViewPaymentDetailsBL(PaymentId);
        //    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        //    {
        //        DataRow row = ds.Tables[0].Rows[0];
        //        txtTreatment.Text = row["TreatmentDetailsID"].ToString();
        //        txtTransactionNo.Text = row["TransactionNumber"].ToString();
        //        txtDate.Text = Convert.ToDateTime(row["PaymentDate"]).ToString("yyyy-MM-dd");
        //        txtRemarks.Text = row["Remarks"].ToString();
        //        txtInstallmentAmount.Text = row["AmountPaid"].ToString();

        //        BindPaymentMethodDropdown();
        //        BindInstallmentPlanDropdown();

        //        ddPType.SelectedValue = row["PaymentType"].ToString();
        //        ddPlanName.SelectedValue = row["InstallmentPlanID"].ToString();
        //        ddPMethod.SelectedValue = row["PaymentMethodID"].ToString();

        //        SetFieldsReadOnly(false);
        //    }
        //}
    }
}