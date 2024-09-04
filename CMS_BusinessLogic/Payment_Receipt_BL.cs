using CMS_DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_BusinessLogic
{
    public class Payment_Receipt_BL
    {
        public DataSet GetInvoiceDetailsBL(int invoiceId)
        {
            Payment_Receipt_DL receipt_DL = new Payment_Receipt_DL();
            try
            {
                return receipt_DL.GetInvoiceDetails(invoiceId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetInvoiceDetailsBL: " + ex.Message);
            }
        }
        public DataSet GetInvoiceDetailsSecondBL(int invoiceId)
        {
            Payment_Receipt_DL receipt_DL = new Payment_Receipt_DL();
            try
            {
                return receipt_DL.GetInvoiceSecondDetails(invoiceId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetInvoiceDetailsBL: " + ex.Message);
            }
        }
    }
}

