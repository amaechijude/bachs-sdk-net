using System.Text.Json;

namespace Bachs.Exceptions;

public sealed class BachsSerializationException : BachsException
{
    public BachsSerializationException(JsonException innerException)
        : base(innerException.Message, innerException) { }

    public BachsSerializationException(string message)
        : base(message) { }
}
