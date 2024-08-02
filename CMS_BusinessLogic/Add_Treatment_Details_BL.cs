using CMS_DataLayer;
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
        public DataSet GetTreatmentDetailsByAppointmentID(int appointmentID)
        {
            DataSet ds = new DataSet();
            Add_Treatment_Details_DL add_Treatment=new Add_Treatment_Details_DL();
            try
            {
                ds = add_Treatment.GetTreatmentDetailsByAppointmentID(appointmentID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return ds;
        }
    }
}
