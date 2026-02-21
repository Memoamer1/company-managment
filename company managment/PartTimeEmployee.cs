namespace CompanyManagement.Models
{
    public class PartTimeEmployee : Employee
    {
        public double HourRate { get; set; }
        public double Hours { get; set; }

        public PartTimeEmployee(string name, double hourRate, double hours)
            : base(name, 0)
        {
            HourRate = hourRate;
            Hours = hours;
        }

        public override double CalculateSalary()
        {
            return HourRate * Hours;
        }
    }
}