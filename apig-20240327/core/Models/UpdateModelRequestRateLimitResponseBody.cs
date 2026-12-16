// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateModelRequestRateLimitResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. The value is Ok if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The saved quotas, version, and rule IDs for the current model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;gatewayId&quot;:&quot;gw-example01&quot;,&quot;modelId&quot;:&quot;msc-example01&quot;,&quot;revision&quot;:1,&quot;appliedRevision&quot;:1,&quot;globalRpm&quot;:1800,&quot;consumers&quot;:[{&quot;consumerId&quot;:&quot;cs-example01&quot;,&quot;rpm&quot;:300}],&quot;globalRuleId&quot;:&quot;model-rpm/gw-example01/msc-example01/global&quot;,&quot;consumerRuleIds&quot;:{&quot;cs-example01&quot;:&quot;model-rpm/gw-example01/msc-example01/consumer/cs-example01&quot;}}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UpdateModelRequestRateLimitResponseBodyData Data { get; set; }
        public class UpdateModelRequestRateLimitResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The configuration version that was most recently and successfully delivered to the control plane.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("appliedRevision")]
            [Validation(Required=false)]
            public long? AppliedRevision { get; set; }

            /// <summary>
            /// <para>The mapping of consumer group IDs to model rate limiting rule IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;csg-example01&quot;:&quot;model-rpm/gw-example01/msc-example01/consumer-group/csg-example01&quot;}</para>
            /// </summary>
            [NameInMap("consumerGroupRuleIds")]
            [Validation(Required=false)]
            public Dictionary<string, string> ConsumerGroupRuleIds { get; set; }

            /// <summary>
            /// <para>The list of per-member quotas for consumer groups. Members in the same group are counted independently.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;consumerGroupId&quot;:&quot;csg-example01&quot;,&quot;rpm&quot;:300}]</para>
            /// </summary>
            [NameInMap("consumerGroups")]
            [Validation(Required=false)]
            public List<UpdateModelRequestRateLimitResponseBodyDataConsumerGroups> ConsumerGroups { get; set; }
            public class UpdateModelRequestRateLimitResponseBodyDataConsumerGroups : TeaModel {
                /// <summary>
                /// <para>The consumer group ID. This parameter is required when submitting rules for the group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>csg-example01</para>
                /// </summary>
                [NameInMap("consumerGroupId")]
                [Validation(Required=false)]
                public string ConsumerGroupId { get; set; }

                /// <summary>
                /// <para>The requests per minute (RPM) limit for each member of the group using the model. This parameter is required when submitting rules for the group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("rpm")]
                [Validation(Required=false)]
                public long? Rpm { get; set; }

            }

            /// <summary>
            /// <para>The mapping of consumer IDs to model rate limiting rule IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;cs-example01&quot;:&quot;model-rpm/gw-example01/msc-example01/consumer/cs-example01&quot;}</para>
            /// </summary>
            [NameInMap("consumerRuleIds")]
            [Validation(Required=false)]
            public Dictionary<string, string> ConsumerRuleIds { get; set; }

            /// <summary>
            /// <para>The list of configured consumer quotas for the model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;consumerId&quot;:&quot;cs-example01&quot;,&quot;rpm&quot;:300}]</para>
            /// </summary>
            [NameInMap("consumers")]
            [Validation(Required=false)]
            public List<UpdateModelRequestRateLimitResponseBodyDataConsumers> Consumers { get; set; }
            public class UpdateModelRequestRateLimitResponseBodyDataConsumers : TeaModel {
                /// <summary>
                /// <para>The consumer ID.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cs-example01</para>
                /// </summary>
                [NameInMap("consumerId")]
                [Validation(Required=false)]
                public string ConsumerId { get; set; }

                /// <summary>
                /// <para>The requests per minute (RPM) limit for the consumer using the model.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("rpm")]
                [Validation(Required=false)]
                public long? Rpm { get; set; }

            }

            /// <summary>
            /// <para>The instance ID of the dedicated AI gateway.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gw-example01</para>
            /// </summary>
            [NameInMap("gatewayId")]
            [Validation(Required=false)]
            public string GatewayId { get; set; }

            /// <summary>
            /// <para>The global requests per minute (RPM) limit for the model shared by all consumers within the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1800</para>
            /// </summary>
            [NameInMap("globalRpm")]
            [Validation(Required=false)]
            public long? GlobalRpm { get; set; }

            /// <summary>
            /// <para>The rule ID for the global model quota. This ID corresponds to the rule hits in the gateway throttling logs. This field is returned only when a global quota is configured.</para>
            /// 
            /// <b>Example:</b>
            /// <para>model-rpm/gw-example01/msc-example01/global</para>
            /// </summary>
            [NameInMap("globalRuleId")]
            [Validation(Required=false)]
            public string GlobalRuleId { get; set; }

            /// <summary>
            /// <para>The actual model card ID that starts with mc- or msc-, or the logical model ID that starts with vm-.</para>
            /// 
            /// <b>Example:</b>
            /// <para>msc-example01</para>
            /// </summary>
            [NameInMap("modelId")]
            [Validation(Required=false)]
            public string ModelId { get; set; }

            /// <summary>
            /// <para>The saved version shared by the model TPM and RPM configurations. Pass this value as expectedRevision for subsequent modifications.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

        }

        /// <summary>
        /// <para>The cause of the error. This parameter can be omitted if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified gateway does not exist.</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7A35E9B2-4C16-4E90-8A71-24F3BB508C01</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
