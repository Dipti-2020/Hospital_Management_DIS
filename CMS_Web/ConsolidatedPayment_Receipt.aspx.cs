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
    public partial class ConsolidatedPayment_Receipt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int patientId = GetPatientIdFromQueryString();

                if (patientId > 0)
                {
                    ConsolidatedPayemntReceiptBL paymentBL = new ConsolidatedPayemntReceiptBL();
                    DataSet paymentDetails = paymentBL.GetTransactionDetailsBL(patientId);
                    DataSet treatmentDetails = paymentBL.GetTreatmentDetailsBL(patientId);
                    BindPaymentTransactions(paymentDetails);
                    BindTreatmentDetails(treatmentDetails);
                    
                    
                    BindPatientDetails(patientId);
                }
                else
                {
                    Response.Write("Invalid Patient ID.");
                }
            }
        }

        private int GetPatientIdFromQueryString()
        {
            if (Request.QueryString["PatientID"] != null)
            {
                return Convert.ToInt32(Request.QueryString["PatientID"]);
            }
            return 0; 
        }

        private void BindPaymentTransactions(DataSet transactionData)
        {
            if (transactionData != null && transactionData.Tables.Count > 0)
            {
                rptPaymentDetails.DataSource = transactionData.Tables[0];
                rptPaymentDetails.DataBind();
                lblTotalPaid.Text = transactionData.Tables[0].Compute("SUM(AmountPaid)", string.Empty).ToString();
                if (transactionData.Tables.Count > 1)
                {
                    rptInvoiceDetails.DataSource = transactionData.Tables[1];
                    rptInvoiceDetails.DataBind();
                }
            }
        }

        private void BindPatientDetails(int PatientId)
        {
            ConsolidatedPayemntReceiptBL receiptBL = new ConsolidatedPayemntReceiptBL();
            try
            {
                DataSet Patient = receiptBL.GetPatientDetailsBL(PatientId);
                if (Patient != null && Patient.Tables.Count > 0)
                {
                    DataTable dtInvoice = Patient.Tables[0]; 

                    if (dtInvoice.Rows.Count > 0)
                    {
                        DataRow row = dtInvoice.Rows[0];
                        lblPatientName.Text = row["PatientName"].ToString();
                        lblPatientAddress.Text = row["Address"].ToString();
                        lblPatientPhone.Text = row["ContactNumber"].ToString(); 
                        lblInvoiceNumber.Text = PatientId.ToString();
                        lblDateIssued.Text = DateTime.Now.ToString("dd/MM/yyyy");
                        lblDoctor.Text = row["DoctorName"].ToString();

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

        private void BindTreatmentDetails(DataSet treatmentData)
        {
            try
            {
                if (treatmentData != null && treatmentData.Tables.Count > 0)
                {
                    rptInvoiceDetails.DataSource = treatmentData.Tables[0];
                    rptInvoiceDetails.DataBind();
                    decimal totalAmountWithTax = 0;

                    foreach (DataRow row in treatmentData.Tables[0].Rows)
                    {
                        decimal amountWithTax = Convert.ToDecimal(row["AmountWithTax"]);
                        totalAmountWithTax += amountWithTax;
                    }
                    lblTotalTreatmentAmount.Text = totalAmountWithTax.ToString("0.00");

                    decimal totalPaid;
                    if (decimal.TryParse(lblTotalPaid.Text, out totalPaid))
                    {
                        decimal balanceAmount = totalAmountWithTax - totalPaid;
                        lblBalanceAmount.Text = balanceAmount.ToString("0.00");
                    }
                    else
                    {
                        lblBalanceAmount.Text = "Error in Total Paid Amount";
                    }
                }
                else
                {
                    lblTotalTreatmentAmount.Text = "No treatment details found for this patient.";
                }
            }
            catch (Exception ex)
            {
                // Handle the exception as needed, such as logging the error message
                Response.Write("<script>alert('An error occurred: " + ex.Message + "');</script>");
                lblTotalTreatmentAmount.Text = "Error retrieving treatment details.";
                lblBalanceAmount.Text = string.Empty;
            }
        }


        protected void btnBack_Click(object sender, EventArgs e)
        {
            if (Session["SelectedPatientID"] != null && Session["SelectedReportTypeID"] != null && Session["SearchText"] != null)
            {
                Response.Redirect("PatientReportFile.aspx");
            }
            else
            {
                Response.Write("<script>alert('Session has expired or missing. Please search again.');</script>");
            }
        }
    }
}

    
