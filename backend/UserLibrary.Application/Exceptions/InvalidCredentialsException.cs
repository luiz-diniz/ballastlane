namespace UserLibrary.Application.Exceptions
{
    public class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException() : base("Invalid e-mail or password.")
        {
        }
    }
}
