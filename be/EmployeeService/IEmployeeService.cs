using Azure.Core;
using PersonalLeave.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService
{
    public interface IEmployeeService
    {
        Task<IEnumerable<PersonalLeave.Models.Employee>> GetEmployeesAsync(string? search, string? sortBy, bool sortAsc, int page, int pageSize);

        Task<int> CreateEmployeeAsync(EmployeeRequest request);

        Task<bool> UpdateEmployeeAsync(int id, EmployeeRequest request);

        Task<Employee> GetByIdAsync(int id);

        Task<bool> DeleteEmployeeAsync(int id);
    }
}
