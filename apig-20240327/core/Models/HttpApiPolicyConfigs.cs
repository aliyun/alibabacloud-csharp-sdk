// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class HttpApiPolicyConfigs : TeaModel {
        /// <summary>
        /// <para>The optional configuration object used only for the AiBasicGuardrail policy. This object is at the same level as the enable field of the policy item. The display field indicates read-only display eligibility. The responseEnabled field controls response detection, and the responseMode field only processes asynchronous requests. If an update omits the response fields or the configuration object, the saved values are retained. If no saved values exist, Detection and Response is enabled by default and no response pattern is declared. To only enable or disable protection, modify the outer enable field and retain other required API parameters. You do not need to pass this object.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;responseEnabled&quot;:true}</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("aiBasicGuardrailConfig")]
        [Validation(Required=false)]
        public AiBasicGuardrailConfig AiBasicGuardrailConfig { get; set; }

        /// <summary>
        /// <para>The AI cache configuration.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("aiCacheConfig")]
        [Validation(Required=false)]
        public AiCacheConfig AiCacheConfig { get; set; }

        /// <summary>
        /// <para>The AI fallback configuration.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("aiFallbackConfig")]
        [Validation(Required=false)]
        public AiFallbackConfig AiFallbackConfig { get; set; }

        /// <summary>
        /// <para>The AI web search configuration.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("aiNetworkSearchConfig")]
        [Validation(Required=false)]
        public AiNetworkSearchConfig AiNetworkSearchConfig { get; set; }

        /// <summary>
        /// <para>The AI security Protection Settings.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("aiSecurityGuardConfig")]
        [Validation(Required=false)]
        public AiSecurityGuardConfig AiSecurityGuardConfig { get; set; }

        /// <summary>
        /// <para>The AI statistics configuration.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("aiStatisticsConfig")]
        [Validation(Required=false)]
        public AiStatisticsConfig AiStatisticsConfig { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The AI token rate limit configuration.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("aiTokenRateLimitConfig")]
        [Validation(Required=false)]
        [Obsolete]
        public AiTokenRateLimitConfig AiTokenRateLimitConfig { get; set; }

        /// <summary>
        /// <para>The AI tool selection configuration.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("aiToolSelectionConfig")]
        [Validation(Required=false)]
        public AiToolSelectionConfig AiToolSelectionConfig { get; set; }

        /// <summary>
        /// <para>Specifies whether the policy is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("enable")]
        [Validation(Required=false)]
        public bool? Enable { get; set; }

        /// <summary>
        /// <para>The read-only compatibility reference. GetHttpApi returns the policyId or policyAttachmentId for ModelAPI AiTokenRateLimit. This reference must be removed before the write path is persisted and must not be used as a bind or unbind instruction.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("policyReference")]
        [Validation(Required=false)]
        public HttpApiPolicyReference PolicyReference { get; set; }

        /// <summary>
        /// <para>The semantic routing configuration.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("semanticRouterConfig")]
        [Validation(Required=false)]
        public HttpApiPolicyConfigsSemanticRouterConfig SemanticRouterConfig { get; set; }
        public class HttpApiPolicyConfigsSemanticRouterConfig : TeaModel {
            /// <summary>
            /// <para>The timeout period in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000</para>
            /// </summary>
            [NameInMap("timeoutMillisecond")]
            [Validation(Required=false)]
            public int? TimeoutMillisecond { get; set; }

        }

        /// <summary>
        /// <para>The SystemParameters policy used only for standard HTTP routes of the dedicated gateway in the Professional Edition. You must provide the configuration object when the policy is enabled and can omit it when the policy is disabled. The policy takes effect when the route is published.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("systemParametersConfig")]
        [Validation(Required=false)]
        public HttpRouteSystemParameters SystemParametersConfig { get; set; }

        /// <summary>
        /// <para>The policy templatetype.</para>
        /// 
        /// <b>Example:</b>
        /// <para>K8S</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
