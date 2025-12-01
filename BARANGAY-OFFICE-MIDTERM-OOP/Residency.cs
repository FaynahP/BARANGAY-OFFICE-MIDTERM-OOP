using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace BARANGAY_OFFICE_MIDTERM_OOP
{
    internal class Residency
    {
        private string _Name;
        private int _Age;
        private string _Address;
        private string _Gender;
        private string _rStatus;
        private static List<Residency> _Rcollect= new List<Residency>();
        public Residency(string name, int age, string gender, string status)
        {
            _Name = name;
            _Age = age;
            _Gender = gender;
            _rStatus = status;            
            
        }
        static Residency()
        {
            _Rcollect.Add(new Residency("RIE", 20, "FEMALE", "PENDING"));
            _Rcollect.Add(new Residency("EMI", 20, "FEMALE", "PENDING"));
            _Rcollect.Add(new Residency("STEPH", 20, "FEMALE", "PENDING"));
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
            return _rStatus;
        }
        public void SetStat(string stat)
        {
            _rStatus = stat;
        }
        public static List<Residency> GetRapp()
        {
            return _Rcollect;
        }

    }
}
