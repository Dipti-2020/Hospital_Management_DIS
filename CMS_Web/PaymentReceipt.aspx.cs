using CMS_BusinessLogic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CMS_Web
{
    public partial class PaymentReceipt : System.Web.UI.Page
    {
        /// <summary>
        /// This function used to laod the page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["PaymentID"] != null)
            {
                int paymentId = Convert.ToInt32(Session["PaymentID"]);
                BindPatientDetails(paymentId);
                BindTreatmentDetails(paymentId);
                BindInvoiceDetailsSecond(paymentId);
                BindAmountDetails(paymentId);
            }
        }
        /// <summary>
        /// This function used to bind the data in table
        /// </summary>
        /// <param name="invoiceId"></param>

        private void BindPatientDetails(int paymentId)
        {
            Payment_Receipt_BL receipt_BL = new Payment_Receipt_BL();
            try
            {
                DataSet invoiceDataSet = receipt_BL.GetPatientDetailsBL(paymentId);
                if (invoiceDataSet != null && invoiceDataSet.Tables.Count >0)
                {
                    DataTable dtInvoice = invoiceDataSet.Tables[0]; // Invoice details
                   
                    if (dtInvoice.Rows.Count > 0)
                    {
                        DataRow row = dtInvoice.Rows[0];
                        lblPatientName.Text = row["PatientName"].ToString();
                        lblPatientAddress.Text = row["Address"].ToString();
                        lblPatientPhone.Text = row["ContactNumber"].ToString(); // Assuming this column exists
                        lblInvoiceNumber.Text = paymentId.ToString();
                        lblDateIssued.Text = DateTime.Now.ToString("dd/MM/yyyy");
                        lblDoctor.Text = row["DoctorName"].ToString();
                        
                    }
                 }
                else
                {
                    // Handle case when no data is found
                    Response.Write("<script>alert('No data found for the provided PaymentID.');</script>");
                }
            }
            catch (Exception ex)
            {
                // Handle exception (e.g., log it and show a user-friendly message)
                Response.Write($"<script>alert('Error: {ex.Message}');</script>");
            }
        }
        private void BindTreatmentDetails(int paymentId)
        {
            Payment_Receipt_BL receipt_BL = new Payment_Receipt_BL();
            try
            {
                DataSet treatmentDataSet = receipt_BL.GetTreatmentDetailsBL(paymentId);
                if (treatmentDataSet != null && treatmentDataSet.Tables.Count > 0)
                {
                    DataTable dtTreatments = treatmentDataSet.Tables[0]; // Treatment details

                    if (dtTreatments.Rows.Count > 0)
                    {
                        // Bind treatment details to the repeater
                        rptInvoiceDetails.DataSource = dtTreatments;
                        rptInvoiceDetails.DataBind();
                    }
                    else
                    {
                        // Handle case when no data is found
                        rptInvoiceDetails.DataSource = null;
                        rptInvoiceDetails.DataBind(); // Ensure the repeater is cleared if no data
                        Response.Write("<script>alert('No treatment details found for the provided PaymentID.');</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception (e.g., log it and show a user-friendly message)
                Response.Write($"<script>alert('Error: {ex.Message}');</script>");
            }
        }
        private void BindInvoiceDetailsSecond(int paymentId)
        {
            Payment_Receipt_BL receipt_BL = new Payment_Receipt_BL();
            try
            {
                DataSet invoiceDataSetSecond = receipt_BL.GetInvoiceDetailsSecondBL(paymentId);
                if (invoiceDataSetSecond != null && invoiceDataSetSecond.Tables.Count > 0)
                {
                    DataTable dtPayments = invoiceDataSetSecond.Tables[0];// Payment details

                    if (dtPayments.Rows.Count > 0)
                    {
                        // Update Label controls
                        DataRow row = dtPayments.Rows[0];
                        rptPaymentDetails.DataSource = dtPayments;
                        rptPaymentDetails.DataBind();
                    }
                    else
                    {
                        // Handle case when no data is found
                        Response.Write("<script>alert('No data found for the provided PaymentID.');</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Error: {ex.Message}');</script>");
            }
        }
        private void BindAmountDetails(int paymentId)
        {
            Payment_Receipt_BL receipt_BL = new Payment_Receipt_BL();
            try
            {
                DataSet amountDataSet = receipt_BL.GetInvoiceLastBL(paymentId);
                if (amountDataSet != null && amountDataSet.Tables.Count > 0)
                {
                    DataTable dtAmount = amountDataSet.Tables[0]; 

                    if (dtAmount.Rows.Count > 0)
                    {
                        DataRow row = dtAmount.Rows[0];
                        
                            lblSubtotal.Text = Convert.ToDecimal(row["AmountPaid"]).ToString("C"); 
                            lblBalance.Text = Convert.ToDecimal(row["BalanceAmount"]).ToString("C"); 
                        
                    }
                }
                else
                {
                    Response.Write("<script>alert('No data found for the provided PaymentID.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Error: {ex.Message}');</script>");
            }
        }
        protected void btnPrintReport_Click(object sender, EventArgs e)
        {
            PrintHelper.PrintWebControl(PrintPanel);
        }

        protected void btnPayment_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddPayment.aspx");
        }
    }
}