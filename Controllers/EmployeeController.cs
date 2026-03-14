using AutoMapper;
using Employee_Management_API.DTOs;
using Employee_Management_API.Models;
using Employee_Management_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Employee_Management_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly IMapper _mapper;
        private readonly ILogger<EmployeeController> _logger;
        public EmployeeController(IEmployeeService service,IMapper mapper,ILogger<EmployeeController> logger)
        {
            _service = service;
            _mapper = mapper;
            _logger = logger;
        }

        //AddEmployee
      
        [ApiVersion("1.0")]
        [HttpPost("create")]
        
        public async Task<IActionResult> CreateEmployee(CreateEmployeeDTO employee)
        {
            if (ModelState.IsValid)
            {
                var e = _mapper.Map<Employee>(employee);
                var emp = await _service.CreateEmployee(e);
                var empdto = _mapper.Map<EmployeeDTO>(emp);
                return CreatedAtAction(nameof(GetEmployee), new { Id = empdto.Id }, empdto);
            }
            _logger.LogWarning("Invalid employee model: {@employee}", employee);
            return BadRequest(ModelState);
        }

        //ReadAllEmployees
       
        [ApiVersion("1.0")]
        [HttpGet("readall")]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _service.GetEmployeesList();
           
            if (!employees.Any())
            {
                _logger.LogWarning("Employees not found");
                return NotFound("Employees not found");
            }
            _logger.LogInformation("Employees retrieved successfully");
            return Ok(_mapper.Map<List<EmployeeDTO>>(employees));
        }

        //ReadEmployeeByID
    
        [ApiVersion("1.0")]
        [HttpGet("read/{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            _logger.LogInformation("Fetching employee with ID {id}", id);
            var employee = await _service.GetEmployee(id);
            if (employee == null)
            {
                _logger.LogWarning("Employee not found with ID {id}", id);
                return NotFound($"no employee found with id : {id}");
            }
            _logger.LogInformation("Employee retrieved successfully with ID {id}", id);
            return Ok(_mapper.Map<EmployeeDTO>(employee));
        }

        //UpdateEmployeeByID
        
        [ApiVersion("1.0")]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateEmployee([FromQuery]int id, UpdateEmployeeDTO employee)
        {
            _logger.LogInformation("Fetching employee with ID {id}", id);
            var existing = await _service.GetEmployee(id);
            if(existing == null)
            {
                _logger.LogWarning("Employee not found with ID {id}", id);
                return NotFound($"no employee found with id : {id}");
            }
         
            _mapper.Map(employee, existing);

            _logger.LogInformation("Updating employee with ID {id}", id);

            await _service.UpdateEmployee(existing);

            return NoContent();
        }
        //DeleteEmployeeByID
        [Authorize(Roles = "Admin")]
        [ApiVersion("1.0")]
        [HttpDelete("delete/{id}")]
        
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            _logger.LogInformation("Fetching employee with ID {id}", id);
            var employee = await _service.GetEmployee(id);
            if(employee == null)
            {
                _logger.LogWarning("Employee not found with ID {id}", id);
                return NotFound($"no employee found with id : {id}");
            }
            _logger.LogInformation("Deleting employee with ID {id}", id);
            await _service.DeleteEmployee(employee.Id);
            return NoContent();
        }
    }
}
