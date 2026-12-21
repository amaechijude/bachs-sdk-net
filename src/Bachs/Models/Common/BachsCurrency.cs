using System.Text.Json.Serialization;
using Bachs.Serialization;

namespace Bachs.Models.Common;

/// <summary>
/// Represents the supported currencies for billing and payments.
/// Fiat members use ISO 4217 codes; crypto members use SYMBOL_NETWORK.
/// </summary>
[JsonConverter(typeof(BachsCurrencyEnumConverter))]
public enum BachsCurrency
{
    /// <summary>Fallback for any code that is not recognised.</summary>
    Unknown = 0,

    // ---------------- Fiat currencies (ISO 4217) ----------------

    /// <summary>United Arab Emirates dirham.</summary>
    AED,

    /// <summary>Afghan afghani.</summary>
    AFN,

    /// <summary>Albanian lek.</summary>
    ALL,

    /// <summary>Armenian dram.</summary>
    AMD,

    /// <summary>Netherlands Antillean guilder (legacy, replaced by XCG).</summary>
    ANG,

    /// <summary>Angolan kwanza.</summary>
    AOA,

    /// <summary>Argentine peso.</summary>
    ARS,

    /// <summary>Australian dollar.</summary>
    AUD,

    /// <summary>Aruban florin.</summary>
    AWG,

    /// <summary>Azerbaijani manat.</summary>
    AZN,

    /// <summary>Bosnia and Herzegovina convertible mark.</summary>
    BAM,

    /// <summary>Barbadian dollar.</summary>
    BBD,

    /// <summary>Bangladeshi taka.</summary>
    BDT,

    /// <summary>Bulgarian lev (legacy, replaced by EUR).</summary>
    BGN,

    /// <summary>Bahraini dinar.</summary>
    BHD,

    /// <summary>Burundian franc.</summary>
    BIF,

    /// <summary>Bermudian dollar.</summary>
    BMD,

    /// <summary>Brunei dollar.</summary>
    BND,

    /// <summary>Bolivian boliviano.</summary>
    BOB,

    /// <summary>Brazilian real.</summary>
    BRL,

    /// <summary>Bahamian dollar.</summary>
    BSD,

    /// <summary>Bhutanese ngultrum.</summary>
    BTN,

    /// <summary>Botswana pula.</summary>
    BWP,

    /// <summary>Belarusian ruble.</summary>
    BYN,

    /// <summary>Belize dollar.</summary>
    BZD,

    /// <summary>Canadian dollar.</summary>
    CAD,

    /// <summary>Congolese franc.</summary>
    CDF,

    /// <summary>Swiss franc.</summary>
    CHF,

    /// <summary>Chilean peso.</summary>
    CLP,

    /// <summary>Chinese yuan.</summary>
    CNY,

    /// <summary>Colombian peso.</summary>
    COP,

    /// <summary>Costa Rican colón.</summary>
    CRC,

    /// <summary>Cuban peso.</summary>
    CUP,

    /// <summary>Cape Verdean escudo.</summary>
    CVE,

    /// <summary>Czech koruna.</summary>
    CZK,

    /// <summary>Djiboutian franc.</summary>
    DJF,

    /// <summary>Danish krone.</summary>
    DKK,

    /// <summary>Dominican peso.</summary>
    DOP,

    /// <summary>Algerian dinar.</summary>
    DZD,

    /// <summary>Egyptian pound.</summary>
    EGP,

    /// <summary>Eritrean nakfa.</summary>
    ERN,

    /// <summary>Ethiopian birr.</summary>
    ETB,

    /// <summary>Euro.</summary>
    EUR,

    /// <summary>Fijian dollar.</summary>
    FJD,

    /// <summary>Falkland Islands pound.</summary>
    FKP,

    /// <summary>Great British pound.</summary>
    GBP,

    /// <summary>Georgian lari.</summary>
    GEL,

    /// <summary>Ghanaian cedi.</summary>
    GHS,

    /// <summary>Gibraltar pound.</summary>
    GIP,

    /// <summary>Gambian dalasi.</summary>
    GMD,

    /// <summary>Guinean franc.</summary>
    GNF,

    /// <summary>Guatemalan quetzal.</summary>
    GTQ,

    /// <summary>Guyanese dollar.</summary>
    GYD,

    /// <summary>Hong Kong dollar.</summary>
    HKD,

    /// <summary>Honduran lempira.</summary>
    HNL,

    /// <summary>Haitian gourde.</summary>
    HTG,

    /// <summary>Hungarian forint.</summary>
    HUF,

    /// <summary>Indonesian rupiah.</summary>
    IDR,

    /// <summary>Israeli new shekel.</summary>
    ILS,

    /// <summary>Indian rupee.</summary>
    INR,

    /// <summary>Iraqi dinar.</summary>
    IQD,

    /// <summary>Iranian rial.</summary>
    IRR,

    /// <summary>Icelandic króna.</summary>
    ISK,

    /// <summary>Jamaican dollar.</summary>
    JMD,

    /// <summary>Jordanian dinar.</summary>
    JOD,

    /// <summary>Japanese yen.</summary>
    JPY,

    /// <summary>Kenyan shilling.</summary>
    KES,

    /// <summary>Kyrgyzstani som.</summary>
    KGS,

    /// <summary>Cambodian riel.</summary>
    KHR,

    /// <summary>Comorian franc.</summary>
    KMF,

    /// <summary>North Korean won.</summary>
    KPW,

    /// <summary>South Korean won.</summary>
    KRW,

    /// <summary>Kuwaiti dinar.</summary>
    KWD,

    /// <summary>Cayman Islands dollar.</summary>
    KYD,

    /// <summary>Kazakhstani tenge.</summary>
    KZT,

    /// <summary>Lao kip.</summary>
    LAK,

    /// <summary>Lebanese pound.</summary>
    LBP,

    /// <summary>Sri Lankan rupee.</summary>
    LKR,

    /// <summary>Liberian dollar.</summary>
    LRD,

    /// <summary>Lesotho loti.</summary>
    LSL,

    /// <summary>Libyan dinar.</summary>
    LYD,

    /// <summary>Moroccan dirham.</summary>
    MAD,

    /// <summary>Moldovan leu.</summary>
    MDL,

    /// <summary>Malagasy ariary.</summary>
    MGA,

    /// <summary>Macedonian denar.</summary>
    MKD,

    /// <summary>Myanmar kyat.</summary>
    MMK,

    /// <summary>Mongolian tögrög.</summary>
    MNT,

    /// <summary>Macanese pataca.</summary>
    MOP,

    /// <summary>Mauritanian ouguiya.</summary>
    MRU,

    /// <summary>Mauritian rupee.</summary>
    MUR,

    /// <summary>Maldivian rufiyaa.</summary>
    MVR,

    /// <summary>Malawian kwacha.</summary>
    MWK,

    /// <summary>Mexican peso.</summary>
    MXN,

    /// <summary>Malaysian ringgit.</summary>
    MYR,

    /// <summary>Mozambican metical.</summary>
    MZN,

    /// <summary>Namibian dollar.</summary>
    NAD,

    /// <summary>Nigerian naira.</summary>
    NGN,

    /// <summary>Nicaraguan córdoba.</summary>
    NIO,

    /// <summary>Norwegian krone.</summary>
    NOK,

    /// <summary>Nepalese rupee.</summary>
    NPR,

    /// <summary>New Zealand dollar.</summary>
    NZD,

    /// <summary>Omani rial.</summary>
    OMR,

    /// <summary>Panamanian balboa.</summary>
    PAB,

    /// <summary>Peruvian sol.</summary>
    PEN,

    /// <summary>Papua New Guinean kina.</summary>
    PGK,

    /// <summary>Philippine peso.</summary>
    PHP,

    /// <summary>Pakistani rupee.</summary>
    PKR,

    /// <summary>Polish złoty.</summary>
    PLN,

    /// <summary>Paraguayan guaraní.</summary>
    PYG,

    /// <summary>Qatari riyal.</summary>
    QAR,

    /// <summary>Romanian leu.</summary>
    RON,

    /// <summary>Serbian dinar.</summary>
    RSD,

    /// <summary>Russian ruble.</summary>
    RUB,

    /// <summary>Rwandan franc.</summary>
    RWF,

    /// <summary>Saudi riyal.</summary>
    SAR,

    /// <summary>Solomon Islands dollar.</summary>
    SBD,

    /// <summary>Seychellois rupee.</summary>
    SCR,

    /// <summary>Sudanese pound.</summary>
    SDG,

    /// <summary>Swedish krona.</summary>
    SEK,

    /// <summary>Singapore dollar.</summary>
    SGD,

    /// <summary>Saint Helena pound.</summary>
    SHP,

    /// <summary>Sierra Leonean leone.</summary>
    SLE,

    /// <summary>Somali shilling.</summary>
    SOS,

    /// <summary>Surinamese dollar.</summary>
    SRD,

    /// <summary>South Sudanese pound.</summary>
    SSP,

    /// <summary>São Tomé and Príncipe dobra.</summary>
    STN,

    /// <summary>Syrian pound.</summary>
    SYP,

    /// <summary>Eswatini lilangeni.</summary>
    SZL,

    /// <summary>Thai baht.</summary>
    THB,

    /// <summary>Tajikistani somoni.</summary>
    TJS,

    /// <summary>Turkmenistan manat.</summary>
    TMT,

    /// <summary>Tunisian dinar.</summary>
    TND,

    /// <summary>Tongan paʻanga.</summary>
    TOP,

    /// <summary>Turkish lira.</summary>
    TRY,

    /// <summary>Trinidad and Tobago dollar.</summary>
    TTD,

    /// <summary>New Taiwan dollar.</summary>
    TWD,

    /// <summary>Tanzanian shilling.</summary>
    TZS,

    /// <summary>Ukrainian hryvnia.</summary>
    UAH,

    /// <summary>Ugandan shilling.</summary>
    UGX,

    /// <summary>United States dollar.</summary>
    USD,

    /// <summary>Uruguayan peso.</summary>
    UYU,

    /// <summary>Uzbekistani som.</summary>
    UZS,

    /// <summary>Venezuelan bolívar.</summary>
    VES,

    /// <summary>Vietnamese dong.</summary>
    VND,

    /// <summary>Vanuatu vatu.</summary>
    VUV,

    /// <summary>Samoan tala.</summary>
    WST,

    /// <summary>Central African CFA franc.</summary>
    XAF,

    /// <summary>East Caribbean dollar.</summary>
    XCD,

    /// <summary>Caribbean guilder.</summary>
    XCG,

    /// <summary>West African CFA franc.</summary>
    XOF,

    // /// <summary>CFP franc.</summary>
    XPF,

    /// <summary>Yemeni rial.</summary>
    YER,

    /// <summary>South African rand.</summary>
    ZAR,

    /// <summary>Zambian kwacha.</summary>
    ZMW,

    /// <summary>Zimbabwe Gold.</summary>
    ZWG,

    // ---------------- Crypto currencies ----------------

    /// <summary>Cardano on the Cardano blockchain.</summary>
    ADA_CARDANO,

    /// <summary>Aptos on the Aptos blockchain.</summary>
    APT_APTOS,

    /// <summary>Arbitrum on the Arbitrum One network.</summary>
    ARB_ARBITRUM,

    /// <summary>Cosmos on the Cosmos Hub.</summary>
    ATOM_COSMOS,

    /// <summary>Avalanche on the Avalanche C-Chain.</summary>
    AVAX_AVAXC,

    /// <summary>Bitcoin Cash on the Bitcoin Cash blockchain.</summary>
    BCH_BCH,

    /// <summary>BNB on the BNB Smart Chain (BEP-20).</summary>
    BNB_BEP20,

    /// <summary>Bitcoin on the Bitcoin blockchain.</summary>
    BTC_BTC,

    /// <summary>Bitcoin on the Lightning Network.</summary>
    BTC_LIGHTNING,

    /// <summary>Celo on the Celo blockchain.</summary>
    CELO_CELO,

    /// <summary>Celo Dollar on the Celo blockchain.</summary>
    CUSD_CELO,

    /// <summary>Dai on the Base network.</summary>
    DAI_BASE,

    /// <summary>Dai on the Ethereum network (ERC-20).</summary>
    DAI_ERC20,

    /// <summary>Dai on the Polygon network.</summary>
    DAI_POLYGON,

    /// <summary>Dogecoin on the Dogecoin blockchain.</summary>
    DOGE_DOGE,

    /// <summary>Polkadot on the Polkadot network.</summary>
    DOT_POLKADOT,

    /// <summary>Ethereum on the Arbitrum One network.</summary>
    ETH_ARBITRUM,

    /// <summary>Ethereum on the Base network.</summary>
    ETH_BASE,

    /// <summary>Ethereum on the Ethereum blockchain.</summary>
    ETH_ETH,

    /// <summary>Ethereum on the Optimism network.</summary>
    ETH_OPTIMISM,

    /// <summary>Euro Coin on the Base network.</summary>
    EURC_BASE,

    /// <summary>Euro Coin on the Ethereum network (ERC-20).</summary>
    EURC_ERC20,

    /// <summary>Chainlink on the Ethereum network (ERC-20).</summary>
    LINK_ERC20,

    /// <summary>Litecoin on the Litecoin blockchain.</summary>
    LTC_LTC,

    /// <summary>NEAR on the NEAR Protocol blockchain.</summary>
    NEAR_NEAR,

    /// <summary>Optimism on the Optimism network.</summary>
    OP_OPTIMISM,

    /// <summary>POL (formerly MATIC) on the Polygon network.</summary>
    POL_POLYGON,

    /// <summary>PayPal USD on the Ethereum network (ERC-20).</summary>
    PYUSD_ERC20,

    /// <summary>PayPal USD on the Solana blockchain.</summary>
    PYUSD_SOL,

    /// <summary>Shiba Inu on the Ethereum network (ERC-20).</summary>
    SHIB_ERC20,

    /// <summary>Solana on the Solana blockchain.</summary>
    SOL_SOL,

    /// <summary>Sui on the Sui blockchain.</summary>
    SUI_SUI,

    /// <summary>Toncoin on the TON blockchain.</summary>
    TON_TON,

    /// <summary>TRON on the TRC-20 network.</summary>
    TRX_TRC20,

    /// <summary>USD Coin on the Arbitrum One network.</summary>
    USDC_ARBITRUM,

    /// <summary>USD Coin on the Avalanche C-Chain.</summary>
    USDC_AVAXC,

    /// <summary>USD Coin on the Base network.</summary>
    USDC_BASE,

    /// <summary>USD Coin on the BNB Smart Chain (BEP-20).</summary>
    USDC_BEP20,

    /// <summary>USD Coin on the Celo blockchain.</summary>
    USDC_CELO,

    /// <summary>USD Coin on the Ethereum network (ERC-20).</summary>
    USDC_ERC20,

    /// <summary>USD Coin on the Optimism network.</summary>
    USDC_OPTIMISM,

    /// <summary>USD Coin on the Polygon network.</summary>
    USDC_POLYGON,

    /// <summary>USD Coin on the Solana blockchain.</summary>
    USDC_SOL,

    /// <summary>USD Coin on the Stellar network.</summary>
    USDC_STELLAR,

    /// <summary>USD Coin on the TRON network (TRC-20).</summary>
    USDC_TRC20,

    /// <summary>Tether on the Arbitrum One network.</summary>
    USDT_ARBITRUM,

    /// <summary>Tether on the Avalanche C-Chain.</summary>
    USDT_AVAXC,

    /// <summary>Tether on the BNB Smart Chain (BEP-20).</summary>
    USDT_BEP20,

    /// <summary>Tether on the Celo blockchain.</summary>
    USDT_CELO,

    /// <summary>Tether on the Ethereum network (ERC-20).</summary>
    USDT_ERC20,

    /// <summary>Tether on the Optimism network.</summary>
    USDT_OPTIMISM,

    /// <summary>Tether on the Polygon network.</summary>
    USDT_POLYGON,

    /// <summary>Tether on the Solana blockchain.</summary>
    USDT_SOL,

    /// <summary>Tether on the TON blockchain.</summary>
    USDT_TON,

    /// <summary>Tether on the TRON network (TRC-20).</summary>
    USDT_TRC20,

    /// <summary>Stellar Lumens on the Stellar network.</summary>
    XLM_XLM,

    /// <summary>Monero on the Monero blockchain.</summary>
    XMR_XMR,

    /// <summary>XRP on the XRP Ledger.</summary>
    XRP_XRP,
}
