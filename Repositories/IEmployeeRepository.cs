using Employee_Management_API.Models;

namespace Employee_Management_API.Repositories
{
    public interface IEmployeeRepository
    {
        Task<Employee> AddEmployee(Employee employee);
        Task<List<Employee>> GetEmployees();
        Task<Employee?> GetEmployeeByID(int id);
        Task UpdateByID(Employee employee);
        Task DeleteEmployeeByID(int id);
    }
}
