using AspNetCoreIdentitySample.InputModels;
using AspNetCoreIdentitySample.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreIdentitySample.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class IdentityController : ControllerBase
	{
		private readonly UserManager<User> _usermanager;
		private readonly SignInManager<User> _signinmanager;

		public IdentityController(UserManager<User> usermanager, SignInManager<User> singinmanager)
		{
			_usermanager = usermanager;
			_signinmanager = singinmanager;
		}

		[HttpPost("Registration")]
		public async Task<ActionResult> Register(RegistrationData data)
		{
			User user = new User()
			{
				Email = data.Email,
				UserName = data.Username,
			};

			await _usermanager.CreateAsync(user, data.Username);

			return Ok();
		}

		//[HttpPost("Authentication")]
		//public async Task<ActionResult> Authentication(AuthenticationData data)
		//{
		//	_signinmanager.CheckPasswordSignInAsync()
		//}
	}
}
