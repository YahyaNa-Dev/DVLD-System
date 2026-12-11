using DVLD_Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using System.Data;

namespace BusinessLayer
{
    public class clsUser
    {
        public enum EnMode
        {
            AddNew = 0,
            Update = 1
        }

        EnMode Mode = EnMode.AddNew;
        public int PersonID { get; set; }
        public int UserID  { get; set; }
        public bool IsActive  { get; set; }

        public  clsPerson PersonInfo = new clsPerson();
        public string UserName  { get; set; }
        public string Password  { get; set; }
        public clsUser()
        {
            Mode = EnMode.AddNew;
            PersonID= -1;
            UserID = -1;
            IsActive = true; 
            UserName = "";
            Password = "";
        }
        public clsUser(int PersonID , int UserID , bool IsActive , string UserName, string Password)
        {
            Mode = EnMode.Update;
            this.PersonID = PersonID;
            this.UserID = UserID;
            this.IsActive = IsActive;
            this.UserName = UserName;
            this.Password = Password;
            this.PersonInfo = clsPerson.Find(PersonID);
        }
        private bool _AddNewUser()
        {
           this.UserID = clsUserData.AddNewUser(
              this.PersonID,  
              this.UserName,
              this.Password, 
              this.IsActive
                );

            return (this.UserID != -1);
        }
        private bool _UpdateUser()
        {
          

            return
        clsUserData.UpdateUser(
                this.UserID,
                this.PersonID,
                this.UserName,
                this.Password,
                this.IsActive
                );

        }
        public static clsUser FindByUserID(int UserID)
        {
            int PersonID = -1;
           bool IsActive = false;
            string UserName = "";
           string Password = "";
            bool IsFound = false;

            IsFound =  clsUserData.GetUserInfoByUserID(UserID,ref PersonID,ref  UserName, ref Password,ref IsActive);

            if (IsFound)
                return new clsUser(PersonID, UserID, IsActive, UserName, Password);
            else
                return null;
        }
        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            bool IsActive = false;
            string UserName = "";
            string Password = "";
            bool IsFound = false;

            IsFound = clsUserData.GetUserInfoByPersonID(  PersonID , ref UserID, ref UserName, ref Password, ref IsActive);

            if (IsFound)
                return new clsUser(PersonID, UserID, IsActive, UserName, Password);
            else
                return null;
        }
        public static clsUser FindByUsernameAndPassword(string UserName , string Password)
        {
            bool IsFound = false;
            int UserID = -1;
            int PersonID = -1;
             bool IsActive = false;
            IsFound =  clsUserData.GetUserInfoByUsernameAndPassword(ref UserID , ref PersonID , UserName, Password , ref IsActive);

            if (IsFound)
                return new clsUser(PersonID, UserID, IsActive, UserName, Password);
            else
                return null;
        }
        public bool Save()
        {
            bool IsTrue = false; 
            switch(Mode)
            {
                case EnMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = EnMode.Update;
                        IsTrue = true;
                    }
                    return IsTrue;
                case EnMode.Update:
                    if (_UpdateUser())
                    {
                        IsTrue = true;
                    }
                    return IsTrue;
            }
            return IsTrue;
        }
        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }
        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }
        public static bool IsUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }
        public static bool isUserExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }
        public static bool isUserExistForPersonID(int PersonID)
        {
            return clsUserData.IsUserExistForPersonID(PersonID);
        }
        public static bool ChangePassword(int UserID ,string NewPassword)
        {
            return clsUserData.ChangePassword(UserID ,  NewPassword);
        }
    }
}

