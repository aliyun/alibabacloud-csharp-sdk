// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class ListAlertEventsRequest : TeaModel {
        /// <summary>
        /// <para>The end timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1761570323090</para>
        /// </summary>
        [NameInMap("FirstTriggerTimestampEndTime")]
        [Validation(Required=false)]
        public long? FirstTriggerTimestampEndTime { get; set; }

        /// <summary>
        /// <para>The start timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1761559501337</para>
        /// </summary>
        [NameInMap("FirstTriggerTimestampStartTime")]
        [Validation(Required=false)]
        public long? FirstTriggerTimestampStartTime { get; set; }

        /// <summary>
        /// <para>The gateway ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-000eg44nmxbsfwbvq***</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The region ID of the gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("GatewayRegionId")]
        [Validation(Required=false)]
        public string GatewayRegionId { get; set; }

        /// <summary>
        /// <para>The page number of the gateway list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page in the gateway list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The share name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nfs_share</para>
        /// </summary>
        [NameInMap("ShareIndexId")]
        [Validation(Required=false)]
        public string ShareIndexId { get; set; }

        /// <summary>
        /// <para>The status of the alert events to list. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>alerting</b>: Lists only active alert events.</description></item>
        /// <item><description>Empty: Lists all alert events.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>alerting</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
