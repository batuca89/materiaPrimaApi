
namespace Domain.Exceptions
{
    public class NombreDuplicadoException : Exception
    {
        public NombreDuplicadoException(string message)
    : base(string.IsNullOrWhiteSpace(message)
        ? throw new ArgumentException("El mensaje no puede estar vacío.", nameof(message))
        : message)
        {
        }
    }
}
