// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeEipResourcesResponseBody : TeaModel {
        /// <summary>
        /// <para>A list of EIP resources.</para>
        /// </summary>
        [NameInMap("EipList")]
        [Validation(Required=false)]
        public List<DescribeEipResourcesResponseBodyEipList> EipList { get; set; }
        public class DescribeEipResourcesResponseBodyEipList : TeaModel {
            /// <summary>
            /// <para>The ID of the EIP instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eip-2zeerraiwb7ujxscd****</para>
            /// </summary>
            [NameInMap("AllocationId")]
            [Validation(Required=false)]
            public string AllocationId { get; set; }

            /// <summary>
            /// <para>The type of the EIP. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>EcsInstance</c>: an ECS instance in a VPC.</para>
            /// </description></item>
            /// <item><description><para><c>SlbInstance</c>: an SLB instance in a VPC.</para>
            /// </description></item>
            /// <item><description><para><c>Nat</c>: a NAT Gateway.</para>
            /// </description></item>
            /// <item><description><para><c>HaVip</c>: a high-availability virtual IP address.</para>
            /// </description></item>
            /// <item><description><para><c>NetworkInterface</c>: a secondary elastic network interface (ENI).</para>
            /// </description></item>
            /// </list>
            /// <para>Default: <c>EcsInstance</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SlbInstance</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

            /// <summary>
            /// <para>The IP address of the EIP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>120.xx.xx.112</para>
            /// </summary>
            [NameInMap("IpAddress")]
            [Validation(Required=false)]
            public string IpAddress { get; set; }

            /// <summary>
            /// <para>The status of the EIP. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>Associating</c>: The EIP is being attached.</para>
            /// </description></item>
            /// <item><description><para><c>Unassociating</c>: The EIP is being detached.</para>
            /// </description></item>
            /// <item><description><para><c>InUse</c>: The EIP is allocated.</para>
            /// </description></item>
            /// <item><description><para><c>Available</c>: The EIP is available.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>InUse</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The paging information.</para>
        /// </summary>
        [NameInMap("PageResult")]
        [Validation(Required=false)]
        public DescribeEipResourcesResponseBodyPageResult PageResult { get; set; }
        public class DescribeEipResourcesResponseBodyPageResult : TeaModel {
            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BD65C0AD-D3C6-48D3-8D93-38D2015C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
