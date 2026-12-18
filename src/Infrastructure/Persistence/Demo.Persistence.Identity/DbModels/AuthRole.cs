using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.Persistence.Identity.DbModels
{
    [Table("UserRoles", Schema = "Identity")]
    internal class AuthRole : IdentityRole<int> { }
}