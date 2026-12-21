using System.Diagnostics.CodeAnalysis;
using Bachs.Exceptions;

namespace Bachs.WebHooks;

/// <summary>
/// Exposes an interface to validate incoming Bachs webhook events, verify signatures,
/// and construct strongly-typed <see cref="BachsWebhookEvent"/> objects.
/// </summary>
public interface IWebhookEventValidator
{
    /// <summary>
    /// Validates an incoming webhook event payload bytes and signature, returning the parsed <see cref="BachsWebhookEvent"/>.
    /// </summary>
    /// <param name="payloadBytes">The raw request body bytes.</param>
    /// <param name="signatureHeader">The signature header value (from 'X-Bachs-Signature-V2' or 'X-Bachs-Signature').</param>
    /// <param name="secret">Optional webhook signing secret. If not specified, the configured default secret will be used.</param>
    /// <param name="toleranceSeconds">Maximum allowed drift in seconds between delivery timestamp and current time. Defaults to 300 (5 minutes).</param>
    /// <param name="timestampHeader">Optional 'X-Bachs-Timestamp' header when using V1 signatures.</param>
    /// <returns>The verified and parsed <see cref="BachsWebhookEvent"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="payloadBytes"/> or <paramref name="signatureHeader"/> is <see langword="null"/>.</exception>
    /// <exception cref="BachsException">Thrown if signature verification fails or payload is invalid.</exception>
    /// <exception cref="BachsInvalidOperationException">Thrown if secret is not provided and no default secret is configured.</exception>
    public BachsWebhookEvent ValidateEvent(
        byte[] payloadBytes,
        string signatureHeader,
        string? secret = null,
        int toleranceSeconds = BachsWebhook.DefaultToleranceSeconds,
        string? timestampHeader = null
    );

    /// <summary>
    /// constructs <see cref="BachsWebhookEvent"/> using an incoming webhook event payload bytes and signature.
    /// </summary>
    /// <param name="payloadBytes">The raw request body bytes.</param>
    /// <param name="signatureHeader">The signature header value (from 'X-Bachs-Signature-V2' or 'X-Bachs-Signature').</param>
    /// <param name="secret">Optional webhook signing secret. If not specified, the configured default secret will be used.</param>
    /// <param name="toleranceSeconds">Maximum allowed drift in seconds between delivery timestamp and current time. Defaults to 300 (5 minutes).</param>
    /// <param name="timestampHeader">Optional 'X-Bachs-Timestamp' header when using V1 signatures.</param>
    /// <returns>The verified and parsed <see cref="BachsWebhookEvent"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="payloadBytes"/> or <paramref name="signatureHeader"/> is <see langword="null"/>.</exception>
    /// <exception cref="BachsException">Thrown if signature verification fails or payload is invalid.</exception>
    /// <exception cref="BachsInvalidOperationException">Thrown if secret is not provided and no default secret is configured.</exception>
    public BachsWebhookEvent ConstructEvent(
        byte[] payloadBytes,
        string signatureHeader,
        string? secret = null,
        int toleranceSeconds = BachsWebhook.DefaultToleranceSeconds,
        string? timestampHeader = null
    );

    /// <summary>
    /// Attempts to validate incoming webhook payload bytes and signature without throwing exceptions on validation failures.
    /// </summary>
    /// <param name="payloadBytes">The raw request body bytes.</param>
    /// <param name="signatureHeader">The signature header value.</param>
    /// <param name="webhookEvent">When this method returns, contains the parsed event if valid; otherwise, null.</param>
    /// <param name="secret">Optional webhook signing secret. If not specified, the configured default secret will be used.</param>
    /// <param name="toleranceSeconds">Maximum allowed drift in seconds.</param>
    /// <param name="timestampHeader">Optional 'X-Bachs-Timestamp' header when using V1 signatures.</param>
    /// <returns>True if signature and payload are valid; otherwise false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="payloadBytes"/> or <paramref name="signatureHeader"/> is <see langword="null"/>.</exception>
    public bool TryValidateEvent(
        byte[] payloadBytes,
        string signatureHeader,
        [NotNullWhen(true)] out BachsWebhookEvent? webhookEvent,
        string? secret = null,
        int toleranceSeconds = BachsWebhook.DefaultToleranceSeconds,
        string? timestampHeader = null
    );

    /// <summary>
    /// Verifies the Bachs webhook signature header against raw payload bytes.
    /// </summary>
    /// <param name="payloadBytes">The raw request body bytes.</param>
    /// <param name="signatureHeader">The signature header value.</param>
    /// <param name="secret">Optional webhook signing secret. If not specified, the configured default secret will be used.</param>
    /// <param name="toleranceSeconds">Maximum allowed drift in seconds.</param>
    /// <param name="timestampHeader">Optional 'X-Bachs-Timestamp' header when using V1 signatures.</param>
    /// <returns>True if the signature is valid; otherwise false.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="payloadBytes"/> or <paramref name="signatureHeader"/> is <see langword="null"/>.</exception>
    /// <exception cref="BachsInvalidOperationException">Thrown if secret is not provided and no default secret is configured.</exception>
    public bool VerifySignature(
        byte[] payloadBytes,
        string signatureHeader,
        string? secret = null,
        int toleranceSeconds = BachsWebhook.DefaultToleranceSeconds,
        string? timestampHeader = null
    );

    /// <summary>
    /// Validates an incoming webhook event payload bytes and signature, returning the parsed strongly-typed <see cref="BachsTypedEvent"/>.
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="payloadBytes"/> or <paramref name="signatureHeader"/> is <see langword="null"/>.</exception>
    /// <exception cref="BachsException">Thrown if signature verification fails or payload is invalid.</exception>
    /// <exception cref="BachsInvalidOperationException">Thrown if secret is not provided and no default secret is configured.</exception>
    public BachsTypedEvent ValidateTypedEvent(
        byte[] payloadBytes,
        string signatureHeader,
        string? secret = null,
        int toleranceSeconds = BachsWebhook.DefaultToleranceSeconds,
        string? timestampHeader = null
    );

    /// <summary>
    /// Constructs  parsed strongly-typed <see cref="BachsTypedEvent"/> using an incoming webhook event payload bytes and signature.
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="payloadBytes"/> or <paramref name="signatureHeader"/> is <see langword="null"/>.</exception>
    /// <exception cref="BachsException">Thrown if signature verification fails or payload is invalid.</exception>
    /// <exception cref="BachsInvalidOperationException">Thrown if secret is not provided and no default secret is configured.</exception>
    public BachsTypedEvent ConstructTypedEvent(
        byte[] payloadBytes,
        string signatureHeader,
        string? secret = null,
        int toleranceSeconds = BachsWebhook.DefaultToleranceSeconds,
        string? timestampHeader = null
    );

    /// <summary>
    /// Attempts to validate incoming webhook payload bytes and signature into a strongly-typed <see cref="BachsTypedEvent"/> without throwing exceptions.
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="payloadBytes"/> or <paramref name="signatureHeader"/> is <see langword="null"/>.</exception>
    public bool TryValidateTypedEvent(
        byte[] payloadBytes,
        string signatureHeader,
        [NotNullWhen(true)] out BachsTypedEvent? typedEvent,
        string? secret = null,
        int toleranceSeconds = BachsWebhook.DefaultToleranceSeconds,
        string? timestampHeader = null
    );

    /// <summary>
    /// Attempts to construct a strongly-typed <see cref="BachsTypedEvent"/> without throwing exceptions using incoming webhook payload bytes and signature.
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="payloadBytes"/> or <paramref name="signatureHeader"/> is <see langword="null"/>.</exception>
    public bool TryConstructTypedEvent(
        byte[] payloadBytes,
        string signatureHeader,
        [NotNullWhen(true)] out BachsTypedEvent? typedEvent,
        string? secret = null,
        int toleranceSeconds = BachsWebhook.DefaultToleranceSeconds,
        string? timestampHeader = null
    );
}
