using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLChungCu.Model
{
   
        public class User
        {
            [Key]
            public int UserId { get; set; }

            [Required]
            [MaxLength(50)]
            public string Username { get; set; }

            [Required]
            public string PasswordHash { get; set; }

            [MaxLength(20)]
            public string Role { get; set; }
        }
}



