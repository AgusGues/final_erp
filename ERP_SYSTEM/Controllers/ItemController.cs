using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ERP_SYSTEM.DTOs;
using ERP_SYSTEM.Services;
using System.Threading.Tasks;

namespace ERP_SYSTEM.Controllers
{
    //[Authorize(Roles = "Admin,Manager")]
    [Route("item")]
    public class ItemController : Controller
    {
        private readonly ItemService _service;
        public ItemController(ItemService service) => _service = service;

        public IActionResult Index() => View();

        // API Get All
        [HttpGet("api")]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50,
                                                [FromQuery] string search = "", [FromQuery] int companyId = 0)
        {
            try
            {
                var items = await _service.GetAllAsync(search, page, pageSize, companyId);
                return Ok(new ERPResponse<object> { Status = "success", Message = "Data retrieved", Data = items });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new ERPResponse<object> { Status = "error", Message = $"Server error: {ex.Message}" });
            }
        }

        // API Get by ID
        [HttpGet("api/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var item = await _service.GetByIdAsync(id);
                if (item == null)
                    return NotFound(new ERPResponse<object> { Status = "fail", Message = "Item not found" });

                return Ok(new ERPResponse<object> { Status = "success", Message = "Item found", Data = item });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new ERPResponse<object> { Status = "error", Message = $"Server error: {ex.Message}" });
            }
        }

        // API Create
        [HttpPost("api")]
        public async Task<IActionResult> Create([FromBody] ItemDTO item)
        {
            if (item == null) return BadRequest(new ERPResponse<object> { Status = "fail", Message = "Item cannot be null" });
            if (!ModelState.IsValid) return BadRequest(new ERPResponse<object> { Status = "fail", Message = "Validation failed", Data = ModelState });

            try
            {
                await _service.CreateAsync(item);
                return Ok(new ERPResponse<object> { Status = "success", Message = "Item created", Data = item });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new ERPResponse<object> { Status = "error", Message = $"Create failed: {ex.Message}" });
            }
        }

        // API Update
        [HttpPut("api/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ItemDTO item)
        {
            if (item == null) return BadRequest(new ERPResponse<object> { Status = "fail", Message = "Item cannot be null" });
            if (!ModelState.IsValid) return BadRequest(new ERPResponse<object> { Status = "fail", Message = "Validation failed", Data = ModelState });

            item.ItemId = id;
            try
            {
                await _service.UpdateAsync(item);
                return Ok(new ERPResponse<object> { Status = "success", Message = "Item updated", Data = item });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new ERPResponse<object> { Status = "error", Message = $"Update failed: {ex.Message}" });
            }
        }

        // API Delete
        [HttpDelete("api/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest(new ERPResponse<object> { Status = "fail", Message = "Invalid ItemId" });

            try
            {
                await _service.DeleteAsync(id);
                return Ok(new ERPResponse<object> { Status = "success", Message = "Item deleted" });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new ERPResponse<object> { Status = "error", Message = $"Delete failed: {ex.Message}" });
            }
        }
    }
}
