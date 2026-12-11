using System;
using System.Data;
using BusinessLayer;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsPerson
    {
        public enum enMode
        {
            AddNew = 0,
            Update = 1
        };
        public enMode mode = enMode.AddNew;

        public int PersonID { set; get; }
        public string FirstName { set; get; }
        public string SecondName { set; get; }
        public string ThirdName { set; get; }
        public string LastName { set; get; }
        public string FullName
        {
            get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; }

        }
        public string NationalNo { set; get; }
        public DateTime DateOfBirth { set; get; }
        public Byte Gendor { set; get; }
        public string Address { set; get; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public int NationalityCountryID { set; get; }

        
        public clsCountry CountryInfo;

        private string _ImagePath;

        public string ImagePath
        {
            get 
            { 
                return _ImagePath;
            }
            set 
            { 
                _ImagePath = value; 
            }
        }

        public clsPerson()
        {
            this.PersonID = -1;
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";

            mode = enMode.AddNew;
        }


        private clsPerson(int PersonID, string FirstName, string SecondName, string ThirdName,
       string LastName, string NationalNo, DateTime DateOfBirth, byte Gendor,
        string Address, string Phone, string Email,
       int NationalityCountryID, string ImagePath)

        {
            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.NationalNo = NationalNo;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            this.CountryInfo = clsCountry.Find(NationalityCountryID);
            mode = enMode.Update;
        }


        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonData.AddNewPerson(
                 FirstName, SecondName,
            ThirdName, LastName, NationalNo, DateOfBirth,
             Gendor, Address, Phone, Email,
             NationalityCountryID, ImagePath
                );

            return (this.PersonID != -1);
        }
    

            private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(
                PersonID, FirstName, SecondName,
            ThirdName, LastName, NationalNo, DateOfBirth,
             Gendor, Address, Phone, Email,
             NationalityCountryID, ImagePath
                );
        }

        public static clsPerson Find(int PersonID)
        {
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", NationalNo = "", Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int NationalityCountryID = -1;
            byte Gendor = 0;

         bool IsFound =    clsPersonData.GetPersonInfoByID(
                 PersonID, ref FirstName, ref SecondName,
          ref ThirdName, ref LastName, ref NationalNo, ref DateOfBirth,
           ref Gendor, ref Address, ref Phone, ref Email,
           ref NationalityCountryID, ref ImagePath
                );

            if (IsFound)
            {
                return new clsPerson(
                       PersonID, FirstName, SecondName,
           ThirdName, LastName, NationalNo, DateOfBirth,
            Gendor,  Address,  Phone,  Email,
            NationalityCountryID,  ImagePath
                    );
            }

            else
            {
                return null;
            }
        }

        public static clsPerson Find(string NationalNo)
        {
            int PersonID = 0;
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int NationalityCountryID = -1;
            byte Gendor = 0;

            bool IsFound = clsPersonData.GetPersonInfoByNationalNo(
                    NationalNo, ref PersonID , ref FirstName, ref SecondName,
             ref ThirdName, ref LastName, ref DateOfBirth,
              ref Gendor, ref Address, ref Phone, ref Email,
              ref NationalityCountryID, ref ImagePath
                   );

            if (IsFound)
            {
                return new clsPerson(
                       PersonID, FirstName, SecondName,
           ThirdName, LastName, NationalNo, DateOfBirth,
            Gendor, Address, Phone, Email,
            NationalityCountryID, ImagePath
                    );
            }

            else
            {
                return null;
            }


            
        }

        public bool _Save()
        {
            switch(mode)
                {
                case enMode.AddNew:
                    if(_AddNewPerson())
                    {
                        mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    if (_UpdatePerson())
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
            }

            return false;
        }

        public static DataTable GetPeople()
        {
           return clsPersonData.GetAllPeople();
        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }

        public static bool IsPersonExist(int PersonID)
        {
            return clsPersonData.IsPersonExist(PersonID);
        }

        public static bool IsPersonExist(string NationalNo)
        {
            return clsPersonData.IsPersonExist(NationalNo);
        }
    }
}
