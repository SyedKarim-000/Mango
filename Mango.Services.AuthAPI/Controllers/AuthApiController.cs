using Mango.MessageBus;
using Mango.Services.AuthAPI.Models.Dto;
using Mango.Services.AuthAPI.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Mango.Services.AuthAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthApiController : ControllerBase
    {
        public readonly IAuthService _authService;
        protected ResponseDto _Response;
        private readonly ImessageBus _messageBus;
        private IConfiguration _configuration;

        public AuthApiController(IAuthService authService, ImessageBus imessageBus, IConfiguration configuration)
        {
            _authService = authService;
            _Response = new();
            _messageBus = imessageBus;
            _configuration = configuration;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegistrationRequestDto model)
        {
            var errorMessage = await _authService.Register(model);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                _Response.IsSuccess = false;
                _Response.Message = errorMessage;
                return BadRequest(_Response);
            }
            await _messageBus.PublicMessage(model, _configuration.GetValue<string>("TopicAndQueueName:EmailUserRegistrationQueue")!);

            return Ok(_Response);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
        {
            var LoginResonse = await _authService.Login(model);

            if (LoginResonse.User == null)
            {
                _Response.IsSuccess = false;
                _Response.Message = "User name or password are not correct";
                return BadRequest(_Response);
            }
            _Response.IsSuccess = true;
            _Response.Result = LoginResonse;
            return Ok(_Response);
        }

        [HttpPost("AssignRole")]
        public async Task<IActionResult> AssignRole([FromBody] RegistrationRequestDto model)
        {
            var AssignRoleSuccessfull = await _authService.AssignRole(model.Email,model.Role.ToUpper());

            if (!AssignRoleSuccessfull)
            {
                _Response.IsSuccess = false;
                _Response.Message = "Error Encountered!";
                return BadRequest(_Response);
            }
            return Ok(_Response);
        }
    }
}