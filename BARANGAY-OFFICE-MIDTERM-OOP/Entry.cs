using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BARANGAY_OFFICE_MIDTERM_OOP
{
    internal class Entry
    {
        Tracker _track = new Tracker();
       public string Enter()
       {
            Console.Clear();
            Console.WriteLine("\t}==BARANGAY PHARLOOM APPLICATIONS=={\n");
            Console.WriteLine("1. Residency Applications");
            Console.WriteLine("2. Drivers' Applications");
            Console.WriteLine("3. Business' Applications");
            Console.WriteLine("4. Add Applicants");
            Console.WriteLine("5. Generate Total Summary");

            Console.Write("\n\nEnter Input: ");
            string input = Console.ReadLine();
            _track.ApplicationStat(input);
            return input;
            
       }
        
        
       
    }
}
