
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Login
    {
        [Key]
        public string? Name { get; set; }
        public string? email { get; set; }
        public int phone { get; set; }
        
    }
}
