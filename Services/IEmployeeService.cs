using Employee_Management_API.Models;



namespace Employee_Management_API.Services
{
    public interface IEmployeeService
    {
        Task<Employee> CreateEmployee(Employee employee);
        Task<List<Employee>> GetEmployeesList();
        Task<Employee?> GetEmployee(int id);
        Task<bool> UpdateEmployee(Employee employee);
        Task<bool> DeleteEmployee(int id);

    }
}
