// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TicketQueryRefundOrderResponseBody : TeaModel {
        /// <summary>
        /// <para>The data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TicketQueryRefundOrderResponseBodyData Data { get; set; }
        public class TicketQueryRefundOrderResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of refund orders.</para>
            /// </summary>
            [NameInMap("RefundOrders")]
            [Validation(Required=false)]
            public List<TicketQueryRefundOrderResponseBodyDataRefundOrders> RefundOrders { get; set; }
            public class TicketQueryRefundOrderResponseBodyDataRefundOrders : TeaModel {
                /// <summary>
                /// <para>The fund status. Valid values: 1: Not refunded. 2: Refunding. 3: Refunded. 4: Refund failed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("FundStatus")]
                [Validation(Required=false)]
                public int? FundStatus { get; set; }

                /// <summary>
                /// <para>The order status. Valid values: 1: Pending review. 2: Pending refund. 3: Completed. 4: Rejected. 5: Canceled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("OrderStatus")]
                [Validation(Required=false)]
                public int? OrderStatus { get; set; }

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
        /// <para>The distributor order ID is invalid</para>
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
