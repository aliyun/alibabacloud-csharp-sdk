// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class StartNisTrafficRankingShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The start timestamp of the query, in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1638239092000</para>
        /// </summary>
        [NameInMap("BeginTime")]
        [Validation(Required=false)]
        public long? BeginTime { get; set; }

        /// <summary>
        /// <para>The network traffic direction based on Alibaba Cloud resources.</para>
        /// <para>In: inbound traffic to the destination resource.
        /// Out: outbound traffic from the destination resource.</para>
        /// <list type="bullet">
        /// <item><description><para>VPC flow log scenario (TrafficScenario = VpcFlowLogAll or VpcFlowLogInternet):</para>
        /// <list type="bullet">
        /// <item><description>In: inbound traffic to the ENI.</description></item>
        /// <item><description>Out: outbound traffic from the ENI.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>TR flow log scenario (TrafficScenario = TRFlowLog):</para>
        /// <list type="bullet">
        /// <item><description>In: inbound traffic to the transit router.</description></item>
        /// <item><description>Out: outbound traffic from the transit router.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>Internet Shared Bandwidth metric analysis scenario (TrafficScenario = CbwpMetric):</para>
        /// <list type="bullet">
        /// <item><description>In: inbound traffic to the EIP.</description></item>
        /// <item><description>Out: outbound traffic from the EIP.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Out</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The end timestamp of the query, in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1684373700099</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The filter conditions used to perform focused network traffic analysis.</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public string FilterShrink { get; set; }

        /// <summary>
        /// <para>The dimensions based on which traffic is aggregated and sorted.</para>
        /// </summary>
        [NameInMap("GroupBy")]
        [Validation(Required=false)]
        public string GroupByShrink { get; set; }

        /// <summary>
        /// <para>The language. Valid values: zh-CN and en-US.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("Language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. If this is the first query or no subsequent query is required, you do not need to specify this parameter. If a subsequent query is required, set this parameter to the NextToken value returned by the previous API call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2A07PfBPlzmmNi/75Qca9SK73UfY48/+WBiREjfVfXqMQxtV8XckOg5lk7F2bhC+</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>You can rank traffic by the following metrics based on the TrafficScenario parameter:</para>
        /// <list type="bullet">
        /// <item><description><para>TrafficScenario = VpcFlowLogAll or VpcFlowLogInternet (VPC flow log scenario):</para>
        /// <list type="bullet">
        /// <item><description>Bytes: bandwidth.</description></item>
        /// <item><description>Packets: number of packets.</description></item>
        /// <item><description>RoundTripTime: TCP RTT.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>TrafficScenario = TRFlowLog (TR flow log scenario):</para>
        /// <list type="bullet">
        /// <item><description>Bytes: bandwidth.</description></item>
        /// <item><description>Packets: number of packets.</description></item>
        /// <item><description>PacketsLostNoRoute: packet loss due to missing routing.</description></item>
        /// <item><description>PacketsLostBlackhole: packet loss due to blackhole routing.</description></item>
        /// <item><description>PacketsLostTTLExpired: packet loss due to TTL timeout.</description></item>
        /// <item><description>BytesIncrease: bandwidth increase.</description></item>
        /// <item><description>BytesIncreaseRatio: bandwidth increase ratio.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>TrafficScenario = CbwpMetric (Internet Shared Bandwidth metric analysis scenario):</para>
        /// <list type="bullet">
        /// <item><description>Bytes: bandwidth.</description></item>
        /// <item><description>Packets: number of packets.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Bytes</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The region where the resource is deployed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionNo")]
        [Validation(Required=false)]
        public string RegionNo { get; set; }

        /// <summary>
        /// <para>The sorting order for network traffic analysis. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ASC: Ascending order.</description></item>
        /// <item><description>DESC: Descending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Desc</para>
        /// </summary>
        [NameInMap("Sort")]
        [Validation(Required=false)]
        public string Sort { get; set; }

        /// <summary>
        /// <para>The storage bucket precision property.</para>
        /// <para>The storage bucket precision is used to query the specified storage aggregation epoch. It supports high precision (such as 1 minute) or long epoch (such as 1 day). The specific precision is determined by the network traffic analysis sampling interval of high-precision traffic statistics or long-epoch traffic statistics when creating or editing a network traffic analysis analyzer.</para>
        /// <list type="bullet">
        /// <item><description><para>The storage precisions supported by the tuples corresponding to the network traffic analysis analyzer are:</para>
        /// <list type="bullet">
        /// <item><description><c>1</c>: Minutes (1 minute).</description></item>
        /// <item><description><c>10</c>: Minutes (10 minutes).</description></item>
        /// <item><description><c>60</c>: Minutes (60 minutes, or 1 hour).</description></item>
        /// <item><description><c>1440</c>: Minutes (1440 minutes, or 1 day).</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>The storage bucket precision is active for two typical purposes:</para>
        /// <list type="bullet">
        /// <item><description>High-precision traffic statistics: such as 1-minute, 10-minute, or 60-minute aggregation.</description></item>
        /// <item><description>Long-epoch traffic statistics: such as 1440-minute (1-day) aggregation.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>When querying, pass a value to this field to specify the storage aggregation epoch to query. Examples:</para>
        /// <list type="bullet">
        /// <item><description>Pass <c>10</c>: Query short-epoch data with a 10-minute aggregation granularity.</description></item>
        /// <item><description>Pass <c>1440</c>: Query long-epoch data with a 1-day aggregation granularity.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("StorageInterval")]
        [Validation(Required=false)]
        public int? StorageInterval { get; set; }

        /// <summary>
        /// <para>The number of entries to return for the traffic sorting query. You can specify a custom number. If this parameter is not specified, all traffic data that meets the specified conditions is sorted and analyzed within the performance support range of network traffic analysis data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TopN")]
        [Validation(Required=false)]
        public int? TopN { get; set; }

        /// <summary>
        /// <para>The ID of the network traffic analysis analyzer.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nta-262****ca07f</para>
        /// </summary>
        [NameInMap("TrafficAnalyzerId")]
        [Validation(Required=false)]
        public string TrafficAnalyzerId { get; set; }

        /// <summary>
        /// <para>The supported analysis scenarios: </para>
        /// <list type="bullet">
        /// <item><description>All VPC flow log analysis</description></item>
        /// <item><description>Public network VPC flow log analysis</description></item>
        /// <item><description>All transit router (TR) flow log analysis</description></item>
        /// <item><description>Internet Shared Bandwidth metric analysis</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>VpcFlowLogAll</para>
        /// </summary>
        [NameInMap("TrafficScenario")]
        [Validation(Required=false)]
        public string TrafficScenario { get; set; }

        /// <summary>
        /// <para>The traffic storage aggregation dimension.</para>
        /// <para>Based on the TrafficScenario parameter:</para>
        /// <list type="bullet">
        /// <item><description><para>VpcFlowLogAll or VpcFlowLog: required. This parameter is used to specify a specific storage aggregation view, which corresponds to the storage aggregation property configured in the network traffic analysis analyzer.</para>
        /// </description></item>
        /// <item><description><para>TRFlowLog or CbwpMetric: optional. The dimension is automatically adapted based on the storage aggregation property of the network traffic analysis analyzer.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Tuple1</para>
        /// </summary>
        [NameInMap("TupleDimension")]
        [Validation(Required=false)]
        public string TupleDimension { get; set; }

    }

}
