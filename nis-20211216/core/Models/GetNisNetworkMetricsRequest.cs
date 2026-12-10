// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class GetNisNetworkMetricsRequest : TeaModel {
        /// <summary>
        /// <para>Explicitly passes the member account IDs.</para>
        /// </summary>
        [NameInMap("AccountIds")]
        [Validation(Required=false)]
        public List<string> AccountIds { get; set; }

        /// <summary>
        /// <para>The start time in <b>ms</b>, in the <b>UNIX</b> timestamp format. If not specified, the last 1 hour is queried by default. The earliest start time can be 7 days ago.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1638239092000</para>
        /// </summary>
        [NameInMap("BeginTime")]
        [Validation(Required=false)]
        public long? BeginTime { get; set; }

        /// <summary>
        /// <para>The metric query parameter set for specific services. For metric descriptions in each scenario, see <a href="https://help.aliyun.com/document_detail/2833348.html">GetNisNetworkMetrics</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;name&quot;:&quot;ResourceId&quot;,&quot;value&quot;:&quot;vbr-uf6axy35jnyxbzenr6ai0&quot;},{&quot;name&quot;:&quot;Direction&quot;,&quot;value&quot;:&quot;out&quot;}]</para>
        /// </summary>
        [NameInMap("Dimensions")]
        [Validation(Required=false)]
        public List<GetNisNetworkMetricsRequestDimensions> Dimensions { get; set; }
        public class GetNisNetworkMetricsRequestDimensions : TeaModel {
            /// <summary>
            /// <para>The name of the filter condition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>instanceId</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The value of the filter condition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eip-sample*</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The end time in <b>ms</b>, in the <b>UNIX</b> timestamp format. If not specified, the last 1 hour is queried by default. If only BeginTime is specified, the 1 hour after BeginTime is queried. The end time can be at most 24 hours after the start time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1684373700099</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The metric name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>bps: bits per second.</description></item>
        /// <item><description>pps: packets per second.</description></item>
        /// <item><description>rtt: the round-trip time (RTT) when a TCP connection is established.</description></item>
        /// <item><description>RetransmitRate: the retransmission rate.</description></item>
        /// <item><description>RatelimitDropPps: the rate of packets dropped due to throttling.</description></item>
        /// <item><description>ActiveSessionCount: the number of concurrent sessions.</description></item>
        /// <item><description>NewSessionPerSecond: the number of new sessions per second.</description></item>
        /// <item><description>BandwidthUtilization: the bandwidth utilization.</description></item>
        /// <item><description>passRate: the inspection pass rate.<remarks>
        /// <para>If no RTT data is available within the selected time range, it is because the connection is a persistent connection and the initial connection establishment was not triggered during this period.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bps</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shenzhen</para>
        /// </summary>
        [NameInMap("RegionNo")]
        [Validation(Required=false)]
        public string RegionNo { get; set; }

        /// <summary>
        /// <para>The type of Alibaba Cloud network resource used for traffic forwarding. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>AccessInternetIpV4: all Alibaba Cloud public IPv4 addresses.</description></item>
        /// <item><description>AccessInternetIpV4Limited: all Alibaba Cloud public IPv4 addresses subject to region-based throttling.</description></item>
        /// <item><description>ElasticIP: Elastic IP addresses (EIPs) (IPv4).</description></item>
        /// <item><description>PublicIpEcs: static public IP addresses assigned to ECS instances (IPv4).</description></item>
        /// <item><description>PublicIpClb: static public IP addresses assigned to CLB instances (IPv4).</description></item>
        /// <item><description>NAT: Internet access traffic through SNAT.</description></item>
        /// <item><description>TR: traffic flowing through Cloud Enterprise Network (CEN) transit routers.</description></item>
        /// <item><description>TRAttachment: traffic flowing through CEN network instances, including intra-region and inter-region connections. Intra-region connections have both inbound and outbound directions, while inter-region connections have only the outbound direction.</description></item>
        /// <item><description>VBR: traffic flowing through virtual border routers (VBRs).</description></item>
        /// <item><description>GA: traffic flowing through Global Accelerator (GA).</description></item>
        /// <item><description>IntranetProbing: internal network quality probing data.</description></item>
        /// <item><description>NisInspectionHistoryReportScore: inspection history scores.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IntranetProbing</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The sorting method. Default value: TimestampAscending. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>TimestampAscending: sorts in ascending order of time.</description></item>
        /// <item><description>TimestampDescending: sorts in descending order of time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>TimestampAscending</para>
        /// </summary>
        [NameInMap("ScanBy")]
        [Validation(Required=false)]
        public string ScanBy { get; set; }

        /// <summary>
        /// <para>The data aggregation granularity in minutes. If not specified, it is automatically selected based on the query time span: 5 minutes for a query time span of less than 1 hour, 1 hour for a query time span of 1 hour to 5 days, and 1 day for a query time span of more than 5 days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("StepMinutes")]
        [Validation(Required=false)]
        public int? StepMinutes { get; set; }

        /// <summary>
        /// <para>Specifies whether to use the multi-account access mode. This parameter is reserved and not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UseCrossAccount")]
        [Validation(Required=false)]
        public bool? UseCrossAccount { get; set; }

    }

}
