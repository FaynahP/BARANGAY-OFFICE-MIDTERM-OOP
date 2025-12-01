using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BARANGAY_OFFICE_MIDTERM_OOP
{
    internal class Reports
    {
        public void Pending()
        {
            int Rcount = 0;
            int Dcount = 0;
            int Bcount = 0;
            
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"*[|==SUMMARY OF PENDING REPORTS==|]*\n");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\n-RESIDENCY APPLICATIONS-: ");
            Console.ResetColor();
            Console.Write($"\nNumber of Pending: ");
            foreach (var x in Residency.GetRapp())
            {
                if (x.GetStat() == "PENDING")
                {
                    Rcount++;
                }

            }
            Console.Write(Rcount);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\n-BUSINESS APPLICATIONS-: ");
            Console.ResetColor();
            Console.Write($"\nNumber of Pending: ");
            foreach (var x in Business.GetBapp())
            {
                if (x.GetStat() == "PENDING")
                {
                    Bcount++;
                }

            }
            Console.Write(Bcount);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\n-DRIVER'S APPLICATIONS-: ");
            Console.ResetColor();
            Console.Write($"\nNumber of Pending: ");
            foreach (var x in Driver.GetDapp())
            {
                if (x.GetStat() == "PENDING")
                {
                    Dcount++;
                }

            }
            Console.WriteLine(Dcount);
            int total = Rcount + Dcount + Bcount;
            Console.WriteLine($"\n\nTOTAL PENDING APPLICATIONS: {total}");


        }
        public void Accepted()
        {
            int Rcount = 0;
            int Dcount = 0;
            int Bcount = 0;
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n*[|==SUMMARY OF ACCEPTED REPORTS==|]*\n");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write($"\n-RESIDENCY APPLICATIONS-: ");
            Console.ResetColor();
            Console.Write($"\nNumber of Accepted: ");
            foreach(var x in Residency.GetRapp())
            {
                if(x.GetStat() == "APPROVED")
                {
                   Rcount++;
                }
                
            }
            Console.Write(Rcount);

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write($"\n-BUSINESS APPLICATIONS-: ");
            Console.ResetColor();
            Console.Write($"\nNumber of Accepted: ");
            foreach (var x in Business.GetBapp())
            {
                if (x.GetStat() == "APPROVED")
                {
                    Bcount++;
                }

            }
            Console.Write(Bcount);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write($"\n-DRIVER'S APPLICATIONS-: ");
            Console.ResetColor();
            Console.Write($"\nNumber of Accepted: ");
            foreach (var x in Driver.GetDapp())
            {
                if (x.GetStat() == "APPROVED")
                {
                    Dcount++;
                }

            }
            Console.WriteLine(Dcount+"\n");

            int total = Rcount + Dcount + Bcount;
            Console.WriteLine($"\n\nTOTAL ACCEPTED APPLICATIONS: {total}");

        

        }
        public void Rejected() 
        {
            int Rcount = 0;
            int Dcount = 0;
            int Bcount = 0;
          
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"*[|==SUMMARY OF REJECTED REPORTS==|]*\n");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\n-RESIDENCY APPLICATIONS-: ");
            Console.ResetColor();
            Console.Write($"\nNumber of Rejected: ");
            foreach (var x in Residency.GetRapp())
            {
                if (x.GetStat() == "REJECTED")
                {
                    Rcount++;
                }

            }
            Console.Write(Rcount);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\n-BUSINESS APPLICATIONS-: ");
            Console.ResetColor();
            Console.Write($"\nNumber of Rejected: ");
            foreach (var x in Business.GetBapp())
            {
                if (x.GetStat() == "REJECTED")
                {
                    Bcount++;
                }

            }
            Console.Write(Bcount);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\n-DRIVER'S APPLICATIONS-: ");
            Console.ResetColor();
            Console.Write($"\nNumber of Rejected: ");
            foreach (var x in Driver.GetDapp())
            {
                if (x.GetStat() == "REJECTED")
                {
                    Dcount++;
                }

            }
            Console.Write(Dcount);

            int total = Rcount + Dcount + Bcount;
            Console.WriteLine($"\n\nTOTAL REJECTED APPLICATIONS: {total}");

        
            Console.ReadKey();
            Entry start = new Entry();
            start.Enter();
        }
    }
}
