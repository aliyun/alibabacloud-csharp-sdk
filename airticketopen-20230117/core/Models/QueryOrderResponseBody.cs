// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class QueryOrderResponseBody : TeaModel {
        /// <summary>
        /// <para>The business data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public QueryOrderResponseBodyData Data { get; set; }
        public class QueryOrderResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The buyer ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("BuyerId")]
            [Validation(Required=false)]
            public string BuyerId { get; set; }

            /// <summary>
            /// <para>The external order number of the buyer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EXT_ORDER_001</para>
            /// </summary>
            [NameInMap("ExternalOrderNo")]
            [Validation(Required=false)]
            public string ExternalOrderNo { get; set; }

            /// <summary>
            /// <para>The creation time (UTC timestamp in milliseconds).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1672531200000</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <para>The item information.</para>
            /// </summary>
            [NameInMap("ItemInfo")]
            [Validation(Required=false)]
            public QueryOrderResponseBodyDataItemInfo ItemInfo { get; set; }
            public class QueryOrderResponseBodyDataItemInfo : TeaModel {
                /// <summary>
                /// <para>The cancellation and modification policy.</para>
                /// </summary>
                [NameInMap("CancelPolicy")]
                [Validation(Required=false)]
                public QueryOrderResponseBodyDataItemInfoCancelPolicy CancelPolicy { get; set; }
                public class QueryOrderResponseBodyDataItemInfoCancelPolicy : TeaModel {
                    /// <summary>
                    /// <para>The details of the cancellation and modification penalties.</para>
                    /// </summary>
                    [NameInMap("Penalties")]
                    [Validation(Required=false)]
                    public List<QueryOrderResponseBodyDataItemInfoCancelPolicyPenalties> Penalties { get; set; }
                    public class QueryOrderResponseBodyDataItemInfoCancelPolicyPenalties : TeaModel {
                        /// <summary>
                        /// <para>The currency code. This parameter has a value only when the penalty type is AMOUNT.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>USD</para>
                        /// </summary>
                        [NameInMap("Currency")]
                        [Validation(Required=false)]
                        public string Currency { get; set; }

                        /// <summary>
                        /// <para>The effective end time (UTC timestamp in milliseconds).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1672617600000</para>
                        /// </summary>
                        [NameInMap("End")]
                        [Validation(Required=false)]
                        public long? End { get; set; }

                        /// <summary>
                        /// <para>The penalty type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>PERCENTAGE</para>
                        /// </summary>
                        [NameInMap("PenaltyType")]
                        [Validation(Required=false)]
                        public string PenaltyType { get; set; }

                        /// <summary>
                        /// <para>The penalty value, which can be a percentage, an amount, or a number of nights.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>50</para>
                        /// </summary>
                        [NameInMap("PenaltyValue")]
                        [Validation(Required=false)]
                        public string PenaltyValue { get; set; }

                        /// <summary>
                        /// <para>The effective start time (UTC timestamp in milliseconds).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1672531200000</para>
                        /// </summary>
                        [NameInMap("Start")]
                        [Validation(Required=false)]
                        public long? Start { get; set; }

                        /// <summary>
                        /// <para>TracerId</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>TracerId</para>
                        /// </summary>
                        [NameInMap("TracerId")]
                        [Validation(Required=false)]
                        public string TracerId { get; set; }

                    }

                    /// <summary>
                    /// <para>The type of the cancellation and modification policy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>FREE_CANCELLATION</para>
                    /// </summary>
                    [NameInMap("PolicyType")]
                    [Validation(Required=false)]
                    public string PolicyType { get; set; }

                    /// <summary>
                    /// <para>TracerId</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TracerId</para>
                    /// </summary>
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                }

                /// <summary>
                /// <para>The check-in date in yyyy-MM-dd format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-07-01</para>
                /// </summary>
                [NameInMap("CheckIn")]
                [Validation(Required=false)]
                public string CheckIn { get; set; }

                /// <summary>
                /// <para>The number of guests.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("CheckInNumber")]
                [Validation(Required=false)]
                public int? CheckInNumber { get; set; }

                /// <summary>
                /// <para>The check-out date in yyyy-MM-dd format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-07-03</para>
                /// </summary>
                [NameInMap("CheckOut")]
                [Validation(Required=false)]
                public string CheckOut { get; set; }

                /// <summary>
                /// <para>The daily room rates.</para>
                /// </summary>
                [NameInMap("DailyPrices")]
                [Validation(Required=false)]
                public List<QueryOrderResponseBodyDataItemInfoDailyPrices> DailyPrices { get; set; }
                public class QueryOrderResponseBodyDataItemInfoDailyPrices : TeaModel {
                    /// <summary>
                    /// <para>The date.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>LocalDate</para>
                    /// </summary>
                    [NameInMap("Date")]
                    [Validation(Required=false)]
                    public string Date { get; set; }

                    /// <summary>
                    /// <para>The price.</para>
                    /// </summary>
                    [NameInMap("Price")]
                    [Validation(Required=false)]
                    public QueryOrderResponseBodyDataItemInfoDailyPricesPrice Price { get; set; }
                    public class QueryOrderResponseBodyDataItemInfoDailyPricesPrice : TeaModel {
                        /// <summary>
                        /// <para>cent</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Cent")]
                        [Validation(Required=false)]
                        public long? Cent { get; set; }

                        /// <summary>
                        /// <para>The currency.</para>
                        /// </summary>
                        [NameInMap("Currency")]
                        [Validation(Required=false)]
                        public QueryOrderResponseBodyDataItemInfoDailyPricesPriceCurrency Currency { get; set; }
                        public class QueryOrderResponseBodyDataItemInfoDailyPricesPriceCurrency : TeaModel {
                            /// <summary>
                            /// <para>The currency code.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>USD</para>
                            /// </summary>
                            [NameInMap("CurrencyCode")]
                            [Validation(Required=false)]
                            public string CurrencyCode { get; set; }

                            /// <summary>
                            /// <para>DefaultFractionDigits</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("DefaultFractionDigits")]
                            [Validation(Required=false)]
                            public int? DefaultFractionDigits { get; set; }

                            /// <summary>
                            /// <para>NumericCode</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("NumericCode")]
                            [Validation(Required=false)]
                            public int? NumericCode { get; set; }

                        }

                    }

                }

                /// <summary>
                /// <para>The meal information.</para>
                /// </summary>
                [NameInMap("Meal")]
                [Validation(Required=false)]
                public QueryOrderResponseBodyDataItemInfoMeal Meal { get; set; }
                public class QueryOrderResponseBodyDataItemInfoMeal : TeaModel {
                    /// <summary>
                    /// <para>The description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Breakfast included</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The meal type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BREAKFAST</para>
                    /// </summary>
                    [NameInMap("MealType")]
                    [Validation(Required=false)]
                    public string MealType { get; set; }

                    /// <summary>
                    /// <para>TracerId</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TracerId</para>
                    /// </summary>
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                }

                /// <summary>
                /// <para>The number of rooms.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RoomCount")]
                [Validation(Required=false)]
                public int? RoomCount { get; set; }

                /// <summary>
                /// <para>The total selling price.</para>
                /// </summary>
                [NameInMap("SellingTotalPrice")]
                [Validation(Required=false)]
                public QueryOrderResponseBodyDataItemInfoSellingTotalPrice SellingTotalPrice { get; set; }
                public class QueryOrderResponseBodyDataItemInfoSellingTotalPrice : TeaModel {
                    /// <summary>
                    /// <para>The amount in the smallest currency unit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10000</para>
                    /// </summary>
                    [NameInMap("Amount")]
                    [Validation(Required=false)]
                    public string Amount { get; set; }

                    /// <summary>
                    /// <para>The currency code based on ISO 4217.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>USD</para>
                    /// </summary>
                    [NameInMap("Currency")]
                    [Validation(Required=false)]
                    public string Currency { get; set; }

                    /// <summary>
                    /// <para>TracerId</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TraceId</para>
                    /// </summary>
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                }

            }

            /// <summary>
            /// <para>The order number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SO202606290001</para>
            /// </summary>
            [NameInMap("OrderNo")]
            [Validation(Required=false)]
            public string OrderNo { get; set; }

            /// <summary>
            /// <para>The payment information.</para>
            /// </summary>
            [NameInMap("Payment")]
            [Validation(Required=false)]
            public QueryOrderResponseBodyDataPayment Payment { get; set; }
            public class QueryOrderResponseBodyDataPayment : TeaModel {
                /// <summary>
                /// <para>The payment amount.</para>
                /// </summary>
                [NameInMap("Amount")]
                [Validation(Required=false)]
                public QueryOrderResponseBodyDataPaymentAmount Amount { get; set; }
                public class QueryOrderResponseBodyDataPaymentAmount : TeaModel {
                    /// <summary>
                    /// <para>The amount in the smallest currency unit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10000</para>
                    /// </summary>
                    [NameInMap("Amount")]
                    [Validation(Required=false)]
                    public string Amount { get; set; }

                    /// <summary>
                    /// <para>The currency code based on ISO 4217.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>USD</para>
                    /// </summary>
                    [NameInMap("Currency")]
                    [Validation(Required=false)]
                    public string Currency { get; set; }

                    /// <summary>
                    /// <para>TracerId</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TracerId</para>
                    /// </summary>
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                }

                /// <summary>
                /// <para>The payment completion time (UTC timestamp in milliseconds).</para>
                /// 
                /// <b>Example:</b>
                /// <para>1672531200000</para>
                /// </summary>
                [NameInMap("GmtPaid")]
                [Validation(Required=false)]
                public long? GmtPaid { get; set; }

                /// <summary>
                /// <para>The payment method.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BALANCE</para>
                /// </summary>
                [NameInMap("PaymentMethod")]
                [Validation(Required=false)]
                public string PaymentMethod { get; set; }

                /// <summary>
                /// <para>The payment transaction ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PAY202606290001</para>
                /// </summary>
                [NameInMap("PaymentTransactionId")]
                [Validation(Required=false)]
                public string PaymentTransactionId { get; set; }

            }

            /// <summary>
            /// <para>The list of refund orders.</para>
            /// </summary>
            [NameInMap("RefundOrders")]
            [Validation(Required=false)]
            public List<QueryOrderResponseBodyDataRefundOrders> RefundOrders { get; set; }
            public class QueryOrderResponseBodyDataRefundOrders : TeaModel {
                /// <summary>
                /// <para>The creation time of the refund order. The value is a UTC timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1672531200000</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public long? GmtCreate { get; set; }

                /// <summary>
                /// <para>The refund transaction ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TXN001</para>
                /// </summary>
                [NameInMap("RefundTransactionId")]
                [Validation(Required=false)]
                public string RefundTransactionId { get; set; }

                /// <summary>
                /// <para>The rejection reason.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Does not meet the conditions</para>
                /// </summary>
                [NameInMap("RejectReason")]
                [Validation(Required=false)]
                public string RejectReason { get; set; }

                /// <summary>
                /// <para>The external refund order number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RF202606290001</para>
                /// </summary>
                [NameInMap("SellRefundOrderNo")]
                [Validation(Required=false)]
                public string SellRefundOrderNo { get; set; }

                /// <summary>
                /// <para>The unified refund status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>REFUNDED</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The total penalty amount on the sales side.</para>
                /// </summary>
                [NameInMap("TotalPenaltyAmount")]
                [Validation(Required=false)]
                public QueryOrderResponseBodyDataRefundOrdersTotalPenaltyAmount TotalPenaltyAmount { get; set; }
                public class QueryOrderResponseBodyDataRefundOrdersTotalPenaltyAmount : TeaModel {
                    /// <summary>
                    /// <para>The amount in the smallest currency unit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10000</para>
                    /// </summary>
                    [NameInMap("Amount")]
                    [Validation(Required=false)]
                    public string Amount { get; set; }

                    /// <summary>
                    /// <para>The currency code based on ISO 4217.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>USD</para>
                    /// </summary>
                    [NameInMap("Currency")]
                    [Validation(Required=false)]
                    public string Currency { get; set; }

                    /// <summary>
                    /// <para>TracerId</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TraceId</para>
                    /// </summary>
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                }

                /// <summary>
                /// <para>The actual refund amount.</para>
                /// </summary>
                [NameInMap("TotalRefundAmount")]
                [Validation(Required=false)]
                public QueryOrderResponseBodyDataRefundOrdersTotalRefundAmount TotalRefundAmount { get; set; }
                public class QueryOrderResponseBodyDataRefundOrdersTotalRefundAmount : TeaModel {
                    /// <summary>
                    /// <para>The amount in the smallest currency unit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10000</para>
                    /// </summary>
                    [NameInMap("Amount")]
                    [Validation(Required=false)]
                    public string Amount { get; set; }

                    /// <summary>
                    /// <para>The currency code based on ISO 4217.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>USD</para>
                    /// </summary>
                    [NameInMap("Currency")]
                    [Validation(Required=false)]
                    public string Currency { get; set; }

                    /// <summary>
                    /// <para>TracerId</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TraceId</para>
                    /// </summary>
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                }

            }

            /// <summary>
            /// <para>The list of room stays.</para>
            /// </summary>
            [NameInMap("RoomStays")]
            [Validation(Required=false)]
            public List<QueryOrderResponseBodyDataRoomStays> RoomStays { get; set; }
            public class QueryOrderResponseBodyDataRoomStays : TeaModel {
                /// <summary>
                /// <para>The room confirmation ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CONF001</para>
                /// </summary>
                [NameInMap("ConfirmationId")]
                [Validation(Required=false)]
                public string ConfirmationId { get; set; }

                /// <summary>
                /// <para>The list of guests.</para>
                /// </summary>
                [NameInMap("Guests")]
                [Validation(Required=false)]
                public List<QueryOrderResponseBodyDataRoomStaysGuests> Guests { get; set; }
                public class QueryOrderResponseBodyDataRoomStaysGuests : TeaModel {
                    /// <summary>
                    /// <para>The first name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>John</para>
                    /// </summary>
                    [NameInMap("FirstName")]
                    [Validation(Required=false)]
                    public string FirstName { get; set; }

                    /// <summary>
                    /// <para>The last name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Doe</para>
                    /// </summary>
                    [NameInMap("LastName")]
                    [Validation(Required=false)]
                    public string LastName { get; set; }

                    /// <summary>
                    /// <para>TraceId</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TracerId</para>
                    /// </summary>
                    [NameInMap("TracerId")]
                    [Validation(Required=false)]
                    public string TracerId { get; set; }

                }

                /// <summary>
                /// <para>The room index, starting from 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RoomIndex")]
                [Validation(Required=false)]
                public int? RoomIndex { get; set; }

                /// <summary>
                /// <para>The room name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Deluxe king room</para>
                /// </summary>
                [NameInMap("RoomName")]
                [Validation(Required=false)]
                public string RoomName { get; set; }

            }

            /// <summary>
            /// <para>The sales channel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>POP</para>
            /// </summary>
            [NameInMap("SalesChannel")]
            [Validation(Required=false)]
            public string SalesChannel { get; set; }

            /// <summary>
            /// <para>The unified order status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CONFIRMED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>TracerId</para>
            /// 
            /// <b>Example:</b>
            /// <para>TracerId</para>
            /// </summary>
            [NameInMap("TracerId")]
            [Validation(Required=false)]
            public string TracerId { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CreateOrderFailed</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Failed to create order</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>260E4F99-983D-1919-834C-5C42E98E5B2B</para>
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

        /// <summary>
        /// <para>TracerId</para>
        /// 
        /// <b>Example:</b>
        /// <para>TracerId</para>
        /// </summary>
        [NameInMap("TracerId")]
        [Validation(Required=false)]
        public string TracerId { get; set; }

    }

}
