using RTH_MonitoringSystem.Application.Common;
using RTH_MonitoringSystem.Application.DTO_s;
using RTH_MonitoringSystem.Application.Features.Admin.CreateAdmin;
using RTH_MonitoringSystem.Application.Features.Admin.CreateDoctor;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RTH_MonitoringSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("doctors")]
        public async Task<IActionResult> CreateDoctor(CreateDoctorCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(BaseResponse<UserResponseDto>.SuccessResponse(result));
        }

        [HttpPost("admins")]
        public async Task<IActionResult> CreateAdmin(CreateAdminCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(BaseResponse<UserResponseDto>.SuccessResponse(result));
        }
    }
}
