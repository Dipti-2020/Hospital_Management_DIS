using CMS_BusinessLogic;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
                ClearFields();
                //txtSearch.Text = "";
                //ddPName.Items.Clear(); // Clear any existing items
                //ddPName.Items.Insert(0, new ListItem("Select Patient", ""));
                BindReportTypeDropdown();
                //ddReportType.Enabled = false; // Disable ddReportType initially

                if (Session["SearchText"] != null)
                {
                    string searchText = Session["SearchText"].ToString();
                    txtSearch.Text = searchText;
                }

                if (Session["SelectedPatientID"] != null)
                {
                    string selectedPatientId = Session["SelectedPatientID"].ToString();
                    BindPatientDetailsDropdown("", "", "", "");
                    ddPName.SelectedValue = selectedPatientId;
                    if (ddPName.SelectedIndex > 0)
                    {
                        var selectedPatientItem = ddPName.Items.FindByValue(selectedPatientId);
                        if (selectedPatientItem != null)
                        {
                            ddPName.SelectedItem.Text = selectedPatientItem.Text;
                        }
                    }
                    ddPName.Enabled = true;
                }

                if (Session["SelectedReportTypeID"] != null)
                {
                    string selectedReportTypeId = Session["SelectedReportTypeID"].ToString();
                    ddReportType.SelectedValue = selectedReportTypeId;
                    if (ddReportType.SelectedIndex > 0)
                    {
                        var selectedReportItem = ddReportType.Items.FindByValue(selectedReportTypeId);
                        if (selectedReportItem != null)
                        {
                            ddReportType.SelectedItem.Text = selectedReportItem.Text;
                        }
                    }
                    ddReportType.Enabled = true;
                }
            }
        }
        
        //public void BindReportTypeDropdown()
        //{
        //    DataSet TypeDS = new DataSet();
        //    PatientReportFileBL fileBL = new PatientReportFileBL();
        //    try
        //    {
        //        TypeDS = fileBL.BindReportTypeBL();
        //        ddReportType.DataSource = TypeDS;
        //        ddReportType.DataTextField = "ReportName";
        //        ddReportType.DataValueField = "ReportId";
        //        ddReportType.DataBind();
        //        ddReportType.Items.Insert(0, new ListItem("Select Report Type", ""));
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Write("<script>alert('Error in Report Type: " + ex.Message + "');</script>");
        //    }
        //    finally
        //    {
        //        TypeDS.Dispose();
        //    }
        //}
        public void BindPatientDetailsDropdown(string contactNo, string firstName, string middleName, string lastName)
        {
            DataSet ds_Details = new DataSet();
            PatientReportFileBL fileBL = new PatientReportFileBL();
            try
            {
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


        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            //if (string.IsNullOrEmpty(searchText))
            //{
            //    Response.Write("<script>alert('Please enter a search term.');</script>");
            //    return;
            //}
            if (string.IsNullOrEmpty(searchText) || searchText.Equals("Search Name or Contact No", StringComparison.OrdinalIgnoreCase))
            {
                // Clear and disable the dropdowns when search is empty or default text
                ddPName.Items.Clear();
                ddPName.Items.Insert(0, new ListItem("Select Patient", ""));
                ddPName.Enabled = false;

                ddReportType.Items.Clear();
                ddReportType.Items.Insert(0, new ListItem("Select Report Type", ""));
                ddReportType.Enabled = false;

                //lblShow.Text = "Please enter a search term.";
                //lblShow.Visible = true;

                return;
            }

            Session["SearchText"] = searchText;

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
                Session["SelectedPatientID"] = selectedPatientId;
                Session["SelectedReportTypeID"] = selectedReportTypeId;
                Session["SearchText"] = txtSearch.Text.Trim();

                // If no patient is selected, show an alert and don't proceed
                if (string.IsNullOrEmpty(selectedPatientId))
                {
                    Response.Write("<script>alert('Please select a patient first.');</script>");
                    return;
                }

                // Redirect to the correct report type based on the selected report
                if (selectedReportTypeId == "1")  // Assuming ID 1 is for "Patient Dental report"
                {
                    Response.Redirect($"Patient_Report_Details.aspx?PatientID={selectedPatientId}");
                }
                else if (selectedReportTypeId == "2")  // Assuming ID 2 is for "Patient Consent form report"
                {
                    Response.Redirect($"PatientRecord.aspx?PatientID={selectedPatientId}");
                }
                else if (selectedReportTypeId == "4")  
                {
                    Response.Redirect($"Patient_TreatmentDetails_Report.aspx?PatientID={selectedPatientId}");
                }
                else if (selectedReportTypeId == "3")  // Assuming ID 3 is for "Patient consolidated Invoice report"
                {
                    PatientReportFileBL fileBL = new PatientReportFileBL();
                    DataSet paymentDetails = fileBL.GetTransactionDetailsBL(Convert.ToInt32(selectedPatientId));

                    // If no transactions are found for the selected patient, show an error message
                    if (paymentDetails == null || paymentDetails.Tables.Count == 0 || paymentDetails.Tables[0].Rows.Count == 0)
                    {
                        // Show the error message and prevent the redirect
                        lblErrorMsg.Text = "Patient doesn't have any payment transaction details.";
                        lblErrorMsg.Visible = true;
                        return;  // Prevent the redirect
                    }
                    else
                    {
                        // Hide the error message and proceed with the redirect to Consolidated Payment Receipt page
                        lblErrorMsg.Visible = false;
                        Response.Redirect($"ConsolidatedPayment_Receipt.aspx?PatientID={selectedPatientId}");
                    }
                }
                else
                {
                    Response.Write("<script>alert('Invalid report type selected.');</script>");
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
                // Enable the Report Type dropdown once a patient is selected
                ddReportType.Enabled = true;
                BindReportTypeDropdown();
            }
            else
            {
                // Disable the Report Type dropdown if no patient is selected
                ddReportType.Enabled = false;

                // Optionally, you can clear the Report Type dropdown
                ddReportType.Items.Clear();
                ddReportType.Items.Insert(0, new ListItem("Select Report Type", ""));
            }
        }

        public void BindReportTypeDropdown()
        {
            // Clear existing items
            ddReportType.Items.Clear();

            // Add static values for Report Type dropdown
            ddReportType.Items.Insert(0, new ListItem("Select Report Type", "")); // Default value
            ddReportType.Items.Insert(1, new ListItem("Patient Examination Report", "1"));
            ddReportType.Items.Insert(2, new ListItem("Patient Consent Form", "2"));
            ddReportType.Items.Insert(3, new ListItem("Patient Consolidated Invoice", "3"));
            ddReportType.Items.Insert(4, new ListItem("Patient TreatmentDetails Report", "4"));

        }

        public void ClearFields()
        {
            // Clear the patient name dropdown
            ddPName.Items.Clear();
            ddPName.Items.Insert(0, new ListItem("Select Patient", ""));  // Default value
            ddPName.Enabled = false;

            // Clear the report type dropdown
            ddReportType.Items.Clear();
            ddReportType.Items.Insert(0, new ListItem("Select Report Type", ""));  // Default value
            ddReportType.Enabled = false;

            // Clear the search text box
            txtSearch.Text = "";

            // Optionally, hide any error messages or labels
            lblShow.Visible = false;
            lblErrorMsg.Visible = false;
        }


    }
}


