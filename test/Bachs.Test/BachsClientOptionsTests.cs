using Bachs.Common;
using Bachs.Exceptions;

namespace Bachs.Test;

public sealed class BachsClientOptionsTests
{
    [Fact]
    public void Validate_ThrowsBachsInvalidOperationException_WhenApiKeyIsEmpty()
    {
        var options = new BachsClientOptions { ApiKey = "" };

        Assert.Throws<BachsInvalidOperationException>(() => options.Validate());
    }

    [Fact]
    public void Validate_Succeeds_WhenApiKeyAndWebhookSecretAreProvided()
    {
        var options = new BachsClientOptions
        {
            ApiKey = "sk_sandbox_test123",
            WebhookSecret = "whsec_test123",
        };

        options.Validate(); // Should not throw
    }

    [Fact]
    public void GetEffectiveBaseUrl_InfersSandbox_WhenKeyStartsWithSkSandbox()
    {
        var options = new BachsClientOptions { ApiKey = "sk_sandbox_abc123" };

        var url = options.GetEffectiveBaseUrl();

        Assert.Equal("https://sandbox-api.bachs.io/", url.ToString());
    }

    [Fact]
    public void GetEffectiveBaseUrl_InfersProduction_WhenKeyStartsWithSkLive()
    {
        var options = new BachsClientOptions { ApiKey = "sk_live_abc123" };

        var url = options.GetEffectiveBaseUrl();

        Assert.Equal("https://api.bachs.io/", url.ToString());
    }

    [Fact]
    public void GetEffectiveBaseUrl_UsesExplicitBaseUrl_WhenSpecified()
    {
        var options = new BachsClientOptions
        {
            ApiKey = "sk_sandbox_abc123",
            BaseUrl = "https://my-custom-proxy.internal",
        };

        var url = options.GetEffectiveBaseUrl();

        Assert.Equal("https://my-custom-proxy.internal/", url.ToString());
    }

    [Fact]
    public void Validate_Throws_WhenCircuitBreakerFailureThresholdIsNotPositive()
    {
        var options = new BachsClientOptions
        {
            ApiKey = "sk_sandbox_test123",
            WebhookSecret = "whsec_test123",
            CircuitBreakerFailureRatio = 0,
        };

        Assert.Throws<BachsInvalidOperationException>(() => options.Validate());
    }

    [Fact]
    public void Validate_Throws_WhenCircuitBreakerBreakDurationIsNotPositive()
    {
        var options = new BachsClientOptions
        {
            ApiKey = "sk_sandbox_test123",
            WebhookSecret = "whsec_test123",
            CircuitBreakerBreakDuration = TimeSpan.Zero,
        };

        Assert.Throws<BachsInvalidOperationException>(() => options.Validate());
    }
}
