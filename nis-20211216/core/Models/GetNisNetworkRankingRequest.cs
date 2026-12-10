// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class GetNisNetworkRankingRequest : TeaModel {
        /// <summary>
        /// <para>The explicitly passed RAM user IDs.</para>
        /// </summary>
        [NameInMap("AccountIds")]
        [Validation(Required=false)]
        public List<string> AccountIds { get; set; }

        /// <summary>
        /// <para>The start timestamp. Unit: <b>ms</b>. If this parameter is not specified, the data of the last 1 hour is queried by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1684373600099</para>
        /// </summary>
        [NameInMap("BeginTime")]
        [Validation(Required=false)]
        public long? BeginTime { get; set; }

        /// <summary>
        /// <para>The traffic direction based on Alibaba Cloud resources. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>in: inbound traffic to the resource.</description></item>
        /// <item><description>out: outbound traffic from the resource.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Notice: For cross-region network traffic analysis, only outbound traffic is collected. Therefore, if you specify in, it is processed as out.
        /// For intra-region and inter-region performance observability, the source or destination must be specified in the Filter parameter. Therefore, specifying Direction has no effect.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>in</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The end timestamp. Unit: <b>ms</b>. If this parameter is not specified, the data of the last 1 hour is queried by default. If only BeginTime is specified, the data of 1 hour after BeginTime is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1684379093000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The filter conditions for focused network traffic analysis.</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public List<GetNisNetworkRankingRequestFilter> Filter { get; set; }
        public class GetNisNetworkRankingRequestFilter : TeaModel {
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
            /// <para>lb-2zxxxxz1d</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The dimension for metric ranking. Valid values in different scenarios:
        ///  <br>Full flow data ranking analysis:</para>
        /// <list type="bullet">
        /// <item><description>Tuple1: 1-tuple. Provides full flow data ranking analysis at the cloud IP address granularity. </description></item>
        /// <item><description>Tuple2: 2-tuple. Provides full flow data ranking analysis at the source and destination IP address granularity. </description></item>
        /// <item><description>Tuple5: 5-tuple. Provides full flow data ranking analysis at the source and destination IP address, port, and protocol granularity.</description></item>
        /// </list>
        /// <para> Traffic statistics ranking analysis: </para>
        /// <list type="bullet">
        /// <item><description>Protocol: aggregates traffic by protocol type.</description></item>
        /// <item><description>SourcePort: aggregates traffic by source port.</description></item>
        /// <item><description>DestinationPort: aggregates traffic by destination port.</description></item>
        /// <item><description>InstanceId: aggregates traffic by cloud resource ID.</description></item>
        /// <item><description>IpPair: aggregates traffic by source and destination IP address pair.</description></item>
        /// <item><description>Country: aggregates traffic by client country.</description></item>
        /// <item><description>Province: aggregates traffic by client province.</description></item>
        /// <item><description>City: aggregates traffic by client city.</description></item>
        /// <item><description>ISP: aggregates traffic by client ISP.</description></item>
        /// <item><description>ASN: aggregates traffic by client ISP ASN.</description></item>
        /// <item><description>CityASN: aggregates traffic by client city and ISP ASN.</description></item>
        /// <item><description>RegionPair: aggregates traffic by CEN cross-region access.</description></item>
        /// </list>
        /// <para>Network access performance ranking analysis: </para>
        /// <list type="bullet">
        /// <item><description>CountryIsp: ranks the performance of accessing the Internet from a specified region by country and ISP. </description></item>
        /// <item><description>Province: ranks the performance of accessing domestic provinces from a specified region.</description></item>
        /// <item><description>ProvinceIsp: ranks the performance of accessing domestic provinces and ISPs from a specified region.</description></item>
        /// <item><description>RegionPair: ranks the cross-region mutual access performance in Alibaba Cloud. </description></item>
        /// <item><description>ZonePair: ranks the mutual access performance between zones in a specified region.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Protocol</para>
        /// </summary>
        [NameInMap("GroupBy")]
        [Validation(Required=false)]
        public string GroupBy { get; set; }

        /// <summary>
        /// <para>The metric for ranking Internet traffic. The value is case-sensitive. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>bps: bits per second.</description></item>
        /// <item><description>pps: packets per second.</description></item>
        /// <item><description>ByteCount: total number of bytes.</description></item>
        /// <item><description>PacketCount: total number of packets.</description></item>
        /// <item><description>rtt: the RTT when a TCP connection is established.</description></item>
        /// <item><description>RetransmitRate: the retransmission rate.</description></item>
        /// <item><description>RatelimitDropPps: the packet drop rate due to throttling.</description></item>
        /// <item><description>ActiveSessionCount: the number of concurrent sessions.</description></item>
        /// <item><description>NewSessionPerSecond: the number of new sessions per second.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bps</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The region of the resource.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionNo")]
        [Validation(Required=false)]
        public string RegionNo { get; set; }

        /// <summary>
        /// <para>The type of Alibaba Cloud network resource used for traffic forwarding analysis. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>AccessInternetIpV4: all Alibaba Cloud public IPv4 addresses.</description></item>
        /// <item><description>AccessInternetIpV4Limited: all Alibaba Cloud public IPv4 addresses subject to region-based throttling.</description></item>
        /// <item><description>ElasticIP: elastic IP addresses (EIPs) (IPv4).</description></item>
        /// <item><description>PublicIpEcs: static public IP addresses assigned to ECS instances (IPv4).</description></item>
        /// <item><description>PublicIpClb: static public IP addresses assigned to CLB instances (IPv4).</description></item>
        /// <item><description>NAT: outbound Internet traffic through SNAT.</description></item>
        /// <item><description>TR: traffic flowing through Cloud Enterprise Network (CEN) transit routers.</description></item>
        /// <item><description>TRAttachment: traffic flowing through CEN network instances, including intra-region and inter-region connections.</description></item>
        /// <item><description>VBR: traffic flowing through virtual border routers (VBRs).</description></item>
        /// <item><description>GA: traffic flowing through Global Accelerator (GA).</description></item>
        /// <item><description>InternetProbing: Internet probing quality data.</description></item>
        /// <item><description>IntranetProbing: internal network probing quality data.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AccessInternetIpV4</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The sort order. Default value: desc. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>asc: ascending order.</description></item>
        /// <item><description>desc: descending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("Sort")]
        [Validation(Required=false)]
        public string Sort { get; set; }

        /// <summary>
        /// <para>The number of top-ranked results to display. Default value: <b>10</b>, which indicates that the top 10 results are displayed by default. Maximum value: <b>100</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TopN")]
        [Validation(Required=false)]
        public int? TopN { get; set; }

        /// <summary>
        /// <para>Specifies whether to use the multi-account access mode. This parameter is reserved and currently not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UseCrossAccount")]
        [Validation(Required=false)]
        public bool? UseCrossAccount { get; set; }

    }

}
