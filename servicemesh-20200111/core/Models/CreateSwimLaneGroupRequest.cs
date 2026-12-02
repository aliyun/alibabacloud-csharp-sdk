// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class CreateSwimLaneGroupRequest : TeaModel {
        /// <summary>
        /// <para>The name of the swimlane group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("GroupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

        /// <summary>
        /// <para>The name of the ASM gateway used for traffic routing. A gateway rule that has the same name as the ASM gateway is required. For ASM instances of v1.17.2.28 or later, you can specify the name of a gateway rule. The gateway rule does not need to have the same name as the ASM gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ingressgateway</para>
        /// </summary>
        [NameInMap("IngressGatewayName")]
        [Validation(Required=false)]
        public string IngressGatewayName { get; set; }

        /// <summary>
        /// <para>The namespace of the gateway rule used to route traffic for the swimlane group. This parameter is available for ASM instances of v1.17.2.28 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>istio-system</para>
        /// </summary>
        [NameInMap("IngressGatewayNamespace")]
        [Validation(Required=false)]
        public string IngressGatewayNamespace { get; set; }

        /// <summary>
        /// <para>The type of Ingress traffic. Only ASM gateways are supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ASM</para>
        /// </summary>
        [NameInMap("IngressType")]
        [Validation(Required=false)]
        public string IngressType { get; set; }

        /// <summary>
        /// <para>Specifies whether to create the swimlane in loose mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsPermissive")]
        [Validation(Required=false)]
        public bool? IsPermissive { get; set; }

        /// <summary>
        /// <para>The request header for routing traffic in a loose-mode swimlane group. This parameter is required if IsPermissive is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>x-asm-prefer-tag</para>
        /// </summary>
        [NameInMap("RouteHeader")]
        [Validation(Required=false)]
        public string RouteHeader { get; set; }

        /// <summary>
        /// <para>The ID of the Service Mesh (ASM) instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c1234567890abcdef1234567890abcdef</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

        /// <summary>
        /// <para>The services to associate with the swimlane group. The value must be a JSON array. The format for a single service is <c>$ClusterName/$ClusterID/$Namespace/$ServiceName</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mocka&quot;,&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mockb&quot;,&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mockc&quot;]</para>
        /// </summary>
        [NameInMap("ServicesList")]
        [Validation(Required=false)]
        public string ServicesList { get; set; }

        /// <summary>
        /// <para>The request header for passing through requests in a loose-mode swimlane group. This parameter is required if IsPermissive is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-request-id</para>
        /// </summary>
        [NameInMap("TraceHeader")]
        [Validation(Required=false)]
        public string TraceHeader { get; set; }

    }

}
