using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading.Tasks;

namespace BARANGAY_OFFICE_MIDTERM_OOP
{
    internal class Tracker
    {
       
        public string AppliChoice(string choice, out string choice1)
        {
            Entry back = new Entry();
            bool loop = false;
            choice1 = " ";
            int count = 0;
            while (!loop)
            {
               
                switch (choice)
                {

                    case "1":
                        Console.Clear();
                        Console.WriteLine("\t}==BARANGAY PHARLOOM: RESIDENCY APPLICANTS=={\n");
                        count = 0;
                        foreach (var x in Residency.GetRapp())
                        {
                            count++;
                            Console.WriteLine($"{count}.) {x.GetName()}");
                        }
                        
                        Console.Write("\nEnter Name or '0' to return: ");

                        choice1 = Console.ReadLine().ToUpper();
                        if(choice1=="0")
                        {
                            
                            back.Enter();
                        }

                        
                        loop = true;
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("\t}==BARANGAY PHARLOOM: DRIVER APPLICANTS=={\n");
                        count = 0;
                        foreach (var x in Driver.GetDapp())
                        {
                            count++;
                            Console.WriteLine($"{count}.) {x.GetName()}");

                        }

                        Console.Write("\nEnter Name or '0' to return: ");
                        choice1 = Console.ReadLine().ToUpper();
                        if (choice1 == "0")
                        {
                           
                            back.Enter();
                        }
                        loop = true;
                        break;
                    case "3":
                        Console.Clear();
                        Console.WriteLine("\t}==BARANGAY PHARLOOM: BUSINESS APPLICANTS=={\n");
                        count = 0;
                        foreach (var x in Business.GetBapp())
                        {
                            count++;
                            Console.WriteLine($"{count}.) {x.GetName()}");

                        }
                        Console.Write("\nEnter Name or '0' to return: ");
                        choice1 = Console.ReadLine().ToUpper();
                        if (choice1 == "0")
                        {

                            back.Enter();
                        }
                        loop = true;
                        break;
                    case "4":
                        AppAdd();
                        loop = true;
                        break;
                    case "5":
                        Reports sum = new Reports();
                        sum.Pending();
                        sum.Accepted();
                        sum.Rejected();
                    break;
                    default:
                        Entry start = new Entry();
                        start.Enter();
                    break;
                   
                }
               
            }return choice;
        }
        public void AppAdd()
        {
            Console.Clear();
            bool enter = false;
            string name = " ";
            Console.WriteLine("\t()==BARANGAY PHARLOOM: BUSINESS APPLICANTS=()");
            Console.WriteLine("1. Residency");
            Console.WriteLine("2. Drivers'");
            Console.WriteLine("3. Business");
            Console.WriteLine("4. Exit");
            Console.Write("\n\nEnter Input:");
            string input= Console.ReadLine();
            switch(input)
            {
                case "1":
                   
                    Console.Write("Name: ");
                    name= Console.ReadLine().ToUpper();
                    
                    for (int i = 0; i < name.Length; i++)
                    {
                        char x = name[i];
                      
                        if (char.IsLetter(x)==true && i==name.Length-1)
                        {
 
                            enter = true;
                        }
                       
                    }
                    
                    if (enter)
                    {
                        Console.Write("Age (18-99): ");
                        string ag = Console.ReadLine();
                        if (int.TryParse(ag, out int age)&&age>18&& age<99)
                        {
                            Console.Write("Gender: ");
                            string gender = Console.ReadLine().ToUpper();
                            
                            if (gender == "FEMALE" || gender == "MALE")
                            {
                                List<Residency> thing = Residency.GetRapp();
                                thing.Add(new Residency($"{name}", age, $"{gender}", "PENDING"));
                                Console.WriteLine("NEW APPLICANT HAS BEEN ADDED");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("Invalid Gender");
                                Console.ReadKey();
                            }

                        }
                        else
                        {
                            Console.WriteLine("Invalid Age: Must be between 18-99 to apply");
                            Console.ReadKey();
                        }

                    }
                break;
                case "2":
                    
                    Console.Write("Name: ");
                    name = Console.ReadLine().ToUpper();

                    for (int i = 0; i < name.Length; i++)
                    {
                        char x = name[i];

                        if (char.IsLetter(x) == true && i == name.Length - 1)
                        {

                            enter = true;
                        }

                    }

                    if (enter)
                    {
                        Console.Write("Age: ");
                        string ag = Console.ReadLine();
                        if (int.TryParse(ag, out int age)&&age>18&&age<99)
                        {
                            Console.Write("Gender: ");
                            string gender = Console.ReadLine().ToUpper();

                            if (gender == "FEMALE" || gender == "MALE")
                            {
                                List<Driver> thing = Driver.GetDapp();
                                thing.Add(new Driver($"{name}", age, $"{gender}", "PENDING"));
                                Console.WriteLine("NEW APPLICANT HAS BEEN ADDED");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("Invalid Gender");
                                Console.ReadKey();
                            }

                        }
                        else
                        {
                            Console.WriteLine("Invalid Age: Must be between 18-99 to apply");
                            Console.ReadKey();
                        }

                    }
                break;
                case "3":
                    enter = false;
                    Console.Write("Name: ");
                    name = Console.ReadLine().ToUpper();

                    for (int i = 0; i < name.Length; i++)
                    {
                        char x = name[i];

                        if (char.IsLetter(x) == true && i == name.Length - 1)
                        {

                            enter = true;
                        }

                    }

                    if (enter)
                    {
                        Console.Write("Age: ");
                        string ag = Console.ReadLine();
                        if (int.TryParse(ag, out int age) && age > 18 && age < 99)
                        {
                            Console.Write("Gender: ");
                            string gender = Console.ReadLine().ToUpper();

                            if (gender == "FEMALE" || gender == "MALE")
                            {
                                List<Business> thing = Business.GetBapp();
                                thing.Add(new Business($"{name}", age, $"{gender}", "PENDING"));
                                Console.WriteLine("NEW APPLICANT HAS BEEN ADDED");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("Invalid Gender");
                                Console.ReadKey();
                            }

                        }
                        else
                        {
                            Console.WriteLine("Invalid Age: Must be between 18-99 to apply");
                            Console.ReadKey();
                        }

                    }
                    break;
                case "4":
                    Entry back = new Entry();
                    back.Enter();
                break;
            }
           
        }
        public string AppliDetails(string choice,out string choice1)
        {
            bool loop = true;
            choice1 = " ";
            
            Console.Clear();
          
            while (loop)
            {
                choice = AppliChoice(choice, out choice1);
                switch (choice)
                {

                    case "1":

                        
                        foreach (var x in Residency.GetRapp())
                        {


                            if (choice1 == x.GetName())
                            {


                                Console.WriteLine($"\t||==BARANGAY PHARLOOM: {x.GetName()}'S INFORMATION==||\n");
                                Console.WriteLine($"NAME: {x.GetName()}");
                                Console.WriteLine($"AGE: {x.GetAge()}");
                                Console.WriteLine($"GENDER: {x.GetGender()}");
                                Console.WriteLine($"STATUS: {x.GetStat()}");
                                loop = false; 

                            }

                        }
                        break;
                    case "2":
                        foreach (var x in Driver.GetDapp())
                        {
                            if (choice1 == x.GetName())
                            {
                                Console.WriteLine($"\t||==BARANGAY PHARLOOM: {x.GetName()}'S INFORMATION==||\n");
                                Console.WriteLine($"NAME: {x.GetName()}");
                                Console.WriteLine($"AGE: {x.GetAge()}");
                                Console.WriteLine($"GENDER: {x.GetGender()}");
                                Console.WriteLine($"STATUS: {x.GetStat()}");
                                loop = false;
                            }
                           
                        }
                        break;
                    case "3":
                        foreach (var x in Business.GetBapp())
                        {
                            if (choice1 == x.GetName())
                            {
                                Console.WriteLine($"\t||==BARANGAY PHARLOOM: {x.GetName()}'S INFORMATION==||\n");
                                Console.WriteLine($"NAME: {x.GetName()}");
                                Console.WriteLine($"AGE: {x.GetAge()}");
                                Console.WriteLine($"GENDER: {x.GetGender()}");
                                Console.WriteLine($"STATUS: {x.GetStat()}");
                                loop = false;
                            }
                           
                        }
                        break;
                }
                
            }
            return choice;
        }
        public void ApplicationStat(string choice)
        {

            string choice1 = " ";
            choice = AppliDetails(choice, out choice1);
            string change = " ";
            bool loop= true;
            while (loop)
            {
                
                switch (choice)
                {

                    case "1":

                        foreach (var x in Residency.GetRapp())
                        {
                            if (choice1 == x.GetName())
                            {

                                Console.Write($"\nA- Approve | R- Reject ('0' to Exit): ");
                                string choiceStat = Console.ReadLine().ToUpper();
                                if (choiceStat == "0")
                                {
                                    loop = false;
                                }
                                else if (choiceStat == "A" && x.GetStat() == "PENDING")
                                {
                                    change = "APPROVED";
                                    x.SetStat(change);
                                    Console.WriteLine($"\n{x.GetName()}'S APPLICATION IS {x.GetStat()}");
                                    Console.ReadKey();
                                    loop = false;
                                }
                                else if (choiceStat == "R" && x.GetStat() == "PENDING")
                                {
                                    change = "REJECTED";
                                    x.SetStat(change);
                                    Console.WriteLine($"\n{x.GetName()}'S APPLICATION IS {x.GetStat()}");
                                    Console.ReadKey();
                                    loop = false;
                                }
                                else if (x.GetStat() != "PENDING")
                                {
                                    Console.WriteLine("You have already reviewed this application");
                                    Console.ReadKey();
                                }
                                else
                                {
                                    Console.WriteLine("Input Invalid");
                                }



                            }

                        }
                        break;
                    case "2":
                        foreach (var x in Driver.GetDapp())
                        {
                            if (choice1 == x.GetName())
                            {
                                Console.Write($"\nA- Approve | R- Reject ('0' to Exit): ");
                                string choiceStat = Console.ReadLine().ToUpper();
                                
                                if (choiceStat == "0")
                                {
                                    loop = false;
                                }
                                else if (choiceStat == "A" && x.GetStat() == "PENDING")
                                {
                                    change = "APPROVED";
                                    x.SetStat(change);
                                    Console.WriteLine($"\n{x.GetName()}'S APPLICATION IS {x.GetStat()}");
                                    Console.ReadKey();
                                    loop = false;
                                }
                                else if (choiceStat == "R" && x.GetStat() == "PENDING")
                                {
                                    change = "REJECTED";
                                    x.SetStat(change);
                                    Console.WriteLine($"\n{x.GetName()}'S APPLICATION IS {x.GetStat()}");
                                    Console.ReadKey();
                                    loop = false;
                                }
                                else if (x.GetStat()!="PENDING")
                                {
                                    Console.WriteLine("You have already reviewed this application");
                                    Console.ReadKey();
                                }
                                else
                                {
                                    Console.WriteLine("Input Invalid");
                                }
                            }

                        }
                        break;
                    case "3":
                        foreach (var x in Business.GetBapp())
                        {
                            if (choice1 == x.GetName())
                            {
                                Console.Write($"\nA- Approve | R- Reject ('0' to Exit): ");
                                string choiceStat = Console.ReadLine().ToUpper();
                                if (choiceStat == "0")
                                {
                                    loop = false;
                                }
                                else if (choiceStat == "A" && x.GetStat() == "PENDING")
                                {
                                    change = "APPROVED";
                                    x.SetStat(change);
                                    Console.WriteLine($"\n{x.GetName()}'S APPLICATION IS {x.GetStat()}");
                                    Console.ReadKey();
                                    loop = false;
                                }
                                else if (choiceStat == "R" && x.GetStat() == "PENDING")
                                {
                                    change = "REJECTED";
                                    x.SetStat(change);
                                    Console.WriteLine($"\n{x.GetName()}'S APPLICATION IS {x.GetStat()}");
                                    Console.ReadKey();
                                    loop = false;
                                }
                                else if (x.GetStat() != "PENDING")
                                {
                                    Console.WriteLine("You have already reviewed this application");
                                    Console.ReadKey();
                                }
                                else
                                {
                                    Console.WriteLine("Input Invalid");
                                }

                            }


                        }
                        break;

                }
            }
            
            Entry start= new Entry();
            start.Enter();
        }
    }
}
