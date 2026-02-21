using CompanyManagement.Interfaces;
using CompanyManagement.Models;

namespace CompanyManagement.Models
{
    public class Manager : Employee, IReportable
    {
        public double Bonus { get; set; }

        public Manager(string name, double salary, double overtime, double bonus)
            : base(name, salary, overtime)
        {
            Bonus = bonus;
        }

        public override double CalculateSalary()
        {
            return Salary + Overtime + Bonus;
        }

        public Report CreateReport(string content)
        {
            return new Report(Name, content);
        }
    }
}