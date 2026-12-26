using ECommerceApp.DTOs;
using ECommerceApp.DTOs.CustomerDTOs;
using ECommerceApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ECommerceApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomersController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        // Register a new customer - Public endpoint
        [AllowAnonymous]
        [HttpPost("RegisterCustomer")]
        public async Task<ActionResult<ApiResponse<CustomerResponseDTO>>>
            RegisterCustomer([FromBody] CustomerRegistrationDTO customerDto)
        {
            var response = await _customerService.RegisterCustomerAsync(customerDto);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Login - Public endpoint
        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<ActionResult<ApiResponse<LoginResponseDTO>>>
            Login([FromBody] LoginDTO loginDto)
        {
            var response = await _customerService.LoginAsync(loginDto);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Get customer details - Admin or account owner
        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("GetCustomerById/{id}")]
        public async Task<ActionResult<ApiResponse<CustomerResponseDTO>>>
            GetCustomerById(int id)
        {
            var currentCustomerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin && currentCustomerId != id)
                return Forbid();

            var response = await _customerService.GetCustomerByIdAsync(id);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Update customer details - Authenticated customer
        [Authorize(Roles = "Customer")]
        [HttpPut("UpdateCustomer")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>>
            UpdateCustomer([FromBody] CustomerUpdateDTO customerDto)
        {
            var response = await _customerService.UpdateCustomerAsync(customerDto);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Delete customer - Admin only
        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteCustomer/{id}")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>>
            DeleteCustomer(int id)
        {
            var response = await _customerService.DeleteCustomerAsync(id);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }

        // Change password - Authenticated customer
        [Authorize(Roles = "Customer")]
        [HttpPost("ChangePassword")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>>
            ChangePassword([FromBody] ChangePasswordDTO changePasswordDto)
        {
            var response = await _customerService.ChangePasswordAsync(changePasswordDto);

            if (response.StatusCode != 200)
                return StatusCode((int)response.StatusCode, response);

            return Ok(response);
        }
    }
}