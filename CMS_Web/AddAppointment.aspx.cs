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
    public partial class AddAppointment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                BindDentistDropdown();
                BindBranchDropdown();
                BindTreatmentDetailsDrodown();
                ShowGridViewDetails();
                btnAddDentalHistory.Enabled = false;
            }
        }
        /// <summary>
        /// This function is used to save the appointment details
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                Add_Appointment_Entity appointment_Entity = new Add_Appointment_Entity();
                Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
                try
                {
                    if (lblPatientId.Text == null)
                    {
                        Response.Write("<script>alert('Patient ID not found. Please search for a patient first.');</script>");
                        return;
                    }
                    appointment_Entity.patientID = Convert.ToInt32(lblPatientId.Text);
                    appointment_Entity.BranchLocation = ddBName.SelectedValue;
                    appointment_Entity.FirstName = ddPName.SelectedValue;

                    //appointment_Entity.LastName = txtLName.Text;
                    //appointment_Entity.Gender = rbMale.Checked ? "Male" : "Female";
                    appointment_Entity.ContactNumber = txtSearch.Text;
                    appointment_Entity.AppointmentDate = DateTime.Parse(txtDate.Text);
                    appointment_Entity.StartTime = TimeSpan.Parse(txtStartTime.Text);
                    appointment_Entity.EndTime = TimeSpan.Parse(txtEndTime.Text);
                    appointment_Entity.TreatmentNameID = Convert.ToInt32(ddTreatment.SelectedValue);
                    appointment_Entity.DoctorInChargeID = Convert.ToInt32(ddDoctor.SelectedValue);
                    appointment_Entity.CreatedBy = "admin";

                    appointment_Entity.TreatmentStatus = string.IsNullOrEmpty(appointment_Entity.TreatmentStatus) ? "No treatment details" : appointment_Entity.TreatmentStatus;
                    if (btnSave.Text == "Save")
                    {
                        appointment_Entity.CreatedDate = DateTime.Now;
                        appointment_BL.SaveAppointmentDetailsBL(appointment_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Appointment added succsessfully!');", true);
                    }
                    else
                    {
                        appointment_Entity.AppointmentID = Convert.ToInt32(ViewState["AppointmentID"]);
                        appointment_Entity.UpdatedDate = DateTime.Now;
                        appointment_BL.UpdateAppointmentDetailsBL(appointment_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Appointment updated successfully!');", true);
                        btnSave.Text = "Save";
                    }
                    clearForm();
                    ShowGridViewDetails();

                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('" + ex.Message + "');</script>");
                }
            }
        }
        /// <summary>
        /// This function is used to get the Dentist Dropdown
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        public void BindDentistDropdown()
        {
            DataSet DentistDD = new DataSet();
            Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            try
            {
                DentistDD = appointment_BL.BindDentistDrodownBL();
                if (DentistDD != null && DentistDD.Tables.Count > 0 && DentistDD.Tables[0].Rows.Count > 0)
                {
                    ddDoctor.DataSource = DentistDD.Tables[0];
                    ddDoctor.DataTextField = "DoctorName";
                    ddDoctor.DataValueField = "DoctorID";
                    ddDoctor.DataBind();
                    ddDoctor.Items.Insert(0, new ListItem("Select Doctor Name", ""));
                }
                else
                {
                    ddDoctor.Items.Clear();
                    ddDoctor.Items.Insert(0, new ListItem("No Doctor found", ""));
                }

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error in Doctor name: " + ex.Message + "');</script>");
            }
            finally
            {
                DentistDD.Dispose();
            }
        }

        public void BindBranchDropdown()
        {
            DataSet BranchDD = new DataSet();
            Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            try
            {
                BranchDD = appointment_BL.BindBranchDrodownBL();
                if (BranchDD != null && BranchDD.Tables.Count > 0 && BranchDD.Tables[0].Rows.Count > 0)
                {
                    ddBName.DataSource = BranchDD.Tables[0];
                    ddBName.DataTextField = "BranchLocation";
                    ddBName.DataValueField = "BranchLocation";
                    ddBName.DataBind();
                    ddBName.Items.Insert(0, new ListItem("Select Branch Location", ""));
                }
                else
                {
                    ddBName.Items.Clear();
                    ddBName.Items.Insert(0, new ListItem("No Branch found", ""));
                }

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error in Branch name: " + ex.Message + "');</script>");
            }
            finally
            {
                BranchDD.Dispose();
            }
        }
        public void BindTreatmentDetailsDrodown()
        {
            DataSet ds_Details = new DataSet();
            Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            try
            {
                ds_Details = appointment_BL.BindTreatmentDetailsDrodownBL();
                ddTreatment.DataSource = ds_Details;
                ddTreatment.DataTextField = "TreatmentPlanName";
                ddTreatment.DataValueField = "TreatmentID";
                ddTreatment.DataBind();
                ddTreatment.Items.Insert(0, new ListItem("Select Treatment Name", ""));
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_Details.Dispose();
            }
        }
        
        
        /// <summary>
        /// This function is used to update the grid view details
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void AppointmentGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        //{
        //    Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
        //    Add_Appointment_Entity appointment_Entity = new Add_Appointment_Entity();
        //    try
        //    {
        //        int rowIndex = e.RowIndex;
        //        appointment_Entity.AppointmentID = Convert.ToInt32(AppointmentGridView.DataKeys[rowIndex].Value);
        //        //appointment_Entity.ContactNumber = ((TextBox)AppointmentGridView.Rows[rowIndex].FindControl("txtGridNumber")).Text;
        //        appointment_Entity.AppointmentDate = Convert.ToDateTime(((TextBox)AppointmentGridView.Rows[rowIndex].FindControl("txtGridDate")).Text);
        //        appointment_Entity.StartTime = TimeSpan.Parse(((TextBox)AppointmentGridView.Rows[rowIndex].FindControl("txtGridTime")).Text);
        //        appointment_Entity.UpdatedDate = DateTime.Now;
        //        appointment_BL.UpdateAppointmentDetailsBL(appointment_Entity);

        //        AppointmentGridView.EditIndex = -1;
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
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void AppointmentGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            try
            {
                int rowIndex = e.RowIndex;
                int id = Convert.ToInt32(AppointmentGridView.DataKeys[rowIndex].Value);
                appointment_BL.DeleteAppointmentDetailsBL(id);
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
        /// Created On:24/07/2024
        /// </summary>
        public void ShowGridViewDetails()
        {
            DataSet ds_grid = new DataSet();
            Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            ds_grid = appointment_BL.ShowGridViewDetailsBL();
            AppointmentGridView.DataSource = ds_grid;
            AppointmentGridView.DataBind();
            AppointmentGridView.UseAccessibleHeader = true;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string contactNumber = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(contactNumber))
            {
                Response.Write("<script>alert('Please enter a contact number to search.');</script>");
                return;
            }
            try
            {
                Add_Appointment_BL appointmentBL = new Add_Appointment_BL();
                DataSet patientData = appointmentBL.GetPatientByContactNumberBL(contactNumber);

                if (patientData != null && patientData.Tables.Count > 0 && patientData.Tables[0].Rows.Count > 0)
                {
                    //DataRow patientRow = patientData.Tables[0].Rows[0];
                    ////txtFName.Text = patientRow["FirstName"].ToString();
                    ////txtLName.Text = patientRow["LastName"].ToString();
                    //ddPName.SelectedValue= patientRow["FullName"].ToString();
                    //int patientId = Convert.ToInt32(patientRow["PatientID"]);

                    //txtNumber.Text = patientRow["ContactNumber"].ToString();
                    //string gender = patientRow["Gender"].ToString();
                    //if (gender == "Male")
                    //{
                    //    rbMale.Checked = true;
                    //}
                    //else if (gender == "Female")
                    //{
                    //    rbFemale.Checked = true;
                    //}
                    //ViewState["PatientID"] = patientId;
                    ddPName.DataSource = patientData.Tables[0];
                    ddPName.DataTextField = "FullName"; // Display full name
                    ddPName.DataValueField = "PatientID"; // Store Patient ID
                    ddPName.DataBind();
                    ddPName.Items.Insert(0, new ListItem("Select Patient Name", ""));
                    //lblPatientId.Text= patientId.ToString();
                    DataRow patientRow = patientData.Tables[0].Rows[0];
                    lblPatientId.Text = patientRow["PatientID"].ToString();
                    btnAddDentalHistory.Enabled = true;
                }
                else
                {
                    Response.Write("<script>alert('No patient found with the provided contact number. Please add the patient.');</script>");
                    // Clear patient-related fields
                    ClearPatientInfo();
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
            }
        }
        private void ClearPatientInfo()
        {
            // Clear dropdown and other patient-related fields
            ddPName.Items.Clear();
            ddPName.Items.Insert(0, new ListItem("Select Patient Name", ""));
            lblPatientId.Text = "";
            
        }
        protected void btnAddPatient_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddPatients.aspx");
        }
        protected void btnTreatmentDetails_Click(object sender, EventArgs e)
        {
            Add_Appointment_BL add = new Add_Appointment_BL();
            LinkButton btn = (LinkButton)sender;
            int appointmentID = Convert.ToInt32(btn.CommandArgument);
            var appointmentDetails = add.GetAppointmentDetailsBL(appointmentID);
            if (appointmentDetails != null && appointmentDetails.Tables.Count > 0 && appointmentDetails.Tables[0].Rows.Count > 0)
            {
                DataRow row = appointmentDetails.Tables[0].Rows[0];
                string patientName = row["PatientName"].ToString();
                string doctorName = row["DoctorName"].ToString();
                string patientId = row["PatientId"].ToString();
                string doctorId = row["DoctorId"].ToString();

                string url = $"AddTreatmentDetails.aspx?AppointmentID={appointmentID}&PatientName={HttpUtility.UrlEncode(patientName)}&DoctorName={HttpUtility.UrlEncode(doctorName)}&PatientId={HttpUtility.UrlEncode(patientId)}&DoctorId={HttpUtility.UrlEncode(doctorId)}";
                Response.Redirect(url);
            }
            else
            {
                Response.Write("<script>alert('No details found for the selected appointment.');</script>");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();
        }
        private void clearForm()
        {
            txtDate.Text = "";
            txtEndTime.Text = "";
            txtStartTime.Text = "";
            txtSearch.Text = "";
            //txtNumber.Text = "";
            //txtFName.Text = "";
            //txtLName.Text = "";
            ddPName.SelectedIndex = -1;
            ddBName.SelectedIndex = -1;
            ddDoctor.SelectedIndex = -1;
            ddTreatment.SelectedIndex = -1;
            if (btnSave.Text == "Update")
            {
                btnSave.Text = "Save";
            }
        }
            protected void btnAddDentalHistory_Click(object sender, EventArgs e)
        {
            if (lblPatientId.Text != null)
            {
                //string patientId = lblPatientId.Text;
                int patientId = Convert.ToInt32(lblPatientId.Text);
                string url = $"Add_Patient_DentalHistory.aspx?PatientID={patientId}";
                Response.Redirect(url);
            }
            else
            {
                Response.Write("<script>alert('PatientID not found.');</script>");
            }

            
        }

        protected void AppointmentGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "View")
            {
                int AppointmentId = Convert.ToInt32(e.CommandArgument);
                ViewAppointmentInfo(AppointmentId);
                SetFieldsReadOnly(true);

            }
            if (e.CommandName == "EditInfo")
            {
                int appointmentId = Convert.ToInt32(e.CommandArgument);
                ViewState["AppointmentID"] = appointmentId;
                ViewAppointmentInfo(appointmentId);
                SetFieldsReadOnly(false);
                btnSave.Text = "Update";
            }
            if (e.CommandName == "PatientRecord")
            { 
                int PatientId= Convert.ToInt32(e.CommandArgument);
                lblPatientId.Text = PatientId.ToString();
                    
                string url = $"PatientRecord.aspx?PatientID={PatientId}";
                Response.Redirect(url);
            }
        }
        private void ViewAppointmentInfo(int AppointmentId)
        {
            try
            {
                Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
                DataSet ds = appointment_BL.ViewAppointmentInfoBL(AppointmentId);
                if (ds.Tables.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    //txtNumber.Text = row["ContactNumber"].ToString();
                    //txtFName.Text = row["FirstName"].ToString();
                    //txtLName.Text = row["LastName"].ToString();
                    txtSearch.Text= row["ContactNumber"].ToString();
                    lblPatientId.Text = row["PatientId"].ToString();
                    txtDate.Text =  Convert.ToDateTime(row["AppointmentDate"]).ToString("yyyy-MM-dd");
                    txtStartTime.Text= row["StartTime"].ToString();
                    txtEndTime.Text= row["EndTime"].ToString();
                    txtSearch.Text= row["ContactNumber"].ToString();
                    //string gender = row["Gender"].ToString();
                    //if (gender == "Male")
                    //{
                    //    rbMale.Checked = true;
                    //}
                    //else if (gender == "Female")
                    //{
                    //    rbFemale.Checked = true;
                    //}
                    //ddPName.SelectedValue = row["PatientId"].ToString();
                    BindTreatmentDetailsDrodown();
                    ddTreatment.SelectedValue = row["TreatmentNameID"].ToString();
                    BindDentistDropdown();
                    ddDoctor.Text= row["DoctorId"].ToString();
                    BindBranchDropdown();
                    ddBName.Text = row["BranchLocation"].ToString();
                    if (row["PatientId"] != DBNull.Value)
                    {
                        // Ensure the dropdown list is populated before setting the value
                        if (ddPName.Items.Count > 1)
                        {
                            ddPName.SelectedValue = row["PatientId"].ToString();
                        }
                    }
                    SetFieldsReadOnly(true);
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void SetFieldsReadOnly(bool isReadOnly)
        {
            txtSearch.ReadOnly = isReadOnly;
            //txtFName.ReadOnly = isReadOnly;
            //txtLName.ReadOnly = isReadOnly;
            //txtNumber.ReadOnly = isReadOnly;
            ddPName.Enabled = !isReadOnly;
            txtStartTime.ReadOnly = isReadOnly;
            txtEndTime.ReadOnly = isReadOnly;
            txtDate.ReadOnly = isReadOnly;
            ddBName.Enabled = !isReadOnly;
            ddDoctor.Enabled = !isReadOnly;
            ddTreatment.Enabled = !isReadOnly;
        }
        public bool ValidateInput()
        {
            bool isValid = true;
            lblError.Text = "";

            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                isValid = false;
                lblError.Text += "Please enter Patient Contact No.<br/>";
            }

            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                isValid = false;
                lblError.Text += "Please select appointment date.<br/>";
            }

            if (string.IsNullOrWhiteSpace(txtStartTime.Text))
            {
                isValid = false;
                lblError.Text += "Please enter start time.<br/>";
            }
            if (string.IsNullOrWhiteSpace(txtEndTime.Text))
            {
                isValid = false;
                lblError.Text += "Please enter start time.<br/>";
            }

            if (ddBName.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select a branch name.<br/>";
            }

            if (ddDoctor.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select a doctor.<br/>";
            }

            if (ddTreatment.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select a Treatment.<br/>";
            }

            lblError.Visible = !isValid;

            return isValid;
        }

    }
}