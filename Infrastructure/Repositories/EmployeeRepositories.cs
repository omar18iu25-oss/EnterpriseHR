using Core.Entities;
using Core.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class EmployeeRepositories : IEmployeeRepositories
    {
        private readonly AppDbContext _context;
        public EmployeeRepositories(AppDbContext context)
        {
           _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployees()
        {
            return await _context.Employees.Include(e => e.Department).ToListAsync();
        }

        public async Task<Employee> GetEmployeeById(int Id)
        {
            return await _context.Employees.Include(e => e.Department).FirstOrDefaultAsync(e=>e.Id==Id);
        }

        public async Task<IEnumerable<Employee>> GetEmployeeByDepartmentName(string Name)
        {
            return await _context.Employees.Include(e => e.Department).Where(e=>e.Department.Name==Name).ToListAsync();
        }

        public async Task<Employee> CreateEmployee(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<bool> UpdateEmployee(Employee employee)
        {
            var employeeExisted = await _context.Employees.FirstOrDefaultAsync(e => e.Id == employee.Id);
            if (employeeExisted == null)
                return false;

            employeeExisted.Name = employee.Name;
            employeeExisted.Salary=employee.Salary;
            employeeExisted.DepartmentId= employee.DepartmentId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteEmployee(int Id)
        {
            var employeeExisted = await _context.Employees.FirstOrDefaultAsync(e => e.Id ==Id);
            if (employeeExisted == null)
                return false;
            _context.Employees.Remove(employeeExisted);
            await _context.SaveChangesAsync();

            return true;
        } 
    }
}
