using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace BARANGAY_OFFICE_MIDTERM_OOP
{
    internal class Driver
    {
        private string _Name;
        private int _Age;
        private string _Gender;
        private static List<Driver> _Dcollect = new List<Driver>();
        private string _dStatus;
        public Driver(string name, int age, string gender, string stat )
        {
            _Name = name;
            _Age = age;
            _Gender = gender;
            _dStatus = stat;

       
        }
        static Driver()
        {
            _Dcollect.Add(new Driver("DANIEL", 25, "MALE", "PENDING"));
            _Dcollect.Add(new Driver("ELIZABETH", 21, "FEMALE", "PENDING"));
            _Dcollect.Add(new Driver("OLIVER", 22, "MALE", "PENDING"));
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
            return _dStatus;
        }
        public void SetStat(string stat)
        {
            _dStatus = stat;
        }
        public static List<Driver> GetDapp()
        {
            return _Dcollect;
        }
    }
}
