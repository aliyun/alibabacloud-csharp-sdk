// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class CreateConsumerAuthorizationRulesRequest : TeaModel {
        /// <summary>
        /// <para>The consumer authorization rules.</para>
        /// </summary>
        [NameInMap("authorizationRules")]
        [Validation(Required=false)]
        public List<CreateConsumerAuthorizationRulesRequestAuthorizationRules> AuthorizationRules { get; set; }
        public class CreateConsumerAuthorizationRulesRequestAuthorizationRules : TeaModel {
            /// <summary>
            /// <para>The ID of the consumer group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>csg-8c13d2b4f8a1</para>
            /// </summary>
            [NameInMap("consumerGroupId")]
            [Validation(Required=false)]
            public string ConsumerGroupId { get; set; }

            /// <summary>
            /// <para>The ID of the consumer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cs-******</para>
            /// </summary>
            [NameInMap("consumerId")]
            [Validation(Required=false)]
            public string ConsumerId { get; set; }

            /// <summary>
            /// <para>The expiration mode. Currently, only LongTerm is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>LongTerm</para>
            /// </summary>
            [NameInMap("expireMode")]
            [Validation(Required=false)]
            public string ExpireMode { get; set; }

            /// <summary>
            /// <para>The expiration timestamp. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1741162221</para>
            /// </summary>
            [NameInMap("expireTimestamp")]
            [Validation(Required=false)]
            public long? ExpireTimestamp { get; set; }

            /// <summary>
            /// <para>The type of the authorized principal.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ConsumerGroup</para>
            /// </summary>
            [NameInMap("principalType")]
            [Validation(Required=false)]
            public string PrincipalType { get; set; }

            /// <summary>
            /// <para>The resource identifier, which is provided to non-standard code sources as a unique identifier for space reuse.</para>
            /// </summary>
            [NameInMap("resourceIdentifier")]
            [Validation(Required=false)]
            public CreateConsumerAuthorizationRulesRequestAuthorizationRulesResourceIdentifier ResourceIdentifier { get; set; }
            public class CreateConsumerAuthorizationRulesRequestAuthorizationRulesResourceIdentifier : TeaModel {
                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para>The ID of the environment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>env-******</para>
                /// </summary>
                [NameInMap("environmentId")]
                [Validation(Required=false)]
                [Obsolete]
                public string EnvironmentId { get; set; }

                /// <summary>
                /// <para>The gateway ID. When provided, the server validates ownership and resolves the unique active default environment of this gateway. When provided together with environmentId, both must belong to the same gateway.</para>
                /// 
                /// <b>Example:</b>
                /// <para>gw-xxxxxxxx</para>
                /// </summary>
                [NameInMap("gatewayId")]
                [Validation(Required=false)]
                public string GatewayId { get; set; }

                /// <summary>
                /// <para>The ID of the parent resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>api-******</para>
                /// </summary>
                [NameInMap("parentResourceId")]
                [Validation(Required=false)]
                public string ParentResourceId { get; set; }

                /// <summary>
                /// <para>The ID of the target resource to be authorized. The required ID type is determined by resourceType, and the prefix must match.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ha-cn-li942gy8p03</para>
                /// </summary>
                [NameInMap("resourceId")]
                [Validation(Required=false)]
                public string ResourceId { get; set; }

                /// <summary>
                /// <para>The resource information.</para>
                /// </summary>
                [NameInMap("resources")]
                [Validation(Required=false)]
                public List<string> Resources { get; set; }

            }

            /// <summary>
            /// <para>The type of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HttpApiRoute</para>
            /// </summary>
            [NameInMap("resourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

        }

    }

}
