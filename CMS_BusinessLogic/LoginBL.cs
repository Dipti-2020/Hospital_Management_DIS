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

        public string GetPassword(string userEmail) 
        {
            string dbpass;
            LoginDL ldl = new LoginDL();
            dbpass=ldl.GetPassword(userEmail);
            return dbpass;
        }

        public string GetUserImagePath(string userEmail) 
        {
            DataSet dspath = new DataSet();
            LoginDL loginDL = new LoginDL();
            string path = loginDL.GetUserImagePath(userEmail);
            return path;
        }
        public bool UpdateUserPasswordBL(string userEmail, string newPassword)
        {
            LoginDL loginDL = new LoginDL();
            bool isUpdated = loginDL.UpdatePassword(userEmail, newPassword);

            return isUpdated;
        }
        public string GetStoredIpAddress(int userId) 
        { 
            LoginDL loginDL = new LoginDL();
            return loginDL.GetStoredIpAddress(userId);
        }
        public bool StoreIpAddress(int userId, string ipAddress) 
        { 
            LoginDL loginDL = new LoginDL();
            return loginDL.StoreIpAddress(userId, ipAddress); 
        }
        public bool UserProfileExists(int userId)
        {
            LoginDL loginDL = new LoginDL();
            return loginDL.UserProfileExists(userId);
        }

        public bool InsertUserProfile(int userId, string userEmail, string ipAddress)
        {
            LoginDL loginDL = new LoginDL();
            return loginDL.InsertUserProfile(userId, userEmail, ipAddress);
        }
        public bool DeleteUserProfileBL(string userEmail)
        {
            LoginDL loginDL = new LoginDL();

            // Optionally, you can validate the email or check if the user profile exists first
            if (string.IsNullOrEmpty(userEmail))
            {
                throw new ArgumentException("User email cannot be null or empty.");
            }

            // Call the method from the Data Layer to delete the profile
            bool isDeleted = loginDL.DeleteUserProfile(userEmail);

            return isDeleted;
        }
    }
}
