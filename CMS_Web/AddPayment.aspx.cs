using CMS_BusinessLogic;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CMS_Web
{
    public partial class AddPayment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string treatmentdetailsID = Request.QueryString["TreatmentDetailsID"];
                string appointmentID = Request.QueryString["AppointmentID"];
                string patientName = Request.QueryString["PatientName"];
                string doctorName = Request.QueryString["DoctorName"];
                string patientId = Request.QueryString["PatientId"];
                string doctorId = Request.QueryString["DoctorId"];
                string treatmentname = Request.QueryString["TreatmentPlanName"];
                string treatmentnameId = Request.QueryString["TreatmentID"];
                string totalCharges = Request.QueryString["TotalCharges"];
                //decimal Charges = Convert.ToDecimal(totalCharges);
                //int TreatmentDetailsID = Convert.ToInt32(treatmentdetailsID);
                //decimal T_AMT=CalculateTotalAmount(Charges, TreatmentDetailsID);
                txtTreatment.Text = string.IsNullOrEmpty(treatmentdetailsID) ? "N/A" : treatmentdetailsID;
                txtAId.Text = string.IsNullOrEmpty(appointmentID) ? "N/A" : appointmentID;
                txtPName.Text = string.IsNullOrEmpty(patientName) ? "N/A" : patientName;
                txtDName.Text = string.IsNullOrEmpty(doctorName) ? "N/A" : doctorName;
                txtTPlan.Text= string.IsNullOrEmpty(treatmentname) ? "N/A" : treatmentname;
                txtAmount.Text = string.IsNullOrEmpty(totalCharges) ? "0.00" : totalCharges;
                txtAmount.ReadOnly = true;
                txtAId.ReadOnly = true;
                txtPName.ReadOnly = true;
                txtDName.ReadOnly = true;
                txtTPlan.ReadOnly = true;
                txtTreatment.ReadOnly = true;

                if (int.TryParse(patientId, out int pId))
                {
                    ViewState["PatientId"] = pId;
                }
                else
                {
                    ViewState["PatientId"] = null;
                }

                if (int.TryParse(doctorId, out int dId))
                {
                    ViewState["DoctorId"] = dId;
                }
                else
                {
                    ViewState["DoctorId"] = null;
                }
                if (int.TryParse(treatmentdetailsID, out int tId))
                {
                    ViewState["TreatmentDetailsID"] = tId;
                }
                else
                {
                    ViewState["TreatmentDetailsID"] = null;
                }
                if (int.TryParse(treatmentnameId, out int tnameId))
                {
                    ViewState["TreatmentID"] = tnameId;
                }
                else
                {
                    ViewState["TreatmentID"] = null;
                }
                BindPaymentMethodDropdown();
                BindInstallmentPlanDropdown();
                if (int.TryParse(treatmentdetailsID, out int tId1))
                {
                    ShowGridViewDetails(tId1);
                }
                else
                {
                }
                UpdateVisibilityBasedOn_PaymentType();
            }
        }
        /// <summary>
        /// Created by : Nilambari
        /// </summary>
        /// <param name="Charges"></param>
        /// <param name="TreatmentDetailsID"></param>
        /// <returns></returns>
        //private decimal CalculateTotalAmount(decimal Charges, int TreatmentDetailsID)
        //{
        //    Add_PaymentBL paymentBL = new Add_PaymentBL();
        //    decimal TAmount = paymentBL.CalculateTotalAmountBL(Charges, TreatmentDetailsID);
        //    return TAmount;
        //}
        protected void ddPType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateVisibilityBasedOn_PaymentType();
        }
        /// <summary>
        /// Thsi function is used to show the paymenttype visibility as per the user selection
        /// Created By:Diptimayee
        /// Created On:06/08/2024
        /// </summary>
        private void UpdateVisibilityBasedOn_PaymentType()
        {
            if (ddPType.SelectedValue == "Installment")
            {
                lblPlanName.Visible = true;
                ddPlanName.Visible = true;
                //lblInstallmentAmount.Visible = true;
                //txtInstallmentAmount.Visible = true;
            }
            else
            {
                lblPlanName.Visible = false;
                ddPlanName.Visible = false;
                //lblInstallmentAmount.Visible = false;
                //txtInstallmentAmount.Visible = false;
            }
            if (ddPType.SelectedValue == "Full Payment")
            {
                //txtInstallmentAmount.Enabled = true;
                txtInstallmentAmount.ReadOnly = true;
            }
            else
            {
                //txtInstallmentAmount.Enabled = false;
                txtInstallmentAmount.ReadOnly = false;
            }
        }
        /// <summary>
        /// This function is used to bind the payment method dropdown
        /// Created By:Diptimayee
        /// Created On:06/08/2024
        /// </summary>
        public void BindPaymentMethodDropdown()
        {
            DataSet ds_method = new DataSet();
            Add_PaymentBL paymentBL = new Add_PaymentBL();
            try
            {
                ds_method = paymentBL.BindPaymentMethodDropdownBL();
                ddPMethod.DataSource = ds_method;
                ddPMethod.DataTextField = "MethodName";
                ddPMethod.DataValueField = "PaymentID";
                ddPMethod.DataBind();
                ddPMethod.Items.Insert(0, new ListItem("Select Payment Method", ""));
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_method.Dispose();
            }
        }
        /// <summary>
        /// This function is used to bind the installment plan dropdown
        /// Created By:Diptimayee
        /// Created On:06/08/2024
        /// </summary>
        public void BindInstallmentPlanDropdown()
        {
            DataSet ds_plan = new DataSet();
            Add_PaymentBL planBL = new Add_PaymentBL();
            try
            {
                ds_plan = planBL.BindInstallmentPlanDropdownBL();
                ddPlanName.DataSource = ds_plan;
                ddPlanName.DataTextField = "Installment_type";
                ddPlanName.DataValueField = "Installment_id";
                ddPlanName.DataBind();
                ddPlanName.Items.Insert(0, new ListItem("Select Plan", ""));
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                ds_plan.Dispose();
            }
        }

        /// <summary>
        /// This function is used to save payment record of the patient
        /// Created By:Diptimayee
        /// Created On:06/08/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                Add_Payment_Entity entity = new Add_Payment_Entity();
                Add_PaymentBL payBL = new Add_PaymentBL();
                try
                {
                    entity.TreatmentDetailslID = Convert.ToInt32(txtTreatment.Text);
                    entity.AppointmentID = Convert.ToInt32(txtAId.Text);
                    entity.PatientID = ViewState["PatientId"] != null ? (int)ViewState["PatientId"] : 0;
                    entity.DoctorID = ViewState["DoctorId"] != null ? (int)ViewState["DoctorId"] : 0;
                    entity.TreatmentPlanID= ViewState["TreatmentID"] != null ? (int)ViewState["TreatmentID"] : 0;
                    entity.PaymentType = ddPType.SelectedValue;
                        
                    //entity.TaxParcent = Convert.ToDecimal(txtTax.Text);
                    //entity.TaxAmount = Convert.ToDecimal(txtTaxAmt.Text);
                    entity.TotalAmountToPay = Convert.ToDecimal(txtAmount.Text);
                    //entity.TotalAmountToPay = payBL.GetCalculateTotalAmountBL(entity.TreatmentDetailslID, entity.PatientID, entity.TreatmentPlanID);
                    if (entity.PaymentType == "Full Payment")
                    {
                        entity.InstallmentPlanID = null;
                        entity.AmountPaid = Convert.ToDecimal(txtInstallmentAmount.Text);
                    }
                    else if (entity.PaymentType == "Partial Payment")
                    {
                        entity.InstallmentPlanID = null;
                        entity.AmountPaid = Convert.ToDecimal(txtInstallmentAmount.Text);
                    }
                    else
                    {
                        entity.InstallmentPlanID = Convert.ToInt32(ddPlanName.SelectedValue);
                        entity.AmountPaid = Convert.ToDecimal(txtInstallmentAmount.Text);
                    }

                    entity.PaymentMethodID = Convert.ToInt32(ddPMethod.SelectedValue);
                    entity.TransactionNumber = txtTransactionNo.Text;
                    entity.PaymentDate = Convert.ToDateTime(txtDate.Text);
                    if (decimal.TryParse(txtTax.Text, out decimal tax))
                    {
                        entity.TaxParcent = tax;
                    }
                    else
                    {
                        entity.TaxParcent = null;
                    }
                    if (decimal.TryParse(txtTaxAmt.Text, out decimal taxAmt))
                    {
                        entity.TaxAmount = taxAmt;
                    }
                    else
                    {
                        entity.TaxAmount = null;
                    }
                    entity.Remark = txtRemarks.Text;
                    entity.BalanceAmountToPay = (entity.TotalAmountToPay + entity.TaxAmount) - (entity.AmountPaid ?? 0);
                    if (btnSave.Text == "Save")
                    {
                        entity.CreatedBy = "Admin";
                        entity.CreatedOn = DateTime.Now;
                        
                        payBL.SavePaymentDetailsBL(entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Payment added successfully!');", true);
                    }
                    else
                    {
                        entity.PaymentID = Convert.ToInt32(ViewState["PaymentID"]);
                        payBL.UpdatePaymentDetailsBL(entity);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Payment updated successfully!');", true);
                        btnSave.Text = "Save";
                    }
                    clearForm();
                        ShowGridViewDetails(entity.TreatmentDetailslID);
                       
                    
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('" + ex.Message + "');</script>");
                }
            }
        }
        /// <summary>
        /// This function is used to cancel the details
        /// Created By:Diptimayee
        /// Created On:07/08/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearForm();

        }
        private void clearForm()
        {
            //txtAId.Text = "";
            //txtAmount.Text = "";
            txtDate.Text = "";
            //txtDName.Text = "";
            //txtTPlan.Text = "";
            //txtTreatment.Text = "";
            txtInstallmentAmount.Text = "";
            //txtPName.Text = "";
            txtTransactionNo.Text = "";
            txtRemarks.Text = "";
            ddPlanName.SelectedIndex = -1;
            ddPMethod.SelectedIndex = -1;
            ddPType.SelectedIndex = -1;
            ddPMethod.SelectedIndex = -1;
            txtTax.Text = "";
            txtTaxAmt.Text = "";
            if (btnSave.Text == "Update")
            {
                btnSave.Text = "Save";
            }
            lblError.Text = "";
            lblError.Visible = false;
        }
        /// <summary>
        /// This function is used to show the grid view details
        /// Craeted By:Diptimayee
        /// Created On:06/08/2024
        /// </summary>
        public void ShowGridViewDetails(int TreatmentId)
        {
            DataSet ds_grid = new DataSet();
            Add_PaymentBL paymentBL = new Add_PaymentBL();
            ds_grid = paymentBL.ShowGridViewDetailsBL(TreatmentId);
            PaymentGridView.DataSource = ds_grid;
            PaymentGridView.DataBind();
            PaymentGridView.UseAccessibleHeader = true;
        }

        /// <summary>
        /// This btn function is used to redirect to Generate receipt screen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //protected void btnGenerateReceipt_Click(object sender, EventArgs e)
        //{
        //    Add_PaymentBL payBL = new Add_PaymentBL();
        //    LinkButton btn = (LinkButton)sender;
        //    int paymentID = Convert.ToInt32(btn.CommandArgument);
        //    var paymentDetails = payBL.GetGenerateReceiptBL(paymentID);
        //    if (paymentDetails != null && paymentDetails.Tables.Count > 0 && paymentDetails.Tables[0].Rows.Count > 0)
        //    {
        //        DataRow row = paymentDetails.Tables[0].Rows[0];
        //        string patientName = row.Table.Columns.Contains("PatientName") ? row["PatientName"].ToString() : "N/A";
        //        string address = row.Table.Columns.Contains("Address") ? row["Address"].ToString() : "N/A";
        //        string treatmentPlanName = row.Table.Columns.Contains("TreatmentPlanName") ? row["TreatmentPlanName"].ToString() : "N/A";
        //        decimal totalAmountToPay = row.Table.Columns.Contains("TotalAmountToPay") ? Convert.ToDecimal(row["TotalAmountToPay"]) : 0;
        //        decimal amountPaid = row.Table.Columns.Contains("AmountPaid") ? Convert.ToDecimal(row["AmountPaid"]) : 0;
        //        decimal balanceAmount = row.Table.Columns.Contains("BalanceAmount") ? Convert.ToDecimal(row["BalanceAmount"]) : 0;
        //        string paymentMode = row.Table.Columns.Contains("PaymentMode") ? row["PaymentMode"].ToString() : "N/A";

        //        string url = $"paymentreceipt.aspx?PaymentID={paymentID}&PatientName={HttpUtility.UrlEncode(patientName)}&Address={HttpUtility.UrlEncode(address)}&TreatmentPlanName={HttpUtility.UrlEncode(treatmentPlanName)}&TotalAmountToPay={totalAmountToPay}&AmountPaid={amountPaid}&BalanceAmount={balanceAmount}&PaymentMode={HttpUtility.UrlEncode(paymentMode)}";
        //        Response.Redirect(url);
        //    }
        //    else
        //    {
        //        Response.Write("<script>alert('No details found for the selected payment.');</script>");
        //    }
        //}
        private void PopulateDetailsSection(int PaymentId)
        {
            try
            {
                clearForm();
                Add_PaymentBL paymentBL = new Add_PaymentBL();
                DataSet ds = paymentBL.ViewPaymentDetailsBL(PaymentId);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    txtAId.Text = row["AppointmentID"].ToString();
                    txtTreatment.Text = row["TreatmentDetailsID"].ToString();
                    txtDName.Text = row["DoctorName"].ToString();
                    txtPName.Text = row["PatientName"].ToString();
                    txtTPlan.Text=row["TreatmentPlanName"].ToString();
                    txtAmount.Text = row["TotalAmountToPay"].ToString();
                    txtTransactionNo.Text = row["TransactionNumber"].ToString();
                    txtTax.Text=row["TaxPercentage"].ToString();
                    txtTaxAmt.Text= row["TaxAmount"].ToString();
                    txtDate.Text = Convert.ToDateTime(row["PaymentDate"]).ToString("yyyy-MM-dd");
                    txtRemarks.Text = row["Remarks"].ToString();
                    txtInstallmentAmount.Text = row["AmountPaid"].ToString();
                    BindPaymentMethodDropdown();
                    BindInstallmentPlanDropdown();
                    string paymentType = row["PaymentType"].ToString();
                    ddPType.SelectedValue = paymentType;

                    if (paymentType == "Installment")
                    {
                        lblPlanName.Visible = true;
                        ddPlanName.Visible = true; 
                        ddPlanName.SelectedValue = row["InstallmentPlanID"].ToString();
                    }
                    else
                    {
                       ddPlanName.Visible = false; 
                    }

                    //ddPType.SelectedValue = row["PaymentType"].ToString();
                    //ddPlanName.SelectedValue = row["InstallmentPlanID"].ToString();
                    ddPMethod.SelectedValue = row["PaymentMethodID"].ToString();
                    SetFieldsReadOnly(true);
                }
                else
                {

                }
            }
            catch (Exception ex)
            {

            }
        }
        private void SetFieldsReadOnly(bool isReadOnly)
        {
            txtAId.ReadOnly = true;
            txtDName.ReadOnly = true;
            txtPName.ReadOnly = true;
            txtTax.ReadOnly = isReadOnly;
            txtTPlan.ReadOnly = true;
            txtInstallmentAmount.ReadOnly = isReadOnly;
            txtRemarks.ReadOnly = isReadOnly;
            txtTransactionNo.ReadOnly = isReadOnly;
            txtTreatment.ReadOnly = true;
            txtAmount.ReadOnly = true;
           
            txtTaxAmt.ReadOnly = isReadOnly;
            txtDate.ReadOnly = isReadOnly;
            ddPlanName.Enabled = !isReadOnly;
            ddPMethod.Enabled = !isReadOnly;
            ddPType.Enabled = !isReadOnly;
        }
        protected void PaymentGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "View")
            {
                int paymentId = Convert.ToInt32(e.CommandArgument);
                PopulateDetailsSection(paymentId);
                SetFieldsReadOnly(true);
                btnSave.Enabled = false;
                btnCancel.Enabled = false;

            }
            if (e.CommandName == "Change")
            {
                int paymentId = Convert.ToInt32(e.CommandArgument);
                ViewState["PaymentID"] = paymentId;
                PopulateDetailsSection(paymentId);
                SetFieldsReadOnly(false);
                btnSave.Text = "Update";
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
            }
            if (e.CommandName == "GenerateReceipt")
            {
                int paymentId = Convert.ToInt32(e.CommandArgument);
                Session["PaymentID"] = paymentId;
                string url = $"PaymentReceipt.aspx?PatientID={paymentId}";
                Response.Redirect(url);
            }
        }

        protected void PaymentGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Add_PaymentBL add_PaymentBL = new Add_PaymentBL();
            try
            {
                int rowIndex = e.RowIndex;
                int PaymentID = Convert.ToInt32(PaymentGridView.DataKeys[rowIndex].Value);
                add_PaymentBL.DeletePaymentDetailsBL(PaymentID);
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
            decimal totalAmount = 0;

            if (decimal.TryParse(txtTax.Text, out taxRate))
            {
                taxRate = taxRate / 100;
            }
            else
            {
                txtTaxAmt.Text = "0.00";
                return;
            }

            if (decimal.TryParse(txtAmount.Text, out totalAmount))
            {
                decimal taxAmount = totalAmount * taxRate;
                txtTaxAmt.Text = taxAmount.ToString("0.00");

                decimal Tamt = 0;
                Tamt = Convert.ToDecimal(txtTaxAmt.Text) + Convert.ToDecimal(txtAmount.Text);
                txtInstallmentAmount.Text = Tamt.ToString();
              
            }
            else
            {
                txtTaxAmt.Text = "0.00";
            }
        }
        public bool ValidateInput()
        {
            bool isValid = true;
            lblError.Text = "";
            //if (!string.IsNullOrWhiteSpace(txtTax.Text))
            //{
            //    if (!decimal.TryParse(txtTax.Text, out decimal tax))
            //    {
            //        isValid = false;
            //        lblError.Text += "Please enter a valid tax percentage.<br/>";
            //    }
            //}
            //if (ddPlanName.SelectedIndex <= 0)
            //{
            //    isValid = false;
            //    lblError.Text += "Please select the Installment Plan Name.<br/>";
            //}

            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                isValid = false;
                lblError.Text += "Please select the date.<br/>";
            }
            if (string.IsNullOrWhiteSpace(txtInstallmentAmount.Text))
            {
                isValid = false;
                lblError.Text += "Please enter the amount.<br/>";
            }

            if (ddPMethod.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select a Payment Method.<br/>";
            }

            if (ddPType.SelectedIndex <= 0)
            {
                isValid = false;
                lblError.Text += "Please select a Payment Type.<br/>";
            }

            lblError.Visible = !isValid;

            return isValid;
        }

        protected void txtTaxAmt_TextChanged(object sender, EventArgs e)
        {
            //decimal Tamt = 0;
            //Tamt = Convert.ToDecimal(txtTaxAmt.Text) + Convert.ToDecimal(txtAmount.Text);
            //txtInstallmentAmount.Text = Tamt.ToString();
            ////if (decimal.TryParse(txtAmount.Text, out Tamt))
            //{
            //    decimal taxAmount = totalAmount * taxRate;
            //    txtTaxAmt.Text = taxAmount.ToString("0.00");
            //}
        }
    }
}
