using ECommerceApp.DTOs;
using ECommerceApp.DTOs.CategoryDTOs;
using ECommerceApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Customer")]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public CategoriesController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // Creates a new category - Admin only.
        [Authorize(Roles = "Admin")]
        [HttpPost("CreateCategory")]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>>
            CreateCategory([FromBody] CategoryCreateDTO categoryDto)
        {
            var response = await _categoryService.CreateCategoryAsync(categoryDto);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Retrieves a category by ID - Admin and Customer.
        [HttpGet("GetCategoryById/{id}")]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>>
            GetCategoryById(int id)
        {
            var response = await _categoryService.GetCategoryByIdAsync(id);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Updates an existing category - Admin only.
        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateCategory")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>>
            UpdateCategory([FromBody] CategoryUpdateDTO categoryDto)
        {
            var response = await _categoryService.UpdateCategoryAsync(categoryDto);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Deletes a category - Admin only.
        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteCategory/{id}")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>>
            DeleteCategory(int id)
        {
            var response = await _categoryService.DeleteCategoryAsync(id);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Retrieves all categories - Admin and Customer.
        [HttpGet("GetAllCategories")]
        public async Task<ActionResult<ApiResponse<List<CategoryResponseDTO>>>>
            GetAllCategories()
        {
            var response = await _categoryService.GetAllCategoriesAsync();

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }
    }
}