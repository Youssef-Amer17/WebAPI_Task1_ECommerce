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
    public class ProductsController : ControllerBase
    {
        private readonly ECommerceDbContext _dbContext;

        public ProductsController(ECommerceDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _dbContext.Products.ToListAsync();
            return Ok(products);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductRequest productRequest)
        {
            if (productRequest is not null)
            {
                if (string.IsNullOrEmpty(productRequest.Name))
                    return BadRequest("Product name is required.");
                if (productRequest.Price <= 0)
                    return BadRequest("Price must be greater than zero.");

                var product = new Product
                {
                    Name = productRequest.Name,
                    Price = productRequest.Price,
                    CategoryId = productRequest.CategoryId
                };
                await _dbContext.Products.AddAsync(product);
                await _dbContext.SaveChangesAsync();
                return Created();
            }
            return BadRequest("Invalid Product data.");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateProduct(UpdateProductRequest productRequest)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == productRequest.Id);
            if (product == null)
                return NotFound();
            product.Name = productRequest.Name;
            product.Price = productRequest.Price;
            product.CategoryId = productRequest.CategoryId;
            _dbContext.Products.Update(product);
            await _dbContext.SaveChangesAsync();
            return Ok(product);

        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return NotFound();
            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();
            return Ok(product);
        }
    }
}
