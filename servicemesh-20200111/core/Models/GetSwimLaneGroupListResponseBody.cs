// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class GetSwimLaneGroupListResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yyyy</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>A list of traffic lane groups.</para>
        /// </summary>
        [NameInMap("SwimLaneGroupList")]
        [Validation(Required=false)]
        public List<GetSwimLaneGroupListResponseBodySwimLaneGroupList> SwimLaneGroupList { get; set; }
        public class GetSwimLaneGroupListResponseBodySwimLaneGroupList : TeaModel {
            /// <summary>
            /// <para>The name of the baseline traffic lane for the traffic lane group. This parameter applies only if the group is in loose mode (<c>IsPermissive</c> is <c>true</c>).</para>
            /// 
            /// <b>Example:</b>
            /// <para>s1</para>
            /// </summary>
            [NameInMap("FallbackTarget")]
            [Validation(Required=false)]
            public string FallbackTarget { get; set; }

            /// <summary>
            /// <para>The name of the traffic lane group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("GroupName")]
            [Validation(Required=false)]
            public string GroupName { get; set; }

            /// <summary>
            /// <para>The name of the ASM gateway.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ingressgateway</para>
            /// </summary>
            [NameInMap("IngressGatewayName")]
            [Validation(Required=false)]
            public string IngressGatewayName { get; set; }

            /// <summary>
            /// <para>The policy for shifting traffic to different traffic lanes within the traffic lane group. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>weighted</c>: A policy that distributes traffic based on weights. A single rule matches requests, and the policy then distributes matched requests to different traffic lanes based on specified proportions.</para>
            /// </description></item>
            /// <item><description><para><c>rule-based</c>: A policy that routes traffic based on specific rules. Each traffic lane has a unique matching rule, and a request is routed to a lane only if it matches that lane&quot;s rule.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>weighted</para>
            /// </summary>
            [NameInMap("IngressRoutingStrategy")]
            [Validation(Required=false)]
            public string IngressRoutingStrategy { get; set; }

            /// <summary>
            /// <para>The type of ingress gateway. Only ASM gateways support traffic shifting. The value must be <c>ASM</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ASM</para>
            /// </summary>
            [NameInMap("IngressType")]
            [Validation(Required=false)]
            public string IngressType { get; set; }

            /// <summary>
            /// <para>Specifies whether the traffic lane group is in loose mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("IsPermissive")]
            [Validation(Required=false)]
            public bool? IsPermissive { get; set; }

            /// <summary>
            /// <para>The request header for traffic shifting when the traffic lane group is in loose mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>x-asm-prefer-tag</para>
            /// </summary>
            [NameInMap("RouteHeader")]
            [Validation(Required=false)]
            public string RouteHeader { get; set; }

            /// <summary>
            /// <para>Specifies a fallback version for each service. This setting overrides the group-level fallback policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;bbbbbbb/ccccccc&quot;:&quot;v9&quot;,&quot;bbbbbbb/ddddddddddd&quot;:&quot;v9&quot;,&quot;bbbbbbb/eeeeeee&quot;:&quot;v9&quot;,&quot;bbbbbbb/fffffff&quot;:&quot;v9&quot;}</para>
            /// </summary>
            [NameInMap("ServiceLevelFallbackTarget")]
            [Validation(Required=false)]
            public string ServiceLevelFallbackTarget { get; set; }

            /// <summary>
            /// <para>A serialized JSON string that lists the services associated with the traffic lane group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mocka&quot;,&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mockb&quot;,&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mockc&quot;]</para>
            /// </summary>
            [NameInMap("ServiceList")]
            [Validation(Required=false)]
            public string ServiceList { get; set; }

            /// <summary>
            /// <para>A serialized JSON string. Each key represents a label key that is common to all services in the traffic lane group. The corresponding value is an array of all possible values for that label key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ASM_TRAFFIC_TAG&quot;:[&quot;v2&quot;,&quot;v3&quot;,&quot;v1&quot;],&quot;version&quot;:[&quot;v3&quot;,&quot;v1&quot;,&quot;v2&quot;]}</para>
            /// </summary>
            [NameInMap("SwimLaneLabels")]
            [Validation(Required=false)]
            public string SwimLaneLabels { get; set; }

            /// <summary>
            /// <para>The request header for trace pass-through in a traffic lane group that is in loose mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-request-id</para>
            /// </summary>
            [NameInMap("TraceHeader")]
            [Validation(Required=false)]
            public string TraceHeader { get; set; }

            /// <summary>
            /// <para>The traffic shifting rule for the entire traffic lane group. This parameter applies only when the traffic shifting policy is <c>weighted</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Domains&quot;:[&quot;*&quot;],&quot;MatchRequests&quot;:[{&quot;URI&quot;:{&quot;MatchingMode&quot;:&quot;exact&quot;,&quot;MatchingContent&quot;:&quot;/mock&quot;},&quot;Headers&quot;:[{&quot;Name&quot;:&quot;test&quot;,&quot;MatchingMode&quot;:&quot;exact&quot;,&quot;MatchingContent&quot;:&quot;yes&quot;}]}]}</para>
            /// </summary>
            [NameInMap("WeightedIngressRule")]
            [Validation(Required=false)]
            public string WeightedIngressRule { get; set; }

        }

    }

}
