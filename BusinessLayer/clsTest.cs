using DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsTest
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int testID { set; get; }
        public int TestAppointmentID { set; get; }

        clsTestAppointment TestAppointmentInfo { set; get; }

        public bool TestResult { set; get; }
        public string Notes { set; get; }

        public int CreatedByUserID { set; get; }



        public clsTest()
        {
            this.Mode = enMode.AddNew;
            this.testID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = "";
            this.CreatedByUserID = -1;
        }

        public clsTest(int testID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            this.Mode = enMode.Update;
            this.testID = testID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
            this.TestAppointmentInfo = clsTestAppointment.Find(TestAppointmentID);
        }

        private bool _AddNewTest()
        {
            this.testID = clsTestData.AddNewTest(this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);

            return (this.testID != -1);
        }

        private bool _UpdateTest()
        {
            return clsTestData.UpdateTest(this.testID, this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
        }

        public static clsTest Find(int TestID)
        {
            int TestAppointmentID = -1;
            bool TestResult = false;
            string Notes = "";
            int CreatedByUserID = -1;
            if (clsTestData.GetTestInfoByID(TestID, ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID))
            {
                return new clsTest(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            }
            else
            {
                return null;
            }

        }

        public static clsTest FindLastTestPerPersonAndLicenseClass
         (int PersonID, int LicenseClassID, clsTestType.enTestType TestTypeID)
        {
            int testID = -1;
            int TestAppointmentID = -1;
            string Notes = "";
            int CreatedByUserID = -1;
            bool TestResult = false;

            if (clsTestData.GetLastTestByPersonAndTestTypeAndLicenseClass(PersonID, LicenseClassID, (int)TestTypeID, ref testID, ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID))
            {
                return new clsTest(testID, TestAppointmentID, TestResult, Notes, CreatedByUserID);

            }
            else
            {
                return null;
            }

        }


        public static DataTable GetAllTests()
        {
            return clsTestData.GetAllTests();
        }

       public bool Save()
        {
            switch(Mode)
            {
                case  enMode.AddNew:
                    if (_AddNewTest())
                    {
                        Mode = enMode.Update;
                        return true;
                    }

                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateTest();

            }

            return false;
        }


        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
           return clsTestData.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }

        public static bool PassedAllTests(int LocalDrivingLicenseApplicationID)
        {
            return GetPassedTestCount(LocalDrivingLicenseApplicationID) == 3;
        }


        }
}
