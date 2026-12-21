using System.Text.Json.Serialization;
using Bachs.Serialization;

namespace Bachs.Models.Common;

/// <summary>
/// Represents a supported or custom currency code for billing and payments.
/// Fiat members use ISO 4217 codes; crypto members use <c>SYMBOL_NETWORK</c>.
/// Unrecognized currency strings returned by the API are preserved verbatim.
/// </summary>
[JsonConverter(typeof(BachsCurrencyJsonConverter))]
public readonly record struct BachsCurrency : IEquatable<BachsCurrency>
{
    private readonly string? _code;

    /// <summary>Creates a <see cref="BachsCurrency"/> from a currency code string.</summary>
    public BachsCurrency(string? code)
    {
        _code = string.IsNullOrWhiteSpace(code) ? null : code.Trim();
    }

    /// <summary>Gets the currency code string (or an empty string if unset/unknown).</summary>
    public string Code => _code ?? string.Empty;

    /// <summary>Gets whether this value represents an empty/unset currency.</summary>
    public bool IsEmpty => string.IsNullOrEmpty(_code);

    /// <summary>Fallback for null, empty, or non-string currency values.</summary>
    public static readonly BachsCurrency Unknown = default;

    // ---------------- Fiat currencies (ISO 4217) ----------------

    /// <summary>United Arab Emirates dirham.</summary>
    public static readonly BachsCurrency AED = new("AED");

    /// <summary>Afghan afghani.</summary>
    public static readonly BachsCurrency AFN = new("AFN");

    /// <summary>Albanian lek.</summary>
    public static readonly BachsCurrency ALL = new("ALL");

    /// <summary>Armenian dram.</summary>
    public static readonly BachsCurrency AMD = new("AMD");

    /// <summary>Netherlands Antillean guilder (legacy, replaced by XCG).</summary>
    public static readonly BachsCurrency ANG = new("ANG");

    /// <summary>Angolan kwanza.</summary>
    public static readonly BachsCurrency AOA = new("AOA");

    /// <summary>Argentine peso.</summary>
    public static readonly BachsCurrency ARS = new("ARS");

    /// <summary>Australian dollar.</summary>
    public static readonly BachsCurrency AUD = new("AUD");

    /// <summary>Aruban florin.</summary>
    public static readonly BachsCurrency AWG = new("AWG");

    /// <summary>Azerbaijani manat.</summary>
    public static readonly BachsCurrency AZN = new("AZN");

    /// <summary>Bosnia and Herzegovina convertible mark.</summary>
    public static readonly BachsCurrency BAM = new("BAM");

    /// <summary>Barbadian dollar.</summary>
    public static readonly BachsCurrency BBD = new("BBD");

    /// <summary>Bangladeshi taka.</summary>
    public static readonly BachsCurrency BDT = new("BDT");

    /// <summary>Bulgarian lev (legacy, replaced by EUR).</summary>
    public static readonly BachsCurrency BGN = new("BGN");

    /// <summary>Bahraini dinar.</summary>
    public static readonly BachsCurrency BHD = new("BHD");

    /// <summary>Burundian franc.</summary>
    public static readonly BachsCurrency BIF = new("BIF");

    /// <summary>Bermudian dollar.</summary>
    public static readonly BachsCurrency BMD = new("BMD");

    /// <summary>Brunei dollar.</summary>
    public static readonly BachsCurrency BND = new("BND");

    /// <summary>Bolivian boliviano.</summary>
    public static readonly BachsCurrency BOB = new("BOB");

    /// <summary>Brazilian real.</summary>
    public static readonly BachsCurrency BRL = new("BRL");

    /// <summary>Bahamian dollar.</summary>
    public static readonly BachsCurrency BSD = new("BSD");

    /// <summary>Bhutanese ngultrum.</summary>
    public static readonly BachsCurrency BTN = new("BTN");

    /// <summary>Botswana pula.</summary>
    public static readonly BachsCurrency BWP = new("BWP");

    /// <summary>Belarusian ruble.</summary>
    public static readonly BachsCurrency BYN = new("BYN");

    /// <summary>Belize dollar.</summary>
    public static readonly BachsCurrency BZD = new("BZD");

    /// <summary>Canadian dollar.</summary>
    public static readonly BachsCurrency CAD = new("CAD");

    /// <summary>Congolese franc.</summary>
    public static readonly BachsCurrency CDF = new("CDF");

    /// <summary>Swiss franc.</summary>
    public static readonly BachsCurrency CHF = new("CHF");

    /// <summary>Chilean peso.</summary>
    public static readonly BachsCurrency CLP = new("CLP");

    /// <summary>Chinese yuan.</summary>
    public static readonly BachsCurrency CNY = new("CNY");

    /// <summary>Colombian peso.</summary>
    public static readonly BachsCurrency COP = new("COP");

    /// <summary>Costa Rican colón.</summary>
    public static readonly BachsCurrency CRC = new("CRC");

    /// <summary>Cuban peso.</summary>
    public static readonly BachsCurrency CUP = new("CUP");

    /// <summary>Cape Verdean escudo.</summary>
    public static readonly BachsCurrency CVE = new("CVE");

    /// <summary>Czech koruna.</summary>
    public static readonly BachsCurrency CZK = new("CZK");

    /// <summary>Djiboutian franc.</summary>
    public static readonly BachsCurrency DJF = new("DJF");

    /// <summary>Danish krone.</summary>
    public static readonly BachsCurrency DKK = new("DKK");

    /// <summary>Dominican peso.</summary>
    public static readonly BachsCurrency DOP = new("DOP");

    /// <summary>Algerian dinar.</summary>
    public static readonly BachsCurrency DZD = new("DZD");

    /// <summary>Egyptian pound.</summary>
    public static readonly BachsCurrency EGP = new("EGP");

    /// <summary>Eritrean nakfa.</summary>
    public static readonly BachsCurrency ERN = new("ERN");

    /// <summary>Ethiopian birr.</summary>
    public static readonly BachsCurrency ETB = new("ETB");

    /// <summary>Euro.</summary>
    public static readonly BachsCurrency EUR = new("EUR");

    /// <summary>Fijian dollar.</summary>
    public static readonly BachsCurrency FJD = new("FJD");

    /// <summary>Falkland Islands pound.</summary>
    public static readonly BachsCurrency FKP = new("FKP");

    /// <summary>Great British pound.</summary>
    public static readonly BachsCurrency GBP = new("GBP");

    /// <summary>Georgian lari.</summary>
    public static readonly BachsCurrency GEL = new("GEL");

    /// <summary>Ghanaian cedi.</summary>
    public static readonly BachsCurrency GHS = new("GHS");

    /// <summary>Gibraltar pound.</summary>
    public static readonly BachsCurrency GIP = new("GIP");

    /// <summary>Gambian dalasi.</summary>
    public static readonly BachsCurrency GMD = new("GMD");

    /// <summary>Guinean franc.</summary>
    public static readonly BachsCurrency GNF = new("GNF");

    /// <summary>Guatemalan quetzal.</summary>
    public static readonly BachsCurrency GTQ = new("GTQ");

    /// <summary>Guyanese dollar.</summary>
    public static readonly BachsCurrency GYD = new("GYD");

    /// <summary>Hong Kong dollar.</summary>
    public static readonly BachsCurrency HKD = new("HKD");

    /// <summary>Honduran lempira.</summary>
    public static readonly BachsCurrency HNL = new("HNL");

    /// <summary>Haitian gourde.</summary>
    public static readonly BachsCurrency HTG = new("HTG");

    /// <summary>Hungarian forint.</summary>
    public static readonly BachsCurrency HUF = new("HUF");

    /// <summary>Indonesian rupiah.</summary>
    public static readonly BachsCurrency IDR = new("IDR");

    /// <summary>Israeli new shekel.</summary>
    public static readonly BachsCurrency ILS = new("ILS");

    /// <summary>Indian rupee.</summary>
    public static readonly BachsCurrency INR = new("INR");

    /// <summary>Iraqi dinar.</summary>
    public static readonly BachsCurrency IQD = new("IQD");

    /// <summary>Iranian rial.</summary>
    public static readonly BachsCurrency IRR = new("IRR");

    /// <summary>Icelandic króna.</summary>
    public static readonly BachsCurrency ISK = new("ISK");

    /// <summary>Jamaican dollar.</summary>
    public static readonly BachsCurrency JMD = new("JMD");

    /// <summary>Jordanian dinar.</summary>
    public static readonly BachsCurrency JOD = new("JOD");

    /// <summary>Japanese yen.</summary>
    public static readonly BachsCurrency JPY = new("JPY");

    /// <summary>Kenyan shilling.</summary>
    public static readonly BachsCurrency KES = new("KES");

    /// <summary>Kyrgyzstani som.</summary>
    public static readonly BachsCurrency KGS = new("KGS");

    /// <summary>Cambodian riel.</summary>
    public static readonly BachsCurrency KHR = new("KHR");

    /// <summary>Comorian franc.</summary>
    public static readonly BachsCurrency KMF = new("KMF");

    /// <summary>North Korean won.</summary>
    public static readonly BachsCurrency KPW = new("KPW");

    /// <summary>South Korean won.</summary>
    public static readonly BachsCurrency KRW = new("KRW");

    /// <summary>Kuwaiti dinar.</summary>
    public static readonly BachsCurrency KWD = new("KWD");

    /// <summary>Cayman Islands dollar.</summary>
    public static readonly BachsCurrency KYD = new("KYD");

    /// <summary>Kazakhstani tenge.</summary>
    public static readonly BachsCurrency KZT = new("KZT");

    /// <summary>Lao kip.</summary>
    public static readonly BachsCurrency LAK = new("LAK");

    /// <summary>Lebanese pound.</summary>
    public static readonly BachsCurrency LBP = new("LBP");

    /// <summary>Sri Lankan rupee.</summary>
    public static readonly BachsCurrency LKR = new("LKR");

    /// <summary>Liberian dollar.</summary>
    public static readonly BachsCurrency LRD = new("LRD");

    /// <summary>Lesotho loti.</summary>
    public static readonly BachsCurrency LSL = new("LSL");

    /// <summary>Libyan dinar.</summary>
    public static readonly BachsCurrency LYD = new("LYD");

    /// <summary>Moroccan dirham.</summary>
    public static readonly BachsCurrency MAD = new("MAD");

    /// <summary>Moldovan leu.</summary>
    public static readonly BachsCurrency MDL = new("MDL");

    /// <summary>Malagasy ariary.</summary>
    public static readonly BachsCurrency MGA = new("MGA");

    /// <summary>Macedonian denar.</summary>
    public static readonly BachsCurrency MKD = new("MKD");

    /// <summary>Myanmar kyat.</summary>
    public static readonly BachsCurrency MMK = new("MMK");

    /// <summary>Mongolian tögrög.</summary>
    public static readonly BachsCurrency MNT = new("MNT");

    /// <summary>Macanese pataca.</summary>
    public static readonly BachsCurrency MOP = new("MOP");

    /// <summary>Mauritanian ouguiya.</summary>
    public static readonly BachsCurrency MRU = new("MRU");

    /// <summary>Mauritian rupee.</summary>
    public static readonly BachsCurrency MUR = new("MUR");

    /// <summary>Maldivian rufiyaa.</summary>
    public static readonly BachsCurrency MVR = new("MVR");

    /// <summary>Malawian kwacha.</summary>
    public static readonly BachsCurrency MWK = new("MWK");

    /// <summary>Mexican peso.</summary>
    public static readonly BachsCurrency MXN = new("MXN");

    /// <summary>Malaysian ringgit.</summary>
    public static readonly BachsCurrency MYR = new("MYR");

    /// <summary>Mozambican metical.</summary>
    public static readonly BachsCurrency MZN = new("MZN");

    /// <summary>Namibian dollar.</summary>
    public static readonly BachsCurrency NAD = new("NAD");

    /// <summary>Nigerian naira.</summary>
    public static readonly BachsCurrency NGN = new("NGN");

    /// <summary>Nicaraguan córdoba.</summary>
    public static readonly BachsCurrency NIO = new("NIO");

    /// <summary>Norwegian krone.</summary>
    public static readonly BachsCurrency NOK = new("NOK");

    /// <summary>Nepalese rupee.</summary>
    public static readonly BachsCurrency NPR = new("NPR");

    /// <summary>New Zealand dollar.</summary>
    public static readonly BachsCurrency NZD = new("NZD");

    /// <summary>Omani rial.</summary>
    public static readonly BachsCurrency OMR = new("OMR");

    /// <summary>Panamanian balboa.</summary>
    public static readonly BachsCurrency PAB = new("PAB");

    /// <summary>Peruvian sol.</summary>
    public static readonly BachsCurrency PEN = new("PEN");

    /// <summary>Papua New Guinean kina.</summary>
    public static readonly BachsCurrency PGK = new("PGK");

    /// <summary>Philippine peso.</summary>
    public static readonly BachsCurrency PHP = new("PHP");

    /// <summary>Pakistani rupee.</summary>
    public static readonly BachsCurrency PKR = new("PKR");

    /// <summary>Polish złoty.</summary>
    public static readonly BachsCurrency PLN = new("PLN");

    /// <summary>Paraguayan guaraní.</summary>
    public static readonly BachsCurrency PYG = new("PYG");

    /// <summary>Qatari riyal.</summary>
    public static readonly BachsCurrency QAR = new("QAR");

    /// <summary>Romanian leu.</summary>
    public static readonly BachsCurrency RON = new("RON");

    /// <summary>Serbian dinar.</summary>
    public static readonly BachsCurrency RSD = new("RSD");

    /// <summary>Russian ruble.</summary>
    public static readonly BachsCurrency RUB = new("RUB");

    /// <summary>Rwandan franc.</summary>
    public static readonly BachsCurrency RWF = new("RWF");

    /// <summary>Saudi riyal.</summary>
    public static readonly BachsCurrency SAR = new("SAR");

    /// <summary>Solomon Islands dollar.</summary>
    public static readonly BachsCurrency SBD = new("SBD");

    /// <summary>Seychellois rupee.</summary>
    public static readonly BachsCurrency SCR = new("SCR");

    /// <summary>Sudanese pound.</summary>
    public static readonly BachsCurrency SDG = new("SDG");

    /// <summary>Swedish krona.</summary>
    public static readonly BachsCurrency SEK = new("SEK");

    /// <summary>Singapore dollar.</summary>
    public static readonly BachsCurrency SGD = new("SGD");

    /// <summary>Saint Helena pound.</summary>
    public static readonly BachsCurrency SHP = new("SHP");

    /// <summary>Sierra Leonean leone.</summary>
    public static readonly BachsCurrency SLE = new("SLE");

    /// <summary>Somali shilling.</summary>
    public static readonly BachsCurrency SOS = new("SOS");

    /// <summary>Surinamese dollar.</summary>
    public static readonly BachsCurrency SRD = new("SRD");

    /// <summary>South Sudanese pound.</summary>
    public static readonly BachsCurrency SSP = new("SSP");

    /// <summary>São Tomé and Príncipe dobra.</summary>
    public static readonly BachsCurrency STN = new("STN");

    /// <summary>Syrian pound.</summary>
    public static readonly BachsCurrency SYP = new("SYP");

    /// <summary>Eswatini lilangeni.</summary>
    public static readonly BachsCurrency SZL = new("SZL");

    /// <summary>Thai baht.</summary>
    public static readonly BachsCurrency THB = new("THB");

    /// <summary>Tajikistani somoni.</summary>
    public static readonly BachsCurrency TJS = new("TJS");

    /// <summary>Turkmenistan manat.</summary>
    public static readonly BachsCurrency TMT = new("TMT");

    /// <summary>Tunisian dinar.</summary>
    public static readonly BachsCurrency TND = new("TND");

    /// <summary>Tongan paʻanga.</summary>
    public static readonly BachsCurrency TOP = new("TOP");

    /// <summary>Turkish lira.</summary>
    public static readonly BachsCurrency TRY = new("TRY");

    /// <summary>Trinidad and Tobago dollar.</summary>
    public static readonly BachsCurrency TTD = new("TTD");

    /// <summary>New Taiwan dollar.</summary>
    public static readonly BachsCurrency TWD = new("TWD");

    /// <summary>Tanzanian shilling.</summary>
    public static readonly BachsCurrency TZS = new("TZS");

    /// <summary>Ukrainian hryvnia.</summary>
    public static readonly BachsCurrency UAH = new("UAH");

    /// <summary>Ugandan shilling.</summary>
    public static readonly BachsCurrency UGX = new("UGX");

    /// <summary>United States dollar.</summary>
    public static readonly BachsCurrency USD = new("USD");

    /// <summary>Uruguayan peso.</summary>
    public static readonly BachsCurrency UYU = new("UYU");

    /// <summary>Uzbekistani som.</summary>
    public static readonly BachsCurrency UZS = new("UZS");

    /// <summary>Venezuelan bolívar.</summary>
    public static readonly BachsCurrency VES = new("VES");

    /// <summary>Vietnamese dong.</summary>
    public static readonly BachsCurrency VND = new("VND");

    /// <summary>Vanuatu vatu.</summary>
    public static readonly BachsCurrency VUV = new("VUV");

    /// <summary>Samoan tala.</summary>
    public static readonly BachsCurrency WST = new("WST");

    /// <summary>Central African CFA franc.</summary>
    public static readonly BachsCurrency XAF = new("XAF");

    /// <summary>East Caribbean dollar.</summary>
    public static readonly BachsCurrency XCD = new("XCD");

    /// <summary>Caribbean guilder.</summary>
    public static readonly BachsCurrency XCG = new("XCG");

    /// <summary>West African CFA franc.</summary>
    public static readonly BachsCurrency XOF = new("XOF");

    /// <summary>CFP franc.</summary>
    public static readonly BachsCurrency XPF = new("XPF");

    /// <summary>Yemeni rial.</summary>
    public static readonly BachsCurrency YER = new("YER");

    /// <summary>South African rand.</summary>
    public static readonly BachsCurrency ZAR = new("ZAR");

    /// <summary>Zambian kwacha.</summary>
    public static readonly BachsCurrency ZMW = new("ZMW");

    /// <summary>Zimbabwe Gold.</summary>
    public static readonly BachsCurrency ZWG = new("ZWG");

    // ---------------- Crypto currencies ----------------

    /// <summary>Cardano on the Cardano blockchain.</summary>
    public static readonly BachsCurrency ADA_CARDANO = new("ADA_CARDANO");

    /// <summary>Aptos on the Aptos blockchain.</summary>
    public static readonly BachsCurrency APT_APTOS = new("APT_APTOS");

    /// <summary>Arbitrum on the Arbitrum One network.</summary>
    public static readonly BachsCurrency ARB_ARBITRUM = new("ARB_ARBITRUM");

    /// <summary>Cosmos on the Cosmos Hub.</summary>
    public static readonly BachsCurrency ATOM_COSMOS = new("ATOM_COSMOS");

    /// <summary>Avalanche on the Avalanche C-Chain.</summary>
    public static readonly BachsCurrency AVAX_AVAXC = new("AVAX_AVAXC");

    /// <summary>Bitcoin Cash on the Bitcoin Cash blockchain.</summary>
    public static readonly BachsCurrency BCH_BCH = new("BCH_BCH");

    /// <summary>BNB on the BNB Smart Chain (BEP-20).</summary>
    public static readonly BachsCurrency BNB_BEP20 = new("BNB_BEP20");

    /// <summary>Bitcoin on the Bitcoin blockchain.</summary>
    public static readonly BachsCurrency BTC_BTC = new("BTC_BTC");

    /// <summary>Bitcoin on the Lightning Network.</summary>
    public static readonly BachsCurrency BTC_LIGHTNING = new("BTC_LIGHTNING");

    /// <summary>Celo on the Celo blockchain.</summary>
    public static readonly BachsCurrency CELO_CELO = new("CELO_CELO");

    /// <summary>Celo Dollar on the Celo blockchain.</summary>
    public static readonly BachsCurrency CUSD_CELO = new("CUSD_CELO");

    /// <summary>Dai on the Base network.</summary>
    public static readonly BachsCurrency DAI_BASE = new("DAI_BASE");

    /// <summary>Dai on the Ethereum network (ERC-20).</summary>
    public static readonly BachsCurrency DAI_ERC20 = new("DAI_ERC20");

    /// <summary>Dai on the Polygon network.</summary>
    public static readonly BachsCurrency DAI_POLYGON = new("DAI_POLYGON");

    /// <summary>Dogecoin on the Dogecoin blockchain.</summary>
    public static readonly BachsCurrency DOGE_DOGE = new("DOGE_DOGE");

    /// <summary>Polkadot on the Polkadot network.</summary>
    public static readonly BachsCurrency DOT_POLKADOT = new("DOT_POLKADOT");

    /// <summary>Ethereum on the Arbitrum One network.</summary>
    public static readonly BachsCurrency ETH_ARBITRUM = new("ETH_ARBITRUM");

    /// <summary>Ethereum on the Base network.</summary>
    public static readonly BachsCurrency ETH_BASE = new("ETH_BASE");

    /// <summary>Ethereum on the Ethereum blockchain.</summary>
    public static readonly BachsCurrency ETH_ETH = new("ETH_ETH");

    /// <summary>Ethereum on the Optimism network.</summary>
    public static readonly BachsCurrency ETH_OPTIMISM = new("ETH_OPTIMISM");

    /// <summary>Euro Coin on the Base network.</summary>
    public static readonly BachsCurrency EURC_BASE = new("EURC_BASE");

    /// <summary>Euro Coin on the Ethereum network (ERC-20).</summary>
    public static readonly BachsCurrency EURC_ERC20 = new("EURC_ERC20");

    /// <summary>Chainlink on the Ethereum network (ERC-20).</summary>
    public static readonly BachsCurrency LINK_ERC20 = new("LINK_ERC20");

    /// <summary>Litecoin on the Litecoin blockchain.</summary>
    public static readonly BachsCurrency LTC_LTC = new("LTC_LTC");

    /// <summary>NEAR on the NEAR Protocol blockchain.</summary>
    public static readonly BachsCurrency NEAR_NEAR = new("NEAR_NEAR");

    /// <summary>Optimism on the Optimism network.</summary>
    public static readonly BachsCurrency OP_OPTIMISM = new("OP_OPTIMISM");

    /// <summary>POL (formerly MATIC) on the Polygon network.</summary>
    public static readonly BachsCurrency POL_POLYGON = new("POL_POLYGON");

    /// <summary>PayPal USD on the Ethereum network (ERC-20).</summary>
    public static readonly BachsCurrency PYUSD_ERC20 = new("PYUSD_ERC20");

    /// <summary>PayPal USD on the Solana blockchain.</summary>
    public static readonly BachsCurrency PYUSD_SOL = new("PYUSD_SOL");

    /// <summary>Shiba Inu on the Ethereum network (ERC-20).</summary>
    public static readonly BachsCurrency SHIB_ERC20 = new("SHIB_ERC20");

    /// <summary>Solana on the Solana blockchain.</summary>
    public static readonly BachsCurrency SOL_SOL = new("SOL_SOL");

    /// <summary>Sui on the Sui blockchain.</summary>
    public static readonly BachsCurrency SUI_SUI = new("SUI_SUI");

    /// <summary>Toncoin on the TON blockchain.</summary>
    public static readonly BachsCurrency TON_TON = new("TON_TON");

    /// <summary>TRON on the TRC-20 network.</summary>
    public static readonly BachsCurrency TRX_TRC20 = new("TRX_TRC20");

    /// <summary>USD Coin on the Arbitrum One network.</summary>
    public static readonly BachsCurrency USDC_ARBITRUM = new("USDC_ARBITRUM");

    /// <summary>USD Coin on the Avalanche C-Chain.</summary>
    public static readonly BachsCurrency USDC_AVAXC = new("USDC_AVAXC");

    /// <summary>USD Coin on the Base network.</summary>
    public static readonly BachsCurrency USDC_BASE = new("USDC_BASE");

    /// <summary>USD Coin on the BNB Smart Chain (BEP-20).</summary>
    public static readonly BachsCurrency USDC_BEP20 = new("USDC_BEP20");

    /// <summary>USD Coin on the Celo blockchain.</summary>
    public static readonly BachsCurrency USDC_CELO = new("USDC_CELO");

    /// <summary>USD Coin on the Ethereum network (ERC-20).</summary>
    public static readonly BachsCurrency USDC_ERC20 = new("USDC_ERC20");

    /// <summary>USD Coin on the Optimism network.</summary>
    public static readonly BachsCurrency USDC_OPTIMISM = new("USDC_OPTIMISM");

    /// <summary>USD Coin on the Polygon network.</summary>
    public static readonly BachsCurrency USDC_POLYGON = new("USDC_POLYGON");

    /// <summary>USD Coin on the Solana blockchain.</summary>
    public static readonly BachsCurrency USDC_SOL = new("USDC_SOL");

    /// <summary>USD Coin on the Stellar network.</summary>
    public static readonly BachsCurrency USDC_STELLAR = new("USDC_STELLAR");

    /// <summary>USD Coin on the TRON network (TRC-20).</summary>
    public static readonly BachsCurrency USDC_TRC20 = new("USDC_TRC20");

    /// <summary>Tether on the Arbitrum One network.</summary>
    public static readonly BachsCurrency USDT_ARBITRUM = new("USDT_ARBITRUM");

    /// <summary>Tether on the Avalanche C-Chain.</summary>
    public static readonly BachsCurrency USDT_AVAXC = new("USDT_AVAXC");

    /// <summary>Tether on the BNB Smart Chain (BEP-20).</summary>
    public static readonly BachsCurrency USDT_BEP20 = new("USDT_BEP20");

    /// <summary>Tether on the Celo blockchain.</summary>
    public static readonly BachsCurrency USDT_CELO = new("USDT_CELO");

    /// <summary>Tether on the Ethereum network (ERC-20).</summary>
    public static readonly BachsCurrency USDT_ERC20 = new("USDT_ERC20");

    /// <summary>Tether on the Optimism network.</summary>
    public static readonly BachsCurrency USDT_OPTIMISM = new("USDT_OPTIMISM");

    /// <summary>Tether on the Polygon network.</summary>
    public static readonly BachsCurrency USDT_POLYGON = new("USDT_POLYGON");

    /// <summary>Tether on the Solana blockchain.</summary>
    public static readonly BachsCurrency USDT_SOL = new("USDT_SOL");

    /// <summary>Tether on the TON blockchain.</summary>
    public static readonly BachsCurrency USDT_TON = new("USDT_TON");

    /// <summary>Tether on the TRON network (TRC-20).</summary>
    public static readonly BachsCurrency USDT_TRC20 = new("USDT_TRC20");

    /// <summary>Stellar Lumens on the Stellar network.</summary>
    public static readonly BachsCurrency XLM_XLM = new("XLM_XLM");

    /// <summary>Monero on the Monero blockchain.</summary>
    public static readonly BachsCurrency XMR_XMR = new("XMR_XMR");

    /// <summary>XRP on the XRP Ledger.</summary>
    public static readonly BachsCurrency XRP_XRP = new("XRP_XRP");

    /// <summary>Parses a currency code string, returning <see cref="Unknown"/> for null or whitespace.</summary>
    public static BachsCurrency Parse(string? code) => new(code);

    /// <summary>Case-insensitive equality comparison on the currency code.</summary>
    public bool Equals(BachsCurrency other) =>
        string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

    /// <inheritdoc/>
    public override string ToString() => Code;

    /// <summary>Implicitly converts a currency code string to <see cref="BachsCurrency"/>.</summary>
    public static implicit operator BachsCurrency(string? code) => new(code);

    /// <summary>Implicitly converts a <see cref="BachsCurrency"/> to its code string.</summary>
    public static implicit operator string(BachsCurrency currency) => currency.Code;
}
