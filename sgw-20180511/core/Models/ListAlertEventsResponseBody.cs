// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class ListAlertEventsResponseBody : TeaModel {
        /// <summary>
        /// <para>The information about the alert events.</para>
        /// </summary>
        [NameInMap("AlertEvents")]
        [Validation(Required=false)]
        public List<ListAlertEventsResponseBodyAlertEvents> AlertEvents { get; set; }
        public class ListAlertEventsResponseBodyAlertEvents : TeaModel {
            /// <summary>
            /// <para><b>[Deprecated]</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>”“</para>
            /// </summary>
            [NameInMap("AccountId")]
            [Validation(Required=false)]
            public long? AccountId { get; set; }

            /// <summary>
            /// <para><b>[Deprecated]</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>”“</para>
            /// </summary>
            [NameInMap("Display")]
            [Validation(Required=false)]
            public bool? Display { get; set; }

            /// <summary>
            /// <para>The time when the alert was first triggered.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1761559501337</para>
            /// </summary>
            [NameInMap("FirstTriggerTimestamp")]
            [Validation(Required=false)]
            public long? FirstTriggerTimestamp { get; set; }

            /// <summary>
            /// <para>The gateway ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gw-000dx594q3j5o663s8nx</para>
            /// </summary>
            [NameInMap("GatewayId")]
            [Validation(Required=false)]
            public string GatewayId { get; set; }

            /// <summary>
            /// <para><b>[Deprecated]</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>”“</para>
            /// </summary>
            [NameInMap("GatewayStatus")]
            [Validation(Required=false)]
            public string GatewayStatus { get; set; }

            /// <summary>
            /// <para>The time when the alert was last triggered.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1761570323090</para>
            /// </summary>
            [NameInMap("LastTriggerTimestamp")]
            [Validation(Required=false)]
            public long? LastTriggerTimestamp { get; set; }

            /// <summary>
            /// <para>The alert level. Valid value: warn.</para>
            /// 
            /// <b>Example:</b>
            /// <para>warn</para>
            /// </summary>
            [NameInMap("Level")]
            [Validation(Required=false)]
            public string Level { get; set; }

            /// <summary>
            /// <para>The region ID of the gateway.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The share index ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NFSnfs_share</para>
            /// </summary>
            [NameInMap("ShareIndexId")]
            [Validation(Required=false)]
            public string ShareIndexId { get; set; }

            /// <summary>
            /// <para><b>[Deprecated]</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>”“</para>
            /// </summary>
            [NameInMap("ShareStatus")]
            [Validation(Required=false)]
            public string ShareStatus { get; set; }

            /// <summary>
            /// <para>The status of the alert event. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>alerting: The alert is active.</description></item>
            /// <item><description>restored: Restored to normal.</description></item>
            /// <item><description>gatewayDeleted: The gateway is deleted.</description></item>
            /// <item><description>shareDeleted: The share is deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>alerting</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The gateway cluster ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sb-000iymnht76bdwsho0lm</para>
            /// </summary>
            [NameInMap("StorageBundleId")]
            [Validation(Required=false)]
            public string StorageBundleId { get; set; }

            /// <summary>
            /// <para>The alerting type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>throttling: Throttling.</description></item>
            /// <item><description>uploadQueueFull: The upload queue is full.</description></item>
            /// <item><description>lowMetaSpace: Insufficient metadata space.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>uploadQueueFull</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The status code. A status code of 200 indicates that the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The description of the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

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

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>395B1136-982E-4F95-BDCE-7323FFEF499E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful.</para>
        /// <list type="bullet">
        /// <item><description>true: The call was successful.</description></item>
        /// <item><description>false: The call failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of alert events.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
