using CompanyManagement.Interfaces;
using CompanyManagement.Models;

namespace CompanyManagement.Interfaces
{
    public interface IReportable
    {
        Report CreateReport(string content);
    }
}