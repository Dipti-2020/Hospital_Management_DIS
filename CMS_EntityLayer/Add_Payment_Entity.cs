using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_EntityLayer
{
    public class Add_Payment_Entity
    {
        public int PaymentID { get; set; }
        public int TreatmentDetailslID { get; set; }
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public int TreatmentPlanID { get; set; }
        public int PaymentDetailsID { get; set; }
        public int? InstallmentPlanID { get; set; }
        public int PaymentMethodID { get; set; }
        public string TransactionNumber { get; set; }
        public decimal TotalAmountToPay { get; set; }
        public decimal? BalanceAmountToPay { get; set; }
        public decimal? AmountPaid { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? TaxParcent { get; set; }
        public string PaymentType { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string Remark { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
