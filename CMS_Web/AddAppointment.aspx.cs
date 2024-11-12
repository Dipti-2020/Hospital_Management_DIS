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
                BindDurationDropdown();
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
                    //string startTimeInput = txtStartTime.Text.Trim();
                    //TimeSpan startTime;
                    //if (!TimeSpan.TryParse(startTimeInput, out startTime))
                    //{
                    //    Response.Write("<script>alert('Please enter a valid start time.');</script>");
                    //    return;
                    //}

                    //// Get selected duration from dropdown
                    //int duration = 0;
                    //if (!int.TryParse(ddDuration.SelectedValue, out duration))
                    //{
                    //    Response.Write("<script>alert('Please select a valid duration.');</script>");
                    //    return;
                    //}

                    //// Calculate end time
                    //TimeSpan endTime = startTime.Add(TimeSpan.FromMinutes(duration));
                    //appointment_Entity.StartTime = startTime;
                    //appointment_Entity.EndTime = endTime;
                    TimeSpan startTime, endTime;

                    if (TimeSpan.TryParse(txtStartTime.Text, out startTime))
                    {
                        appointment_Entity.StartTime = startTime;

                        // Calculate end time if duration is set
                        if (ddDuration.SelectedIndex > 0 && int.TryParse(ddDuration.SelectedValue, out int duration))
                        {
                            endTime = startTime.Add(TimeSpan.FromMinutes(duration));
                            appointment_Entity.EndTime = endTime;
                        }
                        else
                        {
                            // If no duration is selected, you can set a default or keep it empty
                            appointment_Entity.EndTime = TimeSpan.Zero; // or set to a default value
                        }
                    }
                    else
                    {
                        Response.Write("<script>alert('Please enter a valid start time.');</script>");
                        return;
                    }
                    appointment_Entity.patientID = Convert.ToInt32(ddPName.SelectedValue);
                    appointment_Entity.BranchLocation = ddBName.SelectedValue;
                    appointment_Entity.FirstName = ddPName.SelectedValue;
                    appointment_Entity.ContactNumber = txtSearch.Text;
                    appointment_Entity.AppointmentDate = DateTime.Parse(txtDate.Text);
                    //appointment_Entity.StartTime = TimeSpan.Parse(txtStartTime.Text);
                    //appointment_Entity.EndTime = TimeSpan.Parse(txtEndTime.Text);
                    appointment_Entity.TreatmentNameID = Convert.ToInt32(ddTreatment.SelectedValue);
                    appointment_Entity.DoctorInChargeID = Convert.ToInt32(ddDoctor.SelectedValue);
                    appointment_Entity.CreatedBy = "admin";
                    lblPatientId.Text = ddPName.SelectedValue;
                    appointment_Entity.TreatmentStatus = string.IsNullOrEmpty(appointment_Entity.TreatmentStatus) ? "No treatment details" : appointment_Entity.TreatmentStatus;
                    bool isEditing = btnSave.Text != "Save";
                    int currentAppointmentId = isEditing ? Convert.ToInt32(ViewState["AppointmentID"]) : 0;
                    int isAvailable = appointment_BL.CheckDoctorAvailability(appointment_Entity.DoctorInChargeID, appointment_Entity.AppointmentDate, appointment_Entity.StartTime, appointment_Entity.EndTime, currentAppointmentId);
                    if (isAvailable>0)
                    {
                        Response.Write("<script>alert('This doctor is already booked for the selected date and time. Please choose another time.');</script>");
                        return;
                    }
                    
                    if (!isEditing)
                    {
                        appointment_Entity.CreatedDate = DateTime.Now;
                        appointment_BL.SaveAppointmentDetailsBL(appointment_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Appointment added succsessfully!');", true);
                        btnAddDentalHistory.Enabled = false;
                    }
                    else
                    {

                        appointment_Entity.AppointmentID = currentAppointmentId;
                        appointment_Entity.UpdatedDate = DateTime.Now;
                        appointment_BL.UpdateAppointmentDetailsBL(appointment_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Appointment updated successfully!');", true);
                        btnSave.Text = "Save";
                        txtSearch.Enabled = true;
                        //btnSearch.Enabled = true;
                        
                    }
                    clearForm();
                    //ddPName.SelectedIndex = -1; // Or set to 0 if you have a default item
                    ddPName.Enabled = false;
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
        public void BindDurationDropdown()
        {
            DataSet DurationDD = new DataSet();
            Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            try
            {
                DurationDD = appointment_BL.BindDurationDrodownBL();
                if (DurationDD != null && DurationDD.Tables.Count > 0 && DurationDD.Tables[0].Rows.Count > 0)
                {
                    ddDuration.DataSource = DurationDD.Tables[0];
                    ddDuration.DataTextField = "duration";
                    ddDuration.DataValueField = "duration";
                    ddDuration.DataBind();
                    ddDuration.Items.Insert(0, new ListItem("Duration(min)", ""));
                }
                else
                {
                    ddDuration.Items.Clear();
                    ddDuration.Items.Insert(0, new ListItem("Not avaiable", ""));
                }

            }
            catch (Exception ex)
            {
                ex.ToString();  
            }
            finally
            {
                DurationDD.Dispose();
            }
        }
        /// <summary>
        /// Function used to bind the branch dropdown
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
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
        /// <summary>
        /// Function used to bind the treatment details dropdown
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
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
        /// <summary>
        /// Function used to search the patient by contact no
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void btnSearch_Click(object sender, EventArgs e)
        //{

        //    string contactNumber = txtSearch.Text.Trim();

        //    if (string.IsNullOrEmpty(contactNumber))
        //    {
        //        Response.Write("<script>alert('Please enter a contact number to search.');</script>");
        //        return;
        //    }
        //    try
        //    {
        //        Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
        //        bool patientExists = appointment_BL.CheckPatientExistenceBL(contactNumber);

        //        if (!patientExists)
        //        {

        //            lblShow.Text = "Patient doesn't exist.";
        //            lblShow.Visible = true;
        //            ddPName.SelectedIndex = -1;
        //            ddPName.Enabled = false;
        //            DisableControls();

        //        }
        //        else
        //        {
        //            lblShow.Visible = false;
        //            ddPName.Enabled = true;
        //            DisableControls();
        //            BindPatientNameDrodown(contactNumber);
        //        }

        //    }

        //    catch (Exception ex)
        //    {
        //        Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
        //    }
        //}

        private void DisableControls()
        {
          
            btnAddDentalHistory.Enabled = false;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            txtDate.Enabled = false;
            txtStartTime.Enabled = false;
            txtEndTime.Enabled = false;
            ddBName.SelectedIndex = 0;
            ddBName.Enabled = false;
            ddDuration.Enabled = false;
            ddDuration.SelectedIndex = 0;
            ddDoctor.SelectedIndex = 0;
            ddDoctor.Enabled = false;
            ddTreatment.SelectedIndex = 0;
            ddTreatment.Enabled = false;
        }
        private void EnableControls()
        {
            btnAddDentalHistory.Enabled = true;
            txtDate.Enabled = true;
            txtStartTime.Enabled = true;
            txtEndTime.Enabled = true;
            ddBName.Enabled = true;
            ddDoctor.Enabled = true;
            ddDuration.Enabled= true;
            ddTreatment.Enabled = true;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
        }
        /// <summary>
        /// Function used to bind the patient name
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="ContactNo"></param>
        //public void BindPatientNameDrodown(string ContactNo)
        //{
        //    DataSet ds_Details = new DataSet();
        //    Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
        //    try
        //    {
        //        ds_Details = appointment_BL.GetPatientByContactNumberBL(ContactNo);
        //        ddPName.DataSource = ds_Details;
        //        ddPName.DataTextField = "FullName"; 
        //        ddPName.DataValueField = "PatientID"; 
        //        ddPName.DataBind();
        //        ddPName.Items.Insert(0, new ListItem("Select Patient Name", ""));
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    finally
        //    {
        //        ds_Details.Dispose();
        //    }
        //}

        public void BindPatientDetailsDropdown(string contactNo, string firstName, string middleName, string lastName)
        {
            DataSet ds_Details = new DataSet();
            Add_Appointment_BL fileBL = new Add_Appointment_BL();
            try
            {
                //DataTable dt = new DataTable();
                //dt.Columns.Add("FullNameContact", typeof(string));
                //dt.Columns.Add("PatientID", typeof(int));  // Assuming PatientID is an integer

                //// Concatenate the patient name and contact number
                //string fullNameContact = $"{firstName} {middleName} {lastName} - {contactNo}";

                //// Create a new row for the DataTable
                //DataRow row = dt.NewRow();
                //row["FullNameContact"] = fullNameContact;
                //row["PatientID"] = lblPatientId.Text;  // Assuming you have the PatientID already set
                //dt.Rows.Add(row);

                ds_Details = fileBL.BindPatientDetailsBL(contactNo, firstName, middleName, lastName);

                ddPName.DataSource = ds_Details;
                ddPName.DataTextField = "FullNameContact";  
                ddPName.DataValueField = "PatientID";    
                ddPName.DataBind();
                ddPName.Items.Insert(0, new ListItem("Select Patient Name", ""));
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
            }
            finally
            {
                ds_Details.Dispose();
            }
        }
        private void ClearPatientInfo()
        {
            ddPName.Items.Clear();
            ddPName.Items.Insert(0, new ListItem("Select Patient Name", ""));
            lblPatientId.Text = "";
           
        }
        /// <summary>
        /// Function to redierct the add patient screen
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnAddPatient_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddPatients.aspx");
        }
        /// <summary>
        /// Function used to go to the treatment screen
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
                string treatmentplan = row["TreatmentPlanName"].ToString();
                string patientId = row["PatientId"].ToString();
                string doctorId = row["DoctorId"].ToString();
                string treatmentplanId= row["TreatmentNameID"].ToString();

                string url = $"AddTreatmentDetails.aspx?AppointmentID={appointmentID}&PatientName={HttpUtility.UrlEncode(patientName)}&DoctorName={HttpUtility.UrlEncode(doctorName)}&PatientId={HttpUtility.UrlEncode(patientId)}&DoctorId={HttpUtility.UrlEncode(doctorId)}&TreatmentPlanName={HttpUtility.UrlEncode(treatmentplan)}&TreatmentNameID={HttpUtility.UrlEncode(treatmentplanId)}";
                Response.Redirect(url);
            }
            else
            {
                Response.Write("<script>alert('No details found for the selected appointment.');</script>");
            }
        }
        /// <summary>
        /// Function used to clear the field
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();
        }
        private void clearForm()
        {
            ddDuration.SelectedIndex = -1;
            txtDate.Text = "";
            txtEndTime.Text = "";
            txtStartTime.Text = "";
            txtSearch.Text = "";
            ddPName.SelectedIndex = -1;
            ddBName.SelectedIndex = -1;
            ddDoctor.SelectedIndex = -1;
            ddTreatment.SelectedIndex = -1;

            if (btnSave.Text == "Update")
            {
                btnSave.Text = "Save";
            }
            lblError.Text = "";
            lblError.Visible = false;
            lblShow.Text = "";
         }
            protected void btnAddDentalHistory_Click(object sender, EventArgs e)
            {
            string patientId = ddPName.SelectedValue;
            //if (lblPatientId.Text != string.Empty)
            //{
            //    string patientId = lblPatientId.Text;
                //int patientId = Convert.ToInt32(lblPatientId.Text);
                string url = $"Add_Patient_DentalHistory.aspx?PatientID={patientId}";
                Response.Redirect(url);
            //}
            //else
            //{
            //    Response.Write("<script>alert('PatientID not found.');</script>");
            //}            
        }

        protected void AppointmentGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "View")
            {
                int AppointmentId = Convert.ToInt32(e.CommandArgument);
                ViewAppointmentInfo(AppointmentId);
                SetFieldsReadOnly(true);
                btnSave.Enabled = false;
                btnCancel.Enabled = false;
                //btnSearch.Enabled = false;
                ddDuration.Visible = false;
                btnAddDentalHistory.Enabled = false;
            }
            if (e.CommandName == "EditInfo")
            {
                int appointmentId = Convert.ToInt32(e.CommandArgument);
                ViewState["AppointmentID"] = appointmentId;
                ViewAppointmentInfo(appointmentId);
                SetFieldsReadOnly(false);
                btnSave.Text = "Update";
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
                //btnSearch.Enabled = false;
                ddDuration.Visible = true;
                txtSearch.Enabled = false;
                btnAddDentalHistory.Enabled = true;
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

                    string firstName = row.Table.Columns.Contains("FirstName") ? row["FirstName"].ToString() : string.Empty;
                    string middleName = row.Table.Columns.Contains("MiddleName") ? row["MiddleName"].ToString() : string.Empty;
                    string lastName = row.Table.Columns.Contains("LastName") ? row["LastName"].ToString() : string.Empty;
                    string contactNumber = row.Table.Columns.Contains("ContactNumber") ? row["ContactNumber"].ToString() : string.Empty;

                    txtSearch.Text= row["ContactNumber"].ToString();
                    lblPatientId.Text = row["PatientId"].ToString();
                    txtDate.Text =  Convert.ToDateTime(row["AppointmentDate"]).ToString("yyyy-MM-dd");
                    txtStartTime.Text= row["StartTime"].ToString();
                    txtEndTime.Text= row["EndTime"].ToString();
                    txtSearch.Text= row["ContactNumber"].ToString();
                    BindTreatmentDetailsDrodown();
                    ddTreatment.SelectedValue = row["TreatmentNameID"].ToString();
                    BindDentistDropdown();
                    ddDoctor.Text= row["DoctorId"].ToString();
                    BindBranchDropdown();
                    ddBName.Text = row["BranchLocation"].ToString();
                    //BindPatientNameDrodown(txtSearch.Text);
                    //if (row["PatientId"] != DBNull.Value)
                    //{
                    //    // Ensure the dropdown list is populated before setting the value
                    //    if (ddPName.Items.Count > 1)
                    //    {
                    //ddPName.SelectedValue = row["PatientId"].ToString();
                    //    }
                    //}
                    BindPatientDetailsDropdown(contactNumber,firstName, middleName, lastName);

                    // Set the selected value of the patient dropdown
                    //if (row["PatientId"] != DBNull.Value)
                    //{
                    ddPName.SelectedValue = row["PatientID"].ToString();
                    //}
                    SetFieldsReadOnly(true);
                    //txtSearch.ReadOnly = true;
                    //btnSearch.Enabled = false;
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void SetFieldsReadOnly(bool isReadOnly)
        {
            txtSearch.ReadOnly = isReadOnly; 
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
            lblError.Text = string.Empty;
            bool isValid = true;
            //lblError.Text = "";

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
            //if (string.IsNullOrWhiteSpace(txtEndTime.Text))
            //{
            //    isValid = false;
            //    lblError.Text += "Please enter end time.<br/>";
            //}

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

        protected void ddPName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddPName.SelectedValue == "")
            //{
            //    // Disable the button if "Select Patient Name" is selected
            //    btnAddDentalHistory.Enabled = false;
            //    DisableControls();
            //}
            //else
            //{
            //    // Enable the button for any valid selection
            //    btnAddDentalHistory.Enabled = true;
            //    EnableControls();
            //}
            if (string.IsNullOrEmpty(ddPName.SelectedValue))
            {
                DisableControls(); // Disable all controls
            }
            else
            {

                EnableControls(); // Enable all controls
            }
        }

        //protected void txtStartTime_TextChanged(object sender, EventArgs e)
        //{
        //    string startTimeInput = txtStartTime.Text.Trim();
        //    DateTime startTime;
        //    if (startTimeInput.Length == 5 && startTimeInput[2] == ':')
        //    {
        //        if (DateTime.TryParse(startTimeInput, out startTime))
        //        {
        //            DateTime endTime = startTime.AddMinutes(30);
        //            txtEndTime.Text = endTime.ToString("HH:mm");
        //        }
        //        else
        //        {
        //            txtEndTime.Text = string.Empty;
        //            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter a valid start time.');", true);
        //        }
        //    }
        //}

        //protected void ddDuration_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string startTimeInput = txtStartTime.Text.Trim();
        //    DateTime startTime;

        //    // Validate the start time input
        //    if (startTimeInput.Length == 5 && startTimeInput[2] == ':')
        //    {
        //        if (DateTime.TryParse(startTimeInput, out startTime))
        //        {
        //            // Get selected duration from dropdown
        //            int duration = 0;
        //            if (int.TryParse(ddDuration.SelectedValue, out duration))
        //            {
        //                // Calculate end time
        //                DateTime endTime = startTime.AddMinutes(duration);
        //                txtEndTime.Text = endTime.ToString("HH:mm");
        //            }
        //        }
        //        else
        //        {
        //            txtEndTime.Text = string.Empty;
        //            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter a valid start time.');", true);
        //        }
        //    }
        //}

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //string contactNumber = txtSearch.Text.Trim();

            //if (string.IsNullOrEmpty(contactNumber))
            //{
            //    Response.Write("<script>alert('Please enter a contact number to search.');</script>");
            //    return;
            //}
            //try
            //{
            //    Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            //    bool patientExists = appointment_BL.CheckPatientExistenceBL(contactNumber);

            //    if (!patientExists)
            //    {

            //        lblShow.Text = "Patient doesn't exist.";
            //        lblShow.Visible = true;
            //        ddPName.SelectedIndex = -1;
            //        ddPName.Enabled = false;
            //        DisableControls();

            //    }
            //    else
            //    {
            //        lblShow.Visible = false;
            //        ddPName.Enabled = true;
            //        DisableControls();
            //        BindPatientNameDrodown(contactNumber);
            //    }

            //}

            //catch (Exception ex)
            //{
            //    Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
            //}

            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                Response.Write("<script>alert('Please enter a search term.');</script>");
                return;
            }

            try
            {
                Add_Appointment_BL fileBL = new Add_Appointment_BL();

                bool patientExists = false;
                if (IsValidContactNumber(searchText))
                {
                    patientExists = fileBL.CheckPatientExistenceBL(searchText, null, null, null);
                }
                else
                {
                    string[] nameParts = searchText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string firstName = nameParts.Length > 0 ? nameParts[0] : null;
                    string middleName = nameParts.Length > 1 ? nameParts[1] : null;
                    string lastName = nameParts.Length > 2 ? nameParts[2] : null;
                    patientExists = fileBL.CheckPatientExistenceBL(null, firstName, middleName, lastName);
                }
                if (!patientExists)
                {
                    lblShow.Text = "Patient doesn't exist.";
                    lblShow.Visible = true;
                    ddPName.SelectedIndex = -1;
                    ddPName.Enabled = false;
                    DisableControls();
                }
                else
                {
                    lblShow.Visible = false;
                    ddPName.Enabled = true;
                    if (IsValidContactNumber(searchText))
                    {
                        BindPatientDetailsDropdown(searchText, null, null, null);
                    }

                    else
                    {
                        string[] nameParts = searchText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        string firstName = nameParts.Length > 0 ? nameParts[0] : null;
                        string middleName = nameParts.Length > 1 ? nameParts[1] : null;
                        string lastName = nameParts.Length > 2 ? nameParts[2] : null;
                        BindPatientDetailsDropdown(null, firstName, middleName, lastName);
                    }
                    DisableControls();
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
            }
        }

        private bool IsValidContactNumber(string searchText)
        {
            return searchText.All(char.IsDigit);
        }
    }
}