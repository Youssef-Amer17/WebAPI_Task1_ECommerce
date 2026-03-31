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
    public class OrdersController : ControllerBase
    {
        private readonly ECommerceDbContext _dbContext;

        public OrdersController(ECommerceDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var order = await _dbContext.Orders.ToListAsync();
            return Ok(order);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
                return NotFound();
            return Ok(order);
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrders(CreateOrderRequest OrderRequest)
        {
            if (OrderRequest is not null)
            {
                if (OrderRequest.CustomerId <= 0)
                    return BadRequest("CustomerId is required.");
                if (OrderRequest.OrderDate == default)
                    return BadRequest("OrderDate is required.");

                var order = new Order
                {
                    OrderDate = OrderRequest.OrderDate,
                    CustomerId = OrderRequest.CustomerId
                };
                await _dbContext.Orders.AddAsync(order);
                await _dbContext.SaveChangesAsync();
                return Created();
            }
            return BadRequest("Invalid Order data.");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateOrders(UpdateOrderRequest OrderRequest)
        {
            var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == OrderRequest.Id);
            if (order == null)
                return NotFound();
            order.OrderDate = OrderRequest.OrderDate;
            order.CustomerId = OrderRequest.CustomerId;
            _dbContext.Orders.Update(order);
            await _dbContext.SaveChangesAsync();
            return Ok(order);

        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
                return NotFound();
            _dbContext.Orders.Remove(order);
            await _dbContext.SaveChangesAsync();
            return Ok(order);
        }
    }
}
