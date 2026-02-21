using CompanyManagement.Interfaces;

namespace CompanyManagement.Models
{
    public abstract class Employee : IPrintable
    {
        public string Name { get; set; }
        public double Salary { get; set; }
        public double Overtime { get; set; }

        protected Employee(string name, double salary, double overtime = 0)
        {
            Name = name;
            Salary = salary;
            Overtime = overtime;
        }

        public abstract double CalculateSalary();

        public virtual string GetDetails()
        {
            return $"Name: {Name}\nSalary: {CalculateSalary()}";
        }
    }
}