// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TicketPageQueryProductResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TicketPageQueryProductResponseBodyData Data { get; set; }
        public class TicketPageQueryProductResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of products.</para>
            /// </summary>
            [NameInMap("Products")]
            [Validation(Required=false)]
            public List<TicketPageQueryProductResponseBodyDataProducts> Products { get; set; }
            public class TicketPageQueryProductResponseBodyDataProducts : TeaModel {
                /// <summary>
                /// <para>The booking type. Valid values: 1: validity period type. 2: reservation type.</para>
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
                    /// <para>The advance purchase time point rule.</para>
                    /// </summary>
                    [NameInMap("AheadBuyTimePointRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsBuyRuleAheadBuyTimePointRule AheadBuyTimePointRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsBuyRuleAheadBuyTimePointRule : TeaModel {
                        /// <summary>
                        /// <para>The anchor type. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>1: fixed time</description></item>
                        /// <item><description>2: selected travel date</description></item>
                        /// <item><description>3: ticket issuance time</description></item>
                        /// <item><description>4: expiration date</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Anchor")]
                        [Validation(Required=false)]
                        public int? Anchor { get; set; }

                        /// <summary>
                        /// <para>The fixed time. Required when anchor=1. Format: yyyy-MM-dd.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-01-01</para>
                        /// </summary>
                        [NameInMap("FixedTime")]
                        [Validation(Required=false)]
                        public string FixedTime { get; set; }

                        /// <summary>
                        /// <para>The time of day corresponding to the offset day, in HH:MM format.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>18:00</para>
                        /// </summary>
                        [NameInMap("OffsetDayOfTime")]
                        [Validation(Required=false)]
                        public string OffsetDayOfTime { get; set; }

                        /// <summary>
                        /// <para>The offset unit. An empty value indicates no offset. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>1: days</description></item>
                        /// <item><description>2: hours</description></item>
                        /// <item><description>3: minutes</description></item>
                        /// </list>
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
                    public TicketPageQueryProductResponseBodyDataProductsBuyRuleContactRule ContactRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsBuyRuleContactRule : TeaModel {
                        /// <summary>
                        /// <para>The contact field rule.</para>
                        /// </summary>
                        [NameInMap("ContactFieldRule")]
                        [Validation(Required=false)]
                        public TicketPageQueryProductResponseBodyDataProductsBuyRuleContactRuleContactFieldRule ContactFieldRule { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsBuyRuleContactRuleContactFieldRule : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether a certificate is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Certificate")]
                            [Validation(Required=false)]
                            public bool? Certificate { get; set; }

                            /// <summary>
                            /// <para>The supported certificate types. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: national ID card</description></item>
                            /// <item><description>2: passport</description></item>
                            /// <item><description>3: student ID card</description></item>
                            /// <item><description>4: military ID card</description></item>
                            /// <item><description>5: home return permit</description></item>
                            /// <item><description>6: Taiwan compatriot permit</description></item>
                            /// <item><description>7: Hong Kong and Macao travel permit</description></item>
                            /// <item><description>8: international seafarer&quot;s certificate</description></item>
                            /// <item><description>9: permanent residence permit for foreigners</description></item>
                            /// <item><description>10: police officer ID card</description></item>
                            /// <item><description>11: soldier ID card</description></item>
                            /// <item><description>12: Taiwan travel permit</description></item>
                            /// <item><description>13: Taiwan entry permit</description></item>
                            /// <item><description>14: household register</description></item>
                            /// <item><description>15: birth certificate</description></item>
                            /// <item><description>16: driver&quot;s license</description></item>
                            /// <item><description>17: Hong Kong and Macao resident permit</description></item>
                            /// <item><description>18: Taiwan resident permit</description></item>
                            /// <item><description>1000: other</description></item>
                            /// </list>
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
                            /// <para>Specifies whether the last name (English) is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("FirstName")]
                            [Validation(Required=false)]
                            public bool? FirstName { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the first name (English) is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("LastName")]
                            [Validation(Required=false)]
                            public bool? LastName { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the mobile number is required.</para>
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
                        /// <para>The limit day type. Valid values: 1: order date. 2: travel date.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("LimitDayType")]
                        [Validation(Required=false)]
                        public int? LimitDayType { get; set; }

                        /// <summary>
                        /// <para>The number of days for the purchase limit. This field is required when the limit period is set to custom number of days.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>7</para>
                        /// </summary>
                        [NameInMap("LimitDays")]
                        [Validation(Required=false)]
                        public int? LimitDays { get; set; }

                        /// <summary>
                        /// <para>The purchase limit period. Valid values: 1: current day. 2: current week. 3: current month. 4: current quarter. 5: current year. 6: custom number of days.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("LimitPeriod")]
                        [Validation(Required=false)]
                        public int? LimitPeriod { get; set; }

                        /// <summary>
                        /// <para>The limit quantity type. Valid values: 1: number of orders. 2: number of units.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("LimitQuantityType")]
                        [Validation(Required=false)]
                        public int? LimitQuantityType { get; set; }

                        /// <summary>
                        /// <para>The limit type. Valid values: 1: ID card. 2: phone number.</para>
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
                    /// <para>The traveler rule.</para>
                    /// </summary>
                    [NameInMap("TravelerRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRule TravelerRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRule : TeaModel {
                        /// <summary>
                        /// <para>The crowd limit rules.</para>
                        /// </summary>
                        [NameInMap("CrowdLimitRules")]
                        [Validation(Required=false)]
                        public List<TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleCrowdLimitRules> CrowdLimitRules { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleCrowdLimitRules : TeaModel {
                            /// <summary>
                            /// <para>The age reference time type. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: order date</description></item>
                            /// <item><description>2: travel date</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2</para>
                            /// </summary>
                            [NameInMap("AgeBaseTimeType")]
                            [Validation(Required=false)]
                            public int? AgeBaseTimeType { get; set; }

                            /// <summary>
                            /// <para>The age calculation method. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: by birthday</description></item>
                            /// <item><description>2: by year</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("AgeCalculateType")]
                            [Validation(Required=false)]
                            public int? AgeCalculateType { get; set; }

                            /// <summary>
                            /// <para>The maximum age of the restriction range. A null value indicates no limit.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>65</para>
                            /// </summary>
                            [NameInMap("AgeMax")]
                            [Validation(Required=false)]
                            public int? AgeMax { get; set; }

                            /// <summary>
                            /// <para>The minimum age of the restriction range. A null value indicates no limit.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18</para>
                            /// </summary>
                            [NameInMap("AgeMin")]
                            [Validation(Required=false)]
                            public int? AgeMin { get; set; }

                            /// <summary>
                            /// <para>The crowd name.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>Adult Ticket</para>
                            /// </summary>
                            [NameInMap("Name")]
                            [Validation(Required=false)]
                            public string Name { get; set; }

                        }

                        /// <summary>
                        /// <para>The crowd quantity limits.</para>
                        /// </summary>
                        [NameInMap("CrowdQuantityLimits")]
                        [Validation(Required=false)]
                        public List<TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleCrowdQuantityLimits> CrowdQuantityLimits { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleCrowdQuantityLimits : TeaModel {
                            /// <summary>
                            /// <para>The crowd name.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>Adult Ticket</para>
                            /// </summary>
                            [NameInMap("Name")]
                            [Validation(Required=false)]
                            public string Name { get; set; }

                            /// <summary>
                            /// <para>The crowd quantity limits.</para>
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
                        public TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleTravelerFieldRule TravelerFieldRule { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsBuyRuleTravelerRuleTravelerFieldRule : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether the traveler&quot;s date of birth is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Birthday")]
                            [Validation(Required=false)]
                            public bool? Birthday { get; set; }

                            /// <summary>
                            /// <para>Specifies whether a certificate is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Certificate")]
                            [Validation(Required=false)]
                            public bool? Certificate { get; set; }

                            /// <summary>
                            /// <para>The supported certificate types. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: national ID card</description></item>
                            /// <item><description>2: passport</description></item>
                            /// <item><description>3: student ID card</description></item>
                            /// <item><description>4: military ID card</description></item>
                            /// <item><description>5: home return permit</description></item>
                            /// <item><description>6: Taiwan compatriot permit</description></item>
                            /// <item><description>7: Hong Kong and Macao travel permit</description></item>
                            /// <item><description>8: international seafarer&quot;s certificate</description></item>
                            /// <item><description>9: permanent residence permit for foreigners</description></item>
                            /// <item><description>10: police officer ID card</description></item>
                            /// <item><description>11: soldier ID card</description></item>
                            /// <item><description>12: Taiwan travel permit</description></item>
                            /// <item><description>13: Taiwan entry permit</description></item>
                            /// <item><description>14: household register</description></item>
                            /// <item><description>15: birth certificate</description></item>
                            /// <item><description>16: driver&quot;s license</description></item>
                            /// <item><description>17: Hong Kong and Macao resident permit</description></item>
                            /// <item><description>18: Taiwan resident permit</description></item>
                            /// <item><description>1000: other</description></item>
                            /// </list>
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
                            /// <para>Specifies whether the traveler&quot;s email address is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Email")]
                            [Validation(Required=false)]
                            public bool? Email { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the traveler&quot;s last name (English) is required.</para>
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
                            /// <para>Specifies whether the traveler&quot;s first name (English) is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("LastName")]
                            [Validation(Required=false)]
                            public bool? LastName { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the traveler&quot;s mobile number is required.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("Mobile")]
                            [Validation(Required=false)]
                            public bool? Mobile { get; set; }

                            /// <summary>
                            /// <para>Specifies whether the traveler&quot;s name is required.</para>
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
                        /// <para>The dimension for filling in traveler information. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>1: order level</description></item>
                        /// <item><description>2: unit level</description></item>
                        /// </list>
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
                /// <para>The supplementary remarks on what is included in the cost.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Includes one scenic area entrance ticket</para>
                /// </summary>
                [NameInMap("CostIncludeRemark")]
                [Validation(Required=false)]
                public string CostIncludeRemark { get; set; }

                /// <summary>
                /// <para>The ticket delivery guarantee period, in minutes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("DeliverGuaranteeMinutes")]
                [Validation(Required=false)]
                public int? DeliverGuaranteeMinutes { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>西湖游船成人票，含茶点</para>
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
                /// <para>The invoice issuer type. Valid values: 1: Alibaba Travel. 2: merchant.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("InvoiceIssuerType")]
                [Validation(Required=false)]
                public int? InvoiceIssuerType { get; set; }

                /// <summary>
                /// <para>The payment time limit, in minutes.</para>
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
                /// <para>West Lake Boat Ride Adult Ticket</para>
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
                    /// <para>The tiered refund rules.</para>
                    /// </summary>
                    [NameInMap("RefundStageRules")]
                    [Validation(Required=false)]
                    public List<TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRules> RefundStageRules { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRules : TeaModel {
                        /// <summary>
                        /// <para>The service fee value. The meaning is determined by feeType:</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0.2056</para>
                        /// </summary>
                        [NameInMap("Fee")]
                        [Validation(Required=false)]
                        public double? Fee { get; set; }

                        /// <summary>
                        /// <para>The billing basis. Valid values: 1 (per ticket), 2 (per order).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("FeeBase")]
                        [Validation(Required=false)]
                        public int? FeeBase { get; set; }

                        /// <summary>
                        /// <para>The refund service fee type. Valid values: 1 (percentage), 2 (fixed amount).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("FeeType")]
                        [Validation(Required=false)]
                        public int? FeeType { get; set; }

                        /// <summary>
                        /// <para>The tier start time. A null value means no restriction.</para>
                        /// </summary>
                        [NameInMap("From")]
                        [Validation(Required=false)]
                        public TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRulesFrom From { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRulesFrom : TeaModel {
                            /// <summary>
                            /// <para>The anchor type. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: fixed time</description></item>
                            /// <item><description>2: selected travel date</description></item>
                            /// <item><description>3: ticket issuance time</description></item>
                            /// <item><description>4: expiration date</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("Anchor")]
                            [Validation(Required=false)]
                            public int? Anchor { get; set; }

                            /// <summary>
                            /// <para>The fixed time. Required when anchor=1. Format: yyyy-MM-dd.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-01-01</para>
                            /// </summary>
                            [NameInMap("FixedTime")]
                            [Validation(Required=false)]
                            public string FixedTime { get; set; }

                            /// <summary>
                            /// <para>The time of day corresponding to the offset day, in HH:MM format.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: days</description></item>
                            /// <item><description>2: hours</description></item>
                            /// <item><description>3: minutes</description></item>
                            /// </list>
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
                        /// <para>The tier end time. A null value means no restriction.</para>
                        /// </summary>
                        [NameInMap("To")]
                        [Validation(Required=false)]
                        public TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRulesTo To { get; set; }
                        public class TicketPageQueryProductResponseBodyDataProductsRefundRuleRefundStageRulesTo : TeaModel {
                            /// <summary>
                            /// <para>The anchor type. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: fixed time</description></item>
                            /// <item><description>2: selected travel date</description></item>
                            /// <item><description>3: ticket issuance time</description></item>
                            /// <item><description>4: expiration date</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("Anchor")]
                            [Validation(Required=false)]
                            public int? Anchor { get; set; }

                            /// <summary>
                            /// <para>The fixed time. Required when anchor=1. Format: yyyy-MM-dd.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-01-01</para>
                            /// </summary>
                            [NameInMap("FixedTime")]
                            [Validation(Required=false)]
                            public string FixedTime { get; set; }

                            /// <summary>
                            /// <para>The time of day corresponding to the offset day, in HH:MM format.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: days</description></item>
                            /// <item><description>2: hours</description></item>
                            /// <item><description>3: minutes</description></item>
                            /// </list>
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
                    /// <para>The refund type. Valid values: 1 (anytime refund), 2 (conditional refund), 3 (non-refundable).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("RefundType")]
                    [Validation(Required=false)]
                    public int? RefundType { get; set; }

                }

                /// <summary>
                /// <para>The region.</para>
                /// </summary>
                [NameInMap("Region")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsRegion Region { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsRegion : TeaModel {
                    /// <summary>
                    /// <para>The region name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>General Area</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The ID of the scenic spot.</para>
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
                    /// <para>Fliggy Scenic Spots &amp; Theme Parks Flagship Store</para>
                    /// </summary>
                    [NameInMap("AgentName")]
                    [Validation(Required=false)]
                    public string AgentName { get; set; }

                    /// <summary>
                    /// <para>The store type. Valid values: 1 (self-operated), 2 (official flagship), 3 (third-party). A null value means the type is not specified.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("AgentType")]
                    [Validation(Required=false)]
                    public int? AgentType { get; set; }

                }

                /// <summary>
                /// <para>The session information.</para>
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
                /// <para>The settlement price calculation method. Valid values: 1: suggested retail price. 2: distribution price.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("SettlePriceCalculateType")]
                [Validation(Required=false)]
                public int? SettlePriceCalculateType { get; set; }

                /// <summary>
                /// <para>The chargeable item.</para>
                /// </summary>
                [NameInMap("Spu")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsSpu Spu { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsSpu : TeaModel {
                    /// <summary>
                    /// <para>The primary type name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Admission Ticket</para>
                    /// </summary>
                    [NameInMap("PrimaryTypeName")]
                    [Validation(Required=false)]
                    public string PrimaryTypeName { get; set; }

                    /// <summary>
                    /// <para>The reservation details.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Ticket-level calendar details</para>
                    /// </summary>
                    [NameInMap("ReserveDetail")]
                    [Validation(Required=false)]
                    public string ReserveDetail { get; set; }

                    /// <summary>
                    /// <para>The reservation title.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Ticket-level calendar description</para>
                    /// </summary>
                    [NameInMap("ReserveTitle")]
                    [Validation(Required=false)]
                    public string ReserveTitle { get; set; }

                    /// <summary>
                    /// <para>The secondary type name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>First Gate Ticket</para>
                    /// </summary>
                    [NameInMap("SecondaryTypeName")]
                    [Validation(Required=false)]
                    public string SecondaryTypeName { get; set; }

                    /// <summary>
                    /// <para>The chargeable item ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3507</para>
                    /// </summary>
                    [NameInMap("SpuId")]
                    [Validation(Required=false)]
                    public long? SpuId { get; set; }

                    /// <summary>
                    /// <para>The chargeable item name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1-Day Pass</para>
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
                    /// <para>Adult Ticket</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The product use rules.</para>
                /// </summary>
                [NameInMap("UseRule")]
                [Validation(Required=false)]
                public TicketPageQueryProductResponseBodyDataProductsUseRule UseRule { get; set; }
                public class TicketPageQueryProductResponseBodyDataProductsUseRule : TeaModel {
                    /// <summary>
                    /// <para>The effective period rule.</para>
                    /// </summary>
                    [NameInMap("EffectTimePointRule")]
                    [Validation(Required=false)]
                    public TicketPageQueryProductResponseBodyDataProductsUseRuleEffectTimePointRule EffectTimePointRule { get; set; }
                    public class TicketPageQueryProductResponseBodyDataProductsUseRuleEffectTimePointRule : TeaModel {
                        /// <summary>
                        /// <para>The anchor type. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>1: fixed time</description></item>
                        /// <item><description>2: selected travel date</description></item>
                        /// <item><description>3: ticket issuance time</description></item>
                        /// <item><description>4: expiration date</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Anchor")]
                        [Validation(Required=false)]
                        public int? Anchor { get; set; }

                        /// <summary>
                        /// <para>The fixed time. Required when anchor=1. Format: yyyy-MM-dd.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-01-01</para>
                        /// </summary>
                        [NameInMap("FixedTime")]
                        [Validation(Required=false)]
                        public string FixedTime { get; set; }

                        /// <summary>
                        /// <para>The time of day corresponding to the offset day, in HH:MM format.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>18:00</para>
                        /// </summary>
                        [NameInMap("OffsetDayOfTime")]
                        [Validation(Required=false)]
                        public string OffsetDayOfTime { get; set; }

                        /// <summary>
                        /// <para>The offset unit. An empty value indicates no offset. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>1: days</description></item>
                        /// <item><description>2: hours</description></item>
                        /// <item><description>3: minutes</description></item>
                        /// </list>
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
                    /// <para>The park entry instructions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Please visit the manual service counter next to the ticket office at Hong Kong Disneyland Resort at least 2 hours before entry to collect and reserve your tickets. Service hours: 10:00 AM to 8:30 PM</para>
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
                    /// <para>The entry type. Valid values: 1: ticket collection entry. 2: voucher entry.</para>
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
                        /// <para>Enter with QR code</para>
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
                    /// <para>Specifies whether group assembly is required for park entry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("NeedAssemble")]
                    [Validation(Required=false)]
                    public bool? NeedAssemble { get; set; }

                    /// <summary>
                    /// <para>Specifies whether advance reservation is required for park entry.</para>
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
                    /// <para>Bring a valid ID document</para>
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
                        /// <para>Collect ticket with SMS confirmation</para>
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
                        /// <para>The available days per week. Valid values: 1 (Monday) through 7 (Sunday).</para>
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
                            /// <para>The anchor type. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: fixed time</description></item>
                            /// <item><description>2: selected travel date</description></item>
                            /// <item><description>3: ticket issuance time</description></item>
                            /// <item><description>4: expiration date</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("Anchor")]
                            [Validation(Required=false)]
                            public int? Anchor { get; set; }

                            /// <summary>
                            /// <para>The fixed time. Required when anchor=1. Format: yyyy-MM-dd.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-01-01</para>
                            /// </summary>
                            [NameInMap("FixedTime")]
                            [Validation(Required=false)]
                            public string FixedTime { get; set; }

                            /// <summary>
                            /// <para>The time of day corresponding to the offset day, in HH:MM format.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: days</description></item>
                            /// <item><description>2: hours</description></item>
                            /// <item><description>3: minutes</description></item>
                            /// </list>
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
                            /// <para>The anchor type. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: fixed time</description></item>
                            /// <item><description>2: selected travel date</description></item>
                            /// <item><description>3: ticket issuance time</description></item>
                            /// <item><description>4: expiration date</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("Anchor")]
                            [Validation(Required=false)]
                            public int? Anchor { get; set; }

                            /// <summary>
                            /// <para>The fixed time. Required when anchor=1. Format: yyyy-MM-dd.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2026-01-01</para>
                            /// </summary>
                            [NameInMap("FixedTime")]
                            [Validation(Required=false)]
                            public string FixedTime { get; set; }

                            /// <summary>
                            /// <para>The time of day corresponding to the offset day, in HH:MM format.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>18:00</para>
                            /// </summary>
                            [NameInMap("OffsetDayOfTime")]
                            [Validation(Required=false)]
                            public string OffsetDayOfTime { get; set; }

                            /// <summary>
                            /// <para>The offset unit. An empty value indicates no offset. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>1: days</description></item>
                            /// <item><description>2: hours</description></item>
                            /// <item><description>3: minutes</description></item>
                            /// </list>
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
                        /// <para>The unavailable dates in yyyy-MM-dd format.</para>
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
            /// <para>The total number of records.</para>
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
        /// <para>ScenicId is invalid</para>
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
        /// <para>Indicates whether the request succeeded.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
