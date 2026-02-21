using System;
using System.Collections.Generic;
using CompanyManagement.Interfaces;
using CompanyManagement.Models;

namespace CompanyManagement
{
    class Program
    {
        static void Print(IPrintable printable)
        {
            Console.WriteLine("------------");
            Console.WriteLine(printable.GetDetails());
            Console.WriteLine("------------");
        }

        static void Main(string[] args)
        {
            List<Report> reports = new List<Report>();

            var full = new FullTimeEmployee("Ali", 5000, 1000);
            var part = new PartTimeEmployee("Sara", 50, 80);
            var manager = new Manager("Ahmed", 8000, 1500, 2000);
            var hr = new HR("Mona", 6000, 1200);

            reports.Add(manager.CreateReport("Monthly Performance"));
            reports.Add(hr.CreateReport("Attendance Report"));

            Print(full);
            Print(part);
            Print(manager);
            Print(hr);

            foreach (var report in reports)
            {
                Print(report);
            }
        }
    }
}