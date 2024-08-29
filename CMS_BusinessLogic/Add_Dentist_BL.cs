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
    public class Add_Dentist_BL
    {
        /// <summary>
        /// This function is used to save the dentist information
        /// Created By:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        /// <param name="dentist_Entity"></param>
        public void SaveDentistDetailsBL(Add_Dentist_Entity dentist_Entity)
        {
            Add_Dentist_DL dentist_DL = new Add_Dentist_DL();
            try
            {
                dentist_DL.SaveDentistDetailsDL(dentist_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to delete the dentist
        /// Created By:Diptimayee
        /// Creaed On:22/07/2024
        /// </summary>
        /// <param name="Dentist_ID"></param>
        //public void DeleteDentistDetailsBL(int Dentist_ID)
        //{
        //    try
        //    {
        //        Add_Dentist_DL dentist_DL = new Add_Dentist_DL();
        //        dentist_DL.DeleteDentistDetailsDL(Dentist_ID);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //}
        /// <summary>
        /// This function is used to Update the dentist details
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="dentist_Entity"></param>
        public void UpdateDentistDetailsBL(Add_Dentist_Entity dentist_Entity)
        {
            try
            {
                Add_Dentist_DL dentist_DL = new Add_Dentist_DL();
                dentist_DL.UpdateDentistDetailsDL(dentist_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to get the branch dropdown
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindBranchDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_Dentist_DL dentist_DL = new Add_Dentist_DL();
            try
            {
                dropdown = dentist_DL.BindBranchDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        /// <summary>
        /// This function is used to get the Clinic name dropdown
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet GetClinicNameBL()
        {
            
            Add_Dentist_DL dentist_DL = new Add_Dentist_DL();
            
            return dentist_DL.GetClinicNameDL();
           
        }
        /// <summary>
        /// This function is used to get the role dropdown
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet GetRoleDetailsBL()
        {

            Add_Dentist_DL dentist_DL = new Add_Dentist_DL();

            return dentist_DL.GetRoleDetailsDL();

        }
        /// <summary>
        /// This fucntion used to view the doctor information
        /// </summary>
        /// <param name="clinicId"></param>
        /// <returns></returns>
        public DataSet ViewDoctorInfoBL(int DoctorId)
        {
            DataSet ds_grid = new DataSet();
            Add_Dentist_DL dentist_DL = new Add_Dentist_DL();
            ds_grid = dentist_DL.ViewDoctornfoDL(DoctorId);
            return ds_grid;
        }
        /// <summary>
        /// This function is used to show the grid details
        /// Created By:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet ShowGridViewDetailsBL()
        {
            DataSet ds_grid = new DataSet();
            Add_Dentist_DL dentist_DL = new Add_Dentist_DL();
            ds_grid = dentist_DL.ShowGridViewDetailsDL();
            return ds_grid;
        }
    }
}
