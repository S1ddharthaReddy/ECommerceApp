using ECommerceApp.DTOs;
using ECommerceApp.DTOs.ProductDTOs;
using ECommerceApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Customer")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        // Creates a new product - Admin only.
        [Authorize(Roles = "Admin")]
        [HttpPost("CreateProduct")]
        public async Task<ActionResult<ApiResponse<ProductResponseDTO>>>
            CreateProduct([FromBody] ProductCreateDTO productDto)
        {
            var response = await _productService.CreateProductAsync(productDto);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Retrieves a product by ID - Admin and Customer.
        [HttpGet("GetProductById/{id}")]
        public async Task<ActionResult<ApiResponse<ProductResponseDTO>>>
            GetProductById(int id)
        {
            var response = await _productService.GetProductByIdAsync(id);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Updates an existing product - Admin only.
        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateProduct")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>>
            UpdateProduct([FromBody] ProductUpdateDTO productDto)
        {
            var response = await _productService.UpdateProductAsync(productDto);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Deletes a product - Admin only.
        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteProduct/{id}")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>>
            DeleteProduct(int id)
        {
            var response = await _productService.DeleteProductAsync(id);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Retrieves all products - Admin and Customer.
        [HttpGet("GetAllProducts")]
        public async Task<ActionResult<ApiResponse<List<ProductResponseDTO>>>>
            GetAllProducts()
        {
            var response = await _productService.GetAllProductsAsync();

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Retrieves products by category - Admin and Customer.
        [HttpGet("GetAllProductsByCategory/{categoryId}")]
        public async Task<ActionResult<ApiResponse<List<ProductResponseDTO>>>>
            GetAllProductsByCategory(int categoryId)
        {
            var response = await _productService
                .GetAllProductsByCategoryAsync(categoryId);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Updates product status - Admin only.
        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateProductStatus")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>>
            UpdateProductStatus(
                [FromBody] ProductStatusUpdateDTO productStatusUpdateDTO)
        {
            var response = await _productService
                .UpdateProductStatusAsync(productStatusUpdateDTO);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }
    }
}
