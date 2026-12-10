// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class GetNisTrafficMetricsRequest : TeaModel {
        /// <summary>
        /// <para>The start timestamp in milliseconds. If not specified, the default query range is the last 1 hour.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1638239092000</para>
        /// </summary>
        [NameInMap("BeginTime")]
        [Validation(Required=false)]
        public long? BeginTime { get; set; }

        /// <summary>
        /// <para>The direction of network traffic based on Alibaba Cloud resources. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>In: The inbound traffic direction to the target resource.</description></item>
        /// <item><description>Out: The outbound traffic direction from the target resource.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>In</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The end timestamp in milliseconds. If not specified, the default query range is the last 1 hour. If only BeginTime is specified, the query range is 1 hour after BeginTime.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1684373700099</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>Specifies the filter conditions for traffic to perform focused network traffic analysis.</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public List<GetNisTrafficMetricsRequestFilter> Filter { get; set; }
        public class GetNisTrafficMetricsRequestFilter : TeaModel {
            /// <summary>
            /// <para>Based on the TupleDimension and TrafficScenario fields, the supported filter condition label keys are as follows:</para>
            /// <list type="bullet">
            /// <item><description><para><c>TrafficScenario = VpcFlowLogAll</c> / <c>VpcFlowLogInternet</c> (VPC flow log scenarios):</para>
            /// <list type="bullet">
            /// <item><description><para>When <c>TupleDimension</c> is 1-tuple, the following keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>FlowAction</c>: The action type executed on the traffic after it matches the corresponding rule or policy. Required. Single value only.</description></item>
            /// <item><description><c>VpcId</c>: The VPC ID. Multiple values allowed.</description></item>
            /// <item><description><c>VSwitchId</c>: The vSwitch ID. Multiple values allowed.</description></item>
            /// <item><description><c>NetworkInterfaceId</c>: The network interface controller (NIC) ID. Multiple values allowed.</description></item>
            /// <item><description><c>EcsId</c>: The ECS instance ID. Multiple values allowed.</description></item>
            /// <item><description><c>CloudIp</c>: The cloud IP address. Multiple values allowed.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>When <c>TupleDimension</c> is 2-tuple, the following keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>FlowAction</c>: The action type executed on the traffic after it matches the corresponding rule or policy. Required. Single value only.</description></item>
            /// <item><description><c>VpcId</c>: The VPC ID. Multiple values allowed.</description></item>
            /// <item><description><c>VSwitchId</c>: The vSwitch ID. Multiple values allowed.</description></item>
            /// <item><description><c>NetworkInterfaceId</c>: The network interface controller (NIC) ID. Multiple values allowed.</description></item>
            /// <item><description><c>EcsId</c>: The ECS instance ID. Multiple values allowed.</description></item>
            /// <item><description><c>SourceIp</c>: The source IP address. Multiple values allowed.</description></item>
            /// <item><description><c>DestinationIp</c>: The destination IP address. Multiple values allowed.</description></item>
            /// <item><description><c>TrafficPath</c>: The traffic path. Multiple values allowed.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>When <c>TupleDimension</c> is 5-tuple, the following keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>FlowAction</c>: The action type executed on the traffic after it matches the corresponding rule or policy. Required. Single value only.</description></item>
            /// <item><description><c>VpcId</c>: The VPC ID. Multiple values allowed.</description></item>
            /// <item><description><c>VSwitchId</c>: The vSwitch ID. Multiple values allowed.</description></item>
            /// <item><description><c>NetworkInterfaceId</c>: The network interface controller (NIC) ID. Multiple values allowed.</description></item>
            /// <item><description><c>EcsId</c>: The ECS instance ID. Multiple values allowed.</description></item>
            /// <item><description><c>SourceIp</c>: The source IP address.</description></item>
            /// <item><description><c>DestinationIp</c>: The destination IP address.</description></item>
            /// <item><description><c>TrafficPath</c>: The traffic path. Multiple values allowed.</description></item>
            /// <item><description><c>SourcePort</c>: The source port. Multiple values allowed.</description></item>
            /// <item><description><c>DestinationPort</c>: The destination port. Multiple values allowed.</description></item>
            /// <item><description><c>Protocol</c>: The network protocol. Multiple values allowed.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In the VPC Internet scenario (<c>TrafficScenario = VpcFlowLogInternet</c>), when filtering by the Internet location, the following additional keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>ClientCountry</c>: Filters the network traffic analysis scope by country. Multiple values allowed.</description></item>
            /// <item><description><c>ClientCity</c>: Filters the network traffic analysis scope by city. Multiple values allowed.</description></item>
            /// <item><description><c>ClientAsn</c>: Filters the network traffic analysis scope by ASN. Multiple values allowed.</description></item>
            /// <item><description><c>ClientIsp</c>: Filters the network traffic analysis scope by client ISP. Multiple values allowed.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In VPC scenarios, filtering by traffic metrics is supported:</para>
            /// <list type="bullet">
            /// <item><description><c>MinBytes</c>: The minimum traffic volume for sorting, in bytes. Single value only.</description></item>
            /// <item><description><c>MaxBytes</c>: The maximum traffic volume for sorting, in bytes. Single value only.</description></item>
            /// <item><description><c>MinRoundTripTime</c>: The minimum RTT for sorting, in milliseconds. Single value only.</description></item>
            /// <item><description><c>MaxRoundTripTime</c>: The maximum RTT for sorting, in milliseconds. Single value only.</description></item>
            /// <item><description><c>MinPackages</c>: The minimum number of packets for sorting. Single value only.</description></item>
            /// <item><description><c>MaxPackages</c>: The maximum number of packets for sorting. Single value only.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// <hr>
            /// <list type="bullet">
            /// <item><description><para><c>TrafficScenario = TRFlowlog</c> (Transit router flow log scenario):</para>
            /// <list type="bullet">
            /// <item><description><para>When querying 2-tuple or adaptively using 2-tuple, the following keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>TransitRouterAttachmentId</c>: The network instance connection ID. Required. Single value only.</description></item>
            /// <item><description><c>TransitRouterPairAttachmentId</c>: The peer transit router connection ID. Multiple values allowed.</description></item>
            /// <item><description><c>TransitRouterId</c>: The transit router instance ID. Multiple values allowed.</description></item>
            /// <item><description><c>SourceIp</c>: The source IP address. Single value only when Operator is like. Multiple values allowed otherwise.</description></item>
            /// <item><description><c>DestinationIp</c>: The destination IP address. Single value only when Operator is like. Multiple values allowed otherwise.</description></item>
            /// <item><description><c>Dscp</c>: The differentiated services code point. Multiple values allowed.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>When querying 5-tuple or adaptively using 5-tuple, the following additional keys are supported on top of the 2-tuple keys:</para>
            /// <list type="bullet">
            /// <item><description><c>Protocol</c>: The network protocol. Multiple values allowed.</description></item>
            /// <item><description><c>SourcePort</c>: The source port. Multiple values allowed.</description></item>
            /// <item><description><c>DestinationPort</c>: The destination port. Multiple values allowed.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In <c>non-transit router cross-region scenarios</c>, the following additional keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>TransitRouterSourceResourceId</c>: The source network instance ID. Multiple values allowed.</description></item>
            /// <item><description><c>TransitRouterDestinationResourceId</c>: The destination network instance ID. Multiple values allowed.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In <c>VPC connection traffic scenarios</c>, the following additional keys are supported:</para>
            /// <list type="bullet">
            /// <item><description><c>TransitRouterSourceNetworkInterface</c>: The source transit routing network interface controller (NIC). Multiple values allowed.</description></item>
            /// <item><description><c>TransitRouterDestinationNetworkInterface</c>: The destination transit routing network interface controller (NIC). Multiple values allowed.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In transit router scenarios, filtering by traffic metrics is supported:</para>
            /// <list type="bullet">
            /// <item><description><c>MinBytes</c>: The minimum traffic volume for sorting, in bytes. Single value only.</description></item>
            /// <item><description><c>MaxBytes</c>: The maximum traffic volume for sorting, in bytes. Single value only.</description></item>
            /// <item><description><c>MinPackages</c>: The minimum number of packets for sorting. Single value only.</description></item>
            /// <item><description><c>MaxPackages</c>: The maximum number of packets for sorting. Single value only.</description></item>
            /// <item><description><c>MinPacketsLostNoRoute</c>: The minimum no-route packet loss count. Single value only.</description></item>
            /// <item><description><c>MinPacketsLostBlackhole</c>: The minimum blackhole route packet loss count. Single value only.</description></item>
            /// <item><description><c>MinPacketsLostTTLExpired</c>: The minimum TTL timeout packet loss count. Single value only.</description></item>
            /// <item><description><c>MaxPacketsLostNoRoute</c>: The maximum no-route packet loss count. Single value only.</description></item>
            /// <item><description><c>MaxPacketsLostBlackhole</c>: The maximum blackhole route packet loss count. Single value only.</description></item>
            /// <item><description><c>MaxPacketsLostTTLExpired</c>: The maximum TTL timeout packet loss count. Single value only.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// <hr>
            /// <list type="bullet">
            /// <item><description><para><c>TrafficScenario = CbwpMetric</c> (Internet Shared Bandwidth metric analysis scenario):</para>
            /// <list type="bullet">
            /// <item><description><para>Filtering by conditions supports the following keys:</para>
            /// <list type="bullet">
            /// <item><description><c>PublicIpAddress</c>: The public IP address of the bound EIP. Single value only when Operator is like. Multiple values allowed otherwise.</description></item>
            /// <item><description><c>BindingResourceType</c>: The resource type of the instance bound to the EIP. Multiple values allowed.</description></item>
            /// <item><description><c>BindingResourceId</c>: The resource ID of the instance bound to the EIP. Multiple values allowed.</description></item>
            /// <item><description><c>CbwpId</c>: The Internet Shared Bandwidth plan ID. Required. Single value only.</description></item>
            /// <item><description><c>InstanceId</c>: The EIP ID bound to the Internet Shared Bandwidth plan. Multiple values allowed.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>In Internet Shared Bandwidth scenarios, filtering by traffic metrics is supported:</para>
            /// <list type="bullet">
            /// <item><description><c>MinBytes</c>: The minimum traffic volume for sorting, in bytes. Single value only.</description></item>
            /// <item><description><c>MaxBytes</c>: The maximum traffic volume for sorting, in bytes. Single value only.</description></item>
            /// <item><description><c>MinPackages</c>: The minimum number of packets for sorting. Single value only.</description></item>
            /// <item><description><c>MaxPackages</c>: The maximum number of packets for sorting. Single value only.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>NetworkInterfaceId</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The filter operator.</para>
            /// <list type="bullet">
            /// <item><description>Transit router and Internet Shared Bandwidth scenarios:<list type="bullet">
            /// <item><description>Defaults to in if not specified.</description></item>
            /// <item><description>like indicates prefix matching and only one Value can be passed.</description></item>
            /// </list>
            /// </description></item>
            /// <item><description>VPC scenarios:<list type="bullet">
            /// <item><description>This parameter is currently ignored and uniformly processed as IN.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>in</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <para>The filter value corresponding to the filter key type.</para>
            /// <para>Based on the <c>TupleDimension</c> and <c>TrafficScenario</c> fields, the supported values are as follows:</para>
            /// <list type="bullet">
            /// <item><description><para><c>TrafficScenario = VpcFlowLogAll</c> / <c>VpcFlowLogInternet</c> (VPC flow log scenarios)</para>
            /// <list type="bullet">
            /// <item><description>When the key is <c>FlowAction</c>, the value enumerations are:<list type="bullet">
            /// <item><description><c>ACCEPT</c> (default is <c>Accept</c>): Traffic allowed by security groups and network ACLs.</description></item>
            /// <item><description><c>REJECT</c>: Traffic denied by security groups and network ACLs.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para><c>TrafficScenario = TRFlowlog</c> (Transit router flow log scenario)</para>
            /// <list type="bullet">
            /// <item><description>When the key is <c>TransitRouterAttachmentId</c>, it is required, and the corresponding value is also required (specify a specific VPC connection, VPN connection, VBR connection, ECR connection, cross-region connection, or network instance connection ID).</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para><c>TrafficScenario = CbwpMetric</c> (Internet Shared Bandwidth metric analysis scenario)</para>
            /// <list type="bullet">
            /// <item><description>When the key is <c>CbwpId</c>, it is required, and the corresponding value is also required (specify a specific Internet Shared Bandwidth plan ID).</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public List<string> Value { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of results to return. In VPC scenarios, this parameter specifies the paging size. In transit router and Internet Shared Bandwidth scenarios, this parameter specifies the SQL query limit. If not specified, the backend Settings default to 1440.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1440</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The metric name.
        /// Common parameters supported in network traffic analysis scenarios:</para>
        /// <list type="bullet">
        /// <item><description>bps: Bits per second.</description></item>
        /// <item><description>pps: Packets per second.
        /// Parameters specific to the Internet scenario:</description></item>
        /// <item><description>rtt: The round-trip time when a TCP protocol connection is established.</description></item>
        /// <item><description>RetransmitRate: The retransmission rate.
        /// Parameters specific to the area-level bandwidth scenario:</description></item>
        /// <item><description>RatelimitDropPps: The packet loss rate due to throttling.</description></item>
        /// <item><description>BandwidthUtilization: The bandwidth utilization.
        /// Parameters specific to the NAT scenario:</description></item>
        /// <item><description>ActiveSessionCount: The number of concurrent sessions.</description></item>
        /// <item><description>NewSessionPerSecond: The number of new sessions per second.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BandwidthUtilization</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        /// <summary>
        /// <para>The token for the next query. You do not need to specify this parameter for the first query or when no next query is required. If a next query is required, set this parameter to the NextToken value returned by the previous API invoke. This parameter is valid only in VPC scenarios and is not used in transit router and Internet Shared Bandwidth scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>f7zUd3gArYj/xjPttJo5L5dK0R+gSbfHElLqi8C2IPWMQxtV8XckOg5lk7F2bhC+</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionNo")]
        [Validation(Required=false)]
        public string RegionNo { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>TimestampAscending: Sorts in ascending order of time.</description></item>
        /// <item><description>TimestampDescending: Sorts in descending order of time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>TimestampAscending</para>
        /// </summary>
        [NameInMap("ScanBy")]
        [Validation(Required=false)]
        public string ScanBy { get; set; }

        /// <summary>
        /// <para>The time series data aggregation step, in minutes. The final query granularity takes the larger value between StepMinutes and the underlying storage granularity. The number of data points calculated as (EndTime-BeginTime)/StepMinutes cannot exceed 1440.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("StepMinutes")]
        [Validation(Required=false)]
        public int? StepMinutes { get; set; }

        /// <summary>
        /// <para>The storage bucket precision property.</para>
        /// <para>The storage bucket precision is used to query a specified storage aggregation epoch. It supports high precision (such as 1 minute) or long epoch (such as 1 day) precision. The specific precision is determined by the network traffic analysis sampling interval of high-precision traffic statistics or long-epoch traffic statistics when creating or editing a network traffic analysis analyzer.</para>
        /// <list type="bullet">
        /// <item><description><para>The storage precisions supported by the tuples corresponding to the network traffic analysis analyzer are:</para>
        /// <list type="bullet">
        /// <item><description><c>1</c>: In minutes (1 minute).</description></item>
        /// <item><description><c>10</c>: In minutes (10 minutes).</description></item>
        /// <item><description><c>60</c>: In minutes (60 minutes, or 1 hour).</description></item>
        /// <item><description><c>1440</c>: In minutes (1440 minutes, or 1 day).</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>The storage bucket precision can be active for two typical purposes:</para>
        /// <list type="bullet">
        /// <item><description>High-precision traffic statistics: such as 1-minute, 10-minute, or 60-minute aggregation.</description></item>
        /// <item><description>Long-epoch traffic statistics: such as 1440-minute (1-day) aggregation.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>Pass a value for this field during a query to specify the storage aggregation epoch to query. For example:</para>
        /// <list type="bullet">
        /// <item><description>Pass <c>10</c>: Queries short-epoch data with a 10-minute aggregation granularity.</description></item>
        /// <item><description>Pass <c>1440</c>: Queries long-epoch data with a 1-day aggregation granularity.</description></item>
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
        /// <para>The ID of the network traffic analysis analyzer.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nta-e093cb80c7c047afbd1d</para>
        /// </summary>
        [NameInMap("TrafficAnalyzerId")]
        [Validation(Required=false)]
        public string TrafficAnalyzerId { get; set; }

        /// <summary>
        /// <para>The supported analysis scenarios: </para>
        /// <list type="bullet">
        /// <item><description>All VPC flow log analysis</description></item>
        /// <item><description>Internet VPC flow log analysis</description></item>
        /// <item><description>All transit router flow log analysis</description></item>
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
        /// <para>Based on the TrafficScenario:</para>
        /// <list type="bullet">
        /// <item><description><para>VpcFlowLogAll/VpcFlowLog: Required. Used to specify a specific storage aggregation view for querying, which corresponds to the storage aggregation property configured in the network traffic analysis analyzer.</para>
        /// </description></item>
        /// <item><description><para>TRFlowLog/CbwpMetric: Optional. Adapts automatically based on the storage aggregation property of the network traffic analysis analyzer.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Tuple2</para>
        /// </summary>
        [NameInMap("TupleDimension")]
        [Validation(Required=false)]
        public string TupleDimension { get; set; }

    }

}
