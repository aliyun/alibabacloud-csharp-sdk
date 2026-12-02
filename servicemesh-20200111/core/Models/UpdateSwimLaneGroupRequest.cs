// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class UpdateSwimLaneGroupRequest : TeaModel {
        /// <summary>
        /// <para>The name of the baseline swim lane for the group. This parameter is used only if the group operates in loose mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s1</para>
        /// </summary>
        [NameInMap("FallbackTarget")]
        [Validation(Required=false)]
        public string FallbackTarget { get; set; }

        /// <summary>
        /// <para>The name of the swim lane group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("GroupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

        /// <summary>
        /// <para>The policy for routing requests to the swim lanes in the group. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>weighted</c>: Specifies a weight-based routing policy. Requests that match a single, group-wide routing rule are routed to different swim lanes based on specified weights.</para>
        /// </description></item>
        /// <item><description><para><c>rule-based</c>: Specifies a rule-based routing policy. Each swim lane has its own routing rule. A request is forwarded to a swim lane only if it matches that swim lane&quot;s routing rule.</para>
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
        /// <para>This parameter is not in use.</para>
        /// </summary>
        [NameInMap("ServiceLevelFallbackTarget")]
        [Validation(Required=false)]
        public string ServiceLevelFallbackTarget { get; set; }

        /// <summary>
        /// <para>The ID of the Service Mesh instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c1234567890abcdef1234567890abcdef</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

        /// <summary>
        /// <para>The list of services associated with the swim lane group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mocka&quot;,&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mockb&quot;,&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mockc&quot;]</para>
        /// </summary>
        [NameInMap("ServicesList")]
        [Validation(Required=false)]
        public string ServicesList { get; set; }

        /// <summary>
        /// <para>The routing rule for the entire swim lane group. This parameter is used when the group&quot;s routing policy is <c>weighted</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Domains&quot;:[&quot;*&quot;],&quot;MatchRequests&quot;:[{&quot;URI&quot;:{&quot;MatchingMode&quot;:&quot;exact&quot;,&quot;MatchingContent&quot;:&quot;/mock&quot;},&quot;Headers&quot;:[{&quot;Name&quot;:&quot;test&quot;,&quot;MatchingMode&quot;:&quot;exact&quot;,&quot;MatchingContent&quot;:&quot;yes&quot;}]}]}</para>
        /// </summary>
        [NameInMap("WeightedIngressRule")]
        [Validation(Required=false)]
        public string WeightedIngressRule { get; set; }

    }

}
