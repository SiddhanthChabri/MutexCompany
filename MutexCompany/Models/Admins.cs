using System.ComponentModel.DataAnnotations;

namespace MutexCompany.Models
{
    public class Admins
    {
        [Key] public int Id { get; set; }
        [Required] public string Email { get; set; }
        [Required] public string Password { get; set; }
    }
}
