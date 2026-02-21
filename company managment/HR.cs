using CompanyManagement.Interfaces;
using CompanyManagement.Models;

namespace CompanyManagement.Models
{
    public class HR : Employee, IReportable
    {
        public HR(string name, double salary, double overtime)
            : base(name, salary, overtime)
        {
        }

        public override double CalculateSalary()
        {
            return Salary + Overtime;
        }

        public Report CreateReport(string content)
        {
            return new Report(Name, content);
        }
    }
}