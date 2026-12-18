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
            /// <para>The ID of the consumer group. The ID must have the csg- prefix. This parameter is required when principalType is set to ConsumerGroup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>csg-8c13d2b4f8a1</para>
            /// </summary>
            [NameInMap("consumerGroupId")]
            [Validation(Required=false)]
            public string ConsumerGroupId { get; set; }

            /// <summary>
            /// <para>The ID of the authorized consumer. The ID must have the cs- prefix. Specify either this parameter or consumerGroupId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cs-example01</para>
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
            /// <para>The type of the authorization principal. Valid values: Consumer and ConsumerGroup. If this parameter is left empty, the default value Consumer is used for compatibility.</para>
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
                /// <para>The ID of the environment to which the target resource belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>env-d00000000000000000000</para>
                /// </summary>
                [NameInMap("environmentId")]
                [Validation(Required=false)]
                [Obsolete]
                public string EnvironmentId { get; set; }

                /// <summary>
                /// <para>The ID of the gateway. If this field is provided, the server verifies the ownership and resolves the unique active default environment of the gateway. If this field and environmentId are provided at the same time, both must belong to the same gateway.</para>
                /// 
                /// <b>Example:</b>
                /// <para>gw-example01</para>
                /// </summary>
                [NameInMap("gatewayId")]
                [Validation(Required=false)]
                public string GatewayId { get; set; }

                /// <summary>
                /// <para>The ID of the parent resource of the target resource. For example, if resourceType is set to HttpApiRoute, this parameter specifies the ID of the HTTP API to which the route belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>api-example01</para>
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
                /// <para>The list of resource information attached to the resource identifier.</para>
                /// </summary>
                [NameInMap("resources")]
                [Validation(Required=false)]
                public List<string> Resources { get; set; }

            }

            /// <summary>
            /// <para>The type of the target resource to be authorized. This parameter determines the ID type of resourceId in resourceIdentifier.</para>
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
