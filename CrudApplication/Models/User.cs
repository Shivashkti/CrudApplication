using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CrudApplication.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(10)]
        public string Mobile { get; set; }

        [Required]
        public string Country { get; set; }

        public string ProfileImage { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}