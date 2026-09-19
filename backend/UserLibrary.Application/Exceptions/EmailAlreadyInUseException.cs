namespace UserLibrary.Application.Exceptions
{
    public class EmailAlreadyInUseException : Exception
    {
        public EmailAlreadyInUseException(string email)
            : base($"The e-mail '{email}' is already in use.")
        {
        }
    }
}
