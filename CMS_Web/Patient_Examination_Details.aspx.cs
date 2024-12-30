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
    public partial class Patient_Examination_Details : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string patientName = Request.QueryString["PatientName"];
                string patientContactNo = Request.QueryString["PatientContactNo"];
                string patientId = Request.QueryString["PatientID"];
                if (!string.IsNullOrEmpty(patientContactNo))
                {
                    txtSearch.Text = HttpUtility.UrlDecode(patientContactNo);
                    txtSearch.ReadOnly = true;
                }
                if (!string.IsNullOrEmpty(patientName))
                {
                    ListItem patientItem = new ListItem(HttpUtility.UrlDecode(patientName), patientId);
                    ddPName.Items.Add(patientItem);
                    ddPName.SelectedValue = patientId;
                    ddPName.Enabled = false;
                }
                if (int.TryParse(patientId, out int pId))
                {
                    ViewState["PatientID"] = pId;
                    lblPatientId.Text = pId.ToString();
                    CheckAndFillExaminationDetails(pId);
                }
                else
                {
                    ViewState["PatientID"] = null;
                }
                //SetFieldsReadOnly();
                //btnSubmit.Enabled = true;
                //btnEdit.Enabled = false;
            }
        }
        private void CheckAndFillExaminationDetails(int patientId)
        {
            try
            {
                Patients_Examination_DetailsBL patients = new Patients_Examination_DetailsBL(); 
                DataSet ds = patients.GetPatientExaminationDetailsByPatientIDBL(patientId); 
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                { 
                    DataRow row = ds.Tables[0].Rows[0]; 
                    txtChiefComplaint.Text = row["ChiefComplaint"].ToString(); 
                    txtExamination.Text = row["OnExamination"].ToString(); 
                    txtSoftTissue.Text = row["SoftTissueExamination"].ToString(); 
                    txtHardTissue.Text = row["HardTissueExamination"].ToString(); 
                    txtCaries.Text = row["Caries"].ToString(); 
                    txtCervicalAbrasions.Text = row["CervicalAbrasions"].ToString();
                    txtAttrition.Text = row["Attrition"].ToString(); 
                    txtTMJ.Text = row["TMJ"].ToString();
                    txtMuscles.Text = row["MusclesOfMastication"].ToString();
                    txtMouthOpening.Text = row["MouthOpening"].ToString();
                    txtDiagnosis.Text = row["Diagnosis"].ToString(); 
                    SetFieldsReadOnly(); 
                    btnSubmit.Enabled = false; 
                    btnEdit.Enabled = true; 
                } 
                else
                { 
                    ClearFormFields(); 
                    MakeFieldsEditable(); 
                    btnSubmit.Enabled = true; 
                    btnEdit.Enabled = false; 
                }
            } catch (Exception ex) 
            { 
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
            } 
        }
        public void BindPatientDetailsDropdown(string contactNo, string firstName, string middleName, string lastName)
        {
            DataSet ds_Details = new DataSet();
            Patients_Examination_DetailsBL fileBL = new Patients_Examination_DetailsBL();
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
        protected void ddPName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selectedValue = ddPName.SelectedValue;
               
                if (string.IsNullOrEmpty(selectedValue) || selectedValue == "0")
                {
                    ClearFormFields();
                    SetFieldsReadOnly();
                    btnSubmit.Enabled = true;
                    btnEdit.Enabled = false;
                }
                else 
                {
                    int patientId;
                    if (int.TryParse(selectedValue, out patientId))
                    {
                        CheckAndFillExaminationDetails(patientId);
                    }
                    //    if (int.TryParse(selectedValue, out patientId))
                    //    {
                    //        Patients_Examination_DetailsBL patients = new Patients_Examination_DetailsBL();
                    //DataSet ds = patients.GetPatientExaminationDetailsByPatientIDBL(patientId);
                    //        //if (ds.Tables.Count > 0)
                    //        //{
                    //        //    if (ds.Tables[0].Rows.Count > 0)
                    //        //    {
                    //        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    //        {
                    //            // Patient exists, fill the form with the fetched details
                    //            DataRow row = ds.Tables[0].Rows[0];
                    //        txtChiefComplaint.Text = row["ChiefComplaint"].ToString();
                    //        txtExamination.Text = row["OnExamination"].ToString();
                    //        txtSoftTissue.Text = row["SoftTissueExamination"].ToString();
                    //        txtHardTissue.Text = row["HardTissueExamination"].ToString();
                    //        txtCaries.Text = row["Caries"].ToString();
                    //        txtCervicalAbrasions.Text = row["CervicalAbrasions"].ToString();
                    //        txtAttrition.Text = row["Attrition"].ToString();
                    //        txtTMJ.Text = row["TMJ"].ToString();
                    //        txtMuscles.Text = row["MusclesOfMastication"].ToString();
                    //        txtMouthOpening.Text = row["MouthOpening"].ToString();
                    //        txtDiagnosis.Text = row["Diagnosis"].ToString();
                    //        SetFieldsReadOnly();

                    //        btnSubmit.Enabled = false;
                    //        btnEdit.Enabled = true;
                    //    }
                    //    else
                    //    {
                    //        ClearFormFields();
                    //            MakeFieldsEditable();
                    //            btnSubmit.Enabled = true;
                    //        btnEdit.Enabled = false;
                    //    }
                    //}

                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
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
                Patients_Examination_DetailsBL fileBL = new Patients_Examination_DetailsBL();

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
                    lblError.Text = "Patient doesn't exist.";
                    lblError.Visible = true;
                    ddPName.SelectedIndex = -1;
                    ddPName.Enabled = false;
                }
                else
                {
                    ddPName.Enabled = true;
                    lblError.Visible=false;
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

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Patient_Examination_Details_Entity details_Entity=new Patient_Examination_Details_Entity();
            Patients_Examination_DetailsBL patients_Examination=new Patients_Examination_DetailsBL();
            try
            {
                if (ddPName.SelectedValue == null || ddPName.SelectedValue == "0")
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a patient.');", true);
                    return;
                }
                details_Entity.PId = Convert.ToInt32(ddPName.SelectedValue); 
                details_Entity.ChiefComplaint = txtChiefComplaint.Text;
                details_Entity.OnExamination=txtExamination.Text;
                details_Entity.SoftTissueExamination = txtSoftTissue.Text;
                details_Entity.HardTissueExamination = txtHardTissue.Text;
                details_Entity.Caries = txtCaries.Text;
                details_Entity.CervicalAbrasions = txtCervicalAbrasions.Text;
                details_Entity.Attrition = txtAttrition.Text;
                details_Entity.TMJ = txtTMJ.Text;
                details_Entity.MusclesOfMastication = txtMuscles.Text;
                details_Entity.MouthOpening = txtMouthOpening.Text;
                details_Entity.Diagnosis = txtDiagnosis.Text;

                if (btnSubmit.Text == "Save")
                {
                    details_Entity.CreatedDate= DateTime.Now;
                    patients_Examination.SavePatientExaminationDetailsBL(details_Entity);
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Patient examination details saved successfully.');", true);
                }
                else if (btnSubmit.Text == "Update")
                {
                    details_Entity.UpdatedDate = DateTime.Now;
                    patients_Examination.UpdatePatientDentalHistoryBL(details_Entity);
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Patient examination details updated successfully!');", true);
                }

                // Set fields to readonly after submit
                SetFieldsReadOnly();
                btnSubmit.Enabled = false;
                btnCancel.Enabled = false;
                btnEdit.Enabled = true;

            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: " + ex.Message + "');", true);
            }

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFormFields();
        }
        private void SetFieldsReadOnly()
        {
            txtChiefComplaint.ReadOnly = true;
            txtExamination.ReadOnly = true;
            txtSoftTissue.ReadOnly = true;
            txtHardTissue.ReadOnly = true;
            txtCaries.ReadOnly = true;
            txtCervicalAbrasions.ReadOnly = true;
            txtAttrition.ReadOnly = true;
            txtTMJ.ReadOnly = true;
            txtMuscles.ReadOnly = true;
            txtMouthOpening.ReadOnly = true;
            txtDiagnosis.ReadOnly = true;
            //ddPName.Enabled = false;
        }
        private void ClearFormFields()
        {
            txtChiefComplaint.Text = string.Empty;
            txtExamination.Text = string.Empty;
            txtSoftTissue.Text = string.Empty;
            txtHardTissue.Text = string.Empty;
            txtCaries.Text = string.Empty;
            txtCervicalAbrasions.Text = string.Empty;
            txtAttrition.Text = string.Empty;
            txtTMJ.Text = string.Empty;
            txtMuscles.Text = string.Empty;
            txtMouthOpening.Text = string.Empty;
            txtDiagnosis.Text = string.Empty;
            //ddPName.SelectedIndex = -1;
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            btnSubmit.Text = "Update";
            MakeFieldsEditable();
            btnSubmit.Enabled = true;   
            btnEdit.Enabled = false;
        }
        private void MakeFieldsEditable()
        {
            // Enable the textboxes for editing
            txtChiefComplaint.ReadOnly = false;
            txtExamination.ReadOnly = false;
            txtSoftTissue.ReadOnly = false;
            txtHardTissue.ReadOnly = false;
            txtCaries.ReadOnly = false;
            txtCervicalAbrasions.ReadOnly = false;
            txtAttrition.ReadOnly = false;
            txtTMJ.ReadOnly = false;
            txtMuscles.ReadOnly = false;
            txtMouthOpening.ReadOnly = false;
            txtDiagnosis.ReadOnly = false;
        }

        protected void btnPatient_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddPatients.aspx");
        }
    }
}