// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class BookResponseBody : TeaModel {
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
        /// <para>The data returned when the request is successfully processed.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public BookResponseBodyData Data { get; set; }
        public class BookResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of order information.</para>
            /// </summary>
            [NameInMap("order_list")]
            [Validation(Required=false)]
            public List<BookResponseBodyDataOrderList> OrderList { get; set; }
            public class BookResponseBodyDataOrderList : TeaModel {
                /// <summary>
                /// <para>The order attributes.</para>
                /// </summary>
                [NameInMap("order_attribute")]
                [Validation(Required=false)]
                public BookResponseBodyDataOrderListOrderAttribute OrderAttribute { get; set; }
                public class BookResponseBodyDataOrderListOrderAttribute : TeaModel {
                    /// <summary>
                    /// <para>The ABA locked exchange rate information. This parameter has a value only when the payment method is ABA payment and the quotation currency is different from the deduction currency.</para>
                    /// </summary>
                    [NameInMap("aba_pay_lock_rate_info")]
                    [Validation(Required=false)]
                    public BookResponseBodyDataOrderListOrderAttributeAbaPayLockRateInfo AbaPayLockRateInfo { get; set; }
                    public class BookResponseBodyDataOrderListOrderAttributeAbaPayLockRateInfo : TeaModel {
                        /// <summary>
                        /// <para>The intended payment amount, which is the deduction price converted from the quotation price.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>14.2854</para>
                        /// </summary>
                        [NameInMap("pay_intended_amount")]
                        [Validation(Required=false)]
                        public string PayIntendedAmount { get; set; }

                        /// <summary>
                        /// <para>The intended payment currency code, which is the deduction currency and the actual currency paid by the user.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>CNY</para>
                        /// </summary>
                        [NameInMap("pay_intended_currency_code")]
                        [Validation(Required=false)]
                        public string PayIntendedCurrencyCode { get; set; }

                        /// <summary>
                        /// <para>The quotation currency code.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>USD</para>
                        /// </summary>
                        [NameInMap("quotation_currency_code")]
                        [Validation(Required=false)]
                        public string QuotationCurrencyCode { get; set; }

                        /// <summary>
                        /// <para>The locked exchange rate, which is the exchange rate used to convert the quotation price to the actual payment price.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>7.1427</para>
                        /// </summary>
                        [NameInMap("to_pay_currency_rate")]
                        [Validation(Required=false)]
                        public string ToPayCurrencyRate { get; set; }

                    }

                }

                /// <summary>
                /// <para>The order number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4966***617111</para>
                /// </summary>
                [NameInMap("order_num")]
                [Validation(Required=false)]
                public long? OrderNum { get; set; }

            }

        }

        /// <summary>
        /// <para>The business error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("error_code")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The data carried in the error response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("error_data")]
        [Validation(Required=false)]
        public BookResponseBodyErrorData ErrorData { get; set; }
        public class BookResponseBodyErrorData : TeaModel {
            /// <summary>
            /// <para>The list of order information. If a booking request is repeatedly submitted with the same input parameters and the previous booking was successful, the order number is returned.</para>
            /// </summary>
            [NameInMap("order_list")]
            [Validation(Required=false)]
            public List<BookResponseBodyErrorDataOrderList> OrderList { get; set; }
            public class BookResponseBodyErrorDataOrderList : TeaModel {
                /// <summary>
                /// <para>The order attributes.</para>
                /// </summary>
                [NameInMap("order_attribute")]
                [Validation(Required=false)]
                public BookResponseBodyErrorDataOrderListOrderAttribute OrderAttribute { get; set; }
                public class BookResponseBodyErrorDataOrderListOrderAttribute : TeaModel {
                    /// <summary>
                    /// <para>The ABA locked exchange rate information. This parameter has a value only when the payment method is ABA payment and the quotation currency is different from the deduction currency.</para>
                    /// </summary>
                    [NameInMap("aba_pay_lock_rate_info")]
                    [Validation(Required=false)]
                    public BookResponseBodyErrorDataOrderListOrderAttributeAbaPayLockRateInfo AbaPayLockRateInfo { get; set; }
                    public class BookResponseBodyErrorDataOrderListOrderAttributeAbaPayLockRateInfo : TeaModel {
                        /// <summary>
                        /// <para>The intended payment amount, which is the deduction price converted from the quotation price.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>14.2854</para>
                        /// </summary>
                        [NameInMap("pay_intended_amount")]
                        [Validation(Required=false)]
                        public string PayIntendedAmount { get; set; }

                        /// <summary>
                        /// <para>The intended payment currency code, which is the deduction currency and the actual currency paid by the user.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>CNY</para>
                        /// </summary>
                        [NameInMap("pay_intended_currency_code")]
                        [Validation(Required=false)]
                        public string PayIntendedCurrencyCode { get; set; }

                        /// <summary>
                        /// <para>The quotation currency code.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>USD</para>
                        /// </summary>
                        [NameInMap("quotation_currency_code")]
                        [Validation(Required=false)]
                        public string QuotationCurrencyCode { get; set; }

                        /// <summary>
                        /// <para>The locked exchange rate, which is the exchange rate used to convert the quotation price to the actual payment price.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>7.1427</para>
                        /// </summary>
                        [NameInMap("to_pay_currency_rate")]
                        [Validation(Required=false)]
                        public string ToPayCurrencyRate { get; set; }

                    }

                }

                /// <summary>
                /// <para>The order number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4966***617111</para>
                /// </summary>
                [NameInMap("order_num")]
                [Validation(Required=false)]
                public long? OrderNum { get; set; }

            }

        }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("error_msg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP request status. The value is always 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
