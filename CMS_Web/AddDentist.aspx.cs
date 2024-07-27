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
                ShowGridViewDetails();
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
                dentist_Entity.FirstName = txtFName.Text;
                dentist_Entity.LastName = txtLName.Text;
                dentist_Entity.ContactNumber = txtNumber.Text;
                dentist_Entity.PhotoFilePath = lblPhotoFilePath.Text;
                dentist_Entity.Email = txtEmail.Text;
                dentist_Entity.NameInPrescription = txtNameAppear.Text;
                dentist_Entity.LicenseNo = txtLicense.Text;
                dentist_Entity.Degree = txtDegree.Text;
                dentist_Entity.CreatedBy = "admin";
                dentist_Entity.CreatedDate = DateTime.Now;
                dentist_BL.SaveDentistDetailsBL(dentist_Entity);
                ShowGridViewDetails();
                Response.Write("<script>alert('Dentist added succsessfully !!');</script>");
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
            txtNumber.Text = "";
            txtLicense.Text = "";
            txtNameAppear.Text = "";
            txtDegree.Text = "";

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
                dentist_Entity.LicenseNo = ((TextBox)DentistGridView.Rows[rowIndex].FindControl("txtGridLicense")).Text;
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
                    string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
                    string fileExtension = Path.GetExtension(fileUpload.FileName).ToLower();

                    if (allowedExtensions.Contains(fileExtension))
                    {
                        string folderPath = @"D:\CLINIC PROJECT\ClinicManagement_CMS\CMS_Web\Images";

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }
                        string fileName = Path.GetFileName(fileUpload.FileName);
                        string filePath = Path.Combine(folderPath, fileName);
                        fileUpload.SaveAs(filePath);
                        lblPhotoFilePath.Text=filePath;
                        lblUploadStatus.Text = "File uploaded successfully!";

                    }
                    else
                    {

                    }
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