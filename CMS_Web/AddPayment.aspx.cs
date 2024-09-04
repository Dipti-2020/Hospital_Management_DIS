using CMS_BusinessLogic;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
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
                string totalCharges = Request.QueryString["TotalCharges"];
                txtTreatment.Text = string.IsNullOrEmpty(treatmentdetailsID) ? "N/A" : treatmentdetailsID;
                txtAId.Text = string.IsNullOrEmpty(appointmentID) ? "N/A" : appointmentID;
                txtPName.Text = string.IsNullOrEmpty(patientName) ? "N/A" : patientName;
                txtDName.Text = string.IsNullOrEmpty(doctorName) ? "N/A" : doctorName;
                txtAmount.Text = string.IsNullOrEmpty(totalCharges) ? "0.00" : totalCharges;
                txtAmount.ReadOnly = true;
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
                BindPaymentMethodDropdown();
                BindInstallmentPlanDropdown();
                if (int.TryParse(appointmentID, out int appointmentId))
                {
                    ShowGridViewDetails(appointmentId);
                }
                else
                {
                }
                UpdateVisibilityBasedOn_PaymentType();
            }
        }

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
                lblInstallmentAmount.Visible = true;
                txtInstallmentAmount.Visible = true;
            }
            else
            {
                lblPlanName.Visible = false;
                ddPlanName.Visible = false;
                lblInstallmentAmount.Visible = false;
                txtInstallmentAmount.Visible = false;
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
                    //decimal amount = Convert.ToDecimal(txtAmount.Text);
                    //decimal taxAmount = 0;

                    //// Check if the tax amount text box has a valid value
                    //if (decimal.TryParse(txtTaxAmt.Text, out decimal parsedTaxAmount))
                    //{
                    //    taxAmount = parsedTaxAmount;
                    //}

                    //// Calculate the total amount to pay including tax
                    //decimal totalAmountToPay = amount + taxAmount;
                    if (ViewState["EditingPaymentId"] != null)
                    {
                        // Existing PaymentID found in ViewState, so we are updating
                        int paymentId = (int)ViewState["EditingPaymentId"];
                        entity.PaymentID = paymentId;
                        entity.TreatmentDetailslID = Convert.ToInt32(txtTreatment.Text);
                        entity.AppointmentID = Convert.ToInt32(txtAId.Text);
                        entity.PatientID = ViewState["PatientId"] != null ? (int)ViewState["PatientId"] : 0;
                        entity.DoctorID = ViewState["DoctorId"] != null ? (int)ViewState["DoctorId"] : 0;
                        entity.PaymentType = ddPType.SelectedValue;
                        if (entity.PaymentType == "Full Payment")
                        {
                            entity.InstallmentPlanID = null;
                            entity.AmountPaid = Convert.ToDecimal(txtAmount.Text);
                        }
                        else
                        {
                            entity.InstallmentPlanID = Convert.ToInt32(ddPlanName.SelectedValue);
                            entity.AmountPaid = Convert.ToDecimal(txtInstallmentAmount.Text);
                        }
                        entity.PaymentMethodID = Convert.ToInt32(ddPMethod.SelectedValue);
                        entity.TransactionNumber = txtTransactionNo.Text;
                        entity.PaymentDate = Convert.ToDateTime(txtDate.Text);
                        entity.TaxParcent = Convert.ToDecimal(txtTax.Text);
                        entity.TaxAmount = Convert.ToDecimal(txtTaxAmt.Text);
                        entity.TotalAmountToPay = Convert.ToDecimal(txtAmount.Text);
                        entity.Remark = txtRemarks.Text;
                        entity.CreatedBy = "Admin";
                        entity.CreatedOn = DateTime.Now;
                        entity.BalanceAmountToPay = entity.TotalAmountToPay - (entity.AmountPaid ?? 0);
                        payBL.SavePaymentDetailsBL(entity);
                        ShowGridViewDetails(entity.AppointmentID);
                        Response.Write("<script>alert('Payment Details added succsessfully !!');</script>");
                    }
                    else
                    {
                        // No PaymentID found, so we are adding a new record
                        entity.TreatmentDetailslID = Convert.ToInt32(txtTreatment.Text);
                        entity.AppointmentID = Convert.ToInt32(txtAId.Text);
                        entity.PatientID = ViewState["PatientId"] != null ? (int)ViewState["PatientId"] : 0;
                        entity.DoctorID = ViewState["DoctorId"] != null ? (int)ViewState["DoctorId"] : 0;
                        entity.PaymentType = ddPType.SelectedValue;

                        if (entity.PaymentType == "Full Payment")
                        {
                            entity.InstallmentPlanID = null;
                            entity.AmountPaid = Convert.ToDecimal(txtAmount.Text); ;
                        }
                        else
                        {
                            entity.InstallmentPlanID = Convert.ToInt32(ddPlanName.SelectedValue);
                            entity.AmountPaid = Convert.ToDecimal(txtInstallmentAmount.Text);
                        }

                        entity.PaymentMethodID = Convert.ToInt32(ddPMethod.SelectedValue);
                        entity.TransactionNumber = txtTransactionNo.Text;
                        entity.PaymentDate = Convert.ToDateTime(txtDate.Text);
                        entity.TaxParcent = Convert.ToDecimal(txtTax.Text);
                        entity.TaxAmount = Convert.ToDecimal(txtTaxAmt.Text);
                        entity.TotalAmountToPay = Convert.ToDecimal(txtAmount.Text);
                        entity.Remark = txtRemarks.Text;
                        entity.CreatedBy = "Admin";
                        entity.CreatedOn = DateTime.Now;
                        entity.BalanceAmountToPay = entity.TotalAmountToPay - (entity.AmountPaid ?? 0);

                        payBL.SavePaymentDetailsBL(entity);

                        // Refresh the grid or details view
                        ShowGridViewDetails(entity.AppointmentID);

                        Response.Write("<script>alert('Payment details added successfully.');</script>");
                    }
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
            txtAId.Text = "";
            txtAmount.Text = "";
            txtDate.Text = "";
            txtDName.Text = "";
            txtInstallmentAmount.Text = "";
            txtPName.Text = "";
            ddPlanName.SelectedIndex = -1;
            ddPMethod.SelectedIndex = -1;
            ddPType.SelectedIndex = -1;
            ddPMethod.SelectedIndex = -1;
            txtTax.Text = "";
            txtTaxAmt.Text = "";

        }
        /// <summary>
        /// This function is used to show the grid view details
        /// Craeted By:Diptimayee
        /// Created On:06/08/2024
        /// </summary>
        public void ShowGridViewDetails(int AppointmentId)
        {
            DataSet ds_grid = new DataSet();
            Add_PaymentBL paymentBL = new Add_PaymentBL();
            ds_grid = paymentBL.ShowGridViewDetailsBL(AppointmentId);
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
                Add_PaymentBL paymentBL = new Add_PaymentBL();
                DataSet ds = paymentBL.ViewPaymentDetailsBL(PaymentId);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    txtAId.Text = row["AppointmentID"].ToString();
                    txtTreatment.Text = row["TreatmentDetailsID"].ToString();
                    txtDName.Text = row["DoctorName"].ToString();
                    txtPName.Text = row["PatientName"].ToString();
                    txtAmount.Text = row["TotalAmountToPay"].ToString();
                    txtTransactionNo.Text = row["TransactionNumber"].ToString();
                    txtDate.Text = Convert.ToDateTime(row["PaymentDate"]).ToString("yyyy-MM-dd");
                    txtRemarks.Text = row["Remarks"].ToString();
                    txtInstallmentAmount.Text = row["AmountPaid"].ToString();
                    BindPaymentMethodDropdown();
                    BindInstallmentPlanDropdown();

                    ddPType.SelectedValue = row["PaymentType"].ToString();
                    ddPlanName.SelectedValue = row["InstallmentPlanID"].ToString();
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
            txtAId.ReadOnly = isReadOnly;
            txtDName.ReadOnly = isReadOnly;
            txtPName.ReadOnly = isReadOnly;
            txtInstallmentAmount.ReadOnly = isReadOnly;
            txtRemarks.ReadOnly = isReadOnly;
            txtTransactionNo.ReadOnly = isReadOnly;
            txtTreatment.ReadOnly = isReadOnly;
            txtAmount.ReadOnly = isReadOnly;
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
            }
            if (e.CommandName == "Change")
            {
                int paymentId = Convert.ToInt32(e.CommandArgument);
                ViewState["EditingPaymentId"] = paymentId;
                PopulateFieldsForEditing(paymentId);
                SetFieldsReadOnly(false);
            }
            if (e.CommandName == "GenerateReceipt")
            {
                int paymentId = Convert.ToInt32(e.CommandArgument);
                Session["PaymentID"] = paymentId;
                string url = $"PaymentReceipt.aspx?PatientID={paymentId}";
                Response.Redirect(url);
            }
        }

        private void PopulateFieldsForEditing(int PaymentId)
        {
            Add_PaymentBL paymentBL = new Add_PaymentBL();
            DataSet ds = paymentBL.ViewPaymentDetailsBL(PaymentId);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                txtTreatment.Text = row["TreatmentDetailsID"].ToString();
                txtTransactionNo.Text = row["TransactionNumber"].ToString();
                txtDate.Text = Convert.ToDateTime(row["PaymentDate"]).ToString("yyyy-MM-dd");
                txtRemarks.Text = row["Remarks"].ToString();
                txtInstallmentAmount.Text = row["AmountPaid"].ToString();

                BindPaymentMethodDropdown();
                BindInstallmentPlanDropdown();

                ddPType.SelectedValue = row["PaymentType"].ToString();
                ddPlanName.SelectedValue = row["InstallmentPlanID"].ToString();
                ddPMethod.SelectedValue = row["PaymentMethodID"].ToString();

                SetFieldsReadOnly(false);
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

            if (string.IsNullOrWhiteSpace(txtTax.Text))
            {
                isValid = false;
                lblError.Text += "Please enter  the tax %.<br/>";
            }

            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                isValid = false;
                lblError.Text += "Please select the date.<br/>";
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


    }
}
