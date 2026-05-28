using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace LockAndNote.Backend.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Кастомное поле для хранения уникального хеша пользователя (для шифрования паролей)
        public string PasswordAccessHash { get; set; } = string.Empty;

        // Навигационные свойства для связи с другими таблицами
        public virtual ICollection<UserCredential> Credentials { get; set; } = new List<UserCredential>();
        public virtual ICollection<UserNote> Notes { get; set; } = new List<UserNote>();
    }
}