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
    public class Add_Patient_BL
    {
        /// <summary>
        /// This function used to save the patient details
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="patient_Entity"></param>
        public void SavePatientDetailsBL(Add_Patient_Entity patient_Entity)
        {
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            try
            {
                patient_DL.SavePatientDetailsDL(patient_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to delete the patient details
        /// Created By:Diptimayee
        /// Craeted On:24/07/2024
        /// </summary>
        /// <param name="Patient_ID"></param>
        //public void DeletePatientDetailsBL(int Patient_ID)
        //{
        //    try
        //    {
        //        Add_Patient_DL patient_DL = new Add_Patient_DL();
        //        patient_DL.DeletePatientDetailsDL(Patient_ID);
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //    }
        //}
        /// <summary>
        /// This function is used to update the patient details
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="patient_Entity"></param>
        public void UpdatePatientDetailsBL(Add_Patient_Entity patient_Entity)
        {
            try
            {
                Add_Patient_DL patient_DL = new Add_Patient_DL();
                patient_DL.UpdatePatientDetailsDL(patient_Entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to bind the about us dropdown
        /// Created By:Diptimaye
        /// Created On:25/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet BindKnowAboutUsDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            try
            {
                dropdown = patient_DL.BindKnowAboutUsDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet BindGenderDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            try
            {
                dropdown = patient_DL.BindGenderDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet BindMaritalDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            try
            {
                dropdown = patient_DL.BindMaritalDropdownDL();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet BindCountryDrodownBL()
        {
            DataSet dropdown = new DataSet();
            Add_Patient_DL patient_DL=new Add_Patient_DL();
            try
            {
                dropdown = patient_DL.BindCountryDropdownDL();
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
        /// Craeted On:28/07/2024
        /// </summary>
        /// <param name="countryId"></param>
        /// <returns></returns>
        public DataSet BindStateDrodownBL(int countryId)
        {
            DataSet dropdown = new DataSet();
            Add_Patient_DL patient_DL= new Add_Patient_DL();
            try
            {
                dropdown =patient_DL.BindStateDropDownDL(countryId);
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
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            try
            {
                dropdown = patient_DL.BindCityDropDownDL(stateId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet showCountryBL(int CId)
        {
            DataSet dropdown = new DataSet();
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            try
            {
                dropdown = patient_DL.showCountryDL(CId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet showStateBL(int StateId)
        {
            DataSet dropdown = new DataSet();
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            try
            {
                dropdown = patient_DL.showStateDL(StateId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet showCitiBL(int CitiId)
        {
            DataSet dropdown = new DataSet();
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            try
            {
                dropdown = patient_DL.showCitiDL(CitiId);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return dropdown;
        }
        public DataSet ViewPatientInfoBL(int PatientId)
        {
            DataSet ds_grid = new DataSet();
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            ds_grid = patient_DL.ViewPatientInfoDL(PatientId);
            return ds_grid;
        }
        public string CheckPatientExistenceBL(string firstName, string contactNumber)
        {
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            try
            {
                return patient_DL.CheckPatientExistence(firstName, contactNumber);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw; 
            }
        }
        /// <summary>
        /// This function is used to show the grid view details
        /// Created By:Diptimayee
        /// Craeted On:24/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet ShowGridViewDetailsBL()
        {
            DataSet ds_grid = new DataSet();
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            ds_grid = patient_DL.ShowGridViewDetailsDL();
            return ds_grid;
        }
        public DataSet GetPatientInfoBL(int PatientId)
        {
            DataSet ds_grid = new DataSet();
            Add_Patient_DL patient_DL = new Add_Patient_DL();
            ds_grid = patient_DL.GetPatientInfoDL(PatientId);
            return ds_grid;
        }
    }
}
