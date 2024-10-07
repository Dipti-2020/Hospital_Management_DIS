using CMS_DataLayer;
using CMS_EntityLayer;
using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_BusinessLogic
{
    public class Add_PaymentBL
    {
        /// <summary>
        /// This function is used to save the patient payment details
        /// Created By:Diptimayee
        /// Created On:06/08/2024
        /// </summary>
        /// <param name="entity"></param>
        public void SavePaymentDetailsBL(Add_Payment_Entity entity)
        {
            Add_PaymentDL paymentDL = new Add_PaymentDL();
            try
            {
                paymentDL.SavePaymentDetailsDL(entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to update the payment details
        /// </summary>
        /// <param name="entity"></param>
        public void UpdatePaymentDetailsBL(Add_Payment_Entity entity)
        {
            Add_PaymentDL paymentDL = new Add_PaymentDL();
            try
            {
                paymentDL.UpdatePaymentDetailsDL(entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to bind the Payment Method dropdown
        /// Created By:Diptimayee
        /// Created date:06/08/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindPaymentMethodDropdownBL()
        {
            DataSet dropdown = new DataSet();
            Add_PaymentDL paymentDL = new Add_PaymentDL();
            try
            {
                dropdown = paymentDL.BindPaymentMethodDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        /// <summary>
        /// This function is used to bind the Installment Plan dropdown
        /// Created By:Diptimayee
        /// Created date:06/08/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindInstallmentPlanDropdownBL()
        {
            DataSet dropdown = new DataSet();
            Add_PaymentDL planDL = new Add_PaymentDL();
            try
            {
                dropdown = planDL.BindInstallmentPlanDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet GetGenerateReceiptBL(int PaymentID)
        {
            DataSet dropdown = new DataSet();
            Add_PaymentDL planDL = new Add_PaymentDL();
            try
            {
                dropdown = planDL.GetGenerateReceiptDL(PaymentID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet GetAppointmentDateBL(int appointmentID)
        {
            DataSet dropdown = new DataSet();
            Add_PaymentDL planDL = new Add_PaymentDL();
            try
            {
                dropdown = planDL.GetAppointmentDate(appointmentID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public decimal GetCalculateTotalAmountBL(int treatmentDetailsID, int patientID, int treatmentPlanID)
        {
            decimal totalAmountToPay = 0; // Default value in case of failure
            DataSet ds = new DataSet();
            Add_PaymentDL planDL = new Add_PaymentDL();

            try
            {
                // Fetch data from the data access layer
                ds = planDL.GetCalculateTotalAmountDL(treatmentDetailsID, patientID, treatmentPlanID);

                // Check if the dataset has any tables and rows
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    // Assuming the total amount is in the first row, first column of the first table
                    var amount = ds.Tables[0].Rows[0][0];
                    if (amount != DBNull.Value)
                    {
                        totalAmountToPay = Convert.ToDecimal(amount);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                // For now, we just log it to string
                // You might want to use a logging framework or handle the exception more appropriately
                Console.WriteLine(ex.ToString());
            }

            return totalAmountToPay;
        }
        public DataSet ViewPaymentDetailsBL(int PaymentID)
        {
            DataSet ds_grid = new DataSet();
            Add_PaymentDL paymentDL = new Add_PaymentDL();
            ds_grid = paymentDL.ViewPaymentDetailsDL(PaymentID);
            return ds_grid;
        }
        public decimal GetTotalPaymentAmountBL(int patientId, int Treatmentid, int tretamentPlanId)
        {
            Add_PaymentDL paymentDL = new Add_PaymentDL();
            try
            {
                return paymentDL.GetTotalPaymentAmountDL(patientId, Treatmentid, tretamentPlanId);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving the total payment amount.", ex);
            }

        }
        //public decimal CalculateTotalAmountBL(decimal Charges, int treatmentDetailsID)
        //{
        //    Add_PaymentDL paymentDL = new Add_PaymentDL();
        //    decimal T_amt = 0;
        //    try
        //    {
        //        T_amt = paymentDL.CalculateTotalAmountDL(Charges, treatmentDetailsID);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return T_amt;
        //}

        public void DeletePaymentDetailsBL(int PaymentId)
        {
            try
            {
                Add_PaymentDL paymentDL = new Add_PaymentDL();
                paymentDL.DeletePaymentDetailsDL(PaymentId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to show the grid view
        /// Created On:Diptimayee
        /// Created On:06/08/2024
        /// </summary>
        /// <returns></returns>
        public DataSet ShowGridViewDetailsBL()
        {
            DataSet ds_grid = new DataSet();
            Add_PaymentDL paymentDL = new Add_PaymentDL();
            ds_grid = paymentDL.ShowGridViewDetailsDL();
            return ds_grid;
        }
    }
}
