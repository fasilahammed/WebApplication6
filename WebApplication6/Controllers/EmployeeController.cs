using Microsoft.AspNetCore.Mvc;
using WebApplication6.Services;
using WebApplication6.Modals;

namespace WebApplication6.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _service;
        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }
        [HttpGet]
        public ActionResult<List<Employee>> GetAll()
        {
            return _service.GetAll();
        }
        [HttpGet("{id}")]
        public ActionResult<Employee> GetById(int id)
        {
            var emp = _service.GetById(id);
            if (emp == null) return NotFound();
            return emp;
        }
        [HttpPost]
        public ActionResult Add(Employee emp)
        {
            _service.Add(emp);
            return CreatedAtAction(nameof(GetById), new { id = emp.Id }, emp);
        }
        [HttpPut("{id}")]
        public ActionResult Update(int id, Employee emp)
        {
            if (id != emp.Id) return BadRequest();
            var existing = _service.GetById(id);
            if (existing == null) return NotFound();
            _service.Update(emp);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var existing = _service.GetById(id);
            if (existing == null) return NotFound();
            _service.Delete(id);
            return NoContent();
        }


    }
}

