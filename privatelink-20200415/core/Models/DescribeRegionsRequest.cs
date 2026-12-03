// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Privatelink20200415.Models
{
    public class DescribeRegionsRequest : TeaModel {
        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The EPS resource type. The regions supported by PrivateLink vary based on the EPS resource type. You can specify an EPS resource type when you query the regions supported by PrivateLink. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>slb</b> (default): Classic Load Balancer (CLB) for load balancing.</para>
        /// </description></item>
        /// <item><description><para><b>alb</b>: Application Load Balancer (ALB) for load balancing.</para>
        /// </description></item>
        /// <item><description><para><b>nlb</b>: Network Load Balancer (NLB) for load balancing.</para>
        /// </description></item>
        /// <item><description><para><b>gwlb</b>: Gateway Load Balancer (GWLB) for load balancing.</para>
        /// </description></item>
        /// <item><description><para><b>ALL</b>: All the preceding EPS resource types.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>slb</para>
        /// </summary>
        [NameInMap("ServiceResourceType")]
        [Validation(Required=false)]
        public string ServiceResourceType { get; set; }

    }

}
