using CMS_DataLayer;
using CMS_EntityLayer;
using System;
using System.Data;

namespace CMS_BusinessLogic
{
    public class Add_Dentist_BL
    {
        /// <summary>
        /// Save doctor information
        /// Created By: Diptimayee
        /// Updated On: 09/09/2025
        /// </summary>
        public void SaveDoctorDetailsBL(DoctorEntity doctorEntity)
        {
            var doctorDL = new Add_Dentist_DL();
            try
            {
                doctorDL.SaveDentistDetailsDL(doctorEntity);
            }
            catch (Exception ex)
            {
                // Log or rethrow, but don’t just call ToString()
                throw new ApplicationException("Error while saving doctor details.", ex);
            }
        }


        /// <summary>
        /// Update doctor details
        /// Created By: Diptimayee
        /// Updated On: 09/09/2025
        /// </summary>
        public void UpdateDoctorDetailsBL(DoctorEntity doctor_Entity)
        {
            try
            {
                Add_Dentist_DL doctor_DL = new Add_Dentist_DL();
                doctor_DL.UpdateDentistDetailsDL(doctor_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// Show all doctors in grid
        /// </summary>
        public DataSet ShowGridViewDetailsBL()
        {
            DataSet ds_grid = new DataSet();
            Add_Dentist_DL doctor_DL = new Add_Dentist_DL();
            ds_grid = doctor_DL.ShowGridViewDetailsDL();
            return ds_grid;
        }
    }
}
