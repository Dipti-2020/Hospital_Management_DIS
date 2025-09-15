using CMS_BusinessLogic;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CMS_Web
{
    public partial class AddDentist : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShowGridViewDetails();
            }
        }

        /// <summary>
        /// Save or Update Doctor
        /// </summary>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            var doctorEntity = new DoctorEntity();   // <-- use the correct entity class
            var doctorBL = new Add_Dentist_BL();

            try
            {
                // Map fields from the form to the entity
                doctorEntity.FullName = txtFullName.Text.Trim();
                doctorEntity.Specialization = ddSpecialization.SelectedValue;

                doctorEntity.ExperienceYears = string.IsNullOrWhiteSpace(txtExperience.Text)
                                                ? 0
                                                : Convert.ToDecimal(txtExperience.Text);

                doctorEntity.ConsultationFee = string.IsNullOrWhiteSpace(txtFee.Text)
                                                ? 0
                                                : Convert.ToDecimal(txtFee.Text);

                doctorEntity.LicenseNo = txtLicense.Text.Trim();
                doctorEntity.Email = txtEmail.Text.Trim();
                doctorEntity.ContactNumber = txtNumber.Text.Trim();
                doctorEntity.Shift = ddShift.SelectedValue;
                doctorEntity.PhotoFilePath = ViewState["PhotoPath"]?.ToString() ?? string.Empty;

                if (btnSubmit.Text.Equals("Save", StringComparison.OrdinalIgnoreCase))
                {
                    doctorEntity.CreatedBy = "admin";          // Or current user name
                    doctorEntity.CreatedDate = DateTime.Now;

                    doctorBL.SaveDoctorDetailsBL(doctorEntity);

                    ScriptManager.RegisterStartupScript(
                        this, GetType(), "alert",
                        "alert('Doctor added successfully!');", true);
                }
                else   // Update mode
                {
                    doctorEntity.DoctorID = Convert.ToInt32(ViewState["DoctorID"]);
                    doctorEntity.UpdatedDate = DateTime.Now;

                    doctorBL.UpdateDoctorDetailsBL(doctorEntity);

                    ScriptManager.RegisterStartupScript(
                        this, GetType(), "alert",
                        "alert('Doctor updated successfully!');", true);

                    btnSubmit.Text = "Save";
                }

                ClearForm();
                ShowGridViewDetails();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(
                    this, GetType(), "alert",
                    $"alert('Error: {ex.Message}');", true);
            }
        }


        /// <summary>
        /// Validate Required Fields
        /// </summary>
        public bool ValidateInput()
        {
            lblError.Text = "";
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                lblError.Text += "Full Name is required.<br/>";
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(ddSpecialization.SelectedValue))
            {
                lblError.Text += "Please select Specialization.<br/>";
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblError.Text += "Email is required.<br/>";
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                lblError.Text += "Contact Number is required.<br/>";
                isValid = false;
            }

            lblError.Visible = !isValid;
            return isValid;
        }

        /// <summary>
        /// Clear Form
        /// </summary>
        private void ClearForm()
        {
            txtFullName.Text = string.Empty;
            txtExperience.Text = string.Empty;
            txtFee.Text = string.Empty;
            txtLicense.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtNumber.Text = string.Empty;

            // Dropdowns
            ddSpecialization.SelectedIndex = 0;
            ddShift.SelectedIndex = 0;
            // Image preview
            imgPreview.Visible = false;
            ViewState["PhotoPath"] = null;

            // Reset button text if needed
            if (btnSubmit.Text.Equals("Update", StringComparison.OrdinalIgnoreCase))
            {
                btnSubmit.Text = "Save";
            }
        }
        /// <summary>
        /// Show Grid Data
        /// </summary>
        public void ShowGridViewDetails()
        {
            Add_Dentist_BL doctorBL = new Add_Dentist_BL();
            DataSet ds = doctorBL.ShowGridViewDetailsBL();

            if (ds != null && ds.Tables.Count > 0)
            {
                DentistGridView.DataSource = ds;
                DentistGridView.DataBind();
            }
        }

        /// <summary>
        /// Upload Photo
        /// </summary>
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (fileUpload.HasFile)
            {
                try
                {
                    string fileName = Path.GetFileName(fileUpload.FileName);
                    string relativePath = "~/Images/" + fileName;
                    string filePath = Server.MapPath(relativePath);

                    fileUpload.SaveAs(filePath);
                    ViewState["PhotoPath"] = relativePath;
                    imgPreview.ImageUrl = relativePath;
                    imgPreview.Visible = true;
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error uploading photo: " + ex.Message + "');</script>");
                }
            }
        }

        /// <summary>
        /// Make form read-only or editable
        /// </summary>
        private void SetFieldsReadOnly(bool isReadOnly)
        {
            txtFullName.ReadOnly = isReadOnly;
            ddSpecialization.Enabled = !isReadOnly;
            txtExperience.ReadOnly = isReadOnly;
            txtFee.ReadOnly = isReadOnly;
            txtLicense.ReadOnly = isReadOnly;
            txtEmail.ReadOnly = isReadOnly;
            txtNumber.ReadOnly = isReadOnly;
            ddShift.Enabled = !isReadOnly;
           
            fileUpload.Enabled = !isReadOnly;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}
