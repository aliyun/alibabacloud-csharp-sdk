// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeServiceMeshProxyStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code. Valid values:</para>
        /// <para>-<c> 200</c>: The status of the Istio proxy was queried.</para>
        /// <list type="bullet">
        /// <item><description><para><c>403</c>: Permission denied.</para>
        /// </description></item>
        /// <item><description><para><c>503</c>: A backend service error occurred.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>A list of proxy statuses.</para>
        /// </summary>
        [NameInMap("ProxyStatus")]
        [Validation(Required=false)]
        public List<DescribeServiceMeshProxyStatusResponseBodyProxyStatus> ProxyStatus { get; set; }
        public class DescribeServiceMeshProxyStatusResponseBodyProxyStatus : TeaModel {
            /// <summary>
            /// <para>The status of the proxy. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>SYNCED</c>: The proxy status is synchronized.</para>
            /// </description></item>
            /// <item><description><para><c>NOT SENT</c>: The proxy status is not synchronized.</para>
            /// </description></item>
            /// <item><description><para><c>STALE (Never Acknowledged)</c>: Istiod sent a proxy status update to Envoy, but an acknowledgment was never received.</para>
            /// </description></item>
            /// <item><description><para><c>STALE</c>: Istiod sent a proxy status update to Envoy, but an acknowledgment has not been received.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SYNCED</para>
            /// </summary>
            [NameInMap("ClusterSynced")]
            [Validation(Required=false)]
            public string ClusterSynced { get; set; }

            /// <summary>
            /// <para>The percentage of endpoints.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("EndpointPercent")]
            [Validation(Required=false)]
            public string EndpointPercent { get; set; }

            /// <summary>
            /// <para>The synchronization status of the endpoint. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>SYNCED</c>: The endpoint status is synchronized.</para>
            /// </description></item>
            /// <item><description><para><c>NOT SENT</c>: The endpoint status is not synchronized.</para>
            /// </description></item>
            /// <item><description><para><c>STALE (Never Acknowledged)</c>: Istiod sent an endpoint status update to Envoy, but an acknowledgment was never received.</para>
            /// </description></item>
            /// <item><description><para><c>STALE</c>: Istiod sent an endpoint status update to Envoy, but an acknowledgment has not been received.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SYNCED</para>
            /// </summary>
            [NameInMap("EndpointSynced")]
            [Validation(Required=false)]
            public string EndpointSynced { get; set; }

            /// <summary>
            /// <para>The version of Istiod.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.9.7</para>
            /// </summary>
            [NameInMap("IstioVersion")]
            [Validation(Required=false)]
            public string IstioVersion { get; set; }

            /// <summary>
            /// <para>The synchronization status of the listener. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>SYNCED</c>: The listener status is synchronized.</para>
            /// </description></item>
            /// <item><description><para><c>NOT SENT</c>: The listener status is not synchronized.</para>
            /// </description></item>
            /// <item><description><para><c>STALE (Never Acknowledged)</c>: Istiod sent a listener status update to Envoy, but an acknowledgment was never received.</para>
            /// </description></item>
            /// <item><description><para><c>STALE</c>: Istiod sent a listener status update to Envoy, but an acknowledgment has not been received.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SYNCED</para>
            /// </summary>
            [NameInMap("ListenerSynced")]
            [Validation(Required=false)]
            public string ListenerSynced { get; set; }

            /// <summary>
            /// <para>The ID of the proxy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>119q****</para>
            /// </summary>
            [NameInMap("ProxyId")]
            [Validation(Required=false)]
            public string ProxyId { get; set; }

            /// <summary>
            /// <para>The version of the proxy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.9.7</para>
            /// </summary>
            [NameInMap("ProxyVersion")]
            [Validation(Required=false)]
            public string ProxyVersion { get; set; }

            /// <summary>
            /// <para>The synchronization status of the route. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>SYNCED</c>: The route status is synchronized.</para>
            /// </description></item>
            /// <item><description><para><c>NOT SENT</c>: The route status is not synchronized.</para>
            /// </description></item>
            /// <item><description><para><c>STALE (Never Acknowledged)</c>: Istiod sent a route status update to Envoy, but an acknowledgment was never received.</para>
            /// </description></item>
            /// <item><description><para><c>STALE</c>: Istiod sent a route status update to Envoy, but an acknowledgment has not been received.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SYNCED</para>
            /// </summary>
            [NameInMap("RouteSynced")]
            [Validation(Required=false)]
            public string RouteSynced { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>31d3a0f0-07ed-4f6e-9004-1804498c****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

    }

}
