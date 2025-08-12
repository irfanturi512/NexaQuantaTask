
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using ReactCrudDemo.Models;
using ReactCrudDemo.Services;
using ReactCrudDemo.ViewModel;
using ReactCrudDemo.Models.Users;

namespace ReactCrudDemo.Controllers
{

   
    public class AccountController : Controller
    {

        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        private IUserService _userService;

        public AccountController(IUserService userService, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userService = userService;
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Login(string ReturnUrl)
        {

            return View();

        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/Account/Authenticate")]
        public async Task<IActionResult> Authenticate(LoginViewModel model)
        {

            var response = _userService.Authenticate(model);

            if (response != null)
            {

                var user = await userManager.FindByEmailAsync(response.email);
                return Ok(response);
            }
            return Unauthorized();
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/Account/Register")]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {

            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email=model.Email,
              FullName=model.FullName
                };

                var result = await userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    return new JsonResult(new { message = "User Register Successfully" });
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return new JsonResult(new { message = ModelState });
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/Account/Logout")]
        public async Task<IActionResult> Logout(string email)
        {
            
                    return new JsonResult(new { message = "Logout Successfully" });
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _userService.GetAll();
            return Ok(users);
        }

        [HttpPost("register/{1}")]
        public IActionResult GetById(int id)
        {
            var user = _userService.GetById(id);
            return Ok(user);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateRequest model)
        {
            _userService.Update(id, model);
            return Ok(new { message = "User updated successfully" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _userService.Delete(id);
            return Ok(new { message = "User deleted successfully" });
        }
    }

}
