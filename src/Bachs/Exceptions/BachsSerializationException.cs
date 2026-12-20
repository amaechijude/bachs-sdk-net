using System.Text.Json;

namespace Bachs.Exceptions;

public sealed class BachsSerializationException : BachsException
{
    public BachsSerializationException(Exception innerException)
        : base("Failed to deserialize the API response.", innerException) { }

    public BachsSerializationException(string message)
        : base(message) { }
}
