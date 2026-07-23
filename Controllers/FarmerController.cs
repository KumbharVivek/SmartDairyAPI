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
    public class FarmerController : ControllerBase
    {
        private readonly IFarmerService _service;

        public FarmerController(IFarmerService service)
        {
            _service = service;
        }

        // GET : api/Farmer
        [Authorize(Roles = "Admin,Operator")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();

            return Ok(new ApiResponse<IEnumerable<Farmer>>
            {
                Success = true,
                Message = "Farmers fetched successfully.",
                Data = data
            });
        }

        // GET : api/Farmer/5
        [Authorize(Roles = "Admin,Operator")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetByIdAsync(id);

            if (data == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Farmer not found."
                });
            }

            return Ok(new ApiResponse<Farmer>
            {
                Success = true,
                Message = "Farmer fetched successfully.",
                Data = data
            });
        }

        // POST : api/Farmer
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add(Farmer farmer)
        {
            var data = await _service.AddAsync(farmer);

            return Ok(new ApiResponse<Farmer>
            {
                Success = true,
                Message = "Farmer added successfully.",
                Data = data
            });
        }

        // PUT : api/Farmer
        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> Update(Farmer farmer)
        {
            var result = await _service.UpdateAsync(farmer);

            if (!result)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Farmer not found."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Farmer updated successfully."
            });
        }

        // DELETE : api/Farmer/5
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
                    Message = "Farmer not found."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Farmer deleted successfully."
            });
        }
    }
}