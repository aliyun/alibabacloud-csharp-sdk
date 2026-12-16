// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateGatewayLoadBalancerResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UpdateGatewayLoadBalancerResponseBodyData Data { get; set; }
        public class UpdateGatewayLoadBalancerResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether the load balancer can be edited. This parameter serves as the edit switch for a load balancer that is being migrated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("editEnable")]
            [Validation(Required=false)]
            public bool? EditEnable { get; set; }

            /// <summary>
            /// <para>The PVL connection information pass-through settings configured in this request.</para>
            /// </summary>
            [NameInMap("enablePvlConnectionInfo")]
            [Validation(Required=false)]
            public bool? EnablePvlConnectionInfo { get; set; }

            /// <summary>
            /// <para>The address of the load balancer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>47.x.x.x</para>
            /// </summary>
            [NameInMap("loadBalancerAddress")]
            [Validation(Required=false)]
            public string LoadBalancerAddress { get; set; }

            /// <summary>
            /// <para>The ID of the load balancer instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>lb-bp1xxxx</para>
            /// </summary>
            [NameInMap("loadBalancerId")]
            [Validation(Required=false)]
            public string LoadBalancerId { get; set; }

            /// <summary>
            /// <para>The name of the load balancer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-clb</para>
            /// </summary>
            [NameInMap("loadBalancerName")]
            [Validation(Required=false)]
            public string LoadBalancerName { get; set; }

            /// <summary>
            /// <para>The type of the load balancer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CLB</para>
            /// </summary>
            [NameInMap("loadBalancerType")]
            [Validation(Required=false)]
            public string LoadBalancerType { get; set; }

            /// <summary>
            /// <para>The network type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Internet</para>
            /// </summary>
            [NameInMap("networkType")]
            [Validation(Required=false)]
            public string NetworkType { get; set; }

            /// <summary>
            /// <para>The port information.</para>
            /// </summary>
            [NameInMap("ports")]
            [Validation(Required=false)]
            public List<int?> Ports { get; set; }

            /// <summary>
            /// <para>The gateway service weight. Valid values: 0 to 100. This parameter is used in migration and traffic switching scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("serviceWeight")]
            [Validation(Required=false)]
            public long? ServiceWeight { get; set; }

            /// <summary>
            /// <para>The status description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Status description</para>
            /// </summary>
            [NameInMap("statusDescription")]
            [Validation(Required=false)]
            public string StatusDescription { get; set; }

            /// <summary>
            /// <para>The list of backend server group bindings.</para>
            /// </summary>
            [NameInMap("virtualServiceList")]
            [Validation(Required=false)]
            public List<UpdateGatewayLoadBalancerResponseBodyDataVirtualServiceList> VirtualServiceList { get; set; }
            public class UpdateGatewayLoadBalancerResponseBodyDataVirtualServiceList : TeaModel {
                /// <summary>
                /// <para>The port. When an NLB is bound, ports 80 and 443 are fixed and returned as placeholders.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("port")]
                [Validation(Required=false)]
                public string Port { get; set; }

                /// <summary>
                /// <para>The protocol. When an NLB is bound, HTTP and HTTPS are fixed and returned as placeholders. For a CLB, the value is deserialized from the stored vServerGroupMetaInfo.</para>
                /// 
                /// <b>Example:</b>
                /// <para>http</para>
                /// </summary>
                [NameInMap("protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

                /// <summary>
                /// <para>The VServerGroup or ServerGroup ID. When an NLB is bound, an empty string is returned as a placeholder.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rsp-xxxx</para>
                /// </summary>
                [NameInMap("virtualServiceGroupId")]
                [Validation(Required=false)]
                public string VirtualServiceGroupId { get; set; }

                /// <summary>
                /// <para>The name of the group. When an NLB is bound, an empty string is returned as a placeholder.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80-tcp</para>
                /// </summary>
                [NameInMap("virtualServiceGroupName")]
                [Validation(Required=false)]
                public string VirtualServiceGroupName { get; set; }

            }

        }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>CEB8F71F-F889-599E-9D03-250978412350</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
