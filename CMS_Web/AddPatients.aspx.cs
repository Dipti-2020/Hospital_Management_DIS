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
    public partial class AddPatients : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                BindKnowAboutUsDropdDown();
                BindGenderDropdDown();
                BindMaritalDropdDown();
                BindCountryDropdown();
                showCountry(1);
                BindStateDropdDown(1);
                showState(11);
                BindCitiesDropDown(11);
                showCiti(18);
                ShowGridViewDetails();
            }
        }
        /// <summary>
        /// This function is used to save the patient details
        /// Craeted By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                CalculateAge();
                Add_Patient_Entity patient_Entity = new Add_Patient_Entity();
                Add_Patient_BL patient_BL = new Add_Patient_BL();
                try
                {
                    patient_Entity.FirstName = txtFName.Text;
                    patient_Entity.MiddleName = txtMName.Text;
                    patient_Entity.LastName = txtLName.Text;
                    if (DateTime.TryParse(txtBirthDate.Text, out DateTime dob))
                    {
                        if (dob.Date == DateTime.Today)
                        {
                            Response.Write("<script>alert('Date of Birth cannot be the current date.');</script>");
                            return;
                        }
                        patient_Entity.DOB = dob;
                    }
                    else if (string.IsNullOrEmpty(txtBirthDate.Text))
                    {
                        patient_Entity.DOB = null;
                    }
                    else
                    {
                        Response.Write("<script>alert('Invalid Date of Birth format.');</script>");
                        return;
                    }
                    if (int.TryParse(txtAge.Text, out int age))
                    {
                        patient_Entity.Age = age;
                    }
                    else
                    {
                        patient_Entity.Age = null;
                    }
                    if (int.TryParse(ddAbout.SelectedValue, out int knowAboutUsID))
                    {
                        patient_Entity.KnowAboutUsID = knowAboutUsID;
                    }
                    else
                    {
                        patient_Entity.KnowAboutUsID = null; 
                    }
                    if (int.TryParse(ddMarital.SelectedValue, out int maritalStatusId))
                    {
                        patient_Entity.Marital= maritalStatusId;
                    }
                    else
                    {
                        patient_Entity.Marital = null;
                    }
                    patient_Entity.Email = txtEmail.Text;
                    patient_Entity.ContactNumber = txtNumber.Text;
                    patient_Entity.Profession = txtProfession.Text;
                    patient_Entity.Notes = txtNotes.Text;
                    //patient_Entity.Gender = rbMale.Checked ? "Male" : "Female";
                    //patient_Entity.GenderId = Convert.ToInt32(ddGender.SelectedValue);
                    //patient_Entity.IdentificationNumber = txtIdentification.Text;
                    patient_Entity.Address = txtAddress.Text;
                    //patient_Entity.CityName = ddCity.SelectedValue;
                    //patient_Entity.StateID = Convert.ToInt32(ddState.SelectedValue);
                    patient_Entity.CountryID = Convert.ToInt32(ddCountry.SelectedValue);
                    patient_Entity.EmerContactName = txtName.Text;
                    //patient_Entity.EmerContactNo = txtENumber.Text;
                    patient_Entity.CreatedBy = "Admin";
                    //patient_Entity.Allergies = cbAllergies.Checked ? "Yes" : "No";
                    //patient_Entity.Marital= Convert.ToInt32(ddMarital.SelectedValue);

                    patient_Entity.GenderId = ddGender.SelectedIndex > 0 ? Convert.ToInt32(ddGender.SelectedValue) : (int?)null;
                    patient_Entity.IdentificationNumber = string.IsNullOrWhiteSpace(txtIdentification.Text) ? null : txtIdentification.Text;
                    patient_Entity.CityName = ddCity.SelectedIndex > 0 ? ddCity.SelectedValue : null;
                    patient_Entity.StateID = ddState.SelectedIndex > 0 ? Convert.ToInt32(ddState.SelectedValue) : (int?)null;
                    patient_Entity.EmerContactNo = string.IsNullOrWhiteSpace(txtENumber.Text) ? null : txtENumber.Text;
                    if (btnSave.Text == "Save")
                    {
                        string message = patient_BL.CheckPatientExistenceBL(patient_Entity.FirstName, patient_Entity.ContactNumber);
                        if (message.Contains("Patient already exists"))
                        {

                            lblError.Text = message;
                            lblError.Visible = true;
                            return;
                        }
                        patient_Entity.CreatedDate = DateTime.Now;
                        patient_BL.SavePatientDetailsBL(patient_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Patient added successfully!');", true);
                    }
                    else
                    {
                        patient_Entity.PatientID = Convert.ToInt32(ViewState["PatientID"]);
                        patient_Entity.UpdatedDate = DateTime.Now;
                        patient_BL.UpdatePatientDetailsBL(patient_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Patient updated successfully!');", true);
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
        /// Function used to validate the mendatory field
        /// </summary>
        /// <returns></returns>
        public bool ValidateInput()
        {
            lblError.Text = string.Empty;
            bool isValid = true;

                if (string.IsNullOrWhiteSpace(txtFName.Text))
                {
                    isValid = false;
                    lblError.Text += "First Name is required.<br/>";
                }
                if (string.IsNullOrWhiteSpace(txtNumber.Text) || !System.Text.RegularExpressions.Regex.IsMatch(txtNumber.Text, @"^\d{10}$"))
                {
                    isValid = false;
                    lblError.Text += "Contact number is required and must be a 10-digit number.<br/>";
                }
                //if (string.IsNullOrWhiteSpace(txtENumber.Text) || !System.Text.RegularExpressions.Regex.IsMatch(txtENumber.Text, @"^\d{10}$"))
                //{
                //    isValid = false;
                //    lblError.Text += "Emergency contact number is required and must be a 10-digit number.<br/>";
                //}
                if (txtNumber.Text == txtENumber.Text)
                {
                    isValid = false;
                    lblError.Text += "Contact number and emergency contact number must be different.<br/>";
                }
            //if (!rbMale.Checked && !rbFemale.Checked)
            //{
            //isValid = false;
            //lblError.Text += "Gender is required.<br/>";
            //}
                //if (ddGender.SelectedIndex <= 0)
                //{
                //    isValid = false;
                //    lblError.Text += "Please select Gender dropdown.<br/>";
                //}
               
                //if (string.IsNullOrWhiteSpace(txtIdentification.Text))
                //    {
                //        isValid = false;
                //        lblError.Text += "Identification no is required.<br/>";
                //    }
                if (ddCountry.SelectedIndex <= 0)
                {
                    isValid = false;
                    lblError.Text += "Please select Country dropdown.<br/>";
                }
                //if (ddState.SelectedIndex <= 0)
                //{
                //    isValid = false;
                //    lblError.Text += "Please select state dropdown.<br/>";
                //}
                //if (ddCity.SelectedIndex <= 0)
                //{
                //    isValid = false;
                //    lblError.Text += "Please select city dropdown.<br/>";
                //}
                lblError.Visible = !isValid;
                return isValid;
        }
        private bool validateTime(string dateInString)
        {
            DateTime temp;
            string format = "yyyy-MM-dd";
            DateTime minDate = new DateTime(1911, 1, 1);

            if (DateTime.TryParseExact(dateInString, format, null, System.Globalization.DateTimeStyles.None, out temp))
            {
                if (temp > minDate)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// This function used to bind the about us dropdown
        /// Craeted By:Diptimayee
        /// Created On:25/07/2024
        /// </summary>
        public void BindKnowAboutUsDropdDown()
        {
            DataSet ds_About = new DataSet();
            Add_Patient_BL patient_BL= new Add_Patient_BL();
            try
            {
                ds_About = patient_BL.BindKnowAboutUsDrodownBL();
                ddAbout.DataSource = ds_About;
                ddAbout.DataTextField = "Description";
                ddAbout.DataValueField = "Id";
                ddAbout.DataBind();
                ddAbout.Items.Insert(0, new ListItem("   - Select -    ", ""));
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_About.Dispose();
            }
        }
        public void BindGenderDropdDown()
        {
            DataSet ds_About = new DataSet();
            Add_Patient_BL patient_BL = new Add_Patient_BL();
            try
            {
                ds_About = patient_BL.BindGenderDrodownBL();
                ddGender.DataSource = ds_About;
                ddGender.DataTextField = "GenderName";
                ddGender.DataValueField = "GenderId";
                ddGender.DataBind();
                ddGender.Items.Insert(0, new ListItem("Select Gender", ""));
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_About.Dispose();
            }
        }
        public void BindMaritalDropdDown()
        {
            DataSet ds_About = new DataSet();
            Add_Patient_BL patient_BL = new Add_Patient_BL();
            try
            {
                ds_About = patient_BL.BindMaritalDrodownBL();
                ddMarital.DataSource = ds_About;
                ddMarital.DataTextField = "StatusName";
                ddMarital.DataValueField = "MaritalStatusID";
                ddMarital.DataBind();
                ddMarital.Items.Insert(0, new ListItem("Select Marital Status", ""));
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_About.Dispose();
            }
        }
        /// <summary>
        /// This function used to bind the country dropdown
        /// Craeted By:Diptimayee
        /// </summary>
        public void BindCountryDropdown()
        {
            DataSet CountryDD = new DataSet();
            Add_Patient_BL patient_BL=new Add_Patient_BL();
            try
            {
                CountryDD = patient_BL.BindCountryDrodownBL();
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
        /// Created On:28/07/2024
        /// </summary>
        /// <param name="countryid"></param>
        public void BindStateDropdDown(int countryid)
        {
            DataSet ds_states = new DataSet();
            Add_Patient_BL patient_BL=new Add_Patient_BL();
            try
            {
                ds_states = patient_BL.BindStateDrodownBL(countryid);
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
            Add_Patient_BL patient_BL = new Add_Patient_BL();
            try
            {
                ds_cities = patient_BL.BindCityDrodownBL(StateId);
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
        /// Function used to show the countryname for countryid=1
        /// </summary>
        /// <param name="cId"></param>
        public void showCountry(int cId)
        {
            DataSet ds_country = new DataSet();
            Add_Patient_BL patient_BL = new Add_Patient_BL();
            try
            {
                ds_country = patient_BL.showCountryBL(cId);
                if (ds_country.Tables.Count > 0 && ds_country.Tables[0].Rows.Count > 0)
                { 
                    DataRow row = ds_country.Tables[0].Rows[0];
                    ddCountry.SelectedValue= row["CountryId"].ToString();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_country.Dispose();
            }
        }
        /// <summary>
        /// Function used to show the paticular state name
        /// </summary>
        /// <param name="stateId"></param>
        public void showState(int stateId)
        {
            DataSet ds_state = new DataSet();
            Add_Patient_BL patient_BL = new Add_Patient_BL();
            try
            {
                ds_state = patient_BL.showStateBL(stateId);
                if (ds_state.Tables.Count > 0 && ds_state.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds_state.Tables[0].Rows[0];
                    ddState.SelectedValue = row["StateID"].ToString();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_state.Dispose();
            }
        }
        /// <summary>
        /// Function used to show the particular citi name
        /// </summary>
        /// <param name="citiId"></param>
        public void showCiti(int citiId)
        {
            DataSet ds_citi = new DataSet();
            Add_Patient_BL patient_BL = new Add_Patient_BL();
            try
            {
                ds_citi = patient_BL.showCitiBL(citiId);
                if (ds_citi.Tables.Count > 0 && ds_citi.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds_citi.Tables[0].Rows[0];
                    ddCity.SelectedValue = row["CityName"].ToString();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_citi.Dispose();
            }
        }

        /// <summary>
        /// This function is used to delete the row
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void PatientGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        //{
        //    Add_Patient_BL patient_BL = new Add_Patient_BL();
        //    try
        //    {
        //        int rowIndex = e.RowIndex;
        //        int id = Convert.ToInt32(PatientGridView.DataKeys[rowIndex].Value);
        //        patient_BL.DeletePatientDetailsBL(id);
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
        /// This function is used to show the grid view details
        /// Craeted By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        public void ShowGridViewDetails()
        {
            DataSet ds_grid = new DataSet();
            Add_Patient_BL patient_BL = new Add_Patient_BL();
            ds_grid = patient_BL.ShowGridViewDetailsBL();
            PatientGridView.DataSource = ds_grid;
            PatientGridView.DataBind();
            PatientGridView.UseAccessibleHeader = true;
        }
        /// <summary>
        /// Function used to bind the state dropdown as per the country
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void ddCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            int countryid;
            if (int.TryParse(ddCountry.SelectedValue, out countryid))
            {
                BindStateDropdDown(countryid);
            }
        }
        /// <summary>
        /// Function used to bind the citi dropdown as per the state
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void ddState_SelectedIndexChanged(object sender, EventArgs e)
        {
            int stateid;
            if (int.TryParse(ddState.SelectedValue, out stateid))
            {
                BindCitiesDropDown(stateid);
            }
        }
        /// <summary>
        /// function used to clear the field
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();
        }
        private void clearForm()
        {
            txtAddress.Text = "";
            txtAge.Text = "";
            txtEmail.Text = "";
            ddAbout.SelectedIndex = -1;
            ddCity.SelectedIndex = -1;
            ddCountry.SelectedIndex = -1;
            ddState.SelectedIndex = -1;
            txtProfession.Text = "";
            txtFName.Text = "";
            txtMName.Text = "";
            txtLName.Text = "";
            ddMarital.SelectedIndex = -1;
            ddGender.SelectedIndex = -1;
            //rbMale.Checked = false;
            //rbFemale.Checked = false;
            //cbAllergies.Checked = false;
            txtNumber.Text = "";
            txtBirthDate.Text = "";
            txtENumber.Text = "";
            txtName.Text = "";
            txtIdentification.Text = "";
            txtNotes.Text = "";
            txtMName.Text = "";
            if (btnSave.Text == "Update")
            {
                btnSave.Text = "Save";
            }
            lblError.Text = ""; 
            lblError.Visible = false;
        }
        protected void PatientGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "View")
            {
                int PatientId = Convert.ToInt32(e.CommandArgument);
                View_PatientInfo(PatientId);
                SetFieldsReadOnly(true);
                btnSave.Enabled = false;
                btnCancel.Enabled = false;
            }
            if (e.CommandName == "EditInfo")
            {
                int PatientId = Convert.ToInt32(e.CommandArgument);
             
                ViewState["PatientID"] = PatientId;
                View_PatientInfo(PatientId);
                SetFieldsReadOnly(false);
                btnSave.Text = "Update";
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
            }
            //if (e.CommandName == "ConsentReport")
            //{
            //    int PatientId = Convert.ToInt32(e.CommandArgument);
                
            //    string url = $"Add_Patient_DentalHistory.aspx?PatientID={PatientId}";
            //    Response.Redirect(url);
            //}
        }
        /// <summary>
        /// function used to view the details
        /// </summary>
        /// <param name="PatientId"></param>
        private void View_PatientInfo(int PatientId)
        {
            try
            {
                clearForm();
                Add_Patient_BL patient_BL = new Add_Patient_BL();
                DataSet ds = patient_BL.ViewPatientInfoBL(PatientId);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    txtFName.Text = row["FirstName"].ToString();
                    txtMName.Text = row["MiddleName"].ToString();
                    txtLName.Text = row["LastName"].ToString();
                    txtIdentification.Text = row["IdentificationNumber"].ToString();
                    txtNotes.Text = row["Notes"].ToString();
                    txtNumber.Text = row["ContactNumber"].ToString();
                    txtProfession.Text = row["Profession"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    txtAge.Text = row["Age"].ToString();
                    if (row["DOB"] != DBNull.Value)
                    {
                        txtBirthDate.Text = Convert.ToDateTime(row["DOB"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        txtBirthDate.Text = string.Empty; 
                    }
                    txtName.Text= row["EmergencyContactName"].ToString();
                    txtENumber.Text= row["EmergencyContactNumber"].ToString();
                    txtAddress.Text = row["Address"].ToString();
                    //if (row["Gender"].ToString() == "Male")
                    //{
                    //    rbMale.Checked = true;
                    //    rbFemale.Checked = false;
                    //}
                    //else if (row["Gender"].ToString() == "Female")
                    //{
                    //    rbMale.Checked = false;
                    //    rbFemale.Checked = true;
                    //}
                    //else
                    //{
                    //    rbMale.Checked = false;
                    //    rbFemale.Checked = false;
                    //}
                    //if (row["Allergies"].ToString() == "Yes")
                    //{
                    //    cbAllergies.Checked = true;
                    //}
                    //else
                    //{
                    //    cbAllergies.Checked = false;
                    //}
                    BindGenderDropdDown();
                    ddGender.SelectedValue= row["GenderId"].ToString();
                    BindMaritalDropdDown();
                    ddMarital.SelectedValue= row["MaritalStatusID"].ToString();
                    BindKnowAboutUsDropdDown();
                    ddCountry.SelectedValue = row["CountryID"].ToString();
                    int countryid = Convert.ToInt32(ddCountry.SelectedValue);
                    BindStateDropdDown(countryid);
                    ddState.SelectedValue = row["StateID"].ToString();
                    int StateId = Convert.ToInt32(ddState.SelectedValue);
                    BindCitiesDropDown(StateId);
                    ddCity.Text = row["CityName"].ToString();
                    
                    ddAbout.SelectedValue = row["HowYouKnowAboutUsID"].ToString();
                    
                    SetFieldsReadOnly(true);
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// function used to make the field readonly
        /// </summary>
        /// <param name="isReadOnly"></param>
        private void SetFieldsReadOnly(bool isReadOnly)
        {
            txtName.ReadOnly = isReadOnly;
            txtFName.ReadOnly = isReadOnly;
            txtLName.ReadOnly = isReadOnly;
            txtIdentification.ReadOnly = isReadOnly;
            txtEmail.ReadOnly = isReadOnly;
            txtNumber.ReadOnly = isReadOnly;
            txtMName.ReadOnly = isReadOnly;
            txtNotes.ReadOnly = isReadOnly;
            txtProfession.ReadOnly = isReadOnly;
            txtAddress.ReadOnly = isReadOnly;
            txtAge.ReadOnly = isReadOnly;
            txtBirthDate.ReadOnly = isReadOnly;
            txtENumber.ReadOnly = isReadOnly;
            //rbMale.Enabled = !isReadOnly;
            //rbFemale.Enabled = !isReadOnly;
            //cbAllergies.Enabled = !isReadOnly;
            ddMarital.Enabled = !isReadOnly;
            ddGender.Enabled = !isReadOnly;
            ddAbout.Enabled = !isReadOnly;
            ddCity.Enabled = !isReadOnly;
            ddCountry.Enabled = !isReadOnly;
            ddState.Enabled = !isReadOnly;
        }
        /// <summary>
        /// function used to calculate the age as per birthdate
        /// </summary>
        private void CalculateAge()
        {
            string input = txtBirthDate.Text.Trim();
            bool isValidDate = validateTime(input);  

            if (isValidDate && !string.IsNullOrEmpty(input))
            {
                DateTime birthDate;
                if (DateTime.TryParse(input, out birthDate))
                {
                    DateTime today = DateTime.Today;
                    int age = today.Year - birthDate.Year;
                    if (birthDate > today.AddYears(-age))
                        age--;

                    txtAge.Text = age.ToString();
                }
            }
            else
            {
                txtAge.Text = string.Empty;  
            }
        }

        protected void btnConsentForm_Click(object sender, EventArgs e)
        {
            Add_Patient_BL patient_BL = new Add_Patient_BL();
            LinkButton btn = (LinkButton)sender;
            int PatientID = Convert.ToInt32(btn.CommandArgument);
            var patientDetails = patient_BL.GetPatientInfoBL(PatientID);
            if (patientDetails != null && patientDetails.Tables.Count > 0 && patientDetails.Tables[0].Rows.Count > 0)
            {
                DataRow row = patientDetails.Tables[0].Rows[0]; 
                string patientName = row.Table.Columns.Contains("FullName") ? row["FullName"].ToString() : "N/A"; 
                string patientId = row.Table.Columns.Contains("PatientID") ? row["PatientID"].ToString() : "0";
                string contactNo = row.Table.Columns.Contains("ContactNumber") ? row["ContactNumber"].ToString() : "N/A"; 
                string url = $"Add_Patient_DentalHistory.aspx?PatientID={HttpUtility.UrlEncode(patientId)}&PatientName={HttpUtility.UrlEncode(patientName)}&PatientContactNo={HttpUtility.UrlEncode(contactNo)}"; 
                Response.Redirect(url);
            }
            else
            {
                Response.Write("<script>alert('No details found for the selected patient.');</script>");
            }

        }
    }
}