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
    public class Add_Treatment_Plan_BL
    {
        /// <summary>
        /// This function used to save the details
        /// Craeted By:Diptimayee
        /// Created On:26/07/2024
        /// </summary>
        /// <param name="entity"></param>
        public void SaveTreatmentPlanBL(Add_Treatment_Plan_Entity entity)
        {
            Add_Treatment_Plan_DL Plan_DL=new Add_Treatment_Plan_DL();
            try
            {
                Plan_DL.SaveTreatmentPlanDL(entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to delete the Treatement plan information
        /// Created By:Diptimayee
        /// Created On:26/07/2024
        /// </summary>
        /// <param name="Treatment_ID"></param>
        public void DeleteTreatmentPlanBL(int Treatment_ID)
        {
            try
            {
                Add_Treatment_Plan_DL plan_DL=new Add_Treatment_Plan_DL();
                plan_DL.DeleteTreatmentPlanDL(Treatment_ID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
       /// <summary>
        /// This function is used to update the treatment plan details
        /// Created By:Diptimayee
        /// Created On:26/07/2024
        /// </summary>
        /// <param name="entity"></param>
        public void UpdateTreatmentPlanBL(Add_Treatment_Plan_Entity entity)
        {
            try
            {
                Add_Treatment_Plan_DL plan_DL = new Add_Treatment_Plan_DL();
                plan_DL.UpdateTreatmentPlanDL(entity);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        public string CheckPlanExistenceBL(string PlanName)
        {
            Add_Treatment_Plan_DL plan_DL = new Add_Treatment_Plan_DL();
            try
            {
                return plan_DL.CheckPlanExistence(PlanName);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }
        /// <summary>
        /// This function is used to show the grid view
        /// Created On:Diptimayee
        /// Created On:26/07/2024
        /// </summary>
        /// <returns></returns>
        public DataSet ShowGridViewDetailsBL()
        {
            DataSet ds_grid = new DataSet();
            Add_Treatment_Plan_DL plan_DL= new Add_Treatment_Plan_DL();
            ds_grid=plan_DL.ShowGridViewDetailsDL();
            return ds_grid;
        }
    }
}
