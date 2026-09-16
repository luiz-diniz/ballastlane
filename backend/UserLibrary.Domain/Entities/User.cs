namespace UserLibrary.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public User(string name, string email, string passwordHash)
        {
            BaseValidation(name, email, passwordHash);

            Name = name;
            Email = email;
            PasswordHash = passwordHash;
        }

        public User(int id, string name, string email, string passwordHash)
        {
            BaseValidation(name, email, passwordHash);

            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));
            
            Id = id;
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
        }

        private void BaseValidation(string name, string email, string passwordHash)
        {
            if (string.IsNullOrEmpty(name))
                throw new ArgumentNullException(nameof(name));

            if (string.IsNullOrEmpty(email))
                throw new ArgumentNullException(nameof(email));

            if (string.IsNullOrEmpty(passwordHash))
                throw new ArgumentNullException(nameof(passwordHash));
        }


    }
}