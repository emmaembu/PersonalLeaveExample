using Azure.Core;
using PersonalLeave.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalLeave.DataAccess
{
    public interface IPersonalLeaveDataAccess
    {
        Task SeedInitialUsers();
        Task<User?> GetUserAsync(string username);
        Task<IEnumerable<Employee>> GetEmployeesAsync(string? search, string? sortBy, bool sortAsc, int page, int pageSize);
        Task<int> AddEmployeeAsync(string name, string surname, string department, string position, DateTime hireTime);
        Task<bool> UpdateEmployeeAsync(int id, string name, string surname, string department, string position, DateTime hireTime);

        Task<Employee> GetByIdAsync(int id);

        Task<bool> DeleteEmployeeAsync(int id);
    }
}
