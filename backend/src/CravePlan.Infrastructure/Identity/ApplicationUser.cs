using Microsoft.AspNetCore.Identity;

namespace CravePlan.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser
{
	public string FirstName { get; set; } = string.Empty;

	public string LastName { get; set; } = string.Empty;

	public bool IsDeactivated { get; set; }
}