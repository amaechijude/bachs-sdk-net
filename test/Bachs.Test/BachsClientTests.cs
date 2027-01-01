using System.Net;
using System.Text;
using Bachs.Clients;
using Bachs.Common;
using Bachs.Models.Checkout;
using Bachs.Models.Common;

namespace Bachs.Test;

public sealed class BachsClientTests
{
    private sealed class MockHttpMessageHandler : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }
        public string? LastRequestBody { get; private set; }
        public HttpResponseMessage ResponseToReturn { get; set; } = new(HttpStatusCode.OK);

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            LastRequest = request;
            if (request.Content != null)
            {
                LastRequestBody = await request.Content.ReadAsStringAsync(cancellationToken);
            }

            return ResponseToReturn;
        }
    }

    private sealed class CountingHttpMessageHandler(params HttpStatusCode[] statusCodes)
        : HttpMessageHandler
    {
        private readonly Queue<HttpStatusCode> _statusCodes = new(statusCodes);

        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            RequestCount++;
            var statusCode = _statusCodes.Count > 0 ? _statusCodes.Dequeue() : HttpStatusCode.OK;
            return Task.FromResult(new HttpResponseMessage(statusCode));
        }
    }

    [Fact]
    public async Task Client_Applies_DefaultHeaders()
    {
        var handler = new MockHttpMessageHandler
        {
            ResponseToReturn = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"items":[],"pagination":{"limit":20,"offset":0,"returned":0,"has_more":false}}""",
                    Encoding.UTF8,
                    "application/json"
                ),
            },
        };

        var httpClient = new HttpClient(handler);
        var client = new BachsClient(
            httpClient,
            new BachsClientOptions
            {
                ApiKey = "sk_sandbox_testkey123",
                WebhookSecret = "whsec_test123",
            }
        );

        await client.Products.ListAsync();

        Assert.NotNull(handler.LastRequest);
        Assert.Equal("Bearer", handler.LastRequest.Headers.Authorization?.Scheme);
        Assert.Equal("sk_sandbox_testkey123", handler.LastRequest.Headers.Authorization?.Parameter);
        Assert.Contains(handler.LastRequest.Headers.Accept, a => a.MediaType == "application/json");
        Assert.Contains(handler.LastRequest.Headers.UserAgent, u => u.Product?.Name == "Bachs.Net");
    }

    [Fact]
    public async Task Client_Sends_IdempotencyKey_And_AccountId()
    {
        var handler = new MockHttpMessageHandler
        {
            ResponseToReturn = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """
                    {
                        "checkout_id": "chk_123",
                        "checkout_url": "https://checkout.bachs.io/c/abc",
                        "status": "open",
                        "created_at": "2026-04-27T12:00:00Z"
                    }
                    """,
                    Encoding.UTF8,
                    "application/json"
                ),
            },
        };

        var httpClient = new HttpClient(handler);
        var client = new BachsClient(
            httpClient,
            new BachsClientOptions
            {
                ApiKey = "sk_sandbox_testkey123",
                WebhookSecret = "whsec_test123",
            }
        );

        var requestOptions = new BachsRequestOptions()
            .WithIdempotencyKey("idem-unique-123")
            .WithAccountId("acct_connected456");

        var result = await client.CheckoutSessions.CreateAsync(
            new CreateCheckoutSessionRequest
            {
                Pricing = new CheckoutPricingRequest
                {
                    Currency = BachsCurrency.USD,
                    Amount = 50.00m,
                },
                SuccessUrl = "https://example.com/success",
            },
            requestOptions
        );

        Assert.NotNull(result.Data);
        Assert.Equal("chk_123", result.Data.CheckoutId);
        Assert.NotNull(handler.LastRequest);
        Assert.True(handler.LastRequest.Headers.Contains("Idempotency-Key"));
        Assert.Equal(
            "idem-unique-123",
            handler.LastRequest.Headers.GetValues("Idempotency-Key").First()
        );
        Assert.True(handler.LastRequest.Headers.Contains("X-Account-Id"));
        Assert.Equal(
            "acct_connected456",
            handler.LastRequest.Headers.GetValues("X-Account-Id").First()
        );
    }

    [Fact]
    public async Task DeleteAsync_ReturnsSuccess_WhenResponseIs204NoContent()
    {
        var handler = new MockHttpMessageHandler
        {
            ResponseToReturn = new HttpResponseMessage(HttpStatusCode.NoContent),
        };

        var client = new BachsClient(
            new HttpClient(handler),
            new BachsClientOptions
            {
                ApiKey = "sk_sandbox_testkey123",
                WebhookSecret = "whsec_test123",
            }
        );

        var result = await client.Webhooks.DeleteEndpointAsync("wh_123");

        Assert.True(result.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsSuccess_WhenResponseBodyIsJsonNull()
    {
        var handler = new MockHttpMessageHandler
        {
            ResponseToReturn = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("null", Encoding.UTF8, "application/json"),
            },
        };

        var client = new BachsClient(
            new HttpClient(handler),
            new BachsClientOptions
            {
                ApiKey = "sk_sandbox_testkey123",
                WebhookSecret = "whsec_test123",
            }
        );

        var result = await client.PayoutDestinations.DeleteAsync("dest_123");

        Assert.True(result.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task MiscClient_GetSupportedCurrenciesAsync_DeserializesWrapperModel()
    {
        var handler = new MockHttpMessageHandler
        {
            ResponseToReturn = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"fiat":["USD","NGN"],"crypto":["USDC_BASE","FUTURE_TOKEN"]}""",
                    Encoding.UTF8,
                    "application/json"
                ),
            },
        };

        var client = new BachsClient(
            new HttpClient(handler),
            new BachsClientOptions
            {
                ApiKey = "sk_sandbox_testkey123",
                WebhookSecret = "whsec_test123",
            }
        );

        var result = await client.Misc.GetSupportedCurrenciesAsync();

        Assert.True(result.IsSuccessStatusCode);
        Assert.NotNull(result.Data);
        Assert.Equal([BachsCurrency.USD, BachsCurrency.NGN], result.Data.Fiat);
        Assert.Equal([BachsCurrency.USDC_BASE, new BachsCurrency("FUTURE_TOKEN")], result.Data.Crypto);
        Assert.Equal("FUTURE_TOKEN", result.Data.Crypto[1].Code);
        Assert.Equal("/v1/currencies/supported", handler.LastRequest?.RequestUri?.AbsolutePath);
    }

    [Fact]
    public async Task MiscClient_GetBanksAsync_DeserializesWrapperModel_AndUsesCountryEnum()
    {
        var handler = new MockHttpMessageHandler
        {
            ResponseToReturn = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"country":"NG","banks":[{"name":"Access Bank","code":"044"}]}""",
                    Encoding.UTF8,
                    "application/json"
                ),
            },
        };

        var client = new BachsClient(
            new HttpClient(handler),
            new BachsClientOptions
            {
                ApiKey = "sk_sandbox_testkey123",
                WebhookSecret = "whsec_test123",
            }
        );

        var result = await client.Misc.GetBanksAsync(BachsCountry.NG);

        Assert.True(result.IsSuccessStatusCode);
        Assert.NotNull(result.Data);
        Assert.Equal("NG", result.Data.Country);
        Assert.Single(result.Data.Banks);
        Assert.Equal("Access Bank", result.Data.Banks[0].Name);
        Assert.Equal("044", result.Data.Banks[0].Code);
        Assert.Equal("/v1/reference/banks", handler.LastRequest?.RequestUri?.AbsolutePath);
        Assert.Equal("?country=NG", handler.LastRequest?.RequestUri?.Query);
    }
}
