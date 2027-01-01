using DVLD_DataAccessLayers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using DVLD;

namespace DVLD_BusinessLayers
{
    public class clsUser
    {
        public enum enIsActiveOrNot { Active = 1, NotActive = 0 };
        private enum enMode { AddNew = 1, Update = 2 };
        public short UserID;
        public short PersonID;
        public string Username;
        public string Password;
        public bool IsActive;
        public enIsActiveOrNot status;
        private enMode _Mode;


        public clsPerson PersonInfo { get;  set; }
        public clsUser() { 
            this._Mode = enMode.AddNew;
        }
        public clsUser(short userID, short personID, string userName, string password, enIsActiveOrNot status)
        {
            this.UserID = userID;
            this.PersonID = personID;
            this.Username = userName;
            this.Password = password;
            this.status = status;
            this.IsActive = status == enIsActiveOrNot.Active;
            this._Mode = enMode.Update;

            this.PersonInfo = clsPerson.GetPersonByID(personID);
        }

        public static clsUser GetUserByID(short ID)
        {
            string username = "", password = "";
            short personid = -1;
            bool isactive = false;
            if (clsUserDataAccess.GetUserById(ID, ref personid, ref username, ref password, ref isactive))
            {
                enIsActiveOrNot status = isactive ? enIsActiveOrNot.Active : enIsActiveOrNot.NotActive;
                return new clsUser(ID, personid, username, password, status);
            }
            return null;
        }

        public bool UpdateUser()
        {
            return (clsUserDataAccess.UpdateUser(this.UserID, this.PersonID, this.Username, this.Password, this.IsActive));
        }
        
        public bool AddNewUser()
        {
             this.UserID= clsUserDataAccess.AddNewUser(this.PersonID, this.Username, this.Password, this.IsActive);
            return (this.UserID != -1);
        }
        public static bool DeleteUser(short id)
        {
            return (clsUserDataAccess.DeleteUser(id));
        }

        public static DataTable GetAllUsers()
        {
            return (clsUserDataAccess.GetAllUsers());
        }
        public static bool IsUserNameTaken(string username)
        {
            return (clsUserDataAccess.IsUserNameTaken(username));
        }
        public static bool IsPersonHasUser(short  personid)
        {
            return (clsUserDataAccess.IsPersonHasUser(personid));
        }
        public static bool IsUsernameExist(string Username)
        {
            return (clsUserDataAccess.IsUsernameExist(Username));
        }
        public static bool IsPasswordCorrect(string Username,string Password)
        {
            return (clsUserDataAccess.IsPasswordCorrect(Username,Password));
        }
        public static bool IsUserActive(string Username)
        {
            return (clsUserDataAccess.IsUserActive(Username));
        }
        public static short GetUserIDbyUsername(string Username)
        {
            return (clsUserDataAccess.GetUserIDbyUsername(Username));
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (AddNewUser())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else return false;

                case enMode.Update:
                    return UpdateUser();
            } 
            return false;
        }

        public static void SaveRememberMeUserInFile()
        {
            List<string> CurrentUserData = new List<string>();
            CurrentUserData.Add("Username: "+clsAppSettings.RememberMeUser.Username);
            CurrentUserData.Add("Password: "+clsAppSettings.RememberMeUser.Password);
            File.WriteAllLines(clsAppSettings.RememberMeLogPath, CurrentUserData);
        }
        public static void ReadRememberMeUserFromFile()
        {
            if (!File.Exists(clsAppSettings.RememberMeLogPath)) return;

            string[] CurrentUserData = File.ReadAllLines(clsAppSettings.RememberMeLogPath);

            if (CurrentUserData.Length < 2) return;

            clsAppSettings.RememberMeUser.Username = CurrentUserData[0].Replace("Username: ","");
            clsAppSettings.RememberMeUser.Password = CurrentUserData[1].Replace("Password: ","");
        }
    }
}
