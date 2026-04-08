using Mango.Web.Models;
using Mango.Web.Service;
using Mango.Web.Utility;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Mango.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ITokenProvider _tokenProvider;

        public AuthController(IAuthService authService, ITokenProvider tokenProvider)
        {
            _authService = authService;
            _tokenProvider = tokenProvider;
        }
        public IActionResult Login()
        {
            LoginRequestDto loginRequestDto = new LoginRequestDto();
            return View(loginRequestDto);
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequestDto obj)
        {
            var responseDto = await _authService.LoginAsync(obj);
            if (responseDto != null && responseDto.IsSuccess)
            {
                LoginResponseDto loginResponseDto =
                    JsonConvert.DeserializeObject<LoginResponseDto>(Convert.ToString(responseDto.Result)!)!;

                await SignInUser(loginResponseDto);
                _tokenProvider.SetToken(loginResponseDto.Token);

                return RedirectToAction("Index", "Home");
            }
            //else
            //{
            //    ModelState.AddModelError("Custom Error: ", responseDto!.Message);
            //    return View(obj);
            //}
            else
            {
                ModelState.AddModelError("Custom Error: ", responseDto!.Message);
                TempData["Error"] = responseDto!.Message;
                return View(obj);
            }
        }

        public IActionResult Register()
        {
            var RoleList = new List<SelectListItem>() {
                new SelectListItem{Text=SD.RoleAdmin,Value=SD.RoleAdmin},
                new SelectListItem{Text=SD.RoleCustomer,Value=SD.RoleCustomer}
            };

            ViewBag.RoleList=RoleList;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegistrationRequestDto obj)
        {
            var result= await _authService.RegisterAsync(obj);
            ResponseDto AssignRole;
            if(result !=null && result.IsSuccess)
            {
                if (string.IsNullOrEmpty(obj.Role))
                    obj.Role = SD.RoleCustomer;
                AssignRole = await _authService.AssignRoleAsync(obj);
                if (AssignRole != null && AssignRole.IsSuccess)
                {
                    TempData["Success"] = "Registration Successfull!";
                    return RedirectToAction(nameof(Login));
                }
            }
            else
            {
                TempData["Error"] = result!.Message;
                return RedirectToAction(nameof(Login));
            }

            var RoleList = new List<SelectListItem>() {
                new SelectListItem{Text=SD.RoleAdmin,Value=SD.RoleAdmin},
                new SelectListItem{Text=SD.RoleCustomer,Value=SD.RoleCustomer}
            };

            ViewBag.RoleList = RoleList;
            return View(obj);
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            _tokenProvider.ClearToken();
            return RedirectToAction("Index", "Home");
        }
        private async Task SignInUser(LoginResponseDto model)
        {
            var Handler = new JwtSecurityTokenHandler();
            var Jwt = Handler.ReadJwtToken(model.Token);
            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);

            identity.AddClaim(new Claim(JwtRegisteredClaimNames.Email,
                Jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.Email)!.Value));

            identity.AddClaim(new Claim(JwtRegisteredClaimNames.Sub,
                Jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.Sub)!.Value));

            identity.AddClaim(new Claim(JwtRegisteredClaimNames.Name,
                Jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.Name)!.Value));


            identity.AddClaim(new Claim(ClaimTypes.Name,
                Jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.Email)!.Value));

            identity.AddClaim(new Claim(ClaimTypes.Role,
                Jwt.Claims.FirstOrDefault(u => u.Type == "role")!.Value));


            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }
    }
}
