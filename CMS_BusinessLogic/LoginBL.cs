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
    public class LoginBL
    {
        /// <summary>
        /// Created by : Nilambari
        /// Created On : 23/7/24
        /// This method is used to validate login credentials
        /// </summary>
        /// <param name="logent"></param>
        /// <returns></returns>
        public DataSet getMyLogin(LoginEntity logent)
        {

            DataSet dsUser = new DataSet();
            LoginDL ldl = new LoginDL();
            dsUser = ldl.getMyLogin(logent);
            return dsUser;
        }

        public string GetUserImagePath(string userEmail) 
        {
            DataSet dspath = new DataSet();
            LoginDL loginDL = new LoginDL();
            string email = loginDL.GetUserImagePath(userEmail);
            return email;
        }

    }
}
