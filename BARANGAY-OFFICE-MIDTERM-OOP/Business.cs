using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace BARANGAY_OFFICE_MIDTERM_OOP
{
    internal class Business
    {
        private string _Name;
        private int _Age;
        private string _Gender;
        private string _bStatus;
        private static List<Business> _Bcollect = new List<Business>();
        public Business(string name, int age, string gender, string status )
        {
            _Name = name;
            _Age = age;
            _Gender = gender;
            _bStatus = status;

        }
        static Business()
        {
            _Bcollect.Add(new Business("STEWIE", 25, "MALE", "PENDING"));
            _Bcollect.Add(new Business("RYAN", 21, "MALE", "PENDING"));
            _Bcollect.Add(new Business("CHARLES", 22, "MALE", "PENDING"));

        }
        public string GetName()
        {
            return _Name;
        }
        public int GetAge()
        {
            return _Age;
        }
        public string GetGender()
        {
            return _Gender;
        }
        public string GetStat()
        {
            return _bStatus;
        }
        public void SetStat(string stat)
        {
            _bStatus = stat;
        }
        public static List<Business> GetBapp()
        {
            return _Bcollect;
        }
    }   

}
