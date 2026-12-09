// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TicketCheckRefundResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TicketCheckRefundResponseBodyData Data { get; set; }
        public class TicketCheckRefundResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether the order is eligible for a refund.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CanRefund")]
            [Validation(Required=false)]
            public bool? CanRefund { get; set; }

            /// <summary>
            /// <para>The amount eligible for refund.</para>
            /// </summary>
            [NameInMap("RefundAmount")]
            [Validation(Required=false)]
            public TicketCheckRefundResponseBodyDataRefundAmount RefundAmount { get; set; }
            public class TicketCheckRefundResponseBodyDataRefundAmount : TeaModel {
                /// <summary>
                /// <para>The amount in the smallest unit of the currency.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10000</para>
                /// </summary>
                [NameInMap("Amount")]
                [Validation(Required=false)]
                public long? Amount { get; set; }

                /// <summary>
                /// <para>The currency code, such as USD or CNY.</para>
                /// 
                /// <b>Example:</b>
                /// <para>USD</para>
                /// </summary>
                [NameInMap("CurrencyCode")]
                [Validation(Required=false)]
                public string CurrencyCode { get; set; }

            }

            /// <summary>
            /// <para>The refund rule.</para>
            /// </summary>
            [NameInMap("RefundRule")]
            [Validation(Required=false)]
            public TicketCheckRefundResponseBodyDataRefundRule RefundRule { get; set; }
            public class TicketCheckRefundResponseBodyDataRefundRule : TeaModel {
                /// <summary>
                /// <para>The tiered refund rules.</para>
                /// </summary>
                [NameInMap("RefundStageRules")]
                [Validation(Required=false)]
                public List<TicketCheckRefundResponseBodyDataRefundRuleRefundStageRules> RefundStageRules { get; set; }
                public class TicketCheckRefundResponseBodyDataRefundRuleRefundStageRules : TeaModel {
                    /// <summary>
                    /// <para>The service fee value. The meaning of this field depends on the value of feeType.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10000</para>
                    /// </summary>
                    [NameInMap("Fee")]
                    [Validation(Required=false)]
                    public double? Fee { get; set; }

                    /// <summary>
                    /// <para>The billing basis. Valid values: 1: per ticket. 2: per order.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("FeeBase")]
                    [Validation(Required=false)]
                    public int? FeeBase { get; set; }

                    /// <summary>
                    /// <para>The type of refund service fee. Valid values: 1: percentage. 2: fixed amount.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("FeeType")]
                    [Validation(Required=false)]
                    public int? FeeType { get; set; }

                    /// <summary>
                    /// <para>The start time of the tier. A null value indicates no restriction.</para>
                    /// </summary>
                    [NameInMap("From")]
                    [Validation(Required=false)]
                    public TicketCheckRefundResponseBodyDataRefundRuleRefundStageRulesFrom From { get; set; }
                    public class TicketCheckRefundResponseBodyDataRefundRuleRefundStageRulesFrom : TeaModel {
                        /// <summary>
                        /// <para>The anchor type. Valid values: 1: fixed time. 2: selected travel date. 3: ticket issuance time. 4: expiration date.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Anchor")]
                        [Validation(Required=false)]
                        public int? Anchor { get; set; }

                        /// <summary>
                        /// <para>The fixed time. Required when anchor is set to 1. Format: yyyy-MM-dd.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-01-01</para>
                        /// </summary>
                        [NameInMap("FixedTime")]
                        [Validation(Required=false)]
                        public string FixedTime { get; set; }

                        /// <summary>
                        /// <para>The time of day on the offset date, in HH:MM format.</para>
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
                    /// <para>The end time of the tier. A null value indicates no restriction.</para>
                    /// </summary>
                    [NameInMap("To")]
                    [Validation(Required=false)]
                    public TicketCheckRefundResponseBodyDataRefundRuleRefundStageRulesTo To { get; set; }
                    public class TicketCheckRefundResponseBodyDataRefundRuleRefundStageRulesTo : TeaModel {
                        /// <summary>
                        /// <para>The anchor type. Valid values: 1: fixed time. 2: selected travel date. 3: ticket issuance time. 4: expiration date.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Anchor")]
                        [Validation(Required=false)]
                        public int? Anchor { get; set; }

                        /// <summary>
                        /// <para>The fixed time. Required when anchor is set to 1. Format: yyyy-MM-dd.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-01-01</para>
                        /// </summary>
                        [NameInMap("FixedTime")]
                        [Validation(Required=false)]
                        public string FixedTime { get; set; }

                        /// <summary>
                        /// <para>The time of day on the offset date, in HH:MM format.</para>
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
                /// <para>The refund type. Valid values: 1: refundable at any time. 2: conditionally refundable. 3: non-refundable.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("RefundType")]
                [Validation(Required=false)]
                public int? RefundType { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DistributorOrderIdInvalid</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid distributor order ID</para>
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
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
