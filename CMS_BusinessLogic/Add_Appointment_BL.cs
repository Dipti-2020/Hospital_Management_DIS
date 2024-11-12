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
    public class Add_Appointment_BL
    {
        /// <summary>
        /// This function is used to save the appointment details
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="appointment_Entity"></param>
        public void SaveAppointmentDetailsBL(Add_Appointment_Entity appointment_Entity)
        {
            Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
            try
            {
                appointmentDL.SaveAppointmentDetailsDL(appointment_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to delete the Appointment information
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="Appointment_ID"></param>
        public void DeleteAppointmentDetailsBL(int Appointment_ID)
        {
            try
            {
                Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
                appointmentDL.DeleteAppointmentDetailsDL(Appointment_ID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        //public DataSet GetPatientByContactNumberBL(string ContactNo)
        //{
        //    DataSet patient = new DataSet();
        //    Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
        //    try
        //    {
        //        patient = appointmentDL.GetPatientByContactNumber(ContactNo);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //    return patient;
        //}

        public DataSet BindPatientDetailsBL(string contactNumber, string firstName = null, string middleName = null, string lastName = null)
        {
            DataSet dropdown = new DataSet();
            Add_AppointmentDL fileDL = new Add_AppointmentDL();
            try
            {
                dropdown = fileDL.GetPatientByContactNumber(contactNumber, firstName, middleName, lastName);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        /// <summary>
        /// This function is used to bind the appointment dropdown
        /// Created By:Diptimayee
        /// Created date:23/07/2024
        /// </summary>
        public DataSet BindDentistDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
            try
            {
                dropdown = appointmentDL.BindDentistDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet BindDurationDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
            try
            {
                dropdown = appointmentDL.BindDurationDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet BindTreatmentDetailsDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
            try
            {
                dropdown = appointmentDL.BindTreatmentDetailsDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        /// <summary>
        /// This function is used to bind the Branch dropdown
        /// Created By:Diptimayee
        /// Created date:29/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindBranchDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
            try
            {
                dropdown = appointmentDL.BindBranchDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        /// <summary>
        /// This function is used to update the Appointment details
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="appointment_Entity"></param>
        public void UpdateAppointmentDetailsBL(Add_Appointment_Entity appointment_Entity)
        {
            try
            {
                Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
                appointmentDL.UpdateAppointmentDetailsDL(appointment_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        public DataSet GetAppointmentDetailsBL(int appointmentID)
        {
            DataSet appointmentDetails = new DataSet();
            Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
            try
            {
                appointmentDetails = appointmentDL.GetAppointmentDetails(appointmentID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return appointmentDetails;
        }
        public int CheckDoctorAvailability(int doctorId, DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime, int currentAppointmentId)
        {
            Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
            try
            {
                return appointmentDL.CheckDoctorAvailability(doctorId, appointmentDate, startTime, endTime, currentAppointmentId);
            }
            catch (Exception ex)
            {
                // Log exception
                throw new Exception("Error checking doctor's availability: " + ex.Message);
            }
        }
        //public bool CheckPatientExistenceBL(string contactNumber)
        //{
        //    Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
        //    try
        //    {
        //        return appointmentDL.CheckPatientExistence(contactNumber);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log exception
        //        throw new Exception("Error checking patient's existence: " + ex.Message);
        //    }
        //}

        public bool CheckPatientExistenceBL(string contactNumber, string firstName = null, string middleName = null, string lastName = null)
        {
            bool patientExists = false;
            Add_AppointmentDL fileDL = new Add_AppointmentDL();
            try
            {
                patientExists = fileDL.CheckPatientExistence(contactNumber, firstName, middleName, lastName);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking patient existence.", ex);
            }
            return patientExists;
        }

        public DataSet ViewAppointmentInfoBL(int AppointmentId)
        {
            DataSet ds_grid = new DataSet();
            Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
            ds_grid = appointmentDL.ViewAppointmentinfoDL(AppointmentId);
            return ds_grid;
        }
        /// <summary>
        /// This function is used to show the grid view
        /// Created On:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet ShowGridViewDetailsBL()
        {
            DataSet ds_grid = new DataSet();
            Add_AppointmentDL appointmentDL = new Add_AppointmentDL();
            ds_grid = appointmentDL.ShowGridViewDetailsDL();
            return ds_grid;
        }
    }
}
