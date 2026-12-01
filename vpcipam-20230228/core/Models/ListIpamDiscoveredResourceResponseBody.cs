// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VpcIpam20230228.Models
{
    public class ListIpamDiscoveredResourceResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of entries returned in the current response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The list of resources.</para>
        /// </summary>
        [NameInMap("IpamDiscoveredResources")]
        [Validation(Required=false)]
        public List<ListIpamDiscoveredResourceResponseBodyIpamDiscoveredResources> IpamDiscoveredResources { get; set; }
        public class ListIpamDiscoveredResourceResponseBodyIpamDiscoveredResources : TeaModel {
            /// <summary>
            /// <para>The ID of the Alibaba Cloud account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>132193271328****</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public long? AliUid { get; set; }

            /// <summary>
            /// <para>The CIDR block of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.1.0/32</para>
            /// </summary>
            [NameInMap("Cidr")]
            [Validation(Required=false)]
            public string Cidr { get; set; }

            /// <summary>
            /// <para>The time when the resource was discovered. The time is in the YYYY-MM-DD HH:mm:ss format.</para>
            /// <remarks>
            /// <para>If the resource has not been modified since it was created, the discovery time remains unchanged.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>2024-01-01 00:00:00</para>
            /// </summary>
            [NameInMap("DiscoveryTime")]
            [Validation(Required=false)]
            public string DiscoveryTime { get; set; }

            /// <summary>
            /// <para>The details about the IP address count of the resource.</para>
            /// </summary>
            [NameInMap("IpCountDetail")]
            [Validation(Required=false)]
            public ListIpamDiscoveredResourceResponseBodyIpamDiscoveredResourcesIpCountDetail IpCountDetail { get; set; }
            public class ListIpamDiscoveredResourceResponseBodyIpamDiscoveredResourcesIpCountDetail : TeaModel {
                /// <summary>
                /// <para>The number of available IP addresses.</para>
                /// 
                /// <b>Example:</b>
                /// <para>252</para>
                /// </summary>
                [NameInMap("FreeIpCount")]
                [Validation(Required=false)]
                public string FreeIpCount { get; set; }

                /// <summary>
                /// <para>The total number of IP addresses.</para>
                /// 
                /// <b>Example:</b>
                /// <para>256</para>
                /// </summary>
                [NameInMap("TotalIpCount")]
                [Validation(Required=false)]
                public string TotalIpCount { get; set; }

                /// <summary>
                /// <para>The number of assigned IP addresses.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("UsedIpCount")]
                [Validation(Required=false)]
                public string UsedIpCount { get; set; }

            }

            /// <summary>
            /// <para>The IP address utilization, in decimal format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("IpUsage")]
            [Validation(Required=false)]
            public string IpUsage { get; set; }

            /// <summary>
            /// <para>The instance ID of the resource discovery.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-res-disco-jt5f2af2u6nk2z321****</para>
            /// </summary>
            [NameInMap("IpamResourceDiscoveryId")]
            [Validation(Required=false)]
            public string IpamResourceDiscoveryId { get; set; }

            /// <summary>
            /// <para>The ID of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-uf611fp465c7dyb4z****</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The name of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Vpc-1</para>
            /// </summary>
            [NameInMap("ResourceName")]
            [Validation(Required=false)]
            public string ResourceName { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud account ID for resource ownership.</para>
            /// 
            /// <b>Example:</b>
            /// <para>132193271328****</para>
            /// </summary>
            [NameInMap("ResourceOwnerId")]
            [Validation(Required=false)]
            public long? ResourceOwnerId { get; set; }

            /// <summary>
            /// <para>The region ID for resource ownership.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("ResourceRegionId")]
            [Validation(Required=false)]
            public string ResourceRegionId { get; set; }

            /// <summary>
            /// <para>The resource type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>VPC</b>: VPC</para>
            /// </description></item>
            /// <item><description><para><b>VSwitch</b>: vSwitch</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>VPC</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The source CIDR block.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.1.0/24</para>
            /// </summary>
            [NameInMap("SourceCidr")]
            [Validation(Required=false)]
            public string SourceCidr { get; set; }

            /// <summary>
            /// <para>The instance ID of the VPC-connected instance to which the resource belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-uf611fp465c7dyb4z****</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries to return for a single request. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no subsequent query is required.</description></item>
        /// <item><description>If <b>NextToken</b> is returned, the value is the token for the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3748DEFF-68BE-5EED-9937-7C1D0C21BAB4</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
