using CMS_DataLayer;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_BusinessLogic
{
    public class Add_Treatment_Details_BL
    {
        
        public void SaveTreatmentDetailsBL(Add_TreatmentDetails_Entity entity)
        {
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            try
            {
                add_Treatment.SaveTreatmentDetailsDL(entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        public DataSet BindTreatmentPlanDropdownBL()
        {
            DataSet dropdown = new DataSet();
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            try
            {
                dropdown = add_Treatment.BindTreatmentPlanDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }

        public DataSet BindTreatmentStatusDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            try
            {
                dropdown = add_Treatment.BindTreatmentStatusDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet GetPaymentDetailsBL(int TreatmentID)
        {
            DataSet dropdown = new DataSet();
            Add_Treatment_Details_DL payment = new Add_Treatment_Details_DL();
            try
            {
                dropdown = payment.GetPaymentDetailsDL(TreatmentID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet ViewTreatmentDetailsBL(int treatmentDetailsID)
        {
            DataSet ds_grid = new DataSet();
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            ds_grid = add_Treatment.ViewTreatmentDetails(treatmentDetailsID);
            return ds_grid;
        }
        public DataSet ShowGridViewDetailsBL(int appointmentID)
        {
            DataSet ds_grid = new DataSet();
            Add_Treatment_Details_DL add_Treatment = new Add_Treatment_Details_DL();
            ds_grid = add_Treatment.ShowGridViewDetailsDL(appointmentID);
            return ds_grid;
        }
    }
}
