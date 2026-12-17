// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pvtz20180101.Models
{
    public class DescribePvtzStatisticsHistoryRequest : TeaModel {
        /// <summary>
        /// <para>The domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The end time (timestamp).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1571673600000</para>
        /// </summary>
        [NameInMap("EndTimestamp")]
        [Validation(Required=false)]
        public string EndTimestamp { get; set; }

        /// <summary>
        /// <para>The statistics module.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Statistics module (AUTH\FORWARD)</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public string Module { get; set; }

        /// <summary>
        /// <para>The network parameters.</para>
        /// </summary>
        [NameInMap("NetworkParams")]
        [Validation(Required=false)]
        public List<DescribePvtzStatisticsHistoryRequestNetworkParams> NetworkParams { get; set; }
        public class DescribePvtzStatisticsHistoryRequestNetworkParams : TeaModel {
            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The VPC ID. The unique identifier of the VPC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-bp1hneq5pcy2gv87op0uf</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <para>The VPC owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1634808626233933</para>
            /// </summary>
            [NameInMap("VpcOwner")]
            [Validation(Required=false)]
            public string VpcOwner { get; set; }

            /// <summary>
            /// <para>The VPC type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>STANDARD: standard VPC.</para>
            /// </description></item>
            /// <item><description><para>EDS: EDS workspace VPC.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>STANDARD</para>
            /// </summary>
            [NameInMap("VpcType")]
            [Validation(Required=false)]
            public string VpcType { get; set; }

        }

        /// <summary>
        /// <para>The DNS response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Rcode")]
        [Validation(Required=false)]
        public string Rcode { get; set; }

        /// <summary>
        /// <para>The service region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("ServerRegion")]
        [Validation(Required=false)]
        public string ServerRegion { get; set; }

        /// <summary>
        /// <para>The start time (timestamp).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1516779348000</para>
        /// </summary>
        [NameInMap("StartTimestamp")]
        [Validation(Required=false)]
        public string StartTimestamp { get; set; }

        /// <summary>
        /// <para>The collection statistics type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROTOCOL: statistics on DNS requests by UDP and TCP protocols (only for global domain name statistics).
        /// FORWARD: forwarded resolution volume, including the number of successful resolutions, failed resolutions, and total resolutions.
        /// RECURSION: recursive resolution volume, including the number of successful resolutions, failed resolutions, and total resolutions.
        /// QTYPE: distribution of DNS request record types, such as A, AAAA, CNAME, and MX.
        /// RCODE: statistics on DNS negative responses.
        /// SUCCESS_RATIO: average resolution success rate (resolution success rate = number of valid responses matching the requested record type (QTYPE) / total number of resolutions).
        /// LATENCY: average DNS resolution latency (ms), which refers to the average time taken by Alibaba Cloud DNS servers from receiving a DNS query request to generating and returning a resolution response.
        /// REQUEST: statistics on DNS request volume, showing the QPS query trend</para>
        /// </summary>
        [NameInMap("StatisticalType")]
        [Validation(Required=false)]
        public string StatisticalType { get; set; }

        /// <summary>
        /// <para>The zone name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>host.local</para>
        /// </summary>
        [NameInMap("ZoneName")]
        [Validation(Required=false)]
        public string ZoneName { get; set; }

    }

}
