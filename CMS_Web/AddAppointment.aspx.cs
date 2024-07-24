using CMS_BusinessLogic;
using CMS_EntityLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CMS_Web
{
    public partial class AddAppointment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                BindDentistDropdown();
                ShowGridViewDetails();
            }
        }
        /// <summary>
        /// This function is used to save the appointment details
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            Add_Appointment_Entity appointment_Entity = new Add_Appointment_Entity();
            Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            try
            {
                appointment_Entity.FirstName = txtFName.Text;
                appointment_Entity.LastName = txtLName.Text;
                appointment_Entity.Gender = rbMale.Checked ? "Male" : "Female";
                appointment_Entity.ContactNumber = txtNumber.Text;
                appointment_Entity.AppointmentDate = DateTime.Parse(txtDate.Text); 
                appointment_Entity.StartTime = TimeSpan.Parse(txtStartTime.Text); 
                appointment_Entity.EndTime = TimeSpan.Parse(txtEndTime.Text); 
                appointment_Entity.Notes = txtNotes.Text;
                appointment_Entity.DentistInChargeID = Convert.ToInt32(ddDentist.SelectedValue);
                appointment_Entity.CreatedBy = "admin";
                appointment_Entity.CreatedDate = DateTime.Now;
                appointment_BL.SaveAppointmentDetailsBL(appointment_Entity);                      
                ShowGridViewDetails();
                Response.Write("<script>alert('Appointment added succsessfully !!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }
        /// <summary>
        /// This function is used to get the Dentist Dropdown
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        public void BindDentistDropdown()
        {
            DataSet DentistDD = new DataSet();
            Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            try
            {
                DentistDD = appointment_BL.BindDentistDrodownBL();
                if (DentistDD != null && DentistDD.Tables.Count > 0 && DentistDD.Tables[0].Rows.Count > 0)
                {
                    ddDentist.DataSource = DentistDD.Tables[0];
                    ddDentist.DataTextField = "DentistName";
                    ddDentist.DataValueField = "DentistID";
                    ddDentist.DataBind();
                    ddDentist.Items.Insert(0, new ListItem("Select Dentist name", ""));
                }
                else
                {
                    ddDentist.Items.Clear();
                    ddDentist.Items.Insert(0, new ListItem("No Dentist found", ""));
                }

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error in Dentist name: " + ex.Message + "');</script>");
            }
            finally
            {
                DentistDD.Dispose();
            }
        }
        /// <summary>
        /// This function is used to edit the row
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void AppointmentGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                AppointmentGridView.EditIndex = e.NewEditIndex;
                ShowGridViewDetails();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to cancel the edit row
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void AppointmentGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                AppointmentGridView.EditIndex = -1;
                ShowGridViewDetails();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        /// <summary>
        /// This function is used to update the grid view details
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void AppointmentGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            Add_Appointment_Entity appointment_Entity = new Add_Appointment_Entity();
            try
            {
                int rowIndex = e.RowIndex;
                appointment_Entity.AppointmentID = Convert.ToInt32(AppointmentGridView.DataKeys[rowIndex].Value);
                appointment_Entity.FirstName = ((TextBox)AppointmentGridView.Rows[rowIndex].FindControl("txtGridFName")).Text;
                appointment_Entity.LastName = ((TextBox)AppointmentGridView.Rows[rowIndex].FindControl("txtGridLName")).Text;
                appointment_Entity.ContactNumber = ((TextBox)AppointmentGridView.Rows[rowIndex].FindControl("txtGridNumber")).Text;
                appointment_Entity.AppointmentDate = Convert.ToDateTime(((TextBox)AppointmentGridView.Rows[rowIndex].FindControl("txtGridDate")).Text);
                appointment_Entity.DentistInChargeID = Convert.ToInt32(((TextBox)AppointmentGridView.Rows[rowIndex].FindControl("txtGridDentist")).Text);
                appointment_Entity.UpdatedDate = DateTime.Now;
                appointment_BL.UpdateAppointmentDetailsBL(appointment_Entity);

                AppointmentGridView.EditIndex = -1;
                ShowGridViewDetails();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
            }
        }
        /// <summary>
        /// This function is used to delete the row
        /// Created By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void AppointmentGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Add_Appointment_BL appointment_BL = new Add_Appointment_BL();
            try
            {
                int rowIndex = e.RowIndex;
                int id = Convert.ToInt32(AppointmentGridView.DataKeys[rowIndex].Value);
                appointment_BL.DeleteAppointmentDetailsBL(id);
                ShowGridViewDetails();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
            }
        }
        /// <summary>
        /// This function is used to show the grid view details
        /// Craeted By:Diptimayee
        /// Created On:24/07/2024
        /// </summary>
        public void ShowGridViewDetails()
        {
            DataSet ds_grid = new DataSet();
            Add_Appointment_BL appointment_BL= new Add_Appointment_BL();
            ds_grid = appointment_BL.ShowGridViewDetailsBL();
            AppointmentGridView.DataSource = ds_grid;
            AppointmentGridView.DataBind();
            AppointmentGridView.UseAccessibleHeader = true;
        }
    }
}