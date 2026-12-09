// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TicketCheckRefundRequest : TeaModel {
        /// <summary>
        /// <para>The distributor account number.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("AccountNo")]
        [Validation(Required=false)]
        public long? AccountNo { get; set; }

        /// <summary>
        /// <para>The distributor order ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("DistributorOrderId")]
        [Validation(Required=false)]
        public string DistributorOrderId { get; set; }

        /// <summary>
        /// <para>The reason for the refund.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Change of plans</para>
        /// </summary>
        [NameInMap("RefundReason")]
        [Validation(Required=false)]
        public string RefundReason { get; set; }

        /// <summary>
        /// <para>The remarks for the refund.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Schedule conflict</para>
        /// </summary>
        [NameInMap("RefundRemark")]
        [Validation(Required=false)]
        public string RefundRemark { get; set; }

    }

}
