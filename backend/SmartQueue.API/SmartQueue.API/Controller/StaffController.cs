using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartQueue.API.Constants;
using SmartQueue.API.DTO.Staff;
using SmartQueue.API.Service.Interfaces;

namespace SmartQueue.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController(IStaffService staffService) : ControllerBase
    {
        [HttpPost("createStaff")]

        public async Task<IActionResult> CreateStaff([FromBody] CreateStaffRequest createStaffRequest)
        {
            await staffService.CreateStaff(createStaffRequest);
            return Ok(ErrorConstant.Created);
        }
        
    }
}
