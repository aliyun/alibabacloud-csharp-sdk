// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class QueryParentTunnelMetricRequest : TeaModel {
        /// <summary>
        /// <para>The list of grouping dimensions. Valid values: quota and project. The project dimension applies only to the slot usage of the default Tunnel.</para>
        /// </summary>
        [NameInMap("groupList")]
        [Validation(Required=false)]
        public List<string> GroupList { get; set; }

        /// <summary>
        /// <para>The sampling interval in seconds. Valid values: 60, 300, and 900. When explicitly specified, the maximum query span is 3 days. If omitted, the interval is automatically selected based on the duration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("interval")]
        [Validation(Required=false)]
        public long? Interval { get; set; }

        /// <summary>
        /// <para>The level-1 Tunnel quota selection. Pass default to query the default Tunnel. If omitted, the summary of exclusive Tunnels is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("parentQuotaNickname")]
        [Validation(Required=false)]
        public string ParentQuotaNickname { get; set; }

        /// <summary>
        /// <para>The end time of the query, represented as a UNIX timestamp in seconds. It must be later than startTime.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1767229200</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The start time of the query, represented as a UNIX timestamp in seconds. The maximum query span is 7 days.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1767225600</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The aggregation method within the sampling window. max indicates the maximum value, and avg indicates the average value. Default value: max.</para>
        /// 
        /// <b>Example:</b>
        /// <para>max</para>
        /// </summary>
        [NameInMap("strategy")]
        [Validation(Required=false)]
        public string Strategy { get; set; }

    }

}
