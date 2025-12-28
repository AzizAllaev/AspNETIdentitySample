using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AspNetCoreIdentitySample.Models
{
	public class AppDbContext : IdentityDbContext<User>
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;Database=WebAppDB;Trusted_Connection=True;TrustServerCertificate=True");
		}
	}
}
