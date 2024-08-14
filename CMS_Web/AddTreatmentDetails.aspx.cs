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
                string patientId = Request.QueryString["PatientId"];
                string doctorId = Request.QueryString["DoctorId"];

                txtAId.Text = appointmentID;
                txtPName.Text = patientName;
                txtDName.Text = doctorName;
                if (int.TryParse(patientId, out int pId))
                {
                    ViewState["PatientId"] = pId;
                }
                if (int.TryParse(doctorId, out int dId))
                {
                    ViewState["DoctorId"] = dId;
                }
                BindTreatmentStatusDropdown();
                BindTreatmentPlanDropdown();
                if (int.TryParse(appointmentID, out int appointId))
                {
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
                details_Entity.DoctorCharges = Convert.ToInt32(txtDCharge.Text);
                details_Entity.TreatementStatusID = Convert.ToInt32(ddStatus.SelectedValue);
                details_Entity.TreatmentCost = Convert.ToInt32(txtTCharges.Text);
                details_Entity.MedicationNotes = txtMNotes.Text;
                details_Entity.Notes = txtNotes.Text;
                details_Entity.TreatmentPlanID = Convert.ToInt32(ddTreatment.SelectedValue);
                details_Entity.VisitDate = DateTime.Parse(txtDates.Text);
                details_BL.SaveTreatmentDetailsBL(details_Entity);
                ShowGridViewDetails(details_Entity.AppointmentID);
                Response.Write("<script>alert('TreatmentDetails added succsessfully !!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }

        }
        /// <summary>
        /// This function is used to cancel the record
        /// Created By:Diptimayee
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtPName.Text = "";
            txtNotes.Text = "";
            txtMNotes.Text = "";
            txtDates.Text = "";
            txtAId.Text = "";
            //txtAttached.Text = "";
            txtDCharge.Text = "";
            ddStatus.SelectedIndex = -1;
            ddTreatment.SelectedIndex = -1;
            txtTCharges.Text = "";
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
                decimal doctorCharges = row.Table.Columns.Contains("DoctorCharges") ? Convert.ToDecimal(row["DoctorCharges"]) : 0;
                decimal treatmentCharges = row.Table.Columns.Contains("TreatmentCharges") ? Convert.ToDecimal(row["TreatmentCharges"]) : 0;
                decimal totalCharges = doctorCharges + treatmentCharges;
                string patientId = row.Table.Columns.Contains("PatientId") ? row["PatientId"].ToString() : "0";
                string doctorId = row.Table.Columns.Contains("DoctorId") ? row["DoctorId"].ToString() : "0";
                string url = $"AddPayment.aspx?AppointmentID={appointmentId}&PatientName={HttpUtility.UrlEncode(patientName)}&DoctorName={HttpUtility.UrlEncode(doctorName)}&TotalCharges={totalCharges}&PatientId={HttpUtility.UrlEncode(patientId)}&DoctorId={HttpUtility.UrlEncode(doctorId)}";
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
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {
                string filePath = e.CommandArgument.ToString();
                DownloadFile(filePath);
            }
        }
        private void DownloadFile(string filePath)
        {
            string absolutePath = Server.MapPath(filePath);

            if (File.Exists(absolutePath))
            {
                FileInfo fileInfo = new FileInfo(absolutePath);

                Response.Clear();
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileInfo.Name);
                Response.AddHeader("Content-Length", fileInfo.Length.ToString());
                Response.WriteFile(absolutePath);
                Response.End();
            }
            else
            {
                Response.Write("<script>alert('File not found.');</script>");
            }
        }
        protected void btnSaveModal_Click(object sender, EventArgs e)
        {
            if (fileUplaodAttached.HasFiles)
            {
                try
                {
                    string patientId = ViewState["PatientId"]?.ToString() ?? "UnknownPatient";
                    string folderPath = Server.MapPath("~/PatientDocuments/" + patientId);

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    List<string> fileLinks = new List<string>();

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

                                string relativePath = "~/PatientDocuments/" + patientId + "/" + Path.GetFileName(filePath);
                                string fileUrl = ResolveUrl(relativePath);

                                fileLinks.Add($"<div><strong>{fileName}</strong><br/>" +
                                $"<a href='#' class='btn btn-info btn-sm' data-bs-toggle='modal' data-bs-target='#docModal' data-url='{fileUrl}'>View</a></div");
                             }
                            else
                            {
                            }
                        }
                    }
                   litFileLinks.Text = string.Join("<br/><br/>", fileLinks);
                    ScriptManager.RegisterStartupScript(this, GetType(), "ShowViewReportModal", "$('#viewreport').modal('show');", true);
                }
                catch (Exception ex)
                {
                }
            }
        }

        protected void btnCancelModal_Click(object sender, EventArgs e)
        {
            txtDocDate.Text = "";
            txtDocName.Text = "";
        }
}
}