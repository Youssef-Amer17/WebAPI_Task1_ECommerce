using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI_Task1_ECommerce.Data;
using WebAPI_Task1_ECommerce.Dtos;
using WebAPI_Task1_ECommerce.Entites;

namespace WebAPI_Task1_ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ECommerceDbContext _dbContext;

        public CustomersController(ECommerceDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var customer = await _dbContext.Customers.ToListAsync();
            return Ok(customer);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if (customer == null)
                return NotFound();
            return Ok(customer);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CreateCustomerRequest customerRequest)
        {
            if (customerRequest is not null)
            {
                if (string.IsNullOrEmpty(customerRequest.Name))
                    return BadRequest("Customer name is required.");
                if (string.IsNullOrEmpty(customerRequest.Email))
                    return BadRequest("Email is required.");

                var customer = new Customer
                {
                    Name = customerRequest.Name,
                    Email = customerRequest.Email
                };
                await _dbContext.Customers.AddAsync(customer);
                await _dbContext.SaveChangesAsync();
                return Created();
            }
            return BadRequest("Invalid Customer data.");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateCustomer(UpdateCustomerRequest CustomerRequest)
        {
            var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == CustomerRequest.Id);
            if (customer == null)
                return NotFound();
            customer.Name = CustomerRequest.Name;
            customer.Email = CustomerRequest.Email;
            _dbContext.Customers.Update(customer);
            await _dbContext.SaveChangesAsync();
            return Ok(customer);

        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if (customer == null)
                return NotFound();
            _dbContext.Customers.Remove(customer);
            await _dbContext.SaveChangesAsync();
            return Ok(customer);
        }
    }
}
