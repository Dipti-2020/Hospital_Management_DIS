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
    public class Add_Clinic_BL
    {
        /// <summary>
        /// This function is used to Save the clinic information
        /// Created By:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        /// <param name="clinic_Entity"></param>
        public void SaveClinicDetailsBL(Add_Clinic_Entity clinic_Entity)
        {
            Add_Clinic_DL clinic_DL = new Add_Clinic_DL();
            try
            {
                clinic_DL.SaveClinicDetailsDL(clinic_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        
        /// <summary>
        /// This function is used to delete the clinic information
        /// Created By:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        /// <param name="Clinic_ID"></param>
        //public void DeleteClinicDetailsBL(int Clinic_ID)
        //{
        //    try
        //    {
        //        Add_Clinic_DL clinic_DL = new Add_Clinic_DL();
        //        clinic_DL.DeleteClinicDetailsDL(Clinic_ID);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //}
        /// <summary>
        /// This function is used to bind the country dropdown
        /// Created By:Diptimayee
        /// Created date:23/07/2024
        /// </summary>
        public DataSet BindCountryDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_Clinic_DL clinic_DL = new Add_Clinic_DL();
            try
            {
                dropdown = clinic_DL.BindCountryDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        /// <summary>
        /// This function is used to bind the state dropdown
        /// Created by:Diptimayee
        /// Craeted On:25/07/2024
        /// </summary>
        /// <param name="countryId"></param>
        /// <returns></returns>
        public DataSet BindStateDrodownBL(int countryId)
        {
            DataSet dropdown = new DataSet();
            Add_Clinic_DL clinic_DL = new Add_Clinic_DL();
            try
            {
                dropdown = clinic_DL.BindStateDropDownDL(countryId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        /// <summary>
        /// This function used to bind the citi dropdown based on state
        /// Created by:Diptimayee
        /// Craeted On:25/07/2024
        /// </summary>
        /// <param name="stateId"></param>
        /// <returns></returns>
        public DataSet BindCityDrodownBL(int stateId)
        {
            DataSet dropdown = new DataSet();
            Add_Clinic_DL clinic_DL = new Add_Clinic_DL();
            try
            {
                dropdown = clinic_DL.BindCityDropDownDL(stateId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        /// <summary>
        /// This function is used to update the clinic details
        /// Created By:Diptimayee
        /// Created On:23/07/2024
        /// </summary>
        /// <param name="clinic_Entity"></param>
        public void UpdateClinicDetailsBL(Add_Clinic_Entity clinic_Entity)
        {
            try
            {
                Add_Clinic_DL clinic_DL = new Add_Clinic_DL();
                clinic_DL.UpdateClinicDetailsDL(clinic_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        public DataSet ViewClinicInfoBL(int clinicId)
        {
            DataSet ds_grid = new DataSet();
            Add_Clinic_DL clinic_DL = new Add_Clinic_DL();
            ds_grid = clinic_DL.ViewClinicinfoDL(clinicId);
            return ds_grid;
        }
        /// <summary>
        /// This function is used to show the grid view
        /// Created On:Diptimayee
        /// Created On:22/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet ShowGridViewDetailsBL()
        {
            DataSet ds_grid = new DataSet();
            Add_Clinic_DL clinic_DL = new Add_Clinic_DL();
            ds_grid = clinic_DL.ShowGridViewDetailsDL();
            return ds_grid;
        }
    }
}
