namespace Domain.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message ?? throw new ArgumentNullException(nameof(message)))
        {
        }

    }
}
