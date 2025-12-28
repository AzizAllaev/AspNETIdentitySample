using System.ComponentModel.DataAnnotations;

namespace AspNetCoreIdentitySample.InputModels
{
	public class RegistrationData
	{
		[Required]
		public string Email { get; set; } = string.Empty;

		[Required]
		public string Username { get; set; } = string.Empty;

		[Required]
		public string Password { get; set; } = string.Empty;
	}
}
