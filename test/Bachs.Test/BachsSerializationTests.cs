using Bachs.Common;
using Bachs.Models.Balances;
using Bachs.Models.Common;
using Bachs.Models.Conversions;
using Bachs.Models.Payments;
using Bachs.Models.Products;
using Bachs.Models.Refunds;
using Bachs.Models.Transfers;
using Bachs.Serialization;

namespace Bachs.Test;

public sealed class BachsSerializationTests
{
    [Fact]
    public void Deserializes_BachsErrorCode_AndMapsUnknownCodes()
    {
        var knownError = BachsJsonSerializer.Deserialize<BachsError>(
            """{"error_code":"VALIDATION_ERROR","detail":"Invalid input"}"""
        );
        var unknownError = BachsJsonSerializer.Deserialize<BachsError>(
            """{"error_code":"A_FUTURE_ERROR","detail":"A newer API error"}"""
        );

        Assert.NotNull(knownError);
        Assert.Equal(BachsErrorCode.VALIDATION_ERROR, knownError.ErrorCode);
        Assert.NotNull(unknownError);
        Assert.Equal(BachsErrorCode.UNKNOWN, unknownError.ErrorCode);
        Assert.Equal("A newer API error", unknownError.Detail);
    }

    [Theory]
    [InlineData("""{"error_code":null,"detail":"Null code"}""")]
    [InlineData("""{"error_code":123,"detail":"Numeric code"}""")]
    [InlineData("""{"error_code":{},"detail":"Object code"}""")]
    [InlineData("""{"error_code":[1,2],"detail":"Array code"}""")]
    public void Deserializes_BachsErrorCode_NonString_AsUnknown(string json)
    {
        var error = BachsJsonSerializer.Deserialize<BachsError>(json);

        Assert.NotNull(error);
        Assert.Equal(BachsErrorCode.UNKNOWN, error.ErrorCode);
    }

    [Fact]
    public void Serializes_DecimalAmount_AsTwoDecimalPlacesString()
    {
        var product = new ProductPrice
        {
            Amount = 29.5m,
            Currency = BachsCurrency.USD,
            PriceType = "fixed",
        };

        var json = BachsJsonSerializer.Serialize(product);

        Assert.Contains("\"amount\":\"29.50\"", json);
        Assert.Contains("\"currency\":\"USD\"", json);
        Assert.Contains("\"price_type\":\"fixed\"", json);
    }

    [Fact]
    public void Deserializes_DecimalAmount_FromString()
    {
        var json = """{"amount":"75000.00","currency":"NGN","price_type":"fixed"}""";

        var price = BachsJsonSerializer.Deserialize<ProductPrice>(json);

        Assert.NotNull(price);
        Assert.Equal(75000.00m, price.Amount);
        Assert.Equal(BachsCurrency.NGN, price.Currency);
    }

    [Fact]
    public void Deserializes_Price_FromNumberToken()
    {
        var json = """{"amount":49.99,"currency":"USD","price_type":"fixed"}""";

        var price = BachsJsonSerializer.Deserialize<ProductPrice>(json);

        Assert.NotNull(price);
        Assert.Equal(new BachsPrice(49.99m), price.Amount);
        Assert.Equal(49.99m, (decimal)price.Amount!.Value);
    }

    [Fact]
    public void Price_ImplicitConversions_WorkBidirectionally()
    {
        // decimal -> Price
        BachsPrice price = 100.50m;
        Assert.Equal(100.50m, price.Value);

        // Price -> decimal
        decimal amount = price;
        Assert.Equal(100.50m, amount);

        // ToString() formats with 2 decimals
        Assert.Equal("100.50", price.ToString());
    }

    [Fact]
    public void RequestBodies_AreSealedRecords_AndSupportWithExpressions()
    {
        var transfer1 = new CreateTransferRequest
        {
            Amount = 250.00m,
            Currency = BachsCurrency.USD,
            Destination = "acct_target_123",
        };

        var transfer2 = transfer1 with { Amount = 350.00m };

        Assert.Equal(250.00m, (decimal)transfer1.Amount);
        Assert.Equal(350.00m, (decimal)transfer2.Amount);
        Assert.Equal(transfer1.Destination, transfer2.Destination);
    }

    [Fact]
    public void Serializes_CreateRefundRequest_WithPriceAmount()
    {
        var refundReq = new CreateRefundRequest
        {
            ChargeId = "ch_test_999",
            Reference = "ref-abc",
            Amount = 15.5m,
        };

        var json = BachsJsonSerializer.Serialize(refundReq);

        Assert.Contains("\"charge_id\":\"ch_test_999\"", json);
        Assert.Contains("\"amount\":\"15.50\"", json);
    }

    [Fact]
    public void Ignores_NullProperties_WhenSerializing()
    {
        var request = new CreateProductRequest
        {
            Name = "Starter Plan",
            Price = new ProductPriceRequest { Amount = 10.00m, Currency = BachsCurrency.USD },
            Description = null, // should be omitted
        };

        var json = BachsJsonSerializer.Serialize(request);

        Assert.DoesNotContain("\"description\"", json);
    }

    [Theory]
    [InlineData("""{"amount":null}""")]
    [InlineData("""{"amount":""}""")]
    [InlineData("""{"amount":"not-a-number"}""")]
    [InlineData("""{"amount":true}""")]
    [InlineData("""{"amount":{}}""")]
    [InlineData("""{"amount":[1,2]}""")]
    public void Deserializes_BachsPrice_NullNonStringOrInvalid_AsZero(string json)
    {
        var payment = BachsJsonSerializer.Deserialize<Payment>(json);

        Assert.NotNull(payment);
        Assert.Equal(BachsPrice.Zero, payment.Amount);
    }

    [Theory]
    [InlineData("\"USD\"", "USD")]
    [InlineData("\"ngn\"", "ngn")]
    [InlineData("\"future_coin\"", "future_coin")]
    [InlineData("null", "")]
    [InlineData("123", "")]
    [InlineData("{}", "")]
    [InlineData("[1,2]", "")]
    public void Deserializes_BachsCurrency_PreservesRawString_AndFallsBackToUnknown(
        string token,
        string expectedCode
    )
    {
        var json = $$"""{"currency":{{token}}}""";

        var payment = BachsJsonSerializer.Deserialize<Payment>(json);

        Assert.NotNull(payment);
        Assert.Equal(expectedCode, payment.Currency.Code);
        Assert.Equal(string.IsNullOrEmpty(expectedCode), payment.Currency.IsEmpty);
    }

    [Fact]
    public void BachsCurrency_Equality_IsCaseInsensitive()
    {
        Assert.Equal(BachsCurrency.NGN, new BachsCurrency("ngn"));
        Assert.Equal(BachsCurrency.USD, (BachsCurrency)"usd");
        Assert.NotEqual(BachsCurrency.NGN, BachsCurrency.USD);
        Assert.Equal(BachsCurrency.Unknown, new BachsCurrency(null));
        Assert.True(BachsCurrency.Unknown.IsEmpty);
    }

    [Fact]
    public void BalanceSettings_RoundTrips_ScheduleByCurrency_WithKnownAndDistinctUnknownKeys()
    {
        var json = """
            {
                "schedule_by_currency": {
                    "NGN": { "currency": "NGN", "payout_currency": "NGN", "interval": "daily" },
                    "FUTURE_ONE": { "currency": "FUTURE_ONE", "payout_currency": "USD", "interval": "weekly" },
                    "future_two": { "currency": "future_two", "payout_currency": "future_two", "interval": "monthly" }
                }
            }
            """;

        var settings = BachsJsonSerializer.Deserialize<BalanceSettings>(json);

        Assert.NotNull(settings);
        Assert.Equal(3, settings.ScheduleByCurrency.Count);
        Assert.Equal("daily", settings.ScheduleByCurrency[BachsCurrency.NGN].Interval);
        Assert.Equal("weekly", settings.ScheduleByCurrency["FUTURE_ONE"].Interval);
        Assert.Equal("FUTURE_ONE", settings.ScheduleByCurrency["FUTURE_ONE"].Currency.Code);
        Assert.Equal("monthly", settings.ScheduleByCurrency["future_two"].Interval);
        Assert.Equal("future_two", settings.ScheduleByCurrency["future_two"].Currency.Code);

        var serialized = BachsJsonSerializer.Serialize(settings);
        Assert.Contains("\"NGN\":", serialized);
        Assert.Contains("\"FUTURE_ONE\":", serialized);
        Assert.Contains("\"future_two\":", serialized);
    }

    [Fact]
    public void Deserializes_NumericProperties_FromStringTokens()
    {
        var conversion = BachsJsonSerializer.Deserialize<Conversion>("""{"rate":"1550.25"}""");
        var pagination = BachsJsonSerializer.Deserialize<BachsPagination>(
            """{"limit":"20","offset":"0","returned":"5","total":"42","has_more":true}"""
        );

        Assert.NotNull(conversion);
        Assert.Equal(1550.25m, conversion.Rate);
        Assert.NotNull(pagination);
        Assert.Equal(20, pagination.Limit);
        Assert.Equal(42, pagination.Total);
    }

    [Fact]
    public void Payment_ParsesDateOffsetsInvariantly_AndAllowsNullCardDetails()
    {
        var json = """
            {
                "id": "ch_123",
                "transaction_date": "2026-12-21T10:30:00Z",
                "completed_at": "2026-12-21T10:31:00+01:00",
                "payment_method": {
                    "type": "ngn_bank_transfer",
                    "brand": null,
                    "last4": null
                }
            }
            """;

        var payment = BachsJsonSerializer.Deserialize<Payment>(json);

        Assert.NotNull(payment);
        Assert.Equal(
            new DateTimeOffset(2026, 12, 21, 10, 30, 0, TimeSpan.Zero),
            payment.TransactionDateOffset
        );
        Assert.Equal(
            new DateTimeOffset(2026, 12, 21, 10, 31, 0, TimeSpan.FromHours(1)),
            payment.CompletedAtOffset
        );
        Assert.NotNull(payment.PaymentMethod);
        Assert.Null(payment.PaymentMethod.Brand);
        Assert.Null(payment.PaymentMethod.Last4);
    }

    [Fact]
    public void CurrencyBalance_ReserveBalance_DefaultsToZero()
    {
        var balance = new CurrencyBalance();

        Assert.Equal(BachsPrice.Zero, balance.ReserveBalance);
    }
}
