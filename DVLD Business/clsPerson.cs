using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsPerson
    {

        public enum enMode { AddNew = 0 ,Update = 1}
        public enMode Mode = enMode.AddNew;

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
        public short Gendor { set; get; }
        public string Address { set; get; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public int NationalityCountryID { set; get; }

        public clsCountry CountryInfo;

        private string _ImagePath;

        public string ImagePath
        {
            get { return _ImagePath; }
            set { _ImagePath = value; }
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

            Mode = enMode.AddNew;
        }

        public clsPerson(int personID, string firstName, string secondName, string thirdName, string lastName, string nationalNo,
            DateTime dateOfBirth, short gendor, string address, string phone, string email, 
            int nationalityCountryID, string imagePath)
        {
            PersonID = personID;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            NationalNo = nationalNo;
            DateOfBirth = dateOfBirth;
            Gendor = gendor;
            Address = address;
            Phone = phone;
            Email = email;
            NationalityCountryID = nationalityCountryID;
            CountryInfo = clsCountry.Find(NationalityCountryID);
            ImagePath = imagePath;

            Mode = enMode.AddNew;
        }

        public byte GetPersonAge()
        {
            return Convert.ToByte(DateTime.Now - DateOfBirth);
        }

        public static byte GetPersonAge(int PersonID)
        {
            return Convert.ToByte(DateTime.Now.Year - Find(PersonID).DateOfBirth.Year);
        }

        private bool _AddNewPerson()
        {
            
            this.PersonID = clsPersonData.AddNewPerson(this.FirstName, this.SecondName, this.ThirdName, this.LastName
                , this.NationalNo, this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email,
                this.NationalityCountryID, this.ImagePath);

            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {
            return (clsPersonData.UpdatePerson(this.PersonID,
                this.FirstName, this.SecondName, this.ThirdName, this.LastName
                , this.NationalNo, this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email,
                this.NationalityCountryID, this.ImagePath));
        }

        public static clsPerson Find(int PersonID)
        {
            string FirstName = "", SecondName = "", LastName = "", ThirdName = "", NationalNo = "";
            string Address = "", Phone = "", Email = "", ImagePath = "";
            int NationalityCountryID = -1; short Gendor = -1;DateTime DateOfBirth = DateTime.Now;

            bool isFount = clsPersonData.GetPersonInfoByID(PersonID, ref FirstName, ref SecondName, 
                ref ThirdName, ref LastName, ref NationalNo,ref DateOfBirth, ref Gendor, ref Address,
                ref Phone,ref Email,ref NationalityCountryID,ref ImagePath);

            if (isFount)
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName,
                    NationalNo, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID,
                    ImagePath);
            else
                return null;
        }

        public static clsPerson Find(string NationalNo)
        {
            string FirstName = "", SecondName = "", LastName = "", ThirdName = "";
            string Address = "", Phone = "", Email = "", ImagePath = "";
            int NationalityCountryID = -1 ,PersonID = -1;
            short Gendor = -1; DateTime DateOfBirth = DateTime.Now;

            bool isFount = clsPersonData.GetPersonInfoByNationalNo(NationalNo, ref PersonID, ref FirstName, ref SecondName,
                ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor, ref Address,
                ref Phone, ref Email, ref NationalityCountryID, ref ImagePath);

            if (isFount)
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName,
                    NationalNo, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID,
                    ImagePath);
            else
                return null;
        }


        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _UpdatePerson();
            }

            return false;
        }

        public static bool DeletePerson(int ID)
        {
            return clsPersonData.DeletePerson(ID);
        }

        public static bool isPersonExist(int ID)
        {
            return clsPersonData.IsPersonExist(ID);
        }

        public static bool isPersonExist(string NationlNo)
        {
            return clsPersonData.IsPersonExist(NationlNo);
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }
    }
}
