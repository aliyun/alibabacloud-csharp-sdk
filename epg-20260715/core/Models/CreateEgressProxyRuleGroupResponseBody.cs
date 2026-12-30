// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class CreateEgressProxyRuleGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the egress proxy rule group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eprg-uf60966a9633667c51d7</para>
        /// </summary>
        [NameInMap("EgressProxyRuleGroupId")]
        [Validation(Required=false)]
        public string EgressProxyRuleGroupId { get; set; }

        /// <summary>
        /// <para>The list of egress rules grouped by effective phase (PreDns, PreRequest, and PostResponse).</para>
        /// </summary>
        [NameInMap("EgressProxyRules")]
        [Validation(Required=false)]
        public CreateEgressProxyRuleGroupResponseBodyEgressProxyRules EgressProxyRules { get; set; }
        public class CreateEgressProxyRuleGroupResponseBodyEgressProxyRules : TeaModel {
            /// <summary>
            /// <para>The list of rules in the PostResponse stage. This stage is executed after a response is returned.</para>
            /// </summary>
            [NameInMap("PostResponse")]
            [Validation(Required=false)]
            public List<CreateEgressProxyRuleGroupResponseBodyEgressProxyRulesPostResponse> PostResponse { get; set; }
            public class CreateEgressProxyRuleGroupResponseBodyEgressProxyRulesPostResponse : TeaModel {
                /// <summary>
                /// <para>The ID of the egress proxy rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>epr-g2w80bb6a91dbb775****</para>
                /// </summary>
                [NameInMap("EgressProxyRuleId")]
                [Validation(Required=false)]
                public string EgressProxyRuleId { get; set; }

                /// <summary>
                /// <para>The priority of the egress proxy rule within its stage. Valid values: 1 to 1000. A smaller value indicates a higher priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

            }

            /// <summary>
            /// <para>The list of rules in the PreDns stage. This stage is executed before DNS resolution.</para>
            /// </summary>
            [NameInMap("PreDns")]
            [Validation(Required=false)]
            public List<CreateEgressProxyRuleGroupResponseBodyEgressProxyRulesPreDns> PreDns { get; set; }
            public class CreateEgressProxyRuleGroupResponseBodyEgressProxyRulesPreDns : TeaModel {
                /// <summary>
                /// <para>The ID of the egress proxy rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>epr-gw80bb6a91dbb775****</para>
                /// </summary>
                [NameInMap("EgressProxyRuleId")]
                [Validation(Required=false)]
                public string EgressProxyRuleId { get; set; }

                /// <summary>
                /// <para>The priority of the egress proxy rule within its stage. Valid values: 1 to 1000. A smaller value indicates a higher priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

            }

            /// <summary>
            /// <para>The list of rules in the PreRequest stage. This stage is executed before request forwarding.</para>
            /// </summary>
            [NameInMap("PreRequest")]
            [Validation(Required=false)]
            public List<CreateEgressProxyRuleGroupResponseBodyEgressProxyRulesPreRequest> PreRequest { get; set; }
            public class CreateEgressProxyRuleGroupResponseBodyEgressProxyRulesPreRequest : TeaModel {
                /// <summary>
                /// <para>The ID of the egress proxy rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>epr-g1w80bb6a91dbb775****</para>
                /// </summary>
                [NameInMap("EgressProxyRuleId")]
                [Validation(Required=false)]
                public string EgressProxyRuleId { get; set; }

                /// <summary>
                /// <para>The priority of the egress proxy rule within its stage. Valid values: 1 to 1000. A smaller value indicates a higher priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

            }

        }

        /// <summary>
        /// <para>The forwarding policy.</para>
        /// </summary>
        [NameInMap("ForwardPolicy")]
        [Validation(Required=false)]
        public CreateEgressProxyRuleGroupResponseBodyForwardPolicy ForwardPolicy { get; set; }
        public class CreateEgressProxyRuleGroupResponseBodyForwardPolicy : TeaModel {
            /// <summary>
            /// <para>The forwarding mode. Valid values: Direct: Direct forwarding. UpstreamProxy: Forwarding through an upstream proxy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Direct</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The list of associated upstream proxies.</para>
            /// </summary>
            [NameInMap("UpstreamProxies")]
            [Validation(Required=false)]
            public List<CreateEgressProxyRuleGroupResponseBodyForwardPolicyUpstreamProxies> UpstreamProxies { get; set; }
            public class CreateEgressProxyRuleGroupResponseBodyForwardPolicyUpstreamProxies : TeaModel {
                /// <summary>
                /// <para>The ID of the upstream proxy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>epus-bp1ab2cd3ef4gh****</para>
                /// </summary>
                [NameInMap("EgressProxyUpstreamId")]
                [Validation(Required=false)]
                public string EgressProxyUpstreamId { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019F3A67-2D1B-537B-B08D-B2DEB69E8E8B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
