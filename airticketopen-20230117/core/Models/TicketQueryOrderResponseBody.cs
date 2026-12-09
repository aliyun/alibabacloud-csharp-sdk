// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TicketQueryOrderResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TicketQueryOrderResponseBodyData Data { get; set; }
        public class TicketQueryOrderResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The order information.</para>
            /// </summary>
            [NameInMap("Order")]
            [Validation(Required=false)]
            public TicketQueryOrderResponseBodyDataOrder Order { get; set; }
            public class TicketQueryOrderResponseBodyDataOrder : TeaModel {
                /// <summary>
                /// <para>The fund status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Unpaid.</description></item>
                /// <item><description>2: Payment in progress.</description></item>
                /// <item><description>3: Completed.</description></item>
                /// <item><description>4: Refunded.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("FundStatus")]
                [Validation(Required=false)]
                public int? FundStatus { get; set; }

                /// <summary>
                /// <para>The Alibaba Travel order ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456</para>
                /// </summary>
                [NameInMap("OrderId")]
                [Validation(Required=false)]
                public string OrderId { get; set; }

                /// <summary>
                /// <para>The order status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Pending payment.</description></item>
                /// <item><description>2: Pending ticketing.</description></item>
                /// <item><description>3: Completed.</description></item>
                /// <item><description>4: Closed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("OrderStatus")]
                [Validation(Required=false)]
                public int? OrderStatus { get; set; }

            }

            /// <summary>
            /// <para>The list of vouchers.</para>
            /// </summary>
            [NameInMap("Vouchers")]
            [Validation(Required=false)]
            public List<TicketQueryOrderResponseBodyDataVouchers> Vouchers { get; set; }
            public class TicketQueryOrderResponseBodyDataVouchers : TeaModel {
                /// <summary>
                /// <para>The voucher code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567890</para>
                /// </summary>
                [NameInMap("Code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The total number of times the voucher can be redeemed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("TotalTimes")]
                [Validation(Required=false)]
                public int? TotalTimes { get; set; }

                /// <summary>
                /// <para>The voucher type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Voucher code.</description></item>
                /// <item><description>2: Image.</description></item>
                /// <item><description>3: PDF.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public int? Type { get; set; }

                /// <summary>
                /// <para>The URL of the QR code voucher image.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://www.alitrip.com/1234567890.png">https://www.alitrip.com/1234567890.png</a></para>
                /// </summary>
                [NameInMap("Url")]
                [Validation(Required=false)]
                public string Url { get; set; }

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
