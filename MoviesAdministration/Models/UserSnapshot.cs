using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MoviesAdministration.Models
{
    [Table("UserSnapshot")]
    [Index(nameof(Auth0UserId), IsUnique = true)]
    public class UserSnapshot
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Auth0UserId { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Name { get; set; }

        [EmailAddress]
        [StringLength(254)]
        public string? Email { get; set; }

        public DateTime LastLoginAtUtc { get; set; }
    }
}