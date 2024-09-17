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
                BindInvoiceDetails(paymentId);
                BindInvoiceDetailsSecond(paymentId);
                
            }
        }
        /// <summary>
        /// This function used to bind the data in table
        /// </summary>
        /// <param name="invoiceId"></param>

        private void BindInvoiceDetails(int paymentId)
        {
            Payment_Receipt_BL receipt_BL = new Payment_Receipt_BL();
            try
            {
                DataSet invoiceDataSet = receipt_BL.GetInvoiceDetailsBL(paymentId);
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
                    DataTable dtTreatmentDetails = invoiceDataSet.Tables[1]; // Assuming second result set is for treatment details
                    rptInvoiceDetails.DataSource = dtTreatmentDetails;
                    rptInvoiceDetails.DataBind();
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
                        lblSubtotal.Text = Convert.ToDecimal(row["AmountPaid"]).ToString("C");
                        //lblBalance.Text = Convert.ToDecimal(row["BalanceAmount"]).ToString("C");
                        // Bind payment details to the repeater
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
                // Handle exception (e.g., log it and show a user-friendly message)
                Response.Write($"<script>alert('Error: {ex.Message}');</script>");
            }
        }

        protected void btnPrintReport_Click(object sender, EventArgs e)
        {
            PrintHelper.PrintWebControl(PrintPanel);
        }
    }
}