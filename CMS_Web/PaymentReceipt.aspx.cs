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
            string patientName = Request.QueryString["PatientName"];
            string patientAddress = Request.QueryString["Address"];
            string invoiceNumber = Request.QueryString["PaymentID"];
            if (lblPatientName != null)
                lblPatientName.Text = string.IsNullOrEmpty(patientName) ? "N/A" : patientName;

            if (lblPatientAddress != null)
                lblPatientAddress.Text = string.IsNullOrEmpty(patientAddress) ? "N/A" : patientAddress;

            if (lblInvoiceNumber != null)
                lblInvoiceNumber.Text = string.IsNullOrEmpty(invoiceNumber) ? "N/A" : invoiceNumber;
            lblDateIssued.Text = DateTime.Now.ToString("MM/dd/yyyy");
            BindInvoiceDetails(Convert.ToInt32(invoiceNumber));
        }
        /// <summary>
        /// This function used to bind the data in table
        /// </summary>
        /// <param name="invoiceId"></param>

        private void BindInvoiceDetails(int invoiceId)
        {
            Payment_Receipt_BL receipt_BL = new Payment_Receipt_BL();
            try
            {
                DataSet invoiceDataSet = receipt_BL.GetInvoiceDetailsBL(invoiceId);

                if (invoiceDataSet != null && invoiceDataSet.Tables.Count > 0)
                {
                    DataTable headerTable = invoiceDataSet.Tables[0];
                    if (headerTable.Rows.Count > 0)
                    {
                        rptInvoiceDetails.DataSource = headerTable;
                        rptInvoiceDetails.DataBind();
                    }
                    else
                    {
                        rptInvoiceDetails.DataSource = null;
                        rptInvoiceDetails.DataBind();
                    }
                }
                else
                {
                    rptInvoiceDetails.DataSource = null;
                    rptInvoiceDetails.DataBind();
                }
             }

            catch (Exception ex)
            {
                lblPatientName.Text = "Error loading details.";
                lblPatientAddress.Text = "Error loading details.";
                lblInvoiceNumber.Text = "Error loading details.";
                lblDateIssued.Text = "Error loading details.";
            }

        }
    }
}