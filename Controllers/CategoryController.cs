using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Controllers
{
    [Authorize(Roles = "admin")]
    [Route("api/category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] List<string> names)
        {
            ResultResponse<object> response = await _categoryService.CreateCategory(names);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }



        [HttpGet]
        public async Task<IActionResult> GetAllCategory([FromQuery] int limit = 10, [FromQuery] int page = 1, [FromQuery] string search = "")
        {
            ResultResponse<List<CategoryResponse>> response = await _categoryService.GetAllCategory(limit, page, search);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(string id)
        {
            ResultResponse<CategoryResponse> response = await _categoryService.GetCategoryDetail(id);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(string id, [FromBody] string name)
        {
            ResultResponse<object> response = await _categoryService.UpdateCategory(id, name);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(string id)
        {
            ResultResponse<object> response = await _categoryService.DeleteCategory(id);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);

        }
    }
}
