// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeReusableSlbRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data plane cluster. You must specify either this parameter or ServiceMeshId, but not both.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ca2cfe41fefeb489d9b9dba18a7c5****</para>
        /// </summary>
        [NameInMap("K8sClusterId")]
        [Validation(Required=false)]
        public string K8sClusterId { get; set; }

        /// <summary>
        /// <para>The type of the load balancer. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>clb</c>: Classic Load Balancer</para>
        /// </description></item>
        /// <item><description><para><c>nlb</c>: Network Load Balancer (NLB)</para>
        /// </description></item>
        /// </list>
        /// <para>The default value is <c>clb</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>clb</para>
        /// </summary>
        [NameInMap("LbType")]
        [Validation(Required=false)]
        public string LbType { get; set; }

        /// <summary>
        /// <para>The network type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>intranet</c>: virtual private cloud (VPC)</para>
        /// </description></item>
        /// <item><description><para><c>internet</c>: Internet</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>internet</para>
        /// </summary>
        [NameInMap("NetworkType")]
        [Validation(Required=false)]
        public string NetworkType { get; set; }

        /// <summary>
        /// <para>The ID of the ASM instance. You must specify either this parameter or K8sClusterId, but not both.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cb8963379255149cb98c8686f274x****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

    }

}
