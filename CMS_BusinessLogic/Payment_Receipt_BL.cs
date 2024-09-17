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
        public DataSet GetPatientDetailsBL(int paymentId)
        {
            Payment_Receipt_DL receipt_DL = new Payment_Receipt_DL();
            try
            {
                return receipt_DL.GetPatientDetailsDL(paymentId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetInvoiceDetailsBL: " + ex.Message);
            }
        }
        public DataSet GetTreatmentDetailsBL(int paymentId)
        {
            Payment_Receipt_DL receipt_DL = new Payment_Receipt_DL();
            try
            {
                return receipt_DL.GetTreatmentDetailsDL(paymentId); 
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetTreatmentDetailsBL: " + ex.Message);
            }
        }
        public DataSet GetInvoiceLastBL(int paymentId)
        {
            Payment_Receipt_DL receipt_DL = new Payment_Receipt_DL();
            try
            {
                return receipt_DL.GetInvoiceLastDetails(paymentId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetInvoiceLastBL: " + ex.Message);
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

