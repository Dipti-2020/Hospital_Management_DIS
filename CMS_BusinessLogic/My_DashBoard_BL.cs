using CMS_DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_BusinessLogic
{
    public class My_DashBoard_BL
    {
        private readonly My_DashBoard_DL _myDashBoardDL;

        public My_DashBoard_BL(My_DashBoard_DL myDashBoardDL)
        {
            _myDashBoardDL = myDashBoardDL;
        }
        public string GetDoctorNameByEmailBL(string email)
        {
            try
            {
                return _myDashBoardDL.GetDoctorNameByEmail(email);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex.ToString()); // Replace with proper logging
                throw; // Rethrow the exception if needed
            }
        }
    }
}
