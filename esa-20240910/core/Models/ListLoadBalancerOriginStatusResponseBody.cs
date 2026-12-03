// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class ListLoadBalancerOriginStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of origin server statuses under the load balancing instance.</para>
        /// </summary>
        [NameInMap("OriginStatus")]
        [Validation(Required=false)]
        public List<ListLoadBalancerOriginStatusResponseBodyOriginStatus> OriginStatus { get; set; }
        public class ListLoadBalancerOriginStatusResponseBodyOriginStatus : TeaModel {
            /// <summary>
            /// <para>The ID of the load balancing instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>99874066052****</para>
            /// </summary>
            [NameInMap("LoadBalancerId")]
            [Validation(Required=false)]
            public long? LoadBalancerId { get; set; }

            /// <summary>
            /// <para>The origin server ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>99750209487****</para>
            /// </summary>
            [NameInMap("OriginId")]
            [Validation(Required=false)]
            public long? OriginId { get; set; }

            /// <summary>
            /// <para>The origin address pool ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>99750209487****</para>
            /// </summary>
            [NameInMap("PoolId")]
            [Validation(Required=false)]
            public long? PoolId { get; set; }

            /// <summary>
            /// <para>The type of the origin IPAM pool to which the origin server belongs under the load balancing instance. Only default_pool (default IPAM pool) is displayed. For other types, an empty string is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default_pool</para>
            /// </summary>
            [NameInMap("PoolType")]
            [Validation(Required=false)]
            public string PoolType { get; set; }

            /// <summary>
            /// <para>The reason for the probe failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TCP connection error</para>
            /// </summary>
            [NameInMap("Reason")]
            [Validation(Required=false)]
            public string Reason { get; set; }

            /// <summary>
            /// <para>The origin server status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>healthy: The probe result indicates that the origin server is active.</description></item>
            /// <item><description>unhealthy: The probe result indicates that the origin server is unavailable.</description></item>
            /// <item><description>unknown: The status is unknown because the monitor has not probed the origin server yet.</description></item>
            /// <item><description>undetected: The load balancing instance to which the origin server belongs is not bound to a monitor.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>healthy</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The request ID, which is used to track the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0AEDAF20-4DDF-4165-8750-47FF9C1929C9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
