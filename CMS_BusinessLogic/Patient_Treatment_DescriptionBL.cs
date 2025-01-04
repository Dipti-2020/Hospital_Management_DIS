using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_DataLayer;
using CMS_EntityLayer;

namespace CMS_BusinessLogic
{
    public class Patient_Treatment_DescriptionBL
    {
        public void SaveTreatmentDescBL(Patient_Treatment_DescEntity descEntity)
        {
            Patient_Treatement_DescDL patient_Treatement=new Patient_Treatement_DescDL();
            try
            {
                patient_Treatement.SaveTreatmentDescDL(descEntity);   
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        public void DeleteTreatmentDescBL(int Treatment_ID)
        {
            try
            {
                Patient_Treatement_DescDL patient_Treatement = new Patient_Treatement_DescDL();
                patient_Treatement.DeleteTreatmentDescDL(Treatment_ID);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
       
        public void UpdateTreatmentDescBL(Patient_Treatment_DescEntity patient)
        {
            try
            {
                Patient_Treatement_DescDL patient_Treatement = new Patient_Treatement_DescDL();
               patient_Treatement.UpdateTreatmentDescDL(patient);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        public DataSet ShowGridViewDetailsBL(int PatientID, int TreatmentPlanID)
        {
            DataSet ds_grid = new DataSet();
            Patient_Treatement_DescDL patient_Treatement = new Patient_Treatement_DescDL();
            ds_grid = patient_Treatement.ShowGridViewDetailsDL(PatientID, TreatmentPlanID);
            return ds_grid;
        }

        public DataSet ViewDescDetailsBL(int DescId)
        {
            DataSet ds_grid = new DataSet();
            Patient_Treatement_DescDL patient_Treatement = new Patient_Treatement_DescDL();
            ds_grid = patient_Treatement.ViewTreatmentDesc(DescId);
            return ds_grid;
        }
    }
}
