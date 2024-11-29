using CMS_BusinessLogic;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CMS_Web
{
    public partial class Upload_Patient_Documents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddVFolder.Items.Insert(0, new ListItem("Select Folder Name", ""));
                ddPName.Items.Insert(0, new ListItem("Select Patient Name", ""));
                BindDocumentTypeDropdown();
                rbExistingFolder.Visible = false;
                ddExistingFolder.Visible = false;
                rbNewFolder.Visible = false;
                txtNewFolder.Visible = false;
                SetFieldsEditable(false);
            }
        }

        //protected void btnSearch_Click(object sender, EventArgs e)
        //{
        //    //clearForm();
        //    string contactNumber = txtSearch.Text.Trim();
        //    if (string.IsNullOrEmpty(contactNumber))
        //    {
        //        Response.Write("<script>alert('Please enter a contact number to search.');</script>");
        //        return;
        //    }
        //    try
        //    {
        //        Upload_Patient_Document_BL upload =new Upload_Patient_Document_BL();
        //        //bool patientExists =upload.CheckPatientExistenceBL(contactNumber);
        //        var (patientExists, patientIds) = upload.CheckPatientExistenceBL(contactNumber);
        //        if (!patientExists)
        //        {
        //            lblShow.Text = "Patient doesn't exist.";
        //            lblShow.Visible = true;
        //            ddPName.SelectedIndex = 0;
        //            ddPName.Enabled = false;
        //            DisableAllControls();
        //        }
        //        else
        //        {
        //            lblShow.Visible = false;
        //            ddPName.Enabled = true;
        //            DisableAllControls();
        //            BindPatientNameDrodown(contactNumber);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
        //    }
        //}
        private void DisableAllControls()
        {
            ddDType.SelectedIndex = 0;
            ddDType.Enabled = false;

            //txtDocName.ReadOnly = true;
            //txtDocName.Text = "";
            txtDocName.Enabled = false;
            txtDocName.Text = "";

            ddExistingFolder.Enabled = false;
            ddExistingFolder.SelectedIndex = -1;

            //txtNewFolder.ReadOnly = true;
            //txtNewFolder.Text = "";
            txtNewFolder.Enabled = false;
            txtNewFolder.Text = "";

            fileUplaodAttached.Enabled = false;

            //txtDocDate.ReadOnly = true;
            //txtDocDate.Text = "";
            txtDocDate.Enabled = false;
            txtDocDate.Text = "";

            ddVDocType.Enabled = false;
            ddVFolder.Enabled = false;

            btnSave.Enabled = false;
            btnCancel.Enabled = false;

            // Disable the view documents button
            ScriptManager.RegisterStartupScript(this, GetType(), "disableViewDocumentsButton", "document.getElementById('btnViewDocument').disabled = true;", true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (fileUplaodAttached.HasFiles)
            {
                try
                {
                    //string patientId = lblPatientId.Text; 
                    string patientId = ddPName.SelectedValue;
                    if (string.IsNullOrEmpty(patientId))
                    {
                        throw new Exception("Patient ID is not set. Please search for a patient first.");
                    }
                    string documentTypeName = ddDType.SelectedItem.Text;
                    int documentTypeId = int.Parse(ddDType.SelectedValue);
                    string documentDate = txtDocDate.Text;
                    string documentName = txtDocName.Text;
                    string createdBy = "Admin";
                    DateTime createdDate = DateTime.Now;
                    int folderNameId;
                    string folderName;

                    if (rbNewFolder.Checked)
                    {
                        folderName = txtNewFolder.Text;

                        if (string.IsNullOrEmpty(folderName))
                        {
                            throw new Exception("Please provide a new folder name.");
                        }
                        Upload_Patient_Document_BL details = new Upload_Patient_Document_BL();
                        folderNameId = details.CheckFolderExistsBL(folderName, documentTypeId);

                        if (folderNameId == 0) // If it doesn't exist, create it
                        {
                            //Upload_Patient_Document_BL details = new Upload_Patient_Document_BL();
                            folderNameId = details.InsertNewFolderBL(folderName, documentTypeId);
                        }
                    }
                    else if (rbExistingFolder.Checked)
                    {
                        folderNameId = int.Parse(ddExistingFolder.SelectedValue);
                        folderName = ddExistingFolder.SelectedItem.Text;
                    }
                    else
                    {
                        throw new Exception("Please select or create a folder.");
                    }
                    if (folderNameId <= 0)
                    {
                        throw new Exception("Please select or create a folder.");
                    }
                    string baseFolderPath = Server.MapPath("~/PatientDocuments/" + patientId);
                    //string baseFolderPath = "E:\\PatientDocuments/" + patientId;
                    string documentTypePath = Path.Combine(baseFolderPath, documentTypeName);
                    string folderPath = Path.Combine(documentTypePath, folderName);

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    List<string> fileLinks = new List<string>();
                    string attachDocumentLink = string.Empty;
                    foreach (HttpPostedFile file in fileUplaodAttached.PostedFiles)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileExtension = Path.GetExtension(file.FileName).ToLower();
                            string[] allowedExtensions = { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };

                            if (allowedExtensions.Contains(fileExtension))
                            {
                                string fileName = Path.GetFileName(file.FileName);
                                string filePath = Path.Combine(folderPath, fileName);

                                int counter = 1;
                                while (File.Exists(filePath))
                                {
                                    filePath = Path.Combine(folderPath, Path.GetFileNameWithoutExtension(file.FileName) + "_" + counter + fileExtension);
                                    counter++;
                                }

                                file.SaveAs(filePath);
                                string relativePath = "~/PatientDocuments/" + patientId + "/" + documentTypeName + "/" + folderName + "/" + Path.GetFileName(filePath);
                                attachDocumentLink = ResolveUrl(relativePath);



                                fileLinks.Add($"<div><strong>{fileName}</strong><br/>" +
                                     $"<a href='#' class='btn btn-info btn-sm' data-bs-toggle='modal' data-bs-target='#docModal' data-url='{attachDocumentLink}'>View</a></div>");
                                Upload_Patient_Documents_Entity entity = new Upload_Patient_Documents_Entity()
                                {
                                    //DoctorID = ViewState["DoctorId"] != null ? Convert.ToInt32(ViewState["DoctorId"]) : 0,
                                    PatientId = Convert.ToInt32(patientId),
                                    DocumentId = documentTypeId,
                                    MedicalDocName = documentName,
                                    FolderNameId = folderNameId,
                                    DocDate = DateTime.Parse(documentDate),
                                    AttachedLink = attachDocumentLink,
                                    CreatedBy = createdBy,
                                    CreatedDate = createdDate
                                };
                                Upload_Patient_Document_BL details_BL = new Upload_Patient_Document_BL();
                                details_BL.SaveMedicalHistoryBL(entity);
                                ScriptManager.RegisterStartupScript(this, GetType(), "ShowSuccessMessage", "alert('Document uploaded successfully.');", true);
                                clearForm();
                                SetFieldsEditable(false);
                                ddPName.Enabled = false;
                            }
                        }
                    }
                    string folName = txtNewFolder.Text;
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
                }
            }
        }

        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    if (fileUplaodAttached.HasFiles)
        //    {
        //        try
        //        {
        //            string patientId = ddPName.SelectedValue;
        //            if (string.IsNullOrEmpty(patientId))
        //            {
        //                throw new Exception("Patient ID is not set. Please search for a patient first.");
        //            }

        //            string documentTypeName = ddDType.SelectedItem.Text;
        //            int documentTypeId = int.Parse(ddDType.SelectedValue);
        //            string documentDate = txtDocDate.Text;
        //            string documentName = txtDocName.Text;
        //            string createdBy = "Admin";
        //            DateTime createdDate = DateTime.Now;
        //            int folderNameId;
        //            string folderName;

        //            if (rbNewFolder.Checked)
        //            {
        //                folderName = txtNewFolder.Text;

        //                if (string.IsNullOrEmpty(folderName))
        //                {
        //                    throw new Exception("Please provide a new folder name.");
        //                }

        //                Upload_Patient_Document_BL details = new Upload_Patient_Document_BL();
        //                folderNameId = details.CheckFolderExistsBL(folderName, documentTypeId);

        //                if (folderNameId == 0) 
        //                {
        //                    folderNameId = details.InsertNewFolderBL(folderName, documentTypeId);
        //                }
        //            }
        //            else if (rbExistingFolder.Checked)
        //            {
        //                folderNameId = int.Parse(ddExistingFolder.SelectedValue);
        //                folderName = ddExistingFolder.SelectedItem.Text;
        //            }
        //            else
        //            {
        //                throw new Exception("Please select or create a folder.");
        //            }

        //            if (folderNameId <= 0)
        //            {
        //                throw new Exception("Please select or create a folder.");
        //            }

        //            // Construct the full path for PatientDocuments inside IIS application
        //            string iisRootPath = @"C:\inetpub\wwwroot\cms";  
        //            string baseFolderPath = Path.Combine(iisRootPath, "PatientDocuments", patientId);

        //            string documentTypePath = Path.Combine(baseFolderPath, documentTypeName);
        //            string folderPath = Path.Combine(documentTypePath, folderName);

        //            if (!Directory.Exists(folderPath))
        //            {
        //                Directory.CreateDirectory(folderPath);  
        //            }

        //            List<string> fileLinks = new List<string>();
        //            string attachDocumentLink = string.Empty;
        //            foreach (HttpPostedFile file in fileUplaodAttached.PostedFiles)
        //            {
        //                if (file != null && file.ContentLength > 0)
        //                {
        //                    string fileExtension = Path.GetExtension(file.FileName).ToLower();
        //                    string[] allowedExtensions = { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };

        //                    if (allowedExtensions.Contains(fileExtension))
        //                    {
        //                        string fileName = Path.GetFileName(file.FileName);
        //                        string filePath = Path.Combine(folderPath, fileName);

        //                        // Handle duplicate file names by appending a counter
        //                        int counter = 1;
        //                        while (File.Exists(filePath))
        //                        {
        //                            filePath = Path.Combine(folderPath, Path.GetFileNameWithoutExtension(file.FileName) + "_" + counter + fileExtension);
        //                            counter++;
        //                        }

        //                        // Save the file
        //                        file.SaveAs(filePath);

        //                        // Create a relative URL to the uploaded document
        //                        string relativePath = "~/PatientDocuments/" + patientId + "/" + documentTypeName + "/" + folderName + "/" + Path.GetFileName(filePath);
        //                        attachDocumentLink = ResolveUrl(relativePath);
        //                        fileLinks.Add($"<div><strong>{fileName}</strong><br/>" +
        //                                       $"<a href='#' class='btn btn-info btn-sm' data-bs-toggle='modal' data-bs-target='#docModal' data-url='{attachDocumentLink}'>View</a></div>");

        //                        // Save document details to the database
        //                        Upload_Patient_Documents_Entity entity = new Upload_Patient_Documents_Entity()
        //                        {
        //                            PatientId = Convert.ToInt32(patientId),
        //                            DocumentId = documentTypeId,
        //                            MedicalDocName = documentName,
        //                            FolderNameId = folderNameId,
        //                            DocDate = DateTime.Parse(documentDate),
        //                            AttachedLink = attachDocumentLink,
        //                            CreatedBy = createdBy,
        //                            CreatedDate = createdDate
        //                        };

        //                        Upload_Patient_Document_BL details_BL = new Upload_Patient_Document_BL();
        //                        details_BL.SaveMedicalHistoryBL(entity);

        //                        ScriptManager.RegisterStartupScript(this, GetType(), "ShowSuccessMessage", "alert('Document uploaded successfully.');", true);
        //                        clearForm();
        //                        SetFieldsEditable(false);
        //                        ddPName.Enabled = false;
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "ShowErrorMessage", "alert('Error: " + ex.Message + "');", true);
        //        }
        //    }
        //}


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();
        }
        private void clearForm()
        {
            
            txtSearch.Text = "";
            txtDocDate.Text = "";
            txtNewFolder.Text = "";
            ddDType.SelectedIndex = -1;
            ddExistingFolder.SelectedIndex = -1;
            ddPName.SelectedIndex = -1;
            txtDocName.Text = "";
            lblError.Text = "";
            //lblError.Visible = false;
            lblShow.Text = "";
            
        }
       
        public void BindPatientDetailsDropdown(string contactNo, string firstName, string middleName, string lastName)
        {
            DataSet ds_Details = new DataSet();
            Upload_Patient_Document_BL upload_Patient = new Upload_Patient_Document_BL();
            try
            {
                ds_Details = upload_Patient.GetPatientDetailsBL(contactNo, firstName, middleName, lastName);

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
        public void BindDocumentTypeDropdown()
        {
            DataSet ds_Details = new DataSet();
            Upload_Patient_Document_BL details_BL = new Upload_Patient_Document_BL();
            try
            {
                ds_Details = details_BL.BindDocumentTypeBL();
                ddDType.DataSource = ds_Details;
                ddDType.DataTextField = "DocumentType";
                ddDType.DataValueField = "TypeId";
                ddDType.DataBind();
                ddDType.Items.Insert(0, new ListItem("Select Document Type", ""));

                //bind the docuemnt type dropdown for view modal
                ddVDocType.DataSource = ds_Details;
                ddVDocType.DataTextField = "DocumentType";
                ddVDocType.DataValueField = "TypeId";
                ddVDocType.DataBind();
                ddVDocType.Items.Insert(0, new ListItem("Select Document Type", ""));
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
        private void BindViewExistingFolderDropdown(int patientId, int documentTypeId)
        {
            DataSet ds_Details = new DataSet();
            Upload_Patient_Document_BL details_BL = new Upload_Patient_Document_BL();
            try
            {
                ds_Details = details_BL.GetFoldersByPatientAndDocumentTypeBL(patientId, documentTypeId);
                ddVFolder.DataSource = ds_Details;
                ddVFolder.DataTextField = "FolderName";
                ddVFolder.DataValueField = "FolderId";
                ddVFolder.DataBind();
                ddVFolder.Items.Insert(0, new ListItem("Select Folder Name", ""));

                ddExistingFolder.DataSource = ds_Details;
                ddExistingFolder.DataTextField = "FolderName";
                ddExistingFolder.DataValueField = "FolderId";
                ddExistingFolder.DataBind();
                ddExistingFolder.Items.Insert(0, new ListItem("Select Folder Name", ""));
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
            finally
            {
                ds_Details.Dispose();
            }
        }
        
        protected void ddVDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            int documentTypeID;
            int patientId;

            if (int.TryParse(ddVDocType.SelectedValue, out documentTypeID) &&
                int.TryParse(ddPName.SelectedValue, out patientId))
            {
                BindViewExistingFolderDropdown(patientId, documentTypeID);
            }
            else
            {
                ddVFolder.Items.Clear();
                ddVFolder.Items.Add(new ListItem("Select Folder", ""));
            }
        }

        protected void ddVFolder_SelectedIndexChanged(object sender, EventArgs e)
        {
                int patientId;
                if (int.TryParse(ddPName.SelectedValue, out patientId))
                {
                  if (!string.IsNullOrEmpty(ddVDocType.SelectedValue) && !string.IsNullOrEmpty(ddVFolder.SelectedValue))
                  {
                    int documentTypeId;
                    int folderNameId;

                    // Try to parse document type and folder name
                    if (int.TryParse(ddVDocType.SelectedValue, out documentTypeId) &&
                        int.TryParse(ddVFolder.SelectedValue, out folderNameId))
                    {
                        string documentTypeName = ddVDocType.SelectedItem.Text;
                        string folderName = ddVFolder.SelectedItem.Text;

                        Upload_Patient_Document_BL treatment_Details_BL = new Upload_Patient_Document_BL();
                        DataSet fileDetails = treatment_Details_BL.GetFileDetailsByFolderNameBL(patientId, documentTypeId, folderNameId);
                        DataTable fileTable = fileDetails.Tables[0];
                        StringBuilder sb = new StringBuilder();

                        if (fileTable.Rows.Count > 0)
                        {
                            foreach (DataRow row in fileTable.Rows)
                            {
                                string fileName = row["FileName"].ToString();
                                string fileUrl = ResolveUrl("~/PatientDocuments/" + patientId + "/" + documentTypeName + "/" + folderName + "/" + fileName);
                                sb.AppendFormat("<div><strong>{0}</strong><br/>", fileName);
                                sb.AppendFormat("<a href='#' class='btn btn-info btn-sm btn-view' data-url='{0}'>View</a></div>", ResolveUrl(fileUrl));
                            }
                        }
                        else
                        {
                            sb.Append("<div>No files found for this folder.</div>");
                        }

                        litFileLinks.Text = sb.ToString();

                        string baseFolderPath = Server.MapPath("~/PatientDocuments/" + patientId);
                        string documentTypePath = Path.Combine(baseFolderPath, documentTypeName); 
                        string folderPath = Path.Combine(documentTypePath, folderName); 
                        //hiddenSelectedFolderPath.Value = folderPath;
                        txtFolderPath.Text=folderPath;
                    }
                    else
                    {
                        litFileLinks.Text = "<div>Please select a valid document type and folder.</div>";
                    }
                  }
                else
                {
                    litFileLinks.Text = "<div>Please select a valid document type and folder.</div>";
                }
                }
                else
                {
                    litFileLinks.Text = "<div>No files found. Please ensure a patient is selected.</div>";
                }
        }

        protected void ddDType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddDType.SelectedValue != "")
            {
                rbExistingFolder.Visible = true;
                ddExistingFolder.Visible = true;
                rbNewFolder.Visible = true;
                rbExistingFolder.Enabled= true;
                ddExistingFolder.Enabled=true;
                rbNewFolder.Enabled=true;
                int patientId;
                if (int.TryParse(ddPName.SelectedValue, out patientId))
                {
                    int documentTypeId = int.Parse(ddDType.SelectedValue);
                    BindViewExistingFolderDropdown(patientId, documentTypeId);
                }
            }
            else
            {
                rbExistingFolder.Visible = false;
                ddExistingFolder.Visible = false;
                rbNewFolder.Visible = false;
                txtNewFolder.Visible = false;
            }
        }

        protected void rbNewFolder_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNewFolder.Checked)
            {
                txtNewFolder.Visible = true;
                txtNewFolder.Enabled = true;
                ddExistingFolder.Visible = false;
            }
            else
            {
                txtNewFolder.Visible = false;
            }
        }

        protected void rbExistingFolder_CheckedChanged(object sender, EventArgs e)
        {
            if (rbExistingFolder.Checked)
            {
                txtNewFolder.Visible = false;
                ddExistingFolder.Visible = true;
            }
            else
            {
                ddExistingFolder.Visible = false;
            }
        }

        protected void ddPName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddPName.SelectedValue == "")
            {
                // Disable all fields
                ResetAllFields();
                SetFieldsEditable(false);
            }
            else
            {
                // Enable all fields
                SetFieldsEditable(true);
                
            }
        }
        private void SetFieldsEditable(bool isEditable)
        {
            ddDType.Enabled = isEditable;
            ddVDocType.Enabled = isEditable;
            ddExistingFolder.Enabled = isEditable;
            txtNewFolder.Enabled = isEditable;
            ddVFolder.Enabled = isEditable;
            txtDocName.Enabled= isEditable;
            txtDocDate.Enabled= isEditable;         
            rbExistingFolder.Enabled = isEditable;
            rbNewFolder.Enabled = isEditable;
            btnSave.Enabled = isEditable;
            btnCancel.Enabled = isEditable;
            fileUplaodAttached.Enabled = isEditable;
        }
        private void ResetAllFields()
        {
            // Reset all dropdowns to "Select ..." option
            ddDType.SelectedIndex = -1; // Or set to the index of "Select ..."
            ddVDocType.SelectedIndex = -1;
            ddExistingFolder.SelectedIndex = -1;
            ddVFolder.SelectedIndex = -1;

            // Clear all textboxes
            txtDocName.Text = string.Empty;
            txtDocDate.Text = string.Empty;
            txtNewFolder.Text = string.Empty;

            // Reset radio buttons if applicable
            rbNewFolder.Checked = false;
            rbExistingFolder.Checked = false;

            // Optionally, reset file upload control
            fileUplaodAttached.Attributes.Clear(); // Clears any uploaded files

            // Clear any labels or messages
            lblError.Text = string.Empty;
            lblShow.Text = string.Empty;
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

            if (ddPName.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select Patient name.<br/>";
            }

            if (ddDType.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select Document Type.<br/>";
            }

            if (rbExistingFolder.Checked)
            {
                  if (ddExistingFolder.SelectedIndex <= 0)
                {
                    isValid = false;
                    lblError.Text += "Please select an existing folder.<br/>";
                }
            }
            else if (rbNewFolder.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtNewFolder.Text))
                {
                    isValid = false;
                    lblError.Text += "Please enter a name for the new folder.<br/>";
                }
            }
                lblError.Visible = !isValid;

            return isValid;
        }

        //protected void btnOpenFolder_Click(object sender, EventArgs e)
        //{
        //    if (sender == btnOpenFolder)
        //    {
        //        string patientId = ddPName.SelectedValue; 
        //        string documentType = ddVDocType.SelectedItem.Text; 
        //        string folderName = ddVFolder.SelectedItem.Text;
        //        //string folderPath = hiddenSelectedFolderPath.Value;
        //        //string folderPath = "E:\\PatientDocuments\\40\\Current medical report\\current doc";
        //        //string folderPath = Server.MapPath("~/PatientDocuments/" + patientId);
        //        //folderPath = folderPath+ DocumentType + FolderName;

        //        string baseFolderPath = Server.MapPath("~/PatientDocuments/" + patientId);
        //        string documentTypePath = Path.Combine(baseFolderPath, documentType);
        //        string folderPath = Path.Combine(documentTypePath, folderName);
        //        //string folderPath = "E:\\PatientDocuments\\40\\Medical history report\\CurDoc";
        //        if (!string.IsNullOrEmpty(folderPath) && Directory.Exists(folderPath))
        //        {
        //            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
        //            {
        //                FileName = folderPath,
        //                UseShellExecute = true,
        //                Verb = "open"
        //            });
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "ShowErrorMessage", "alert('Folder does not exist.');", true);
        //        }
        //    }
        //}



        // protected void btnOpenFolder_Click(object sender, EventArgs e)
        //{
        //if (sender == btnOpenFolder)
        //{
        //    string folderPath = hiddenSelectedFolderPath.Value;

        //    // Ensure folder path is valid
        //    if (!string.IsNullOrEmpty(folderPath) && Directory.Exists(folderPath))
        //    {
        //        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
        //        {
        //            FileName = folderPath,
        //            UseShellExecute = true,
        //            Verb = "open"
        //        });
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, GetType(), "ShowErrorMessage", "alert('Folder does not exist.');", true);
        //    }
        //}

        // }
        //protected void btnOpenFolder_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string patientId = ddPName.SelectedValue;
        //        if (string.IsNullOrEmpty(patientId))
        //        {
        //            throw new Exception("Please select a patient first.");
        //        }

        //        string documentTypeName = ddVDocType.SelectedItem.Text;
        //        string folderName = ddVFolder.SelectedItem.Text;// Assuming you're passing this as a parameter or using a selected folder

        //        // Define baseFolderPath depending on whether running locally or on IIS
        //        string baseFolderPath;

        //        if (HttpContext.Current.Request.IsLocal)  // Running locally
        //        {
        //            baseFolderPath = Path.Combine(@"C:\YourApp\PatientDocuments", patientId);  
        //        }
        //        else  // Running on IIS
        //        {

        //            baseFolderPath = Path.Combine(@"C:\inetpub\wwwroot\cms\PatientDocuments",patientId); 
        //        }
        //        if (!Directory.Exists(baseFolderPath))
        //        {
        //            throw new Exception("Patient folder does not exist: " + baseFolderPath);
        //        }
        //        // Construct the full path for the folder
        //        string documentTypePath = Path.Combine(baseFolderPath, documentTypeName);
        //        string folderPath = Path.Combine(documentTypePath, folderName);

        //        // Check if the folder exists
        //        if (Directory.Exists(folderPath))
        //        {
        //            // If the folder exists, open it (in browser or File Explorer)
        //            string folderUrl = "~/PatientDocuments/" + patientId + "/" + documentTypeName + "/" + folderName;

        //            // Open the folder in a new browser tab (URL resolution to the application folder)
        //            ScriptManager.RegisterStartupScript(this, GetType(), "OpenFolder",
        //                "window.open('" + ResolveUrl(folderUrl) + "', '_blank');", true);
        //        }
        //        else
        //        {
        //            throw new Exception("The folder does not exist: " + folderPath);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Show error message if any exception occurs
        //        ScriptManager.RegisterStartupScript(this, GetType(), "ShowErrorMessage",
        //            "alert('Error: " + ex.Message + "');", true);
        //    }
        //}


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
                Upload_Patient_Document_BL fileBL = new Upload_Patient_Document_BL();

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
    }
}