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
        public DataSet getMyLogin(LoginEntity logent)
        {

            DataSet dsUser = new DataSet();
            LoginDL ldl = new LoginDL();

            dsUser = ldl.getMyLogin(logent);
            return dsUser;
        }
    }
}
