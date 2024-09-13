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
    public partial class AddDentist : System.Web.UI.Page
    {
        string password;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                BindBranchDropdown();
                PopulateClinicName();
                ShowGridViewDetails();
                GetRoleDetailsDropdown();
            }
        }
        private void PopulateClinicName()
        {
            Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
            try
            {
                DataSet clinicDS = dentist_BL.GetClinicNameBL(); // Fetch the clinic details
                if (clinicDS != null && clinicDS.Tables.Count > 0 && clinicDS.Tables[0].Rows.Count > 0)
                {
                    // Assuming you want the first clinic's name
                    string clinicName = clinicDS.Tables[0].Rows[0]["ClinicName"].ToString();
                    txtCName.Text = clinicName; // Set clinic name to label
                }
                else
                {
                    txtCName.Text = "Clinic name not found";
                }
            }
            catch (Exception ex)
            {
                txtCName.Text = "Error: " + ex.Message; // Display error message if any
            }
        }

        /// <summary>
        /// This function is used to save the dentist information
        /// Created By:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                
                Add_Dentist_Entity dentist_Entity = new Add_Dentist_Entity();
                Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
                try
                {
                    
                    dentist_Entity.ClinicName = txtCName.Text;
                    dentist_Entity.BranchLocation = ddBName.SelectedValue;
                    dentist_Entity.FirstName = txtFName.Text;
                    dentist_Entity.LastName = txtLName.Text;
                    dentist_Entity.ContactNumber = txtNumber.Text;
                    dentist_Entity.PhotoFilePath = lblPhotoFilePath.Text;
                    dentist_Entity.Email = txtEmail.Text;
                    dentist_Entity.Password = txtPass.Text;
                    //dentist_Entity.Password = encryptPass(password);

                    dentist_Entity.RoleID = Convert.ToInt32(ddRole.SelectedValue);
                    dentist_Entity.NameInPrescription = txtNameAppear.Text;
                    dentist_Entity.LicenseNo = txtLicense.Text;
                    dentist_Entity.Degree = txtDegree.Text;
                    dentist_Entity.CreatedBy = "admin";
                    
                    if (btnSubmit.Text == "Save")
                    {
                        dentist_Entity.CreatedDate = DateTime.Now;
                        dentist_BL.SaveDentistDetailsBL(dentist_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Doctor added successfully!');", true);
                    }
                    else
                    {
                        dentist_Entity.DentistID = Convert.ToInt32(ViewState["DoctorID"]);
                        dentist_Entity.UpdatedDate = DateTime.Now;
                        dentist_BL.UpdateDentistDetailsBL(dentist_Entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Doctor updated successfully!');", true);
                        btnSubmit.Text = "Save";
                    }
                    hiddenPassword.Value = string.Empty;
                    clearForm();
                    ShowGridViewDetails();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('" + ex.Message + "');</script>");
                }
            }
        }
        public bool ValidateInput()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtFName.Text))
            {
                isValid = false;
                lblError.Text += "First Name is required.<br/>";
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                isValid = false;
                lblError.Text += "Email is required.<br/>";
            }
            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                isValid = false;
                lblError.Text += "Password is required.<br/>";
            }
            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                isValid = false;
                lblError.Text += "Contact Number is required.<br/>";
            }
            if (ddBName.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select branch dropdown.<br/>";
            }
            if (ddRole.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select role dropdown.<br/>";
            }
            lblError.Visible = !isValid;

            return isValid;
        }

        public static string encryptPass(string password)
        {
            try
            {
                byte[] encData_byte = new byte[password.Length];
                encData_byte = System.Text.Encoding.UTF8.GetBytes(password);
                string encodedData = Convert.ToBase64String(encData_byte);
                return encodedData;
            }
            catch (Exception ex)
            {
                throw new Exception("Error in base64Encode" + ex.Message);
            }
        }

        public string decryptPass(string passdata)
        {
            System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
            System.Text.Decoder utf8Decode = encoder.GetDecoder();
            byte[] todecode_byte = Convert.FromBase64String(passdata);
            int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
            char[] decoded_char = new char[charCount];
            utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
            string result = new String(decoded_char);
            return result;
        }


        /// <summary>
        /// This function is used to cancel the dentist information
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
            txtFName.Text = "";
            txtLName.Text = "";
            txtEmail.Text = "";
            txtPass.Text=string.Empty;
            txtNumber.Text = "";
            txtLicense.Text = "";
            txtNameAppear.Text = "";
            txtDegree.Text = "";
            ddRole.SelectedIndex = -1;
            ddBName.SelectedIndex = -1;
            SetFieldsReadOnly(false,false);
            if (btnSubmit.Text == "Update")
            {
                btnSubmit.Text = "Save";
            }
            hiddenPassword.Value=string.Empty;
        }
        /// <summary>
        /// This function is used to bind the branch dropdown
        /// Created By:Diptimayee
        /// Created Date:30/07/2024
        /// </summary>
        public void BindBranchDropdown()
        {
            DataSet BranchDD = new DataSet();
            Add_Dentist_BL dentist_BL= new Add_Dentist_BL();
            try
            {
                BranchDD = dentist_BL.BindBranchDrodownBL();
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
        public void GetRoleDetailsDropdown()
        {
            DataSet RoleDD = new DataSet();
            Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
            try
            {
                RoleDD = dentist_BL.GetRoleDetailsBL();
                if (RoleDD != null && RoleDD.Tables.Count > 0 && RoleDD.Tables[0].Rows.Count > 0)
                {
                    ddRole.DataSource = RoleDD.Tables[0];
                    ddRole.DataTextField = "RoleName";
                    ddRole.DataValueField = "RoleId";
                    ddRole.DataBind();
                    ddRole.Items.Insert(0, new ListItem("Select Role name", ""));
                }
                else
                {
                    ddRole.Items.Clear();
                    ddRole.Items.Insert(0, new ListItem("No Role found", ""));
                }

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error in Role name: " + ex.Message + "');</script>");
            }
            finally
            {
                RoleDD.Dispose();
            }
        }
        /// <summary>
        /// This function is used to edit the row
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void DentistGridView_RowEditing(object sender, GridViewEditEventArgs e)
        //{
        //    try
        //    {
        //        DentistGridView.EditIndex = e.NewEditIndex;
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
        //protected void DentistGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        //{
        //    try
        //    {
        //        DentistGridView.EditIndex = -1;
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
        //protected void DentistGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        //{
        //    Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
        //    Add_Dentist_Entity dentist_Entity = new Add_Dentist_Entity();
        //    try
        //    {
        //        int rowIndex = e.RowIndex;
        //        dentist_Entity.DentistID = Convert.ToInt32(DentistGridView.DataKeys[rowIndex].Value);
        //        dentist_Entity.BranchLocation = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridBranch")).Text;
        //        dentist_Entity.FirstName = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridFName")).Text;
        //        dentist_Entity.LastName = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridLName")).Text;
        //        dentist_Entity.Email = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridEmail")).Text;
        //        dentist_Entity.ContactNumber = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridNumber")).Text;
                
        //        dentist_Entity.UpdatedDate = DateTime.Now;
        //        dentist_BL.UpdateDentistDetailsBL(dentist_Entity);

        //        DentistGridView.EditIndex = -1;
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
        //protected void DentistGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        //{
        //    Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
        //    try
        //    {
        //        int rowIndex = e.RowIndex;
        //        int id = Convert.ToInt32(DentistGridView.DataKeys[rowIndex].Value);
        //        dentist_BL.DeleteDentistDetailsBL(id);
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
        /// Craeted On:22/07/2024
        /// </summary>
        public void ShowGridViewDetails()
        {
            DataSet ds_grid = new DataSet();
            Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
            ds_grid = dentist_BL.ShowGridViewDetailsBL();
            DentistGridView.DataSource = ds_grid;
            DentistGridView.DataBind();
            DentistGridView.UseAccessibleHeader = true;
        }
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
                    lblPhotoFilePath.Text = relativePath;
                    lblUploadStatus.Text = "File uploaded successfully!";

                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error uploading document: " + ex.Message + "');</script>");
                }
            }
            else
            {
                Response.Write("<script>alert('Please select a file to upload.');</script>");
            }
            
        }

        protected void DentistGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "View")
            {
                int DoctorId = Convert.ToInt32(e.CommandArgument);
                //SetFieldsReadOnly(true);
                SetFieldsReadOnly(true, true);
                View_DoctorInfo(DoctorId);
                btnSubmit.Enabled = false;
                btnCancel.Enabled = false;
            }
            if (e.CommandName == "EditInfo")
            {
                int DoctorId = Convert.ToInt32(e.CommandArgument);
                ViewState["DoctorID"] = DoctorId;
                //txtCName.ReadOnly = true;
                View_DoctorInfo(DoctorId);
                SetFieldsReadOnly(false,false);
                btnSubmit.Text = "Update";
                btnSubmit.Enabled = true;
                btnCancel.Enabled = true;
            }
        }
        private void View_DoctorInfo(int DoctorId)
        {
            try
            {
                Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
                DataSet ds = dentist_BL.ViewDoctorInfoBL(DoctorId);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    txtCName.Text = row["ClinicName"].ToString();
                    txtDegree.Text = row["Degree"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    txtFName.Text = row["FirstName"].ToString();
                    txtLName.Text = row["LastName"].ToString();
                    txtNameAppear.Text = row["NameInPrescription"].ToString();
                    txtNumber.Text = row["ContactNumber"].ToString();
                    //password = row["Password"].ToString();
                    //hiddenPassword.Value = decryptPass(password);
                    //txtPass.Text = MaskPassword(hiddenPassword.Value);
                    hiddenPassword.Value= row["Password"].ToString();
                    txtPass.Text = MaskPassword(hiddenPassword.Value);
                    txtLicense.Text = row["LicenseNo"].ToString();
                    BindBranchDropdown();
                    GetRoleDetailsDropdown();
                    ddBName.SelectedValue = row["BranchLocation"].ToString();
                    ddRole.SelectedValue = row["RoleID"].ToString();
                    //SetFieldsReadOnly(true);
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        private string MaskPassword(string value)
        {
            // Replace each character with an asterisk (*).
            return new string('*', value.Length);
        }
        private void SetFieldsReadOnly(bool isReadOnly, bool disableUploadButton)
        {
            //txtCName.ReadOnly = isReadOnly;
            txtCName.ReadOnly = true;
            txtFName.ReadOnly = isReadOnly;
            txtLName.ReadOnly = isReadOnly;
            txtLicense.ReadOnly = isReadOnly;
            txtEmail.ReadOnly = isReadOnly;
            txtNumber.ReadOnly = isReadOnly;
            txtPass.ReadOnly = isReadOnly;
            txtDegree.ReadOnly = isReadOnly;
            txtNameAppear.ReadOnly = isReadOnly;
            ddRole.Enabled = !isReadOnly;
            ddBName.Enabled = !isReadOnly;
            btnUpload.Enabled = !disableUploadButton;
        }

        protected void btnAddAppointment_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddAppointment.aspx");
        }
    }
}