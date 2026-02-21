namespace CompanyManagement.Models
{
    public class FullTimeEmployee : Employee
    {
        public FullTimeEmployee(string name, double salary, double overtime)
            : base(name, salary, overtime)
        {
        }

        public override double CalculateSalary()
        {
            return Salary + Overtime;
        }
    }
}