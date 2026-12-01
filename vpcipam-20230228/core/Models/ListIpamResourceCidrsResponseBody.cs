// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VpcIpam20230228.Models
{
    public class ListIpamResourceCidrsResponseBody : TeaModel {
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
        /// <para>The list of resource information.</para>
        /// </summary>
        [NameInMap("IpamResourceCidrs")]
        [Validation(Required=false)]
        public List<ListIpamResourceCidrsResponseBodyIpamResourceCidrs> IpamResourceCidrs { get; set; }
        public class ListIpamResourceCidrsResponseBodyIpamResourceCidrs : TeaModel {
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
            /// <para>192.168.1.0/24</para>
            /// </summary>
            [NameInMap("Cidr")]
            [Validation(Required=false)]
            public string Cidr { get; set; }

            /// <summary>
            /// <para>The compliance status of the resource. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Compliant</b>: The CIDR block of the managed resource complies with the allocation rules of the IPAM pool.</description></item>
            /// <item><description><b>Noncompliant</b>: The CIDR block of the managed resource does not comply with one or more allocation rules of the IPAM pool.</description></item>
            /// <item><description><b>Ignored</b>: The resource is excluded from monitoring. IPAM does not evaluate ignored resources for overlaps or allocation rule compliance.</description></item>
            /// <item><description><b>Unmanaged</b>: The resource does not have a CIDR block allocated from an IPAM pool. IPAM does not monitor whether the CIDR block of the resource complies with the allocation rules of the pool, but monitors the CIDR block for overlaps.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Compliant</para>
            /// </summary>
            [NameInMap("ComplianceStatus")]
            [Validation(Required=false)]
            public string ComplianceStatus { get; set; }

            /// <summary>
            /// <para>The details of the IP address count for the resource.</para>
            /// </summary>
            [NameInMap("IpCountDetail")]
            [Validation(Required=false)]
            public ListIpamResourceCidrsResponseBodyIpamResourceCidrsIpCountDetail IpCountDetail { get; set; }
            public class ListIpamResourceCidrsResponseBodyIpamResourceCidrsIpCountDetail : TeaModel {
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
                /// <para>The number of allocated IP addresses.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("UsedIpCount")]
                [Validation(Required=false)]
                public string UsedIpCount { get; set; }

            }

            /// <summary>
            /// <para>The IP address utilization rate, in decimal format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("IpUsage")]
            [Validation(Required=false)]
            public string IpUsage { get; set; }

            /// <summary>
            /// <para>The instance ID used to allocate the IPAM pool CIDR.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-pool-alloc-112za33e4****</para>
            /// </summary>
            [NameInMap("IpamAllocationId")]
            [Validation(Required=false)]
            public string IpamAllocationId { get; set; }

            /// <summary>
            /// <para>The instance ID of the IPAM.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-uq5dcfc2eqhpf4****</para>
            /// </summary>
            [NameInMap("IpamId")]
            [Validation(Required=false)]
            public string IpamId { get; set; }

            /// <summary>
            /// <para>The instance ID of the IPAM pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-pool-6rcq3tobayc20t***</para>
            /// </summary>
            [NameInMap("IpamPoolId")]
            [Validation(Required=false)]
            public string IpamPoolId { get; set; }

            /// <summary>
            /// <para>The instance ID of the IPAM scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-scope-glfmcyldpm8lsy****</para>
            /// </summary>
            [NameInMap("IpamScopeId")]
            [Validation(Required=false)]
            public string IpamScopeId { get; set; }

            /// <summary>
            /// <para>The management status of the resource. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Managed</b>: The resource has a CIDR block allocated from an IPAM pool. IPAM monitors the resource for potential CIDR overlaps and compliance with pool allocation rules.</description></item>
            /// <item><description><b>Unmanaged</b>: The resource does not have a CIDR block allocated from an IPAM pool. IPAM monitors the resource for potential CIDR blocks that comply with pool allocation rules and checks for CIDR overlaps.</description></item>
            /// <item><description><b>Ignored</b>: The resource is excluded from monitoring. IPAM does not evaluate ignored resources for overlaps or allocation rule compliance. When you ignore a resource, any space allocated to it from an IPAM pool is returned to the pool, and the resource is not re-imported through automatic import (if automatic import allocation rules are configured for the pool).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Managed</para>
            /// </summary>
            [NameInMap("ManagementStatus")]
            [Validation(Required=false)]
            public string ManagementStatus { get; set; }

            /// <summary>
            /// <para>The list of resources that overlap with the current resource.</para>
            /// </summary>
            [NameInMap("OverlapDetail")]
            [Validation(Required=false)]
            public List<ListIpamResourceCidrsResponseBodyIpamResourceCidrsOverlapDetail> OverlapDetail { get; set; }
            public class ListIpamResourceCidrsResponseBodyIpamResourceCidrsOverlapDetail : TeaModel {
                /// <summary>
                /// <para>The CIDR block information of the resource that overlaps with the current resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.168.1.0/24</para>
                /// </summary>
                [NameInMap("OverlapResourceCidr")]
                [Validation(Required=false)]
                public string OverlapResourceCidr { get; set; }

                /// <summary>
                /// <para>The instance ID that overlaps with the current resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-aq3fjgnig5av6jb8d****</para>
                /// </summary>
                [NameInMap("OverlapResourceId")]
                [Validation(Required=false)]
                public string OverlapResourceId { get; set; }

                /// <summary>
                /// <para>The region information of the instance that overlaps with the current resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("OverlapResourceRegion")]
                [Validation(Required=false)]
                public string OverlapResourceRegion { get; set; }

            }

            /// <summary>
            /// <para>The overlap status of the resource. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Nonoverlapping</b>: The CIDR block of the resource does not overlap with other CIDR blocks within the same scope.</description></item>
            /// <item><description><b>Overlapping</b>: The CIDR block of the resource overlaps with another CIDR block within the same scope.</description></item>
            /// <item><description><b>Ignored</b>: The resource is excluded from monitoring. IPAM does not evaluate ignored resources for overlaps or allocation rule compliance.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Nonoverlapping</para>
            /// </summary>
            [NameInMap("OverlapStatus")]
            [Validation(Required=false)]
            public string OverlapStatus { get; set; }

            /// <summary>
            /// <para>The ID of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-bp16qjewdsunr41m1****</para>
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
            /// <para>The ID of the Alibaba Cloud account that holds the resource ownership.</para>
            /// 
            /// <b>Example:</b>
            /// <para>132193271328****</para>
            /// </summary>
            [NameInMap("ResourceOwnerId")]
            [Validation(Required=false)]
            public long? ResourceOwnerId { get; set; }

            /// <summary>
            /// <para>The ID of the region where the resource is effective.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("ResourceRegionId")]
            [Validation(Required=false)]
            public string ResourceRegionId { get; set; }

            /// <summary>
            /// <para>The type of the resource. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>VPC</b>: VPC.</description></item>
            /// <item><description><b>VSwitch</b>: vSwitch.</description></item>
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
            /// <para>The status of the resource in the IPAM pool. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Created</b>: The resource is created.</description></item>
            /// <item><description><b>Deleted</b>: The resource is deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The instance ID of the VPC-connected instance to which the resource belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-bp1fjfnrg3av6zb9e****</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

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
        /// <para>The pagination token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no subsequent query is required.</description></item>
        /// <item><description>If <b>NextToken</b> has a return value, the value is the token for the next query.</description></item>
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
        /// <para>49A9DE56-B68C-5FFC-BC06-509D086F287C</para>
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
