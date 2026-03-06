using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Novitsky.Data;
using Novitsky.Models;

namespace Novitsky.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers()
        {
            try
            {
                var customers = await _context.Customers
                    .OrderBy(c => c.Id)
                    .ToListAsync();
                return Ok(customers);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Ошибка при получении данных", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetCustomer(long id)
        {
            try
            {
                var customer = await _context.Customers.FindAsync(id);

                if (customer == null)
                {
                    return NotFound(new { message = "Клиент не найден" });
                }

                return Ok(customer);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Ошибка при получении данных", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> CreateCustomer([FromBody] Customer customer)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(customer.Name))
                {
                    return BadRequest(new { message = "Имя обязательно для заполнения" });
                }

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Ошибка при создании клиента", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(long id, [FromBody] Customer customer)
        {
            try
            {
                if (id != customer.Id)
                {
                    return BadRequest(new { message = "ID в запросе не совпадает с ID клиента" });
                }

                var existingCustomer = await _context.Customers.FindAsync(id);
                if (existingCustomer == null)
                {
                    return NotFound(new { message = "Клиент не найден" });
                }

                existingCustomer.Name = customer.Name;
                existingCustomer.Email = customer.Email;
                existingCustomer.Address = customer.Address;

                _context.Entry(existingCustomer).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await CustomerExists(id))
                {
                    return NotFound(new { message = "Клиент не найден" });
                }
                throw;
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Ошибка при обновлении клиента", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(long id)
        {
            try
            {
                var customer = await _context.Customers.FindAsync(id);
                if (customer == null)
                {
                    return NotFound(new { message = "Клиент не найден" });
                }

                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Ошибка при удалении клиента", error = ex.Message });
            }
        }

        private async Task<bool> CustomerExists(long id)
        {
            return await _context.Customers.AnyAsync(e => e.Id == id);
        }
    }
}