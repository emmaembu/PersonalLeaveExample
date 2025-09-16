using AutoMapper;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using PersonalLeave.DataAccess;
using PersonalLeave.DataAccess.Models;
using DTO =  PersonalLeave.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService
{
    public class EmployeesService : IEmployeeService
    {
        private readonly IPersonalLeaveDataAccess _dataAccess;
        private readonly IMapper _mapper;

        public EmployeesService(IPersonalLeaveDataAccess dataAccess, IMapper mapper)
        {
            _dataAccess = dataAccess;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PersonalLeave.Models.Employee>> GetEmployeesAsync(string? search, string? sortBy, bool sortAsc, int page, int pageSize)
        {
            var employees = await _dataAccess.GetEmployeesAsync(search, sortBy, sortAsc, page, pageSize);

            return _mapper.Map<IEnumerable<PersonalLeave.Models.Employee>>(employees);
        }

        public async Task<int> CreateEmployeeAsync(PersonalLeave.Models.EmployeeRequest request)
        {
            var employeeId = await _dataAccess.AddEmployeeAsync(request.Name, request.Surname, request.Department, request.Position, request.HireTime);

            return employeeId;
        }

        public async Task<bool> UpdateEmployeeAsync(int id, PersonalLeave.Models.EmployeeRequest request)
        {
            try
            {
                await _dataAccess.UpdateEmployeeAsync(id, request.Name, request.Surname, request.Department, request.Position, request.HireTime);
            }
            catch
            {
                return false;
            }

            return true;
        }

        public async Task<PersonalLeave.Models.Employee> GetByIdAsync(int id)
        {
            var employee = await _dataAccess.GetByIdAsync(id);

            return _mapper.Map<PersonalLeave.Models.Employee>(employee);
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            return await _dataAccess.DeleteEmployeeAsync(id);
 
        }
    }
}
