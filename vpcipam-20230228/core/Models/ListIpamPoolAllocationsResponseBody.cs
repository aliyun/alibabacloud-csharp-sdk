// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VpcIpam20230228.Models
{
    public class ListIpamPoolAllocationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of entries returned for the paginated query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public long? Count { get; set; }

        /// <summary>
        /// <para>The list of CIDR allocations of the IPAM pool.</para>
        /// </summary>
        [NameInMap("IpamPoolAllocations")]
        [Validation(Required=false)]
        public List<ListIpamPoolAllocationsResponseBodyIpamPoolAllocations> IpamPoolAllocations { get; set; }
        public class ListIpamPoolAllocationsResponseBodyIpamPoolAllocations : TeaModel {
            /// <summary>
            /// <para>The allocated CIDR block.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.1.0/24</para>
            /// </summary>
            [NameInMap("Cidr")]
            [Validation(Required=false)]
            public string Cidr { get; set; }

            /// <summary>
            /// <para>The time when the instance was created. The time follows the ISO 8601 standard in the UTC time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-05-19T08:59:18Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The description of the CIDR allocation of the IPAM pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test description</para>
            /// </summary>
            [NameInMap("IpamPoolAllocationDescription")]
            [Validation(Required=false)]
            public string IpamPoolAllocationDescription { get; set; }

            /// <summary>
            /// <para>The instance ID of the CIDR block that you allocate from the IPAM pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-pool-alloc-112za33e4****</para>
            /// </summary>
            [NameInMap("IpamPoolAllocationId")]
            [Validation(Required=false)]
            public string IpamPoolAllocationId { get; set; }

            /// <summary>
            /// <para>The name of the CIDR allocation of the IPAM pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test name</para>
            /// </summary>
            [NameInMap("IpamPoolAllocationName")]
            [Validation(Required=false)]
            public string IpamPoolAllocationName { get; set; }

            /// <summary>
            /// <para>The instance ID of the IPAM pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-pool-6rcq3tobayc20t****</para>
            /// </summary>
            [NameInMap("IpamPoolId")]
            [Validation(Required=false)]
            public string IpamPoolId { get; set; }

            /// <summary>
            /// <para>The region of the IPAM pool to which the CIDR allocation belongs.</para>
            /// <remarks>
            /// <para>If the IPAM pool to which the CIDR allocation belongs has a region attribute, this value is the region of the IPAM pool. If the IPAM pool does not have a region attribute, this value is the hosted region of the IPAM.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ID of the resource to which the CIDR block is allocated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-bp16qjewdsunr41m1****</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The ID of the Alibaba Cloud account that has resource ownership.</para>
            /// 
            /// <b>Example:</b>
            /// <para>132193271328****</para>
            /// </summary>
            [NameInMap("ResourceOwnerId")]
            [Validation(Required=false)]
            public long? ResourceOwnerId { get; set; }

            /// <summary>
            /// <para>The ID of the region where the resource takes effect.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("ResourceRegionId")]
            [Validation(Required=false)]
            public string ResourceRegionId { get; set; }

            /// <summary>
            /// <para>The type of the resource to which the CIDR block is allocated. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>VPC</b>: The resource is a VPC.</description></item>
            /// <item><description><b>IpamPool</b>: The resource is a subpool.</description></item>
            /// <item><description><b>Custom</b>: The resource is a custom reserved CIDR block.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Custom</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The source CIDR block.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.0.0/16</para>
            /// </summary>
            [NameInMap("SourceCidr")]
            [Validation(Required=false)]
            public string SourceCidr { get; set; }

            /// <summary>
            /// <para>The status of the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Created</b>: The instance is created.</description></item>
            /// <item><description><b>Deleted</b>: The instance is deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries to return for a paginated query. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no subsequent query is available.</description></item>
        /// <item><description>If <b>NextToken</b> has a return value, the value indicates the token for the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3748DEFF-68BE-5EED-9937-7C1D0C21BAB4</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries that meet the request conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
