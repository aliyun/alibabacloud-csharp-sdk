// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pvtz20180101.Models
{
    public class DescribePvtzStatisticsSummaryRequest : TeaModel {
        /// <summary>
        /// <para>The sort direction (ASC, DESC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>ASC</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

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
        /// <para>The end time (UNIX timestamp).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1571673600000</para>
        /// </summary>
        [NameInMap("EndTimestamp")]
        [Validation(Required=false)]
        public string EndTimestamp { get; set; }

        /// <summary>
        /// <para>The report on subdomains with sudden increases or decreases in request volume.</para>
        /// 
        /// <b>Example:</b>
        /// <para>up</para>
        /// </summary>
        [NameInMap("GrowType")]
        [Validation(Required=false)]
        public string GrowType { get; set; }

        /// <summary>
        /// <para>The statistics module.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AUTHORITY
        /// Statistics module (AUTH_FAST, AUTH_SLOW, GLOBAL, CACHE, FORWARD, RECURSION)</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public string Module { get; set; }

        /// <summary>
        /// <para>The network parameters.</para>
        /// </summary>
        [NameInMap("NetworkParams")]
        [Validation(Required=false)]
        public List<DescribePvtzStatisticsSummaryRequestNetworkParams> NetworkParams { get; set; }
        public class DescribePvtzStatisticsSummaryRequestNetworkParams : TeaModel {
            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>VPC ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-bp1uvv79h1t8unnzdh3nq</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <para>The VPC owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1256177436790486</para>
            /// </summary>
            [NameInMap("VpcOwner")]
            [Validation(Required=false)]
            public string VpcOwner { get; set; }

            /// <summary>
            /// <para>The VPC type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>STANDARD: Standard VPC.</para>
            /// </description></item>
            /// <item><description><para>EDS: WUYING Workspace VPC.</para>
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
        /// <para>The sort field. Sort by fluctuation rate: fluctuation_ratio.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fluctuation_ratio</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The page number of the returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The statistical period.</para>
        /// 
        /// <b>Example:</b>
        /// <para>day</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string Period { get; set; }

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
        /// <para>The start time (UNIX timestamp).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1571587200000</para>
        /// </summary>
        [NameInMap("StartTimestamp")]
        [Validation(Required=false)]
        public string StartTimestamp { get; set; }

        /// <summary>
        /// <para>The collection statistics type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>QTYPE_RATIO: Ratio of DNS request record types
        /// NEGATIVE_RCODE: Statistics on DNS negative response types
        /// RCODE_DOMAIN: Top ranking of negative response domain names
        /// RCODE_SOURCE_IP: Top ranking of request source addresses for a specific negative response domain name
        /// REQUEST_ZONE: Domain name request volume ranking (zone level)
        /// REQUEST_DOMAIN: Subdomain request volume ranking (domain name level)
        /// VPC_RATIO: Request source ratio
        /// SOURCE_VPC: Request hotspot source network analysis
        /// SOURCE_IP: Request source address statistics
        /// LINE_RATIO: Resolution line traffic ratio
        /// LINE_HIT: Resolution line hit details</para>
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
