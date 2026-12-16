// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ListGatewayLoadBalancersRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to return all instances in the optional list mode. This parameter affects the pagination and filtering strategies.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("all")]
        [Validation(Required=false)]
        public bool? All { get; set; }

        /// <summary>
        /// <para>The exact ID of the load balancer instance. In the optional list mode, this parameter is used to query details by ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lb-xxxx</para>
        /// </summary>
        [NameInMap("loadBalancerId")]
        [Validation(Required=false)]
        public string LoadBalancerId { get; set; }

        /// <summary>
        /// <para>The filter for the network type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Internet</para>
        /// </summary>
        [NameInMap("network")]
        [Validation(Required=false)]
        public string Network { get; set; }

        /// <summary>
        /// <para>The mode switch. If set to true, the API returns the list of load balancers associated with the gateway by reading database relationships. If set to false or left empty, the API uses the optional list mode and calls the SLB or NLB POP API to filter bindable instances. Set this parameter to true to retrieve the associated load balancers. In the default mode where related is false, calling the SLB or NLB POP API to filter bindable instances may return a 500 error due to backend data issues in common scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("related")]
        [Validation(Required=false)]
        public bool? Related { get; set; }

        /// <summary>
        /// <para>The filter for the load balancer type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NLB</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The filter for the VPC. In the optional list mode, this parameter filters instances within the specified VPC. If type is set to NLB and related is not set to true, this parameter is required. Otherwise, the API returns a 500 error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-xxxx</para>
        /// </summary>
        [NameInMap("vpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
