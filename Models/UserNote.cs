using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LockAndNote.Backend.Models
{
    public class UserNote
    {
        [Key]
        public Guid NoteId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(256)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTimeOffset CreationDate { get; set; }

        public bool IsLocked { get; set; }

        // Связь с таблицей пользователей AspNetUsers
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser User { get; set; } = null!;
    }
}