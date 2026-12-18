using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.Persistence.Identity.DbModels
{
    [Table("AspNetUsers")]
    public class AuthUser : IdentityUser<int>
    {
        public string? UserTimeZone { get; set; }
    }
}