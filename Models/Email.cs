using System.ComponentModel.DataAnnotations;

namespace EmailDemo.Models
{
    public class ComposeEmailModel
    {
        [EmailAddress]
        [Required]
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}