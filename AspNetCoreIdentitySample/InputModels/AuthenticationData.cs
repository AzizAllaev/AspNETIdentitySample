using System.ComponentModel.DataAnnotations;

namespace AspNetCoreIdentitySample.InputModels
{
	public class AuthenticationData
	{
		[Required]
		public string Email { get; set; } = string.Empty;

		[Required] 
		public string Password { get; set; } = string.Empty;
	}
}
