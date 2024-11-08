using CMS_DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_BusinessLogic
{
    public class My_Profile_BL
    {
        public DataSet show_Doctorprofile_data(string MailID)
        {
            DataSet ds_data = new DataSet();
            My_Profile_DL profile_DL = new My_Profile_DL();
            ds_data = profile_DL.show_Doctorprofile_data(MailID);
            return ds_data;
        }
        public DataSet GetAppointmentsForDateBL(DateTime AppointmentDate)
        {
            DataSet ds_data = new DataSet();
            My_Profile_DL profile_DL = new My_Profile_DL();
            ds_data = profile_DL.GetAppointmentsForDateDL(AppointmentDate);
            return ds_data;
        }
        public DataSet BindDentistDropdownBL()
        {
            DataSet ds_data = new DataSet();
            My_Profile_DL profile_DL = new My_Profile_DL();
            ds_data = profile_DL.BindDentistDropdownDL();
            return ds_data;
        }

        public DataSet GetPendingAppointmentBL()
        {
            DataSet ds_data = new DataSet();
            My_Profile_DL profile_DL = new My_Profile_DL();
            ds_data = profile_DL.GetPendingAppointmentDL();
            return ds_data;
        }
        public DataSet GetAppointmentsByDoctorBL(int doctorID)
        {
            DataSet ds_data = new DataSet();
            My_Profile_DL profile_DL = new My_Profile_DL();
            ds_data = profile_DL.GetAppointmentsByDoctorDL(doctorID);
            return ds_data;
        }
        public DataSet GetAppointmentDetailsBL(int appointmentID)
        {
            DataSet appointmentDetails = new DataSet();
            My_Profile_DL profile_DL = new My_Profile_DL();
            try
            {
                appointmentDetails = profile_DL.GetAppointmentDetails(appointmentID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return appointmentDetails;
        }
    }
}
