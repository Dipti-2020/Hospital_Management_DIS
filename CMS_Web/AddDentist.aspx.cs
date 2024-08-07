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
            Add_Dentist_Entity dentist_Entity = new Add_Dentist_Entity();
            Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
            try
            {
                dentist_Entity.ClinicName=txtCName.Text;
                dentist_Entity.BranchLocation = ddBName.SelectedValue;
                dentist_Entity.FirstName = txtFName.Text;
                dentist_Entity.LastName = txtLName.Text;
                dentist_Entity.ContactNumber = txtNumber.Text;
                dentist_Entity.PhotoFilePath = lblPhotoFilePath.Text;
                dentist_Entity.Email = txtEmail.Text;
                dentist_Entity.Password = txtPswd.Text;
                dentist_Entity.RoleID = Convert.ToInt32(ddRole.SelectedValue);
                dentist_Entity.NameInPrescription = txtNameAppear.Text;
                dentist_Entity.LicenseNo = txtLicense.Text;
                dentist_Entity.Degree = txtDegree.Text;
                dentist_Entity.CreatedBy = "admin";
                dentist_Entity.CreatedDate = DateTime.Now;
                //int roleId = 2;
                dentist_BL.SaveDentistDetailsBL(dentist_Entity);

                ShowGridViewDetails();
                Response.Write("<script>alert('Doctor added succsessfully !!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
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
            txtFName.Text = "";
            txtLName.Text = "";
            txtEmail.Text = "";
            txtPswd.Text = "";
            txtNumber.Text = "";
            txtLicense.Text = "";
            txtNameAppear.Text = "";
            txtDegree.Text = "";
            ddRole.SelectedIndex = -1;
            ddBName.SelectedIndex = -1;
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
        protected void DentistGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                DentistGridView.EditIndex = e.NewEditIndex;
                ShowGridViewDetails();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to cancel the edit row
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void DentistGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                DentistGridView.EditIndex = -1;
                ShowGridViewDetails();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to update the grid view details
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void DentistGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
            Add_Dentist_Entity dentist_Entity = new Add_Dentist_Entity();
            try
            {
                int rowIndex = e.RowIndex;
                dentist_Entity.DentistID = Convert.ToInt32(DentistGridView.DataKeys[rowIndex].Value);
                dentist_Entity.NameInPrescription = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridDName")).Text;
                //dentist_Entity.LastName = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridLName")).Text;
                dentist_Entity.Email = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridEmail")).Text;
                dentist_Entity.ContactNumber = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridNumber")).Text;
                //dentist_Entity.LicenseNo = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridLicense")).Text;
                dentist_Entity.UpdatedDate = DateTime.Now;
                dentist_BL.UpdateDentistDetailsBL(dentist_Entity);

                DentistGridView.EditIndex = -1;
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
        /// This function is used to delete the row
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void DentistGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
            try
            {
                int rowIndex = e.RowIndex;
                int id = Convert.ToInt32(DentistGridView.DataKeys[rowIndex].Value);
                dentist_BL.DeleteDentistDetailsBL(id);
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
        /// This function is used to show the grid view
        /// Created By:Diptimayee
        /// Craeted On:22/07/2024
        /// </summary>
        public void ShowGridViewDetails()
        {
            DataSet ds_grid = new DataSet();
            Add_Dentist_BL dentist_BL = new Add_Dentist_BL();
            ds_grid = dentist_BL.ShowGridViewDetailsBL();
            DataTable dt = ds_grid.Tables[0];
            DataView dv = dt.DefaultView;
            dv.Sort = "CreatedDate DESC";
            DataTable sortedDT = dv.ToTable();
            DentistGridView.DataSource = sortedDT;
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

                    // Save the file to the server
                    fileUpload.SaveAs(filePath);
                    lblPhotoFilePath.Text = relativePath;
                    lblUploadStatus.Text = "File uploaded successfully!";

                    //// Save the relative path in the database
                    //UserData userData = new UserData();
                    //int userId = 1; // Replace with the actual user's ID
                    //userData.SaveUserImagePath(userId, relativePath);

                    // Update the displayed image
                    //UserImage.ImageUrl = relativePath;


                    //string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
                    //string fileExtension = Path.GetExtension(fileUpload.FileName).ToLower();

                    //if (allowedExtensions.Contains(fileExtension))
                    //{
                    //    string folderPath = @"D:\CLINIC PROJECT\ClinicManagement_CMS\CMS_Web\Images";

                    //    if (!Directory.Exists(folderPath))
                    //    {
                    //        Directory.CreateDirectory(folderPath);
                    //    }
                    //    string fileName = Path.GetFileName(fileUpload.FileName);
                    //    string filePath = Path.Combine(folderPath, fileName);
                    //    fileUpload.SaveAs(filePath);
                    //    lblPhotoFilePath.Text=filePath;
                    //    lblUploadStatus.Text = "File uploaded successfully!";

                    //}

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
    }
}