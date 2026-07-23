using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartDairy.Entities;
using SmartDairy.Interface;
using SmartDairy.Response;

namespace SmartDairy.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentController(IPaymentService service)
        {
            _service = service;
        }

        // GET: api/Payment
        [Authorize(Roles = "Admin,Operator")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var payments = await _service.GetAllAsync();

            return Ok(new ApiResponse<IEnumerable<Payment>>
            {
                Success = true,
                Message = "Payments fetched successfully.",
                Data = payments
            });
        }

        // GET: api/Payment/5
        [Authorize(Roles = "Admin,Operator")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var payment = await _service.GetByIdAsync(id);

            if (payment == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Payment not found."
                });
            }

            return Ok(new ApiResponse<Payment>
            {
                Success = true,
                Message = "Payment fetched successfully.",
                Data = payment
            });
        }

        // POST: api/Payment
        [Authorize(Roles = "Admin,Operator")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Payment payment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Validation failed.",
                    Errors = ModelState
                });
            }

            var result = await _service.AddAsync(payment);

            return Ok(new ApiResponse<Payment>
            {
                Success = true,
                Message = "Payment added successfully.",
                Data = result
            });
        }

        // PUT: api/Payment
        [Authorize(Roles = "Admin,Operator")]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Payment payment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Validation failed.",
                    Errors = ModelState
                });
            }

            var result = await _service.UpdateAsync(payment);

            if (!result)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Payment not found."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Payment updated successfully."
            });
        }

        // DELETE: api/Payment/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Payment not found."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Payment deleted successfully."
            });
        }
    }
}