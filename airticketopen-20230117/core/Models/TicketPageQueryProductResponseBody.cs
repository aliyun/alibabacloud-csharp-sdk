// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TicketPageQueryProductResponseBody : TeaModel {
        /// <summary>
        /// <para>The data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TicketPageQueryProductResponseBodyData Data { get; set; }
        public class TicketPageQueryProductResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The product list.</para>
            /// </summary>
            [NameInMap("Products")]
            [Validation(Required=false)]
            public List<TicketPageQueryProductResponseBodyDataProducts> Products { get; set; }
            public class TicketPageQueryProductResponseBodyDataProducts : TeaModel {
                /// <summary>
                /// <para>The booking type. Valid values: 1: Validity period type. 2: Reservation type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("BookingType")]
                [Validation(Required=false)]
                public int? BookingType { get; set; }

                /// <summary>
                /// <para>The product purchase rules.</para>
                /// </summary>
                [NameInMap("BuyRule")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsBuyRule BuyRule { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsBuyRule : TeaModel {
                    /// <summary>
                    /// <para>The advance purchase time rule.</para>
                    /// </summary>
                    [NameInMap("AheadBuyTimePointRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsBuyRuleAheadBuyTimePointRule AheadBuyTimePointRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsBuyRuleAheadBuyTimePointRule : TeaModel {
                        /// <summary>
                        /// <para>The anchor type. Valid values: 1: Fixed time. 2: Selected travel date. 3: Ticketing time. 4: Expiration date.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Anchor")]
                        [Validation(Required=false)]
                        public int? Anchor { get; set; }

                        /// <summary>
                        /// <para>The fixed time. This parameter is required when Anchor is set to 1. Format: yyyy-MM-dd.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-01-01</para>
                        /// </summary>
                        [NameInMap("FixedTime")]
                        [Validation(Required=false)]
                        public string FixedTime { get; set; }

                        /// <summary>
                        /// <para>The time of the day for the offset. Format: HH:MM.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>18:00</para>
                        /// </summary>
                        [NameInMap("OffsetDayOfTime")]
                        [Validation(Required=false)]
                        public string OffsetDayOfTime { get; set; }

                        /// <summary>
                        /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: Days. 2: Hours. 3: Minutes.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("OffsetUnit")]
                        [Validation(Required=false)]
                        public int? OffsetUnit { get; set; }

                        /// <summary>
                        /// <para>The offset value.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("OffsetValue")]
                        [Validation(Required=false)]
                        public int? OffsetValue { get; set; }

                    }

                    /// <summary>
                    /// <para>The contact rules.</para>
                    /// </summary>
                    [NameInMap("ContactRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsBuyRuleContactRule ContactRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsBuyRuleContactRule : TeaModel {
                        /// <summary>
                        /// <para>The contact field rules.</para>
                        /// </summary>
                        [NameInMap("ContactFieldRule")]
                        [Validation(Required=false)]
                        public TicketPageQueryProductResponseBodyDataProductsBuyRuleContactRuleContactFieldRule ContactFieldRule { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsBuyRuleContactRuleContactFieldRule : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether an identity document is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Certificate")]
                            [Validation(Required=false)]
                            public bool? Certificate { get; set; }

                            /// <summary>
                            /// <para>The supported identity document types. Valid values: 1: ID card. 2: Passport. 3: Student ID card. 4: Military ID card. 5: Home Return Permit. 6: Mainland Travel Permit for Taiwan Residents. 7: Exit-Entry Permit for Travelling to and from Hong Kong and Macao. 8: International Seafarer Certificate. 9: Foreign Permanent Resident ID Card. 10: Police Officer Certificate. 11: Soldier Certificate. 12: Exit-Entry Permit for Travelling to and from Taiwan. 13: Entry Permit for Taiwan. 14: Household Register. 15: Birth Certificate. 16: Driver&quot;s License. 17: Residence Permit for Hong Kong and Macao Residents. 18: Residence Permit for Taiwan Residents. 1000: Other.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>[1, 2]</para>
                            /// </summary>
                            [NameInMap("CertificateTypes")]
                            [Validation(Required=false)]
                            public List<int?> CertificateTypes { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the international dialing code is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("DialingCode")]
                            [Validation(Required=false)]
                            public bool? DialingCode { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the email address is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Email")]
                            [Validation(Required=false)]
                            public bool? Email { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the last name in English is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("FirstName")]
                            [Validation(Required=false)]
                            public bool? FirstName { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the first name in English is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("LastName")]
                            [Validation(Required=false)]
                            public bool? LastName { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the mobile phone number is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Mobile")]
                            [Validation(Required=false)]
                            public bool? Mobile { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the name is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Name")]
                            [Validation(Required=false)]
                            public bool? Name { get; set; }

                        }

                    }

                    /// <summary>
                    /// <para>The cross-order purchase quantity limit rules.</para>
                    /// </summary>
                    [NameInMap("CrossOrderBuyQuantityLimitRules")]
                    [Validation(Required=false)]
                    public List<TicketPageQueryProductResponseBodyDataProductsBuyRuleCrossOrderBuyQuantityLimitRules> CrossOrderBuyQuantityLimitRules { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsBuyRuleCrossOrderBuyQuantityLimitRules : TeaModel {
                        /// <summary>
                        /// <para>The limit day type. Valid values: 1: Order date. 2: Travel date.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("LimitDayType")]
                        [Validation(Required=false)]
                        public int? LimitDayType { get; set; }

                        /// <summary>
                        /// <para>The number of limit days, specified when the limit period is set to custom days.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>7</para>
                        /// </summary>
                        [NameInMap("LimitDays")]
                        [Validation(Required=false)]
                        public int? LimitDays { get; set; }

                        /// <summary>
                        /// <para>The limit period. Valid values: 1: Current day. 2: Current week. 3: Current month. 4: Current quarter. 5: Current year. 6: Custom days.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("LimitPeriod")]
                        [Validation(Required=false)]
                        public int? LimitPeriod { get; set; }

                        /// <summary>
                        /// <para>The limit quantity type. Valid values: 1: Number of orders. 2: Number of copies.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("LimitQuantityType")]
                        [Validation(Required=false)]
                        public int? LimitQuantityType { get; set; }

                        /// <summary>
                        /// <para>The limit type. Valid values: 1: ID card. 2: Mobile phone number.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("LimitType")]
                        [Validation(Required=false)]
                        public int? LimitType { get; set; }

                        /// <summary>
                        /// <para>The maximum purchase quantity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>5</para>
                        /// </summary>
                        [NameInMap("MaxBuyQuantity")]
                        [Validation(Required=false)]
                        public int? MaxBuyQuantity { get; set; }

                    }

                    /// <summary>
                    /// <para>The per-order purchase quantity limit rule.</para>
                    /// </summary>
                    [NameInMap("PerOrderBuyQuantityLimitRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsBuyRulePerOrderBuyQuantityLimitRule PerOrderBuyQuantityLimitRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsBuyRulePerOrderBuyQuantityLimitRule : TeaModel {
                        /// <summary>
                        /// <para>The maximum purchase quantity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("MaxBuyQuantity")]
                        [Validation(Required=false)]
                        public int? MaxBuyQuantity { get; set; }

                        /// <summary>
                        /// <para>The minimum purchase quantity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("MinBuyQuantity")]
                        [Validation(Required=false)]
                        public int? MinBuyQuantity { get; set; }

                    }

                    /// <summary>
                    /// <para>The traveler rules.</para>
                    /// </summary>
                    [NameInMap("TravelerRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRule TravelerRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRule : TeaModel {
                        /// <summary>
                        /// <para>The passenger group restriction rules.</para>
                        /// </summary>
                        [NameInMap("CrowdLimitRules")]
                        [Validation(Required=false)]
                        public List<TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleCrowdLimitRules> CrowdLimitRules { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleCrowdLimitRules : TeaModel {
                            /// <summary>
                            /// <para>The base time type for age calculation. Valid values: 1: Order placement date. 2: Travel date.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2</para>
                            /// </summary>
                            [NameInMap("AgeBaseTimeType")]
                            [Validation(Required=false)]
                            public int? AgeBaseTimeType { get; set; }

                            /// <summary>
                            /// <para>The age calculation method. Valid values: 1: By birthday. 2: By year.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("AgeCalculateType")]
                            [Validation(Required=false)]
                            public int? AgeCalculateType { get; set; }

                            /// <summary>
                            /// <para>The maximum age for the restriction range. A null value indicates no limit.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>65</para>
                            /// </summary>
                            [NameInMap("AgeMax")]
                            [Validation(Required=false)]
                            public int? AgeMax { get; set; }

                            /// <summary>
                            /// <para>The minimum age for the restriction range. A null value indicates no limit.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18</para>
                            /// </summary>
                            [NameInMap("AgeMin")]
                            [Validation(Required=false)]
                            public int? AgeMin { get; set; }

                            /// <summary>
                            /// <para>The name of the passenger group.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>Adult ticket</para>
                            /// </summary>
                            [NameInMap("Name")]
                            [Validation(Required=false)]
                            public string Name { get; set; }

                        }

                        /// <summary>
                        /// <para>The quantity limits for passenger groups.</para>
                        /// </summary>
                        [NameInMap("CrowdQuantityLimits")]
                        [Validation(Required=false)]
                        public List<TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleCrowdQuantityLimits> CrowdQuantityLimits { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleCrowdQuantityLimits : TeaModel {
                            /// <summary>
                            /// <para>The name of the passenger group.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>Adult ticket</para>
                            /// </summary>
                            [NameInMap("Name")]
                            [Validation(Required=false)]
                            public string Name { get; set; }

                            /// <summary>
                            /// <para>The quantity limits for passenger groups.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2</para>
                            /// </summary>
                            [NameInMap("Quantity")]
                            [Validation(Required=false)]
                            public int? Quantity { get; set; }

                        }

                        /// <summary>
                        /// <para>Specifies whether traveler information is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("NeedFillTraveler")]
                        [Validation(Required=false)]
                        public bool? NeedFillTraveler { get; set; }

                        /// <summary>
                        /// <para>The traveler field rules.</para>
                        /// </summary>
                        [NameInMap("TravelerFieldRule")]
                        [Validation(Required=false)]
                        public TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleTravelerFieldRule TravelerFieldRule { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleTravelerFieldRule : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether the date of birth is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Birthday")]
                            [Validation(Required=false)]
                            public bool? Birthday { get; set; }

                            /// <summary>
                            /// <para>Specifies whether an identity document is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Certificate")]
                            [Validation(Required=false)]
                            public bool? Certificate { get; set; }

                            /// <summary>
                            /// <para>The supported identity document types. Valid values: 1: ID card. 2: Passport. 3: Student ID card. 4: Military ID card. 5: Home Return Permit. 6: Mainland Travel Permit for Taiwan Residents. 7: Exit-Entry Permit for Travelling to and from Hong Kong and Macao. 8: International Seafarer Certificate. 9: Foreign Permanent Resident ID Card. 10: Police Officer Certificate. 11: Soldier Certificate. 12: Exit-Entry Permit for Travelling to and from Taiwan. 13: Entry Permit for Taiwan. 14: Household Register. 15: Birth Certificate. 16: Driver&quot;s License. 17: Residence Permit for Hong Kong and Macao Residents. 18: Residence Permit for Taiwan Residents. 1000: Other.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>[1, 2]</para>
                            /// </summary>
                            [NameInMap("CertificateTypes")]
                            [Validation(Required=false)]
                            public List<int?> CertificateTypes { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the international dialing code is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("DialingCode")]
                            [Validation(Required=false)]
                            public bool? DialingCode { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the traveler email address is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Email")]
                            [Validation(Required=false)]
                            public bool? Email { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the traveler last name in English is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("FirstName")]
                            [Validation(Required=false)]
                            public bool? FirstName { get; set; }

                            /// <summary>
                            /// <para>Specifies whether gender is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Gender")]
                            [Validation(Required=false)]
                            public bool? Gender { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the traveler first name in English is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("LastName")]
                            [Validation(Required=false)]
                            public bool? LastName { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the traveler mobile phone number is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Mobile")]
                            [Validation(Required=false)]
                            public bool? Mobile { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the traveler name is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Name")]
                            [Validation(Required=false)]
                            public bool? Name { get; set; }

                            /// <summary>
                            /// <para>Specifies whether nationality is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Nationality")]
                            [Validation(Required=false)]
                            public bool? Nationality { get; set; }

                        }

                        /// <summary>
                        /// <para>The dimension for filling in traveler information. Valid values: 1: Order dimension. 2: Copy dimension.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("TravelerFillDimension")]
                        [Validation(Required=false)]
                        public int? TravelerFillDimension { get; set; }

                        /// <summary>
                        /// <para>The number of travelers.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("TravelerQuantity")]
                        [Validation(Required=false)]
                        public int? TravelerQuantity { get; set; }

                    }

                }

                /// <summary>
                /// <para>The cost inclusion remark.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Includes one main admission ticket to the scenic area</para>
                /// </summary>
                [NameInMap("CostIncludeRemark")]
                [Validation(Required=false)]
                public string CostIncludeRemark { get; set; }

                /// <summary>
                /// <para>The ticket issuance guarantee duration in minutes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("DeliverGuaranteeMinutes")]
                [Validation(Required=false)]
                public int? DeliverGuaranteeMinutes { get; set; }

                /// <summary>
                /// <para>The product description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>West Lake cruise adult ticket, including tea and snacks</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The product images.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;<a href="https://example.com/detail1.jpg%22%5D">https://example.com/detail1.jpg&quot;]</a></para>
                /// </summary>
                [NameInMap("Images")]
                [Validation(Required=false)]
                public List<string> Images { get; set; }

                /// <summary>
                /// <para>The invoice issuer type. Valid values: 1: Alitrip. 2: Merchant.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("InvoiceIssuerType")]
                [Validation(Required=false)]
                public int? InvoiceIssuerType { get; set; }

                /// <summary>
                /// <para>The payment time limit in minutes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("PaymentLimitMinutes")]
                [Validation(Required=false)]
                public int? PaymentLimitMinutes { get; set; }

                /// <summary>
                /// <para>The product ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456</para>
                /// </summary>
                [NameInMap("ProductId")]
                [Validation(Required=false)]
                public string ProductId { get; set; }

                /// <summary>
                /// <para>The product name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>West Lake Cruise Adult Ticket</para>
                /// </summary>
                [NameInMap("ProductName")]
                [Validation(Required=false)]
                public string ProductName { get; set; }

                /// <summary>
                /// <para>The product refund rule.</para>
                /// </summary>
                [NameInMap("RefundRule")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsRefundRule RefundRule { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsRefundRule : TeaModel {
                    /// <summary>
                    /// <para>The refund rules.</para>
                    /// </summary>
                    [NameInMap("RefundStageRules")]
                    [Validation(Required=false)]
                    public List<TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRules> RefundStageRules { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRules : TeaModel {
                        /// <summary>
                        /// <para>The fee value. The semantics are determined by the feeType parameter.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0.2056</para>
                        /// </summary>
                        [NameInMap("Fee")]
                        [Validation(Required=false)]
                        public double? Fee { get; set; }

                        /// <summary>
                        /// <para>The fee base. Valid values: 1 for single ticket and 2 for order.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("FeeBase")]
                        [Validation(Required=false)]
                        public int? FeeBase { get; set; }

                        /// <summary>
                        /// <para>The refund fee type. Valid values: 1 for percentage and 2 for fixed amount.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("FeeType")]
                        [Validation(Required=false)]
                        public int? FeeType { get; set; }

                        /// <summary>
                        /// <para>The tier start time. A value of null indicates no limit.</para>
                        /// </summary>
                        [NameInMap("From")]
                        [Validation(Required=false)]
                        public TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRulesFrom From { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRulesFrom : TeaModel {
                            /// <summary>
                            /// <para>The anchor type. Valid values: 1: Fixed time. 2: Selected travel date. 3: Ticketing time. 4: Expiration date.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("Anchor")]
                            [Validation(Required=false)]
                            public int? Anchor { get; set; }

                            /// <summary>
                            /// <para>The fixed time. This parameter is required when Anchor is set to 1. Format: yyyy-MM-dd.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-01-01</para>
                            /// </summary>
                            [NameInMap("FixedTime")]
                            [Validation(Required=false)]
                            public string FixedTime { get; set; }

                            /// <summary>
                            /// <para>The time of the day for the offset. Format: HH:MM.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: Days. 2: Hours. 3: Minutes.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("OffsetUnit")]
                            [Validation(Required=false)]
                            public int? OffsetUnit { get; set; }

                            /// <summary>
                            /// <para>The offset value.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("OffsetValue")]
                            [Validation(Required=false)]
                            public int? OffsetValue { get; set; }

                        }

                        /// <summary>
                        /// <para>The tier end time. A value of null indicates no limit.</para>
                        /// </summary>
                        [NameInMap("To")]
                        [Validation(Required=false)]
                        public TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRulesTo To { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRulesTo : TeaModel {
                            /// <summary>
                            /// <para>The anchor type. Valid values: 1: Fixed time. 2: Selected travel date. 3: Ticketing time. 4: Expiration date.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("Anchor")]
                            [Validation(Required=false)]
                            public int? Anchor { get; set; }

                            /// <summary>
                            /// <para>The fixed time. This parameter is required when Anchor is set to 1. Format: yyyy-MM-dd.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-01-01</para>
                            /// </summary>
                            [NameInMap("FixedTime")]
                            [Validation(Required=false)]
                            public string FixedTime { get; set; }

                            /// <summary>
                            /// <para>The time of the day for the offset. Format: HH:MM.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: Days. 2: Hours. 3: Minutes.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("OffsetUnit")]
                            [Validation(Required=false)]
                            public int? OffsetUnit { get; set; }

                            /// <summary>
                            /// <para>The offset value.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("OffsetValue")]
                            [Validation(Required=false)]
                            public int? OffsetValue { get; set; }

                        }

                    }

                    /// <summary>
                    /// <para>The refund type. Valid values: 1 for anytime refund, 2 for conditional refund, and 3 for non-refundable.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("RefundType")]
                    [Validation(Required=false)]
                    public int? RefundType { get; set; }

                }

                /// <summary>
                /// <para>The area.</para>
                /// </summary>
                [NameInMap("Region")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsRegion Region { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsRegion : TeaModel {
                    /// <summary>
                    /// <para>The area name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Standard area</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The scenic spot ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456</para>
                /// </summary>
                [NameInMap("ScenicId")]
                [Validation(Required=false)]
                public long? ScenicId { get; set; }

                /// <summary>
                /// <para>The store information.</para>
                /// </summary>
                [NameInMap("SellerAgent")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsSellerAgent SellerAgent { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsSellerAgent : TeaModel {
                    /// <summary>
                    /// <para>The store name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Fliggy Scenic Spot and Theme Park Flagship Store</para>
                    /// </summary>
                    [NameInMap("AgentName")]
                    [Validation(Required=false)]
                    public string AgentName { get; set; }

                    /// <summary>
                    /// <para>The store type. Valid values: 1 for self-operated, 2 for official flagship, and 3 for third-party. A value of null indicates empty.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("AgentType")]
                    [Validation(Required=false)]
                    public int? AgentType { get; set; }

                }

                /// <summary>
                /// <para>The session.</para>
                /// </summary>
                [NameInMap("Session")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsSession Session { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsSession : TeaModel {
                    /// <summary>
                    /// <para>The session end time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>12:00</para>
                    /// </summary>
                    [NameInMap("SessionEndTime")]
                    [Validation(Required=false)]
                    public string SessionEndTime { get; set; }

                    /// <summary>
                    /// <para>The session name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>08:00-12:00</para>
                    /// </summary>
                    [NameInMap("SessionName")]
                    [Validation(Required=false)]
                    public string SessionName { get; set; }

                    /// <summary>
                    /// <para>The session start time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>08:00</para>
                    /// </summary>
                    [NameInMap("SessionStartTime")]
                    [Validation(Required=false)]
                    public string SessionStartTime { get; set; }

                }

                /// <summary>
                /// <para>The settlement price calculation method. Valid values: 1: Suggested retail price. 2: Distribution price.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("SettlePriceCalculateType")]
                [Validation(Required=false)]
                public int? SettlePriceCalculateType { get; set; }

                /// <summary>
                /// <para>The charge item.</para>
                /// </summary>
                [NameInMap("Spu")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsSpu Spu { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsSpu : TeaModel {
                    /// <summary>
                    /// <para>The primary type name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Admission ticket</para>
                    /// </summary>
                    [NameInMap("PrimaryTypeName")]
                    [Validation(Required=false)]
                    public string PrimaryTypeName { get; set; }

                    /// <summary>
                    /// <para>The reservation details.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Ticket level calendar details</para>
                    /// </summary>
                    [NameInMap("ReserveDetail")]
                    [Validation(Required=false)]
                    public string ReserveDetail { get; set; }

                    /// <summary>
                    /// <para>The reservation title.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Ticket level calendar description</para>
                    /// </summary>
                    [NameInMap("ReserveTitle")]
                    [Validation(Required=false)]
                    public string ReserveTitle { get; set; }

                    /// <summary>
                    /// <para>The secondary type name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Primary admission ticket</para>
                    /// </summary>
                    [NameInMap("SecondaryTypeName")]
                    [Validation(Required=false)]
                    public string SecondaryTypeName { get; set; }

                    /// <summary>
                    /// <para>The charge item ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3507</para>
                    /// </summary>
                    [NameInMap("SpuId")]
                    [Validation(Required=false)]
                    public long? SpuId { get; set; }

                    /// <summary>
                    /// <para>The charge item name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1-Day Ticket</para>
                    /// </summary>
                    [NameInMap("SpuName")]
                    [Validation(Required=false)]
                    public string SpuName { get; set; }

                }

                /// <summary>
                /// <para>The ticket type.</para>
                /// </summary>
                [NameInMap("TicketKind")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsTicketKind TicketKind { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsTicketKind : TeaModel {
                    /// <summary>
                    /// <para>The description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Applicable to visitors aged 18 to 59, inclusive</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The ticket type ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>60484007</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The ticket type name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Adult ticket</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The product usage rules.</para>
                /// </summary>
                [NameInMap("UseRule")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsUseRule UseRule { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsUseRule : TeaModel {
                    /// <summary>
                    /// <para>The effective period point rule.</para>
                    /// </summary>
                    [NameInMap("EffectTimePointRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsUseRuleEffectTimePointRule EffectTimePointRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsUseRuleEffectTimePointRule : TeaModel {
                        /// <summary>
                        /// <para>The anchor type. Valid values: 1: Fixed time. 2: Selected travel date. 3: Ticketing time. 4: Expiration date.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Anchor")]
                        [Validation(Required=false)]
                        public int? Anchor { get; set; }

                        /// <summary>
                        /// <para>The fixed time. This parameter is required when Anchor is set to 1. Format: yyyy-MM-dd.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-01-01</para>
                        /// </summary>
                        [NameInMap("FixedTime")]
                        [Validation(Required=false)]
                        public string FixedTime { get; set; }

                        /// <summary>
                        /// <para>The time of the day for the offset. Format: HH:MM.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>18:00</para>
                        /// </summary>
                        [NameInMap("OffsetDayOfTime")]
                        [Validation(Required=false)]
                        public string OffsetDayOfTime { get; set; }

                        /// <summary>
                        /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: Days. 2: Hours. 3: Minutes.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("OffsetUnit")]
                        [Validation(Required=false)]
                        public int? OffsetUnit { get; set; }

                        /// <summary>
                        /// <para>The offset value.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("OffsetValue")]
                        [Validation(Required=false)]
                        public int? OffsetValue { get; set; }

                    }

                    /// <summary>
                    /// <para>The entry address.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Main entrance of the scenic area</para>
                    /// </summary>
                    [NameInMap("EntryAddress")]
                    [Validation(Required=false)]
                    public string EntryAddress { get; set; }

                    /// <summary>
                    /// <para>The entry instructions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Make a ticket collection reservation at the manual service station next to the Hong Kong Disneyland Resort ticket office 2 hours before entry. Service hours are from 10:00 AM to 8:30 PM</para>
                    /// </summary>
                    [NameInMap("EntryRemark")]
                    [Validation(Required=false)]
                    public string EntryRemark { get; set; }

                    /// <summary>
                    /// <para>The entry time periods.</para>
                    /// </summary>
                    [NameInMap("EntryTimePeriods")]
                    [Validation(Required=false)]
                    public List<TicketPageQueryProductResponseBodyDataProductsUseRuleEntryTimePeriods> EntryTimePeriods { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsUseRuleEntryTimePeriods : TeaModel {
                        /// <summary>
                        /// <para>The start time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>08:00</para>
                        /// </summary>
                        [NameInMap("BeginTime")]
                        [Validation(Required=false)]
                        public string BeginTime { get; set; }

                        /// <summary>
                        /// <para>The end time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>17:00</para>
                        /// </summary>
                        [NameInMap("EndTime")]
                        [Validation(Required=false)]
                        public string EndTime { get; set; }

                    }

                    /// <summary>
                    /// <para>The entry method. Valid values: 1: Ticket collection. 2: Voucher entry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("EntryType")]
                    [Validation(Required=false)]
                    public int? EntryType { get; set; }

                    /// <summary>
                    /// <para>The voucher entry rules.</para>
                    /// </summary>
                    [NameInMap("EntryWithVoucherRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsUseRuleEntryWithVoucherRule EntryWithVoucherRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsUseRuleEntryWithVoucherRule : TeaModel {
                        /// <summary>
                        /// <para>The supplementary information for the voucher.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Enter with a QR code</para>
                        /// </summary>
                        [NameInMap("VoucherRemark")]
                        [Validation(Required=false)]
                        public string VoucherRemark { get; set; }

                        /// <summary>
                        /// <para>The voucher types.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>[1]</para>
                        /// </summary>
                        [NameInMap("VoucherTypes")]
                        [Validation(Required=false)]
                        public List<int?> VoucherTypes { get; set; }

                    }

                    /// <summary>
                    /// <para>Specifies whether group assembly is required for entry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("NeedAssemble")]
                    [Validation(Required=false)]
                    public bool? NeedAssemble { get; set; }

                    /// <summary>
                    /// <para>Specifies whether advance booking is required for entry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("NeedPrebook")]
                    [Validation(Required=false)]
                    public bool? NeedPrebook { get; set; }

                    /// <summary>
                    /// <para>Other precautions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Bring a valid ID card</para>
                    /// </summary>
                    [NameInMap("OtherNote")]
                    [Validation(Required=false)]
                    public string OtherNote { get; set; }

                    /// <summary>
                    /// <para>The ticket collection rules.</para>
                    /// </summary>
                    [NameInMap("PickupsRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsUseRulePickupsRule PickupsRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsUseRulePickupsRule : TeaModel {
                        /// <summary>
                        /// <para>The list of ticket collection addresses.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Scenic area visitor center</para>
                        /// </summary>
                        [NameInMap("PickupsAddress")]
                        [Validation(Required=false)]
                        public string PickupsAddress { get; set; }

                        /// <summary>
                        /// <para>The supplementary information for the voucher.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Collect tickets with SMS</para>
                        /// </summary>
                        [NameInMap("VoucherRemark")]
                        [Validation(Required=false)]
                        public string VoucherRemark { get; set; }

                        /// <summary>
                        /// <para>The voucher types.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>[1]</para>
                        /// </summary>
                        [NameInMap("VoucherTypes")]
                        [Validation(Required=false)]
                        public List<int?> VoucherTypes { get; set; }

                    }

                    /// <summary>
                    /// <para>The validity period rules.</para>
                    /// </summary>
                    [NameInMap("ValidityPeriodRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsUseRuleValidityPeriodRule ValidityPeriodRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsUseRuleValidityPeriodRule : TeaModel {
                        /// <summary>
                        /// <para>The available days of the week. Valid values: 1 to 7, where 1 represents Monday and 7 represents Sunday.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>[1, 2, 3, 4, 5, 6, 7]</para>
                        /// </summary>
                        [NameInMap("AvailableWeeks")]
                        [Validation(Required=false)]
                        public List<int?> AvailableWeeks { get; set; }

                        /// <summary>
                        /// <para>The start of the validity period. An empty value indicates negative infinity.</para>
                        /// </summary>
                        [NameInMap("From")]
                        [Validation(Required=false)]
                        public TicketPageQueryProductResponseBodyDataProductsUseRuleValidityPeriodRuleFrom From { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsUseRuleValidityPeriodRuleFrom : TeaModel {
                            /// <summary>
                            /// <para>The anchor type. Valid values: 1: Fixed time. 2: Selected travel date. 3: Ticketing time. 4: Expiration date.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("Anchor")]
                            [Validation(Required=false)]
                            public int? Anchor { get; set; }

                            /// <summary>
                            /// <para>The fixed time. This parameter is required when Anchor is set to 1. Format: yyyy-MM-dd.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-01-01</para>
                            /// </summary>
                            [NameInMap("FixedTime")]
                            [Validation(Required=false)]
                            public string FixedTime { get; set; }

                            /// <summary>
                            /// <para>The time of the day for the offset. Format: HH:MM.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: Days. 2: Hours. 3: Minutes.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("OffsetUnit")]
                            [Validation(Required=false)]
                            public int? OffsetUnit { get; set; }

                            /// <summary>
                            /// <para>The offset value.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("OffsetValue")]
                            [Validation(Required=false)]
                            public int? OffsetValue { get; set; }

                        }

                        /// <summary>
                        /// <para>The end of the validity period. An empty value indicates positive infinity.</para>
                        /// </summary>
                        [NameInMap("To")]
                        [Validation(Required=false)]
                        public TicketPageQueryProductResponseBodyDataProductsUseRuleValidityPeriodRuleTo To { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsUseRuleValidityPeriodRuleTo : TeaModel {
                            /// <summary>
                            /// <para>The anchor type. Valid values: 1: Fixed time. 2: Selected travel date. 3: Ticketing time. 4: Expiration date.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("Anchor")]
                            [Validation(Required=false)]
                            public int? Anchor { get; set; }

                            /// <summary>
                            /// <para>The fixed time. This parameter is required when Anchor is set to 1. Format: yyyy-MM-dd.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-01-01</para>
                            /// </summary>
                            [NameInMap("FixedTime")]
                            [Validation(Required=false)]
                            public string FixedTime { get; set; }

                            /// <summary>
                            /// <para>The time of the day for the offset. Format: HH:MM.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: Days. 2: Hours. 3: Minutes.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("OffsetUnit")]
                            [Validation(Required=false)]
                            public int? OffsetUnit { get; set; }

                            /// <summary>
                            /// <para>The offset value.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("OffsetValue")]
                            [Validation(Required=false)]
                            public int? OffsetValue { get; set; }

                        }

                        /// <summary>
                        /// <para>The unavailable dates in the yyyy-MM-dd format.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>[&quot;2026-01-01&quot;]</para>
                        /// </summary>
                        [NameInMap("UnavailableDates")]
                        [Validation(Required=false)]
                        public List<string> UnavailableDates { get; set; }

                    }

                }

            }

            /// <summary>
            /// <para>The total count.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalSize")]
            [Validation(Required=false)]
            public long? TotalSize { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ScenicIdInvalid</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid ScenicId</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>51593418-8C73-5E47-8BA8-3F1D4A00CC0B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
