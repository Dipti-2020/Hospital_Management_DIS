using CMS_DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_BusinessLogic
{
    public class ConsolidatedPayemntReceiptBL
    {
        public DataSet GetTransactionDetailsBL(int PatientId)
        {
            ConsolidatedPaymentReceiptDL receiptDL = new ConsolidatedPaymentReceiptDL(); 
            try
            {
                return receiptDL.GetTransactionDetails(PatientId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetTransactionDetailsBL: " + ex.Message);
            }
        }
        public DataSet GetPatientDetailsBL(int PatientId)
        {
            ConsolidatedPaymentReceiptDL patientDL = new ConsolidatedPaymentReceiptDL();
            try
            {
                return patientDL.GetPatientDetailsDL(PatientId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetPatientDetailsBL: " + ex.Message);
            }
        }
        public DataSet GetTreatmentDetailsBL(int PatientId)
        {
            ConsolidatedPaymentReceiptDL treatmentDL = new ConsolidatedPaymentReceiptDL();
            try
            {
                return treatmentDL.GetTreatmentDetails(PatientId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetTreatmentDetailsBL: " + ex.Message);
            }
        }
    }
}
