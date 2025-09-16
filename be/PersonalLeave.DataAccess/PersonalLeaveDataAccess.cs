using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PersonalLeave.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalLeave.DataAccess
{
    public class PersonalLeaveDataAccess :IPersonalLeaveDataAccess
    {
        public readonly PersonalLeaveContext _dbContext;
        
        public PersonalLeaveDataAccess(PersonalLeaveContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> GetUserAsync(string username )
        {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task SeedInitialUsers()
        {
            if (!_dbContext.Users.Any())
            {
                var passwordHasher = new PasswordHasher<User>();
                var users = new List<User>
                {
                    new User
                    {
                        Username = "admin",
                        IsAdmin = 1
                    },
                    new User
                    {
                        Username = "user",
                        IsAdmin = 0
                    }
                };

                foreach (var user in users)
                {
                    user.Password = passwordHasher.HashPassword(user, "admin123.");
                }

                _dbContext.Users.AddRange(users);

                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Employee>> GetEmployeesAsync(string? search, string? sortBy, bool sortAsc, int page, int pageSize)
        {
            var query =  _dbContext.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Name.Contains(search) || e.Surname.Contains(search));
            }

            query = !string.IsNullOrEmpty(sortBy) ?
            sortBy?.ToLower() switch
            {
                "surname" => sortAsc ? query.OrderBy(e => e.Surname) : query.OrderByDescending(e => e.Surname),
                _ => sortAsc ? query.OrderBy(e => e.Name) : query.OrderByDescending(e => e.Name)
            } : query;

            if (page < 1) page = 1;

            if (pageSize < 1) pageSize = 10;

            var result = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return result;
        }

        public async Task<int> AddEmployeeAsync(string name, string surname, string department, string position, DateTime hireTime)
        {
            var employee = new Employee
            {
                Name = name,
                Surname = surname,
                Department = department,
                Position = position,
                HireTime = hireTime
            };

            _dbContext.Employees.AddRange(employee);

            await _dbContext.SaveChangesAsync();
            return employee.Id;

        }

        public async Task<bool> UpdateEmployeeAsync(int id, string name, string surname, string department, string position, DateTime hireTime)
        {
            var employee = await _dbContext.Employees.FirstOrDefaultAsync(r => r.Id == id);

            if (employee == null) return false;

            employee.Name = name;
            employee.Surname = surname; 
            employee.Department = department; 
            employee.Position = position;
            employee.HireTime = hireTime;

            await _dbContext.SaveChangesAsync();

            return true;

            
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            var emp = await _dbContext.Employees.FirstOrDefaultAsync(r => r.Id == id);

            return emp!;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _dbContext.Employees.FindAsync(id);

            if (employee == null) return false;

            _dbContext.Employees.Remove(employee);
            await _dbContext.SaveChangesAsync();

            return true;

        }
    }
}
