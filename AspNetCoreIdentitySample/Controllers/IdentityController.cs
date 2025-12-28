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
		private readonly UserManager<User> _manager;

		public IdentityController(UserManager<User> manager)
		{
			_manager = manager;
		}

		[HttpPost("Registration")]
		public async Task<ActionResult> Register(RegistrationData data)
		{
			User user = new User()
			{
				Email = data.Email,
				UserName = data.Username,
			};

			await _manager.CreateAsync(user, data.Username);

			return Ok();
		}

		//[HttpPost("Authentication")]
		//public async Task<ActionResult> Authentication(AuthenticationData data)
		//{

		//}
	}
}
