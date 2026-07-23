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
    public class MilkCollectionController : ControllerBase
    {
        private readonly IMilkCollectionService _service;

        public MilkCollectionController(IMilkCollectionService service)
        {
            _service = service;
        }

        // GET: api/MilkCollection
        [Authorize(Roles = "Admin,Operator")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();

            return Ok(new ApiResponse<IEnumerable<MilkCollection>>
            {
                Success = true,
                Message = "Milk collections fetched successfully.",
                Data = data
            });
        }

        // GET: api/MilkCollection/5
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
                    Message = "Milk collection not found."
                });
            }

            return Ok(new ApiResponse<MilkCollection>
            {
                Success = true,
                Message = "Milk collection fetched successfully.",
                Data = data
            });
        }

        // POST: api/MilkCollection
        [Authorize(Roles = "Admin,Operator")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] MilkCollection collection)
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

            var data = await _service.AddAsync(collection);

            return Ok(new ApiResponse<MilkCollection>
            {
                Success = true,
                Message = "Milk collection added successfully.",
                Data = data
            });
        }

        // PUT: api/MilkCollection
        [Authorize(Roles = "Admin,Operator")]
        [HttpPut]
        public async Task<IActionResult> Update(MilkCollection collection)
        {
            var result = await _service.UpdateAsync(collection);

            if (!result)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Milk collection not found."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Milk collection updated successfully."
            });
        }

        // DELETE: api/MilkCollection/5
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
                    Message = "Milk collection not found."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Milk collection deleted successfully."
            });
        }
    }
}