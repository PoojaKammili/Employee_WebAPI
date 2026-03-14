using Employee_Management_API.Models;
using Employee_Management_API.Repositories;

namespace Employee_Management_API.Services
{
    public class EmployeeService: IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }
        public async Task<Employee> CreateEmployee(Employee employee)
        {
            return await _repo.AddEmployee(employee);
        }
        public async Task<List<Employee>> GetEmployeesList()
        {
            return await _repo.GetEmployees();
        }
        public async Task<Employee?> GetEmployee(int id)
        {
            return await _repo.GetEmployeeByID(id);
        }
        public async Task<bool> UpdateEmployee(Employee employee)
        {
            var existing = await _repo.GetEmployeeByID(employee.Id);

            if (existing == null)
                return false;

            await _repo.UpdateByID(employee);
            return true;
        }
        public async Task<bool> DeleteEmployee(int id)
        {
            var existing = await _repo.GetEmployeeByID(id);

            if (existing == null)
                return false;
            await _repo.DeleteEmployeeByID(id);
            return true;
        }
    }
}
