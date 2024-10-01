using CMS_BusinessLogic;
using CMS_EntityLayer;
using System;
using System.Text;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySqlX.XDevAPI.Relational;
using System.Text.RegularExpressions;

namespace CMS_Web
{
    public partial class AddTreatmentDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                string appointmentID = Request.QueryString["AppointmentID"];
                string patientName = Request.QueryString["PatientName"];
                string treatmentplanName = Request.QueryString["TreatmentPlanName"];
                string doctorName = Request.QueryString["DoctorName"];
                string patientId = Request.QueryString["PatientId"];
                string doctorId = Request.QueryString["DoctorId"];
                string treatmentplanId = Request.QueryString["TreatmentNameID"];

                txtAId.Text = appointmentID;
                txtPName.Text = patientName;
                txtDName.Text = doctorName;
                ddTreatment.Text = treatmentplanName;
                txtAId.ReadOnly = true;
                txtPName.ReadOnly = true;
                txtDName.ReadOnly = true;

                if (int.TryParse(patientId, out int pId))
                {
                    ViewState["PatientId"] = pId;
                }
                //if (int.TryParse(doctorId, out int dId))
                //{
                //    ViewState["DoctorId"] = dId;
                //}
                if (!string.IsNullOrEmpty(doctorId))
                {
                    doctorId = doctorId.Trim(); // Clean any spaces
                    if (int.TryParse(doctorId, out int dId))
                    {
                        ViewState["DoctorId"] = dId; // Ensure it stores only one ID
                    }
                }
                BindTreatmentStatusDropdown();
                BindTreatmentPlanDropdown();
                //BindDocumentTypeDropdown();
                //BindExistingFolderDropdown();
                if (int.TryParse(appointmentID, out int appointId))
                {
                    ViewState["AppointmentID"] = appointId;
                    ShowGridViewDetails(appointId);
                }
                else
                {
                    Response.Write("<script>alert('Invalid Appointment ID.');</script>");
                }
               
            }
        }
        /// <summary>
        /// This function is used to save the treatment details
        /// Created By:Diptimayee
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
                Add_TreatmentDetails_Entity details_Entity = new Add_TreatmentDetails_Entity();
                try
                {
                    details_Entity.AppointmentID = Convert.ToInt32(txtAId.Text);
                    if (ViewState["PatientId"] != null && int.TryParse(ViewState["PatientId"].ToString(), out int patientId))
                    {
                        details_Entity.PatientID = patientId;
                    }
                    else
                    {
                        details_Entity.PatientID = 0;
                    }

                    if (ViewState["DoctorId"] != null && int.TryParse(ViewState["DoctorId"].ToString(), out int doctorId))
                    {
                        details_Entity.DoctorID = doctorId;
                    }
                    else
                    {
                        details_Entity.DoctorID = 0;
                    }
                    details_Entity.DoctorCharges = Convert.ToDecimal(txtDCharge.Text);
                    details_Entity.TreatementStatusID = Convert.ToInt32(ddStatus.SelectedValue);
                    details_Entity.TreatmentCost = Convert.ToDecimal(txtTCharges.Text);
                    details_Entity.MedicationNotes = txtMNotes.Text;
                    details_Entity.Notes = txtNotes.Text;
                    details_Entity.TreatmentPlanID = Convert.ToInt32(ddTreatment.SelectedValue);
                    if (decimal.TryParse(txtTax.Text, out decimal tax))
                    {
                        details_Entity.TaxPercent = tax;
                    }
                    else
                    {
                        details_Entity.TaxPercent = null;
                    }
                    DataSet appointmentData = details_BL.GetAppointmentDateBL(details_Entity.AppointmentID);
                    DateTime appointmentDate = DateTime.MinValue;
                    if (appointmentData != null && appointmentData.Tables.Count > 0 && appointmentData.Tables[0].Rows.Count > 0)
                    {
                        appointmentDate = Convert.ToDateTime(appointmentData.Tables[0].Rows[0][0]); 
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Appointment not found.');", true);
                        return;
                    }
                    if (!string.IsNullOrWhiteSpace(txtDates.Text))
                    {
                        details_Entity.VisitDate = DateTime.Parse(txtDates.Text);
                        if (details_Entity.VisitDate <= appointmentDate)
                        {
                            lblError.Text = "Re-visit date must be after the appointment date.";
                            lblError.Visible = true; 
                            return;
                        }
                    }
                    else
                    {
                        details_Entity.VisitDate = (DateTime?)null; 
                    }
                    details_Entity.TotalAmt = Convert.ToDecimal(txtTotalAmt.Text);
                    if (btnSubmit.Text == "Save")
                    {
                        details_BL.SaveTreatmentDetailsBL(details_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Treatment added successfully!');", true);
                    }
                    else
                    {
                        details_Entity.TreatmentDetailsID = Convert.ToInt32(ViewState["TreatmentDetailsID"]);
                        details_BL.UpdateTreatmentDetailsBL(details_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Treatment updated successfully!');", true);
                        btnSubmit.Text = "Save";
                    }
                    clearForm();
                    ShowGridViewDetails(details_Entity.AppointmentID);
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('" + ex.Message + "');</script>");
                }
            }
        }
        /// <summary>
        /// This function used for mendatory field validation
        /// </summary>
        /// <returns></returns>
        public bool ValidateInput()
        {
            lblError.Text = string.Empty;
            bool isValid = true;
            if (string.IsNullOrWhiteSpace(txtDCharge.Text))
            {
                isValid = false;
                lblError.Text += "Please enter Doctor Charges.<br/>";
            }

            if (string.IsNullOrWhiteSpace(txtTCharges.Text))
            {
                isValid = false;
                lblError.Text += "Please enter Treatment Charges.<br/>";
            }

            if (string.IsNullOrWhiteSpace(txtMNotes.Text))
            {
                isValid = false;
                lblError.Text += "Please enter further treatment.<br/>";
            }
            if (string.IsNullOrWhiteSpace(txtNotes.Text))
            {
                isValid = false;
                lblError.Text += "Please enter Clinical examination details.<br/>";
            }
            if (string.IsNullOrWhiteSpace(txtTotalAmt.Text))
            {
                isValid = false;
                lblError.Text += "Please enter Total Amount.<br/>";
            }
            if (string.IsNullOrWhiteSpace(ddTreatment.SelectedValue) || ddTreatment.SelectedValue == "0")
            {
                isValid = false;
                lblError.Text += "Please select a valid Treatment Plan.<br/>";
            }
            else if (ddTreatment.Items.FindByValue(ddTreatment.SelectedValue) == null)
            {
                isValid = false;
                lblError.Text += "Selected Treatment Plan is invalid.<br/>";
            }

            if (ddStatus.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select a Treatment Status.<br/>";
            }

            lblError.Visible = !isValid;

            return isValid;
        }
        /// <summary>
        /// This function is used to cancel the record
        /// Created By:Diptimayee
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();
        }
        private void clearForm()
        {
            txtPName.ReadOnly = true;
            txtAId.ReadOnly = true;
            txtDName.ReadOnly = true;
            txtNotes.Text = "";
            txtMNotes.Text = "";
            txtDates.Text = "";
            txtDCharge.Text = "";
            txtTax.Text = "";
            txtTotalAmt.Text = "";
            ddStatus.SelectedIndex = -1;
            ddTreatment.SelectedIndex = -1;
            txtTCharges.Text = "";
            if (btnSubmit.Text == "Update")
            {
                btnSubmit.Text = "Save";
            }
            lblError.Text = "";
            lblError.Visible = false;
        }
            /// <summary>
            /// This function used to bind the Treatment Plan dropdown
            /// Craeted By:Diptimayee
            /// </summary>
        public void BindTreatmentPlanDropdown()
        {
            DataSet ds_Details = new DataSet();
            Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
            try
            {
                ds_Details = details_BL.BindTreatmentPlanDropdownBL();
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
        /// This function is used to bind the dropdwon inside modal
        /// </summary>
        //public void BindDocumentTypeDropdown()
        //{
        //    DataSet ds_Details = new DataSet();
        //    Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
        //    try
        //    {
        //        ds_Details = details_BL.BindDocumentTypeBL();
        //        ddDType.DataSource = ds_Details;
        //        ddDType.DataTextField = "DocumentType";
        //        ddDType.DataValueField = "TypeId";
        //        ddDType.DataBind();
        //        ddDType.Items.Insert(0, new ListItem("Select Document Type", ""));

        //        //bind the docuemnt type dropdown for view modal
        //        ddVDocType.DataSource = ds_Details;
        //        ddVDocType.DataTextField = "DocumentType";
        //        ddVDocType.DataValueField = "TypeId";
        //        ddVDocType.DataBind();
        //        ddVDocType.Items.Insert(0, new ListItem("Select Document Type", ""));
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
        /// <summary>
        /// This function is used to bind the folder name insdie the modal
        /// </summary>
        //public void BindExistingFolderDropdown()
        //{
        //    DataSet ds_Details = new DataSet();
        //    Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
        //    try
        //    {
        //        ds_Details = details_BL.BindExistingFolderBL();
        //        ddExistingFolder.DataSource = ds_Details;
        //        ddExistingFolder.DataTextField = "FolderName";
        //        ddExistingFolder.DataValueField = "FolderId";
        //        ddExistingFolder.DataBind();
        //        ddExistingFolder.Items.Insert(0, new ListItem("Select Folder Name", ""));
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
        /// <summary>
        /// This function is used to bind the treatment status dropdown
        /// Created By:Diptimayee
        /// </summary>
        public void BindTreatmentStatusDropdown()
        {
            DataSet status = new DataSet();
            Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
            try
            {
                status = details_BL.BindTreatmentStatusDrodownBL();
                ddStatus.DataSource = status;
                ddStatus.DataTextField = "StatusName";
                ddStatus.DataValueField = "Id";
                ddStatus.DataBind();
                ddStatus.Items.Insert(0, new ListItem("Select Treatment Status", ""));
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                status.Dispose();
            }
        }
        /// <summary>
        /// This function is used to show the payment details in the payment page
        /// Craeted By:Diptimayee
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnPaymentDetails_Click(object sender, EventArgs e)
        {
            Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
            LinkButton btn = (LinkButton)sender;
            int treatmentID = Convert.ToInt32(btn.CommandArgument);

            var treatmentDetails = details_BL.GetPaymentDetailsBL(treatmentID);
            if (treatmentDetails != null && treatmentDetails.Tables.Count > 0 && treatmentDetails.Tables[0].Rows.Count > 0)
            {
                DataRow row = treatmentDetails.Tables[0].Rows[0];
                int appointmentId = Convert.ToInt32(row["AppointmentID"]);
                string patientName = row.Table.Columns.Contains("PatientName") ? row["PatientName"].ToString() : "N/A";
                string doctorName = row.Table.Columns.Contains("DoctorName") ? row["DoctorName"].ToString() : "N/A";
                string patientId = row.Table.Columns.Contains("PatientId") ? row["PatientId"].ToString() : "0";
                string doctorId = row.Table.Columns.Contains("DoctorId") ? row["DoctorId"].ToString() : "0";
                int treatmentDetailsId = row.Table.Columns.Contains("TreatmentDetailsID") ? Convert.ToInt32(row["TreatmentDetailsID"]) : 0;
                string treatmentPlanName = row.Table.Columns.Contains("TreatmentPlanName") ? row["TreatmentPlanName"].ToString() : "N/A";
                string treatmentPlanNameId = row.Table.Columns.Contains("TreatmentID") ? row["TreatmentID"].ToString() : "0";
                decimal totalCharges = details_BL.GetTotalPaymentAmountBL(Convert.ToInt32(patientId), treatmentDetailsId, Convert.ToInt32(treatmentPlanNameId));
                string url = $"AddPayment.aspx?AppointmentID={appointmentId}&PatientName={HttpUtility.UrlEncode(patientName)}&DoctorName={HttpUtility.UrlEncode(doctorName)}&TotalCharges={totalCharges}&PatientId={HttpUtility.UrlEncode(patientId)}&DoctorId={HttpUtility.UrlEncode(doctorId)}&TreatmentDetailsID={treatmentDetailsId}&TreatmentPlanName={HttpUtility.UrlEncode(treatmentPlanName)}&TreatmentID={HttpUtility.UrlEncode(treatmentPlanNameId)}";
                Response.Redirect(url);
            }
            else
            {
                Response.Write("<script>alert('No details found for the selected appointment.');</script>");
            }
        }
        /// <summary>
        /// This function used to show the grid view details
        /// Craeted By:Diptimayee
        /// </summary>
        public void ShowGridViewDetails(int appointmentID)
        {
            DataSet ds_grid = new DataSet();
            Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
            ds_grid = details_BL.ShowGridViewDetailsBL(appointmentID);
            TreatmentDetailsGridView.DataSource = ds_grid;
            TreatmentDetailsGridView.DataBind();
            TreatmentDetailsGridView.UseAccessibleHeader = true;
        }
        /// <summary>
        /// This function used to save the medical document
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void btnSaveModal_Click(object sender, EventArgs e)
        //{
        //    if (fileUplaodAttached.HasFiles)
        //    {
        //        try
        //        {
        //            string patientId = ViewState["PatientId"]?.ToString() ?? "UnknownPatient";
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
        //                Add_Treatment_Details_BL details = new Add_Treatment_Details_BL();
        //                folderNameId = details.InsertNewFolderBL(folderName);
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
        //            string baseFolderPath = Server.MapPath("~/PatientDocuments/" + patientId);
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

        //                        int counter = 1;
        //                        while (File.Exists(filePath))
        //                        {
        //                            filePath = Path.Combine(folderPath, Path.GetFileNameWithoutExtension(file.FileName) + "_" + counter + fileExtension);
        //                            counter++;
        //                        }

        //                        file.SaveAs(filePath);
        //                        string relativePath = "~/PatientDocuments/" + patientId + "/" + documentTypeName + "/" + folderName + "/" + Path.GetFileName(filePath);
        //                        attachDocumentLink = ResolveUrl(relativePath);
        //                        fileLinks.Add($"<div><strong>{fileName}</strong><br/>" +
        //                             $"<a href='#' class='btn btn-info btn-sm' data-bs-toggle='modal' data-bs-target='#docModal' data-url='{attachDocumentLink}'>View</a></div>");
        //                        Add_TreatmentDetails_Entity entity = new Add_TreatmentDetails_Entity
        //                        {
        //                            DoctorID = ViewState["DoctorId"] != null ? Convert.ToInt32(ViewState["DoctorId"]) : 0,
        //                            PatientID = Convert.ToInt32(patientId),
        //                            DocumentTypeID = documentTypeId,
        //                            MedicalDocumentName = documentName,
        //                            FolderNameID = folderNameId,
        //                            DocumentDate = DateTime.Parse(documentDate),
        //                            AttachedReport = attachDocumentLink,
        //                            CreatedBy = createdBy,
        //                            CreatedDate = createdDate
        //                        };
        //                        Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
        //                        details_BL.SaveMedicalHistoryBL(entity);
        //                        ScriptManager.RegisterStartupScript(this, GetType(), "ShowSuccessMessage", "alert('Document uploaded successfully.');", true);
        //                    }
        //                }
        //            }
        //            string folName = txtNewFolder.Text;
        //            }
        //        catch (Exception ex)
        //        {
        //            Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
        //        }
        //    }
        //}
        /// <summary>
        /// This function used to cancel the enter value in modal
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void btnCancelModal_Click(object sender, EventArgs e)
        //{
        //    txtDocDate.Text = "";
        //    txtDocName.Text = "";
        //    txtNewFolder.Text = "";
        //    ddExistingFolder.SelectedIndex = -1;
        //    ddDType.SelectedIndex = -1;
        //}
        /// <summary>
        /// This function used to view the details
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void TreatmentDetailsGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "View")
            {
                int treatmentDetailsId = Convert.ToInt32(e.CommandArgument);
                PopulateDetailsSection(treatmentDetailsId);
                SetFieldsReadOnly(true);
                btnSubmit.Enabled = false;
                btnCancel.Enabled = false;
               //btnUploadDocument.Enabled = false;
            }
            if (e.CommandName == "EditInfo")
            {
                int treatmentDetailsId = Convert.ToInt32(e.CommandArgument);
                ViewState["TreatmentDetailsID"] = treatmentDetailsId;
                PopulateDetailsSection(treatmentDetailsId);
                SetFieldsReadOnly(false);
                btnSubmit.Text = "Update";
                btnSubmit.Enabled = true;
                btnCancel.Enabled = true;
            }
        }
        /// <summary>
        /// This function used to populate the textbox an dropdown value.
        /// </summary>
        /// <param name="treatmentDetailsId"></param>
        private void PopulateDetailsSection(int treatmentDetailsId)
        {
            try
            {
                Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
                DataSet ds = details_BL.ViewTreatmentDetailsBL(treatmentDetailsId);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                        DataRow row = ds.Tables[0].Rows[0];
                        txtAId.Text = row["AppointmentID"].ToString();
                        txtDName.Text = row["DoctorName"].ToString();
                        txtPName.Text = row["PatientName"].ToString();
                        txtNotes.Text = row["Notes"].ToString();
                        txtDCharge.Text = row["DoctorCharges"].ToString();
                        txtTCharges.Text = row["TreatmentCharges"].ToString();
                        if (row["TaxPercentage"] != DBNull.Value)
                        {
                            txtTax.Text = row["TaxPercentage"].ToString();
                        }
                        else
                        {
                            txtTax.Text = string.Empty;
                        }
                        txtTotalAmt.Text=row["TotalAmount"].ToString();
                        if (row["VisitDate"] != DBNull.Value)
                        {
                            txtDates.Text = Convert.ToDateTime(row["VisitDate"]).ToString("yyyy-MM-dd");
                        }
                        else
                        {
                            txtDates.Text = string.Empty; 
                        }
                        txtMNotes.Text = row["MedicationNotes"].ToString(); 

                        BindTreatmentStatusDropdown();
                        ddStatus.SelectedValue = row["TreatmentStatusID"].ToString();
                        BindTreatmentPlanDropdown();
                        ddTreatment.SelectedValue = row["TreatmentPlanID"].ToString();
                    
                        SetFieldsReadOnly(true);
                }
             }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function used to show the detaisl view readonly option
        /// </summary>
        /// <param name="isReadOnly"></param>
        private void SetFieldsReadOnly(bool isReadOnly)
        {
            txtAId.ReadOnly = true; 
            txtDName.ReadOnly = true; 
            txtPName.ReadOnly = true;
            txtNotes.ReadOnly = isReadOnly;
            txtDCharge.ReadOnly = isReadOnly;
            txtMNotes.ReadOnly = isReadOnly;
            txtDates.ReadOnly = isReadOnly;
            txtTCharges.ReadOnly = isReadOnly;
            ddTreatment.Enabled = !isReadOnly;
            ddStatus.Enabled = !isReadOnly;
            txtTotalAmt.Enabled = !isReadOnly;
            txtTax.Enabled = !isReadOnly;
        }
        /// <summary>
        /// This function used to bind the existing folder name
        /// </summary>
        /// <param name="patientId"></param>
        /// <param name="documentTypeId"></param>
        //private void BindViewExistingFolderDropdown(int patientId, int documentTypeId)
        //{
        //    DataSet ds_Details = new DataSet();
        //    Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
        //    try
        //    {
        //        ds_Details = details_BL.GetFoldersByPatientAndDocumentTypeBL(patientId, documentTypeId);
        //        ddVFolder.DataSource = ds_Details;
        //        ddVFolder.DataTextField = "FolderName";
        //        ddVFolder.DataValueField = "FolderNameID";
        //        ddVFolder.DataBind();
        //        ddVFolder.Items.Insert(0, new ListItem("Select Folder Name", ""));
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
        //    }
        //    finally
        //    {
        //        ds_Details.Dispose();
        //    }
        //}
        /// <summary>
        /// Thus function used to show the folder details by selecting the docuemnttype
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void ddVDocType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    int documentTypeID;
        //    int patientId;

        //    if (int.TryParse(ddVDocType.SelectedValue, out documentTypeID) &&
        //        ViewState["PatientId"] != null &&
        //        int.TryParse(ViewState["PatientId"].ToString(), out patientId))
        //    {
        //        BindViewExistingFolderDropdown(patientId, documentTypeID);
        //    }
        //    else
        //    {
        //        ddVFolder.Items.Clear();
        //        ddVFolder.Items.Add(new ListItem("Select Folder", ""));
        //    }
        //}
   /// <summary>
   /// This function used to bind all the files inside the folder
   /// </summary>
   /// <param name="sender"></param>
   /// <param name="e"></param>
        //protected void ddVFolder_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (IsPostBack)
        //    {
        //        int patientId = Convert.ToInt32(ViewState["PatientId"]);
        //        int documentTypeId = int.Parse(ddVDocType.SelectedValue);
        //        int folderNameId = int.Parse(ddVFolder.SelectedValue);
        //        string documentTypeName = ddVDocType.SelectedItem.Text;
        //        string folderName = ddVFolder.SelectedItem.Text;
        //        Add_Treatment_Details_BL treatment_Details_BL = new Add_Treatment_Details_BL();
        //        DataSet fileDetails = treatment_Details_BL.GetFileDetailsByFolderNameBL(patientId, documentTypeId, folderNameId);
        //        DataTable fileTable = fileDetails.Tables[0];
        //        StringBuilder sb = new StringBuilder();
        //        foreach (DataRow row in fileTable.Rows)
        //        {
        //            string fileName = row["FileName"].ToString();
        //            string fileUrl = ResolveUrl("~/PatientDocuments/" + patientId + "/" + documentTypeName + "/" + folderName + "/" + fileName);
        //            sb.AppendFormat("<div><strong>{0}</strong><br/>", fileName);
        //            sb.AppendFormat("<a href='#' class='btn btn-info btn-sm btn-view' data-url='{0}'>View</a>", ResolveUrl(fileUrl));
        //        }
        //        litFileLinks.Text = sb.ToString();
        //    }
        //}

        
         /// <summary>
        /// This function used to delete the row
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void TreatmentDetailsGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Add_Treatment_Details_BL treatmentDetails_BL = new Add_Treatment_Details_BL();
            try
            {
                int rowIndex = e.RowIndex;
                int treatmentdetailsID = Convert.ToInt32(TreatmentDetailsGridView.DataKeys[rowIndex].Value);
                treatmentDetails_BL.DeleteATreatmentDetailsBL(treatmentdetailsID);
                if (ViewState["AppointmentID"] != null)
                {
                    int appointId = Convert.ToInt32(ViewState["AppointmentID"]);
                    ShowGridViewDetails(appointId);
                }
                else
                {
                    Response.Write("<script>alert('Appointment ID is not available.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void txtTax_TextChanged(object sender, EventArgs e)
        {
            decimal taxRate = 0;
            decimal doctorCharges = decimal.TryParse(txtDCharge.Text, out decimal tempDocCharge) ? tempDocCharge : 0;
            decimal treatmentCharges = decimal.TryParse(txtTCharges.Text, out decimal tempTreatCharge) ? tempTreatCharge : 0;
            if (decimal.TryParse(txtTax.Text, out taxRate))
            {
                taxRate = taxRate / 100; 
                decimal totalCharges = doctorCharges + treatmentCharges;
                decimal taxAmount = totalCharges * taxRate;
                decimal totalAmount = totalCharges + taxAmount;
                txtTotalAmt.Text = totalAmount.ToString("0.00"); 
            }
            else
            {
                decimal totalAmount = doctorCharges + treatmentCharges;
                txtTotalAmt.Text = totalAmount.ToString("0.00"); 
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            Response.Redirect("Upload_Patient_Documents.aspx");
        }
    }
}
