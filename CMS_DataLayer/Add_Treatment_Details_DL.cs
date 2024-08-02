using CMS_Repository;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataLayer
{
    public class Add_Treatment_Details_DL
    {
        public DataSet GetTreatmentDetailsByAppointmentID(int appointmentID)
        {
            BaseRepository baserepo = new BaseRepository();
            using (var connection = baserepo.GetDBConnection())
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand("Get_TreatmentDetails_By_AppointmentID", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_AppointmentId", appointmentID);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataSet treatmentDetails = new DataSet();
                    da.Fill(treatmentDetails);
                    return treatmentDetails;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    connection.Dispose();
                }
            }
        }

    }
}
