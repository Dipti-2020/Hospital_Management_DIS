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
    public partial class AddTreatmentDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string appointmentID = Request.QueryString["AppointmentID"];
                string patientName = Request.QueryString["PatientName"];
                string doctorName = Request.QueryString["DoctorName"];

                // Display the values in appropriate controls
                txtAId.Text = appointmentID;
                txtPName.Text = patientName;
                txtDName.Text = doctorName;
                BindTreatmentStatusDropdown();
                BindTreatmentPlanDropdown();
                ShowGridViewDetails();
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (fileUpload.HasFile)
            {
                try
                {
                    string[] allowedExtensions = { ".pdf", ".txt", ".doc", ".png" };
                    string fileExtension = Path.GetExtension(fileUpload.FileName).ToLower();

                    if (allowedExtensions.Contains(fileExtension))
                    {
                        string folderPath = @"D:\CLINIC PROJECT\AttchedDocument";

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }
                        string fileName = Path.GetFileName(fileUpload.FileName);
                        string filePath = Path.Combine(folderPath, fileName);
                        fileUpload.SaveAs(filePath);
                        lblUpload.Text = "File uploaded successfully!";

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

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
            Add_TreatmentDetails_Entity details_Entity = new Add_TreatmentDetails_Entity();
            try
            {
                details_Entity.AppointmentID = Convert.ToInt32(txtAId.Text);
                details_Entity.PatientName = txtPName.Text;
                details_Entity.DoctorName=txtDName.Text;
                details_Entity.DoctorCharges = Convert.ToInt32(txtDCharge.Text);
                details_Entity.TreatementStatus = Convert.ToInt32(ddStatus.SelectedValue);
                details_Entity.TreatmentCost = Convert.ToInt32(txtTCharges.Text);
                details_Entity.MedicationNotes = txtMNotes.Text;
                details_Entity.Notes = txtNotes.Text;
                details_Entity.TreatmentPlanID = Convert.ToInt32(ddTreatment.SelectedValue);
                details_Entity.VisitDate = DateTime.Parse(txtDates.Text);
                details_Entity.AttachedReport = txtAttached.Text;

                details_BL.SaveTreatmentDetailsBL(details_Entity);
                ShowGridViewDetails();
                Response.Write("<script>alert('TreatmentDetails added succsessfully !!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
        public void BindTreatmentPlanDropdown()
        {
            DataSet ds_Details = new DataSet();
            Add_Treatment_Details_BL details_BL=new Add_Treatment_Details_BL();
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
        public void ShowGridViewDetails()
        {
            DataSet ds_grid = new DataSet();
            Add_Treatment_Details_BL details_BL = new Add_Treatment_Details_BL();
            ds_grid = details_BL.ShowGridViewDetailsBL();
            TreatmentDetailsGridView.DataSource = ds_grid;
            TreatmentDetailsGridView.DataBind();
            TreatmentDetailsGridView.UseAccessibleHeader = true;
        }

    }
}