using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Coresp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // GET
        [HttpGet]
        public IActionResult GetEmployees()
        {
            var data = _context.Employee
                .FromSqlRaw("EXEC sp_GetEmployees")
                .ToList();

            return Ok(data);
        }

        // POST
        [HttpPost]
        public IActionResult AddEmployee(Employee emp)
        {
             _context.Database.ExecuteSqlRaw(
                "EXEC sp_AddEmployee @Name, @Salary,@Email,@Phno,@Address",
                new SqlParameter("@Name", emp.Name),
                new SqlParameter("@Salary", emp.Salary),
                new SqlParameter("@Email",emp.Email),
                new SqlParameter("@Phno",emp.Phno),
                new SqlParameter("Address",emp.Address)
            );

            return Ok("Employee Added");
        }

        // PUT
        [HttpPut]
        public IActionResult UpdateEmployee(Employee emp)
        {
            _context.Database.ExecuteSqlRaw(
                "EXEC sp_UpdateEmployee @Empid, @Name, @Salary,@Email,@Phno,@Address",
                new SqlParameter("@Empid", emp.Empid),
                new SqlParameter("@Name", emp.Name),
                new SqlParameter("@Salary", emp.Salary),
                 new SqlParameter("@Email", emp.Email),
                new SqlParameter("@Phno", emp.Phno),
                new SqlParameter("Address", emp.Address)
            );

            return Ok("Employee Updated");
        }

        // DELETE
        [HttpDelete("{Empid}")]
        public IActionResult DeleteEmployee(int Empid)
        {
            _context.Database.ExecuteSqlRaw(
                "EXEC sp_DeleteEmployee @Empid",
                new SqlParameter("@Empid", Empid)
            );

            return Ok("Employee Deleted");
        }
    }

}

