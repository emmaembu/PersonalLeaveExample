using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeService;
using PersonalLeave.Models;

namespace PersonalLeaveApp.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees([FromQuery] string? search, string? sortBy, bool sortAsc, int page, int pageSize)
        {

            var results = await _employeeService.GetEmployeesAsync(search, sortBy, sortAsc, page, pageSize);
            var result = new
            {
                data = results,
                count = results.Count()
            };

            return Ok(result);
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _employeeService.CreateEmployeeAsync(request);

            return Ok(new { message = "Employee created!" });


        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _employeeService.UpdateEmployeeAsync(id, request);

            return Ok(new { message = "Employee updated!" });

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);

            if (employee == null) return NotFound();

            return Ok(employee);
        }

        [Authorize(Policy="AdminOnly")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var result = await _employeeService.DeleteEmployeeAsync(id);

                if (!result) return NotFound($"Employee with ID {id} not found"); return NoContent();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
