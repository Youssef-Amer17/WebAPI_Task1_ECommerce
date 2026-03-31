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
    public class CategoriesController : ControllerBase
    {
        private readonly ECommerceDbContext _dbContext;

        public CategoriesController(ECommerceDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _dbContext.Categories.ToListAsync();
            return Ok(categories);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
                return NotFound();
            return Ok(category);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequest categoryRequest)
        {
            if (categoryRequest is not null)
            {
                if (string.IsNullOrEmpty(categoryRequest.Name))
                    return BadRequest("Category name is required.");

                var category = new Category
                {
                    Name = categoryRequest.Name
                };
                await _dbContext.Categories.AddAsync(category);
                await _dbContext.SaveChangesAsync();
                return Created();
            }
            return BadRequest("Invalid category data.");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryRequest categoryRequest)
        {
            var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == categoryRequest.Id);
            if (category == null)
                return NotFound();
            category.Name = categoryRequest.Name;
            _dbContext.Categories.Update(category);
            await _dbContext.SaveChangesAsync();
            return Ok(category);

        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
                return NotFound();
            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync();
            return Ok(category);
        }
    }
}
