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
            My_Profile_DL profile_DL= new My_Profile_DL();
            ds_data = profile_DL.show_Doctorprofile_data(MailID);
            return ds_data;
        }
    }
}
