using System;
using System.Collections.Generic;
using System.Linq;
using WebApplication6.Modals;


namespace WebApplication6.Services
{
    public class EmployeeService
    {
        private readonly List<Employee> _employees = new List<Employee>
        {
            new Employee { Id =1 , Name= "Fasil", Department ="Hr"},
            new Employee { Id =2 , Name= "Aflah", Department ="IT"},
            new Employee { Id =3 , Name= "Rashi", Department ="Finance"}


        };

        public List<Employee> GetAll() => _employees;
        public Employee? GetById(int id) => _employees.FirstOrDefault(e => e.Id == id);
        public void Add(Employee emp)
        {
            emp.Id= _employees.Max(e => e.Id)+1;
        }

        public void Update(Employee emp)
        {
            var existing = GetById(emp.Id);
            if(existing !=null)
            {
                existing.Name= emp.Name;
                existing.Department= emp.Department;

            }
        }
        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing != null) _employees.Remove(existing);
        }


    }
}
