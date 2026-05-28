using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LockAndNote.Backend.Models
{
    public class UserCredential
    {
        [Key]
        public Guid CredentialId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(256)]
        public string EncryptedUsername { get; set; } = string.Empty;

        [Required]
        [StringLength(256)]
        public string EncryptedPassword { get; set; } = string.Empty;

        // Связь с таблицей пользователей AspNetUsers
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser User { get; set; } = null!;
    }
}