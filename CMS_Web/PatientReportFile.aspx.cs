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
    public partial class PatientReportFile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) 
            {
                BindReportTypeDropdown();
                ddPName.Items.Insert(0, new ListItem("Select Patient", ""));
                ddReportType.Enabled = false;
            }
        }
        public void BindReportTypeDropdown()
        {
            DataSet TypeDS = new DataSet();
            PatientReportFileBL fileBL = new PatientReportFileBL();
            try
            { 
                TypeDS = fileBL.BindReportTypeBL();
                ddReportType.DataSource = TypeDS;
                    ddReportType.DataTextField = "ReportName";
                    ddReportType.DataValueField = "ReportId";
                    ddReportType.DataBind();
                    ddReportType.Items.Insert(0, new ListItem("Select Report Type", ""));
             
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error in Report Type: " + ex.Message + "');</script>");
            }
            finally
            {
                TypeDS.Dispose();
            }
        }
        public void BindPatientDetailsDropdown(string contactNo, string firstName, string middleName, string lastName)
        {
            DataSet ds_Details = new DataSet();
            PatientReportFileBL fileBL= new PatientReportFileBL();
            try
            {
                // Call the method to get patient details by passing the search parameters
                ds_Details = fileBL.BindPatientDetailsBL(contactNo, firstName, middleName, lastName);

                // Bind the dropdown with the patient details
                ddPName.DataSource = ds_Details;
                ddPName.DataTextField = "FullNameContact";  // Ensure this is the concatenated field (FullName - ContactNo)
                ddPName.DataValueField = "PatientID";      // Set PatientID as the value field
                ddPName.DataBind();

                // Insert the default "Select Patient Name" item at the top of the dropdown list
                ddPName.Items.Insert(0, new ListItem("Select Patient Name", ""));
            }
            catch (Exception ex)
            {
                // Log or handle exception (e.g., display message to user)
                Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
            }
            finally
            {
                // Dispose of the DataSet to release resources
                ds_Details.Dispose();
            }
        }


        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                Response.Write("<script>alert('Please enter a search term.');</script>");
                return;
            }

            try
            { 
                PatientReportFileBL fileBL = new PatientReportFileBL();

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
        protected void ddReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddReportType.SelectedIndex > 0)  
            {
                string selectedPatientId = ddPName.SelectedValue;
                string selectedReportTypeId = ddReportType.SelectedValue;
                Response.Write($"<script>alert('Selected Report Type ID: {selectedReportTypeId}');</script>");

                if (!string.IsNullOrEmpty(selectedPatientId))
                {
                    // Use the selected report type ID to decide which report to generate
                    if (selectedReportTypeId == "1")  // Assuming ID 1 is for "Patient Dental report"
                    {
                        Response.Redirect($"Patient_Report_Details.aspx?PatientID={selectedPatientId}");
                    }
                    else if (selectedReportTypeId == "2")  // Assuming ID 2 is for "Patient Consent form report"
                    {
                        Response.Redirect($"PatientRecord.aspx?PatientID={selectedPatientId}");
                    }
                    else if (selectedReportTypeId == "3")  // Assuming ID 3 is for "Patient consolidated Invoice report"
                    {
                        Response.Redirect($"ConsolidatedPayment_Receipt.aspx?PatientID={selectedPatientId}");
                    }
                    else
                    {
                        Response.Write("<script>alert('Invalid report type selected.');</script>");
                    }
                }
                else
                {
                    Response.Write("<script>alert('Please select a patient first.');</script>");
                }
            }
            else
            {
                Response.Write("<script>alert('Please select a valid report type.');</script>");
            }
        }

        protected void ddPName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddPName.SelectedIndex > 0)  
            {
                ddReportType.Enabled = true;
            }
            else
            {
                ddReportType.Enabled = false;
            }
        }
    }
    }
