// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TicketQueryProductResponseBody : TeaModel {
        /// <summary>
        /// <para>The data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TicketQueryProductResponseBodyData Data { get; set; }
        public class TicketQueryProductResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The product.</para>
            /// </summary>
            [NameInMap("Product")]
            [Validation(Required=false)]
            public TicketQueryProductResponseBodyDataProduct Product { get; set; }
            public class TicketQueryProductResponseBodyDataProduct : TeaModel {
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
                public TicketQueryProductResponseBodyDataProductBuyRule BuyRule { get; set; }
                public class TicketQueryProductResponseBodyDataProductBuyRule : TeaModel {
                    /// <summary>
                    /// <para>The advance purchase time point rule.</para>
                    /// </summary>
                    [NameInMap("AheadBuyTimePointRule")]
                    [Validation(Required=false)]
                    public TicketQueryProductResponseBodyDataProductBuyRuleAheadBuyTimePointRule AheadBuyTimePointRule { get; set; }
                    public class TicketQueryProductResponseBodyDataProductBuyRuleAheadBuyTimePointRule : TeaModel {
                        /// <summary>
                        /// <para>The anchor type. Valid values: 1: fixed time. 2: selected travel date. 3: ticketing time. 4: expiration date.</para>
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
                        /// <para>The time of day for the offset. Format: HH:MM.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>18:00</para>
                        /// </summary>
                        [NameInMap("OffsetDayOfTime")]
                        [Validation(Required=false)]
                        public string OffsetDayOfTime { get; set; }

                        /// <summary>
                        /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: days. 2: hours. 3: minutes.</para>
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
                    /// <para>The contact rule.</para>
                    /// </summary>
                    [NameInMap("ContactRule")]
                    [Validation(Required=false)]
                    public TicketQueryProductResponseBodyDataProductBuyRuleContactRule ContactRule { get; set; }
                    public class TicketQueryProductResponseBodyDataProductBuyRuleContactRule : TeaModel {
                        /// <summary>
                        /// <para>The contact field rule.</para>
                        /// </summary>
                        [NameInMap("ContactFieldRule")]
                        [Validation(Required=false)]
                        public TicketQueryProductResponseBodyDataProductBuyRuleContactRuleContactFieldRule ContactFieldRule { get; set; }
                        public class TicketQueryProductResponseBodyDataProductBuyRuleContactRuleContactFieldRule : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether the certificate is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Certificate")]
                            [Validation(Required=false)]
                            public bool? Certificate { get; set; }

                            /// <summary>
                            /// <para>The supported certificate types. Valid values: 1: ID card. 2: passport. 3: student ID card. 4: military ID card. 5: Home Return Permit. 6: Mainland Travel Permit for Taiwan Residents. 7: Exit-Entry Permit for Travelling to and from Hong Kong and Macao. 8: international seafarer certificate. 9: foreign permanent resident ID card. 10: police officer certificate. 11: soldier certificate. 12: travel permit to Taiwan. 13: entry permit to Taiwan. 14: household register. 15: birth certificate. 16: driver&quot;s license. 17: residence permit for Hong Kong and Macao residents. 18: residence permit for Taiwan residents. 1000: other.</para>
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
                    public List<TicketQueryProductResponseBodyDataProductBuyRuleCrossOrderBuyQuantityLimitRules> CrossOrderBuyQuantityLimitRules { get; set; }
                    public class TicketQueryProductResponseBodyDataProductBuyRuleCrossOrderBuyQuantityLimitRules : TeaModel {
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
                        /// <para>The number of limit days. This parameter is specified when the limit period is set to custom days.</para>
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
                    /// <para>The purchase quantity limit rule per order.</para>
                    /// </summary>
                    [NameInMap("PerOrderBuyQuantityLimitRule")]
                    [Validation(Required=false)]
                    public TicketQueryProductResponseBodyDataProductBuyRulePerOrderBuyQuantityLimitRule PerOrderBuyQuantityLimitRule { get; set; }
                    public class TicketQueryProductResponseBodyDataProductBuyRulePerOrderBuyQuantityLimitRule : TeaModel {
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
                    /// <para>The traveler rule.</para>
                    /// </summary>
                    [NameInMap("TravelerRule")]
                    [Validation(Required=false)]
                    public TicketQueryProductResponseBodyDataProductBuyRuleTravelerRule TravelerRule { get; set; }
                    public class TicketQueryProductResponseBodyDataProductBuyRuleTravelerRule : TeaModel {
                        /// <summary>
                        /// <para>The crowd limit rules.</para>
                        /// </summary>
                        [NameInMap("CrowdLimitRules")]
                        [Validation(Required=false)]
                        public List<TicketQueryProductResponseBodyDataProductBuyRuleTravelerRuleCrowdLimitRules> CrowdLimitRules { get; set; }
                        public class TicketQueryProductResponseBodyDataProductBuyRuleTravelerRuleCrowdLimitRules : TeaModel {
                            /// <summary>
                            /// <para>The base time type for age calculation. Valid values: 1: order placement date. 2: travel date.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2</para>
                            /// </summary>
                            [NameInMap("AgeBaseTimeType")]
                            [Validation(Required=false)]
                            public int? AgeBaseTimeType { get; set; }

                            /// <summary>
                            /// <para>The age calculation method. Valid values: 1: by birthday. 2: by year.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("AgeCalculateType")]
                            [Validation(Required=false)]
                            public int? AgeCalculateType { get; set; }

                            /// <summary>
                            /// <para>The maximum age in the limit range. A null value indicates no limit.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>65</para>
                            /// </summary>
                            [NameInMap("AgeMax")]
                            [Validation(Required=false)]
                            public int? AgeMax { get; set; }

                            /// <summary>
                            /// <para>The minimum age in the limit range. A null value indicates no limit.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18</para>
                            /// </summary>
                            [NameInMap("AgeMin")]
                            [Validation(Required=false)]
                            public int? AgeMin { get; set; }

                            /// <summary>
                            /// <para>The name of the crowd.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>Adult ticket</para>
                            /// </summary>
                            [NameInMap("Name")]
                            [Validation(Required=false)]
                            public string Name { get; set; }

                        }

                        /// <summary>
                        /// <para>The quantity limits for crowds.</para>
                        /// </summary>
                        [NameInMap("CrowdQuantityLimits")]
                        [Validation(Required=false)]
                        public List<TicketQueryProductResponseBodyDataProductBuyRuleTravelerRuleCrowdQuantityLimits> CrowdQuantityLimits { get; set; }
                        public class TicketQueryProductResponseBodyDataProductBuyRuleTravelerRuleCrowdQuantityLimits : TeaModel {
                            /// <summary>
                            /// <para>The name of the crowd.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>Adult ticket</para>
                            /// </summary>
                            [NameInMap("Name")]
                            [Validation(Required=false)]
                            public string Name { get; set; }

                            /// <summary>
                            /// <para>The quantity limits for crowds.</para>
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
                        /// <para>The traveler field rule.</para>
                        /// </summary>
                        [NameInMap("TravelerFieldRule")]
                        [Validation(Required=false)]
                        public TicketQueryProductResponseBodyDataProductBuyRuleTravelerRuleTravelerFieldRule TravelerFieldRule { get; set; }
                        public class TicketQueryProductResponseBodyDataProductBuyRuleTravelerRuleTravelerFieldRule : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether the traveler date of birth is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Birthday")]
                            [Validation(Required=false)]
                            public bool? Birthday { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the certificate is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Certificate")]
                            [Validation(Required=false)]
                            public bool? Certificate { get; set; }

                            /// <summary>
                            /// <para>The supported certificate types. Valid values: 1: ID card. 2: passport. 3: student ID card. 4: military ID card. 5: Home Return Permit. 6: Mainland Travel Permit for Taiwan Residents. 7: Exit-Entry Permit for Travelling to and from Hong Kong and Macao. 8: international seafarer certificate. 9: foreign permanent resident ID card. 10: police officer certificate. 11: soldier certificate. 12: travel permit to Taiwan. 13: entry permit to Taiwan. 14: household register. 15: birth certificate. 16: driver&quot;s license. 17: residence permit for Hong Kong and Macao residents. 18: residence permit for Taiwan residents. 1000: other.</para>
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
                        /// <para>The dimension for filling in traveler information. Valid values: 1: order dimension. 2: item dimension.</para>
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
                /// <para>The supplementary description of included fees.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Includes one general admission ticket to the scenic spot</para>
                /// </summary>
                [NameInMap("CostIncludeRemark")]
                [Validation(Required=false)]
                public string CostIncludeRemark { get; set; }

                /// <summary>
                /// <para>The ticket issuance guarantee time in minutes.</para>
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
                /// <para>West Lake cruise adult ticket, including refreshments</para>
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
                /// <para>The product refund rules.</para>
                /// </summary>
                [NameInMap("RefundRule")]
                [Validation(Required=false)]
                public TicketQueryProductResponseBodyDataProductRefundRule RefundRule { get; set; }
                public class TicketQueryProductResponseBodyDataProductRefundRule : TeaModel {
                    /// <summary>
                    /// <para>The refund rules.</para>
                    /// </summary>
                    [NameInMap("RefundStageRules")]
                    [Validation(Required=false)]
                    public List<TicketQueryProductResponseBodyDataProductRefundRuleRefundStageRules> RefundStageRules { get; set; }
                    public class TicketQueryProductResponseBodyDataProductRefundRuleRefundStageRules : TeaModel {
                        /// <summary>
                        /// <para>The fee value. The meaning is determined by feeType.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0.2056</para>
                        /// </summary>
                        [NameInMap("Fee")]
                        [Validation(Required=false)]
                        public double? Fee { get; set; }

                        /// <summary>
                        /// <para>The fee base. Valid values: 1: Single ticket, 2: Order.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("FeeBase")]
                        [Validation(Required=false)]
                        public int? FeeBase { get; set; }

                        /// <summary>
                        /// <para>The refund fee type. Valid values: 1: Percentage, 2: Fixed amount.</para>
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
                        public TicketQueryProductResponseBodyDataProductRefundRuleRefundStageRulesFrom From { get; set; }
                        public class TicketQueryProductResponseBodyDataProductRefundRuleRefundStageRulesFrom : TeaModel {
                            /// <summary>
                            /// <para>The anchor type. Valid values: 1: fixed time. 2: selected travel date. 3: ticketing time. 4: expiration date.</para>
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
                            /// <para>The time of day for the offset. Format: HH:MM.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: days. 2: hours. 3: minutes.</para>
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
                        public TicketQueryProductResponseBodyDataProductRefundRuleRefundStageRulesTo To { get; set; }
                        public class TicketQueryProductResponseBodyDataProductRefundRuleRefundStageRulesTo : TeaModel {
                            /// <summary>
                            /// <para>The anchor type. Valid values: 1: fixed time. 2: selected travel date. 3: ticketing time. 4: expiration date.</para>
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
                            /// <para>The time of day for the offset. Format: HH:MM.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: days. 2: hours. 3: minutes.</para>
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
                    /// <para>The refund type. Valid values: 1: Anytime, 2: Conditional, 3: Non-refundable.</para>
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
                public TicketQueryProductResponseBodyDataProductRegion Region { get; set; }
                public class TicketQueryProductResponseBodyDataProductRegion : TeaModel {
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
                public TicketQueryProductResponseBodyDataProductSellerAgent SellerAgent { get; set; }
                public class TicketQueryProductResponseBodyDataProductSellerAgent : TeaModel {
                    /// <summary>
                    /// <para>The store name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Fliggy Scenic Area and Theme Park Flagship Store</para>
                    /// </summary>
                    [NameInMap("AgentName")]
                    [Validation(Required=false)]
                    public string AgentName { get; set; }

                    /// <summary>
                    /// <para>The store type. Valid values: 1: Self-operated, 2: Official flagship, 3: Third-party. A value of null indicates empty.</para>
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
                public TicketQueryProductResponseBodyDataProductSession Session { get; set; }
                public class TicketQueryProductResponseBodyDataProductSession : TeaModel {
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
                public TicketQueryProductResponseBodyDataProductSpu Spu { get; set; }
                public class TicketQueryProductResponseBodyDataProductSpu : TeaModel {
                    /// <summary>
                    /// <para>The primary type name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Ticket</para>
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
                    /// <para>First-entry ticket</para>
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
                    /// <para>1-day ticket</para>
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
                public TicketQueryProductResponseBodyDataProductTicketKind TicketKind { get; set; }
                public class TicketQueryProductResponseBodyDataProductTicketKind : TeaModel {
                    /// <summary>
                    /// <para>The description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Applicable to visitors aged 18 (inclusive) to 59 (inclusive)</para>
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
                public TicketQueryProductResponseBodyDataProductUseRule UseRule { get; set; }
                public class TicketQueryProductResponseBodyDataProductUseRule : TeaModel {
                    /// <summary>
                    /// <para>The effective period point rule.</para>
                    /// </summary>
                    [NameInMap("EffectTimePointRule")]
                    [Validation(Required=false)]
                    public TicketQueryProductResponseBodyDataProductUseRuleEffectTimePointRule EffectTimePointRule { get; set; }
                    public class TicketQueryProductResponseBodyDataProductUseRuleEffectTimePointRule : TeaModel {
                        /// <summary>
                        /// <para>The anchor type. Valid values: 1: fixed time. 2: selected travel date. 3: ticketing time. 4: expiration date.</para>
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
                        /// <para>The time of day for the offset. Format: HH:MM.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>18:00</para>
                        /// </summary>
                        [NameInMap("OffsetDayOfTime")]
                        [Validation(Required=false)]
                        public string OffsetDayOfTime { get; set; }

                        /// <summary>
                        /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: days. 2: hours. 3: minutes.</para>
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
                    public List<TicketQueryProductResponseBodyDataProductUseRuleEntryTimePeriods> EntryTimePeriods { get; set; }
                    public class TicketQueryProductResponseBodyDataProductUseRuleEntryTimePeriods : TeaModel {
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
                    /// <para>The entry method. Valid values: 1: Ticket collection. 2: Voucher.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("EntryType")]
                    [Validation(Required=false)]
                    public int? EntryType { get; set; }

                    /// <summary>
                    /// <para>The rules for entering with a voucher.</para>
                    /// </summary>
                    [NameInMap("EntryWithVoucherRule")]
                    [Validation(Required=false)]
                    public TicketQueryProductResponseBodyDataProductUseRuleEntryWithVoucherRule EntryWithVoucherRule { get; set; }
                    public class TicketQueryProductResponseBodyDataProductUseRuleEntryWithVoucherRule : TeaModel {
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
                    /// <para>The other precautions.</para>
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
                    public TicketQueryProductResponseBodyDataProductUseRulePickupsRule PickupsRule { get; set; }
                    public class TicketQueryProductResponseBodyDataProductUseRulePickupsRule : TeaModel {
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
                    public TicketQueryProductResponseBodyDataProductUseRuleValidityPeriodRule ValidityPeriodRule { get; set; }
                    public class TicketQueryProductResponseBodyDataProductUseRuleValidityPeriodRule : TeaModel {
                        /// <summary>
                        /// <para>The available days of the week. Valid values: 1: Monday ... 7: Sunday.</para>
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
                        public TicketQueryProductResponseBodyDataProductUseRuleValidityPeriodRuleFrom From { get; set; }
                        public class TicketQueryProductResponseBodyDataProductUseRuleValidityPeriodRuleFrom : TeaModel {
                            /// <summary>
                            /// <para>The anchor type. Valid values: 1: fixed time. 2: selected travel date. 3: ticketing time. 4: expiration date.</para>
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
                            /// <para>The time of day for the offset. Format: HH:MM.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: days. 2: hours. 3: minutes.</para>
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
                        public TicketQueryProductResponseBodyDataProductUseRuleValidityPeriodRuleTo To { get; set; }
                        public class TicketQueryProductResponseBodyDataProductUseRuleValidityPeriodRuleTo : TeaModel {
                            /// <summary>
                            /// <para>The anchor type. Valid values: 1: fixed time. 2: selected travel date. 3: ticketing time. 4: expiration date.</para>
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
                            /// <para>The time of day for the offset. Format: HH:MM.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values: 1: days. 2: hours. 3: minutes.</para>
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
