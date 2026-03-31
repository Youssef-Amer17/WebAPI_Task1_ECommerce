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
    public class OrderDetailsController : ControllerBase
    {
        private readonly ECommerceDbContext _dbContext;

        public OrderDetailsController(ECommerceDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetOrdersDetails()
        {
            var orderDetails = await _dbContext.OrderDetails.ToListAsync();
            return Ok(orderDetails);
        }
        [HttpGet("{orderId:int}/{productId:int}")]
        public async Task<IActionResult> GetByIds(int orderId, int productId)
        {
            var orderDetail = await _dbContext.OrderDetails
                .FirstOrDefaultAsync(od => od.OrderId == orderId && od.ProductId == productId);

            if (orderDetail == null)
                return NotFound();

            return Ok(orderDetail);
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrderDetail(CreateOrderDetailRequest orderDetailrequest)
        {
            if (orderDetailrequest is not null)
            {
                if (orderDetailrequest.OrderId <= 0)
                    return BadRequest("OrderId is required.");

                if (orderDetailrequest.ProductId <= 0)
                    return BadRequest("ProductId is required.");

                if (orderDetailrequest.Quantity <= 0)
                    return BadRequest("Quantity must be greater than 0.");

                var orderDetail = new OrderDetail
                {
                    OrderId = orderDetailrequest.OrderId,
                    ProductId = orderDetailrequest.ProductId,
                    Quantity = orderDetailrequest.Quantity
                };

                await _dbContext.OrderDetails.AddAsync(orderDetail);
                await _dbContext.SaveChangesAsync();

                return Created();
            }

            return BadRequest("Invalid data.");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateOrderDetail(UpdateOrderDetailRequest request)
        {
            var orderDetail = await _dbContext.OrderDetails
                .FirstOrDefaultAsync(od => od.OrderId == request.OrderId
                                        && od.ProductId == request.ProductId);

            if (orderDetail == null)
                return NotFound();

            orderDetail.Quantity = request.Quantity;

            _dbContext.OrderDetails.Update(orderDetail);
            await _dbContext.SaveChangesAsync();

            return Ok(orderDetail);
        }
        [HttpDelete("{orderId:int}/{productId:int}")]
        public async Task<IActionResult> DeleteOrderDetail(int orderId, int productId)
        {
            var orderDetail = await _dbContext.OrderDetails
                .FirstOrDefaultAsync(od => od.OrderId == orderId
                                        && od.ProductId == productId);

            if (orderDetail == null)
                return NotFound();

            _dbContext.OrderDetails.Remove(orderDetail);
            await _dbContext.SaveChangesAsync();

            return Ok(orderDetail);
        }
    }
}
