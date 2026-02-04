using System.ComponentModel.DataAnnotations;

namespace ProductsAPI.DTO
{
    public class UserDTo
    {
        public int Id { get; set; }
        public string UserName { get; set; }=null!;
        [Required]
        public string FullName { get; set; }=null!;
        public string Email { get; set; }=null!;
        public string Password { get; set; }=null!;
    }
}