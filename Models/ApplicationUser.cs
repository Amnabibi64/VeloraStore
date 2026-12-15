using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace VeloraStore.Models;
public class ApplicationUser : IdentityUser
{
 [Required, StringLength(80)] public string FullName {get;set;} = "";
 public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
 public ICollection<Address> Addresses {get;set;} = new List<Address>();
}
