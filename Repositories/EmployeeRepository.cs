using Employee_Management_API.Models;
using Employee_Management_API.Repositories;
using Employee_Management_API.Data;
using Microsoft.EntityFrameworkCore;


namespace Employee_Management_API.Repositories
{
    public class EmployeeRepository:IEmployeeRepository
    {
        private readonly EmployeeDBContext _context;
        public EmployeeRepository(EmployeeDBContext context)
        {
            _context = context;
        }
        public async Task<Employee> AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }
        public async Task<List<Employee>> GetEmployees()
        {
            return await _context.Employees.ToListAsync();
        }
        public async Task<Employee?> GetEmployeeByID(int id)
        {
            return await _context.Employees.FindAsync(id);
            
        }
        public async Task UpdateByID(Employee employee)
        {
             _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteEmployeeByID(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }
    }
}
