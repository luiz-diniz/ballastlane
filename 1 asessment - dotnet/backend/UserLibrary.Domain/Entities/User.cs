using System.Text.RegularExpressions;

namespace UserLibrary.Domain.Entities
{
    public class User
    {
        public const int NameMaxLength = 150;
        public const int EmailMaxLength = 320;

        private static readonly Regex EmailPattern =
            new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }

        public User(string name, string email, string passwordHash)
        {
            BaseValidation(name, email, passwordHash);

            Name = name.Trim();
            Email = email.Trim().ToLowerInvariant();
            PasswordHash = passwordHash;
        }

        public User(int id, string name, string email, string passwordHash)
            : this(name, email, passwordHash)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            Id = id;
        }

        private static void BaseValidation(string name, string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException(nameof(name));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentNullException(nameof(email));

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentNullException(nameof(passwordHash));

            if (name.Trim().Length > NameMaxLength)
                throw new ArgumentException($"Name must be at most {NameMaxLength} characters long.", nameof(name));

            var normalizedEmail = email.Trim();

            if (normalizedEmail.Length > EmailMaxLength || !EmailPattern.IsMatch(normalizedEmail))
                throw new ArgumentException("Email is not a valid e-mail address.", nameof(email));
        }
    }
}
