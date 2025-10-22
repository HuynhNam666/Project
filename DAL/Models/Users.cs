using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.DAL.Entities
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Username { get; set; }

        [Required, StringLength(20)]
        public string Phone { get; set; }

        [Required, StringLength(100)]
        public string Password { get; set; }

        [StringLength(50)]
        public string Name { get; set; }
    }
}
