// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class StartNisTrafficRankingRequest : TeaModel {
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
        public List<StartNisTrafficRankingRequestFilter> Filter { get; set; }
        public class StartNisTrafficRankingRequestFilter : TeaModel {
            /// <summary>
            /// <para>The supported filter condition label keys based on the TupleDimension and TrafficScenario fields:</para>
            /// <list type="bullet">
            /// <item><description><para><c>TrafficScenario = VpcFlowLogAll</c> / <c>VpcFlowLogInternet</c> (VPC flow log scenario):</para>
            /// <list type="bullet">
            /// <item><description><para>When <c>TupleDimension</c> is 1-tuple, the following keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>FlowAction</c>: The action type executed on the traffic after it matches the corresponding rule or policy. This parameter is required and does not support multiple values.</description></item>
            /// <item><description><c>VpcId</c>: The VPC ID. Supports multiple values.</description></item>
            /// <item><description><c>VSwitchId</c>: The vSwitch ID. Supports multiple values.</description></item>
            /// <item><description><c>NetworkInterfaceId</c>: The elastic network interfaces (ENIs) and network interface controller (NIC) ID. Supports multiple values.</description></item>
            /// <item><description><c>EcsId</c>: The cloud server ECS ID. Supports multiple values.</description></item>
            /// <item><description><c>CloudIp</c>: The cloud IP address. Supports multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>When <c>TupleDimension</c> is 2-tuple, the following keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>FlowAction</c>: The action type executed on the traffic after it matches the corresponding rule or policy. This parameter is required and does not support multiple values.</description></item>
            /// <item><description><c>VpcId</c>: The VPC ID. Supports multiple values.</description></item>
            /// <item><description><c>VSwitchId</c>: The vSwitch ID. Supports multiple values.</description></item>
            /// <item><description><c>NetworkInterfaceId</c>: The elastic network interfaces (ENIs) and network interface controller (NIC) ID. Supports multiple values.</description></item>
            /// <item><description><c>EcsId</c>: The cloud server ECS ID. Supports multiple values.</description></item>
            /// <item><description><c>SourceIp</c>: The source IP address. Supports multiple values.</description></item>
            /// <item><description><c>DestinationIp</c>: The destination IP address. Supports multiple values.</description></item>
            /// <item><description><c>TrafficPath</c>: The traffic path. Supports multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>When <c>TupleDimension</c> is 5-tuple, the following keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>FlowAction</c>: The action type executed on the traffic after it matches the corresponding rule or policy. This parameter is required and does not support multiple values.</description></item>
            /// <item><description><c>VpcId</c>: The VPC ID. Supports multiple values.</description></item>
            /// <item><description><c>VSwitchId</c>: The vSwitch ID. Supports multiple values.</description></item>
            /// <item><description><c>NetworkInterfaceId</c>: The elastic network interfaces (ENIs) and network interface controller (NIC) ID. Supports multiple values.</description></item>
            /// <item><description><c>EcsId</c>: The cloud server ECS ID. Supports multiple values.</description></item>
            /// <item><description><c>SourceIp</c>: The source IP address.</description></item>
            /// <item><description><c>DestinationIp</c>: The destination IP address.</description></item>
            /// <item><description><c>TrafficPath</c>: The traffic path. Supports multiple values.</description></item>
            /// <item><description><c>SourcePort</c>: The source port. Supports multiple values.</description></item>
            /// <item><description><c>DestinationPort</c>: The destination port. Supports multiple values.</description></item>
            /// <item><description><c>Protocol</c>: The network protocol. Supports multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In the VPC public network scenario (<c>TrafficScenario = VpcFlowLogInternet</c>), when filtering by the Internet location, the following keys are additionally supported:</para>
            /// <list type="bullet">
            /// <item><description><c>ClientCountry</c>: Filters network traffic analysis scope by country. Supports multiple values.</description></item>
            /// <item><description><c>ClientCity</c>: Filters network traffic analysis scope by city. Supports multiple values.</description></item>
            /// <item><description><c>ClientAsn</c>: Filters network traffic analysis scope by ASN. Supports multiple values.</description></item>
            /// <item><description><c>ClientIsp</c>: Filters network traffic analysis scope by client ISP. Supports multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In VPC scenarios, filtering by traffic metrics is supported for all:</para>
            /// <list type="bullet">
            /// <item><description><c>MinBytes</c>: The minimum traffic volume for sorting, in bytes. Does not support multiple values.</description></item>
            /// <item><description><c>MaxBytes</c>: The maximum traffic volume for sorting, in bytes. Does not support multiple values.</description></item>
            /// <item><description><c>MinRoundTripTime</c>: The minimum RTT for sorting, in milliseconds. Does not support multiple values.</description></item>
            /// <item><description><c>MaxRoundTripTime</c>: The maximum RTT for sorting, in milliseconds. Does not support multiple values.</description></item>
            /// <item><description><c>MinPackages</c>: The minimum number of packets for sorting. Does not support multiple values.</description></item>
            /// <item><description><c>MaxPackages</c>: The maximum number of packets for sorting. Does not support multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// <hr>
            /// <list type="bullet">
            /// <item><description><para><c>TrafficScenario = TRFlowlog</c> (TR flow log scenario):</para>
            /// <list type="bullet">
            /// <item><description><para>When querying 2-tuple or adaptively using 2-tuple, the following keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>TransitRouterAttachmentId</c>: The forward routing router attachment ID. This parameter is required and does not support multiple values.</description></item>
            /// <item><description><c>TransitRouterPairAttachmentId</c>: The peer forward routing router attachment ID. Supports multiple values.</description></item>
            /// <item><description><c>TransitRouterId</c>: The forward routing router instance ID. Supports multiple values.</description></item>
            /// <item><description><c>SourceIp</c>: The source IP address. Does not support multiple values when Operator is set to like, and supports multiple values when Operator is not set to like.</description></item>
            /// <item><description><c>DestinationIp</c>: The destination IP address. Does not support multiple values when Operator is set to like, and supports multiple values when Operator is not set to like.</description></item>
            /// <item><description><c>Dscp</c>: The differentiated services code point (DSCP). Supports multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>When querying 5-tuple or adaptively using 5-tuple, the following keys are additionally supported based on 2-tuple:</para>
            /// <list type="bullet">
            /// <item><description><c>Protocol</c>: The network protocol. Supports multiple values.</description></item>
            /// <item><description><c>SourcePort</c>: The source port. Supports multiple values.</description></item>
            /// <item><description><c>DestinationPort</c>: The destination port. Supports multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In <c>non-cross-region TR scenarios</c>, the following keys are additionally supported:</para>
            /// <list type="bullet">
            /// <item><description><c>TransitRouterSourceResourceId</c>: The source network instance ID. Supports multiple values.</description></item>
            /// <item><description><c>TransitRouterDestinationResourceId</c>: The destination network instance ID. Supports multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In <c>VPC connection traffic scenarios</c>, the following keys are additionally supported:</para>
            /// <list type="bullet">
            /// <item><description><c>TransitRouterSourceNetworkInterface</c>: The source forward routing router elastic network interfaces (ENIs) and network interface controller (NIC). Supports multiple values.</description></item>
            /// <item><description><c>TransitRouterDestinationNetworkInterface</c>: The destination forward routing router elastic network interfaces (ENIs) and network interface controller (NIC). Supports multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In TR scenarios, filtering by traffic metrics is supported for all:</para>
            /// <list type="bullet">
            /// <item><description><c>MinBytes</c>: The minimum traffic volume for sorting, in bytes. Does not support multiple values.</description></item>
            /// <item><description><c>MaxBytes</c>: The maximum traffic volume for sorting, in bytes. Does not support multiple values.</description></item>
            /// <item><description><c>MinPackages</c>: The minimum number of packets for sorting. Does not support multiple values.</description></item>
            /// <item><description><c>MaxPackages</c>: The maximum number of packets for sorting. Does not support multiple values.</description></item>
            /// <item><description><c>MinPacketsLostNoRoute</c>: The minimum number of packets dropped due to no route. Does not support multiple values.</description></item>
            /// <item><description><c>MinPacketsLostBlackhole</c>: The minimum number of packets dropped due to blackhole routing. Does not support multiple values.</description></item>
            /// <item><description><c>MinPacketsLostTTLExpired</c>: The minimum number of packets dropped due to TTL timeout. Does not support multiple values.</description></item>
            /// <item><description><c>MaxPacketsLostNoRoute</c>: The maximum number of packets dropped due to no route. Does not support multiple values.</description></item>
            /// <item><description><c>MaxPacketsLostBlackhole</c>: The maximum number of packets dropped due to blackhole routing. Does not support multiple values.</description></item>
            /// <item><description><c>MaxPacketsLostTTLExpired</c>: The maximum number of packets dropped due to TTL timeout. Does not support multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// <hr>
            /// <list type="bullet">
            /// <item><description><para><c>TrafficScenario = CbwpMetric</c> (Internet Shared Bandwidth metric analysis scenario):</para>
            /// <list type="bullet">
            /// <item><description><para>Filter by conditions, the following keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>PublicIpAddress</c>: The public IP address of the associated EIP. Does not support multiple values when Operator is set to like, and supports multiple values when Operator is not set to like.</description></item>
            /// <item><description><c>BindingResourceType</c>: The resource type of the instance associated with the EIP. Supports multiple values.</description></item>
            /// <item><description><c>BindingResourceId</c>: The resource ID of the instance associated with the EIP. Supports multiple values.</description></item>
            /// <item><description><c>CbwpId</c>: The Internet Shared Bandwidth plan ID. This parameter is required and does not support multiple values.</description></item>
            /// <item><description><c>InstanceId</c>: The EIP ID associated with the Internet Shared Bandwidth plan. Supports multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In CBWP scenarios, filtering by traffic metrics is supported for all:</para>
            /// <list type="bullet">
            /// <item><description><c>MinBytes</c>: The minimum traffic volume for sorting, in bytes. Does not support multiple values.</description></item>
            /// <item><description><c>MaxBytes</c>: The maximum traffic volume for sorting, in bytes. Does not support multiple values.</description></item>
            /// <item><description><c>MinPackages</c>: The minimum number of packets for sorting. Does not support multiple values.</description></item>
            /// <item><description><c>MaxPackages</c>: The maximum number of packets for sorting. Does not support multiple values.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FlowAction</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The operator used for character string matching on the specified value based on the key type. Some keys support operators for each branch. Valid values (default value: <c>in</c>):</para>
            /// <list type="bullet">
            /// <item><description><c>in</c>: Equal to.</description></item>
            /// <item><description><c>not in</c>: Not equal to.</description></item>
            /// <item><description><c>like</c>: Contains.</description></item>
            /// </list>
            /// <para>Based on the TupleDimension and TrafficScenario fields, the support for <c>like</c> is as follows:</para>
            /// <list type="bullet">
            /// <item><description><para><c>TrafficScenario = VpcFlowLogAll</c> / <c>VpcFlowLogInternet</c> (VPC flow log scenario):</para>
            /// <list type="bullet">
            /// <item><description>When the key is one of the following fields, <c>like</c> is supported:<list type="bullet">
            /// <item><description><c>CloudIp</c></description></item>
            /// <item><description><c>SourceIp</c></description></item>
            /// <item><description><c>DestinationIp</c></description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para><c>TrafficScenario = TRFlowlog</c> (TR flow log scenario):</para>
            /// <list type="bullet">
            /// <item><description>When the key is one of the following fields, <c>like</c> is supported:<list type="bullet">
            /// <item><description><c>SourceIp</c></description></item>
            /// <item><description><c>DestinationIp</c></description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para><c>TrafficScenario = CbwpMetric</c> (Internet Shared Bandwidth metric analysis scenario):</para>
            /// <list type="bullet">
            /// <item><description>When the key is one of the following fields, <c>like</c> is supported:<list type="bullet">
            /// <item><description><c>PublicIpAddress</c></description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// <para>Except for the preceding fields, other fields only support the <c>in</c> and <c>not in</c> operators.</para>
            /// 
            /// <b>Example:</b>
            /// <para>in</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <para>The value of the filter condition.</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public List<string> Value { get; set; }

        }

        /// <summary>
        /// <para>The dimensions based on which traffic is aggregated and sorted.</para>
        /// </summary>
        [NameInMap("GroupBy")]
        [Validation(Required=false)]
        public List<string> GroupBy { get; set; }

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
