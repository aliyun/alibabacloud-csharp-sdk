// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class GetSwimLaneDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The traffic routing rule. This rule corresponds to one or more custom routes defined for the ASM gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Domains&quot;:[&quot;<em>&quot;],&quot;RouteName&quot;:&quot;r1&quot;,&quot;MatchRequest&quot;:{&quot;Headers&quot;:[{&quot;Name&quot;:&quot;x-asm-prefer-tag&quot;,&quot;MatchingMode&quot;:&quot;exact&quot;,&quot;MatchingContent&quot;:&quot;s1&quot;}],&quot;URI&quot;:{&quot;MatchingMode&quot;:&quot;exact&quot;,&quot;MatchingContent&quot;:&quot;/mock&quot;}},&quot;RouteDestinations&quot;:[{&quot;Destination&quot;:{&quot;Host&quot;:&quot;mocka.default.svc.cluster.local&quot;,&quot;Subset&quot;:&quot;s1&quot;}}]},{&quot;Domains&quot;:[&quot;</em>&quot;],&quot;RouteName&quot;:&quot;hello&quot;,&quot;MatchRequest&quot;:{&quot;Headers&quot;:[{&quot;Name&quot;:&quot;x-asm-prefer-tag&quot;,&quot;MatchingMode&quot;:&quot;exact&quot;,&quot;MatchingContent&quot;:&quot;s1&quot;}],&quot;URI&quot;:{&quot;MatchingMode&quot;:&quot;exact&quot;,&quot;MatchingContent&quot;:&quot;/mocktest&quot;}},&quot;RouteDestinations&quot;:[{&quot;Destination&quot;:{&quot;Host&quot;:&quot;mocka.default.svc.cluster.local&quot;,&quot;Subset&quot;:&quot;s1&quot;}}]}]</para>
        /// </summary>
        [NameInMap("IngressRule")]
        [Validation(Required=false)]
        public string IngressRule { get; set; }

        /// <summary>
        /// <para>This field is deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mocka.default.svc.cluster.local</para>
        /// </summary>
        [NameInMap("IngressService")]
        [Validation(Required=false)]
        public string IngressService { get; set; }

        /// <summary>
        /// <para>The value is fixed to <b>ASM_TRAFFIC_TAG</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ASM_TRAFFIC_TAG</para>
        /// </summary>
        [NameInMap("LabelSelectorKey")]
        [Validation(Required=false)]
        public string LabelSelectorKey { get; set; }

        /// <summary>
        /// <para>The value of the ASM_TRAFFIC_TAG label.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v1</para>
        /// </summary>
        [NameInMap("LabelSelectorValue")]
        [Validation(Required=false)]
        public string LabelSelectorValue { get; set; }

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
        /// <para>A list of all services associated with the swimlane.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mocka&quot;,&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mockb&quot;,&quot;sh01/c089443ea9e50403fa4f0a6237d11e0a9/default/mockc&quot;]</para>
        /// </summary>
        [NameInMap("ServicesList")]
        [Validation(Required=false)]
        public string ServicesList { get; set; }

        /// <summary>
        /// <para>The current status of the swimlane. If the configuration is successful and takes effect, `null` is returned. Otherwise, an error message is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;code&quot;:&quot;CODE_UNEFFECTED_SWIMLANE_LABEL&quot;,&quot;level&quot;:&quot;warning&quot;,&quot;message&quot;:&quot;The label selector defined in the ASMSwimLane has no effect on any workload instance.&quot;}]</para>
        /// </summary>
        [NameInMap("ValidationMessage")]
        [Validation(Required=false)]
        public string ValidationMessage { get; set; }

        /// <summary>
        /// <para>This parameter is available when the traffic routing policy of the swimlane group is `weighted`. The value is a JSON string that specifies the domain name of the ingress service and the traffic weight for each swimlane.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;RouteDestination&quot;:{&quot;Host&quot;:&quot;mocka.default.svc.cluster.local&quot;,&quot;Subset&quot;:&quot;s1&quot;},&quot;Weight&quot;:40}</para>
        /// </summary>
        [NameInMap("WeightedIngressDestination")]
        [Validation(Required=false)]
        public string WeightedIngressDestination { get; set; }

    }

}
