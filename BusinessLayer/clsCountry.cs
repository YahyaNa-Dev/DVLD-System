using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using System.Data;

namespace BusinessLayer
{
    public class clsCountry
    {
    public string CountryName {  get; set; }
        public int ID {  get; set; }

        public clsCountry(string CountryName , int ID)
        {
            this.CountryName = CountryName;
            this.ID = ID;
        }

        public clsCountry()
        {
            this.CountryName = "";
            this.ID = -1;
        }

        public static clsCountry Find(int ID)
        {
            string CountryName = "";
         if( clsCountryData.GetCountryInfoByID(ID, ref CountryName))
            {
                return new clsCountry( CountryName , ID);
            }
            else
            {
                return null;
            }

        }

        public static clsCountry Find(string CountryName)
        {
           int ID = -1;
            if (clsCountryData.GetCountryInfoByName(ref ID, CountryName))
            {
                return new clsCountry(CountryName, ID);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllCountries()
        {
           return clsCountryData.GetAllCountries();
        }

    }
}
