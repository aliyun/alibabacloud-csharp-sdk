// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class GetModelConcurrencyLimitResponseBody : TeaModel {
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
        /// <para>The saved quotas, versions, and rule IDs for the current model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;gatewayId&quot;:&quot;gw-example01&quot;,&quot;modelId&quot;:&quot;msc-example01&quot;,&quot;revision&quot;:1,&quot;appliedRevision&quot;:1,&quot;globalConcurrency&quot;:1800,&quot;consumers&quot;:[{&quot;consumerId&quot;:&quot;cs-example01&quot;,&quot;concurrency&quot;:300}],&quot;globalRuleId&quot;:&quot;model-concurrency/gw-example01/msc-example01/global&quot;,&quot;consumerRuleIds&quot;:{&quot;cs-example01&quot;:&quot;model-concurrency/gw-example01/msc-example01/consumer/cs-example01&quot;}}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetModelConcurrencyLimitResponseBodyData Data { get; set; }
        public class GetModelConcurrencyLimitResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The configuration version that was most recently delivered to the control plane successfully.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("appliedRevision")]
            [Validation(Required=false)]
            public long? AppliedRevision { get; set; }

            /// <summary>
            /// <para>The mapping from consumer group IDs to model throttling rule IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;csg-example01&quot;:&quot;model-concurrency/gw-example01/msc-example01/consumer-group/csg-example01&quot;}</para>
            /// </summary>
            [NameInMap("consumerGroupRuleIds")]
            [Validation(Required=false)]
            public Dictionary<string, string> ConsumerGroupRuleIds { get; set; }

            /// <summary>
            /// <para>The list of per-member quotas for consumer groups. Members of the same group are counted independently.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;consumerGroupId&quot;:&quot;csg-example01&quot;,&quot;concurrency&quot;:300}]</para>
            /// </summary>
            [NameInMap("consumerGroups")]
            [Validation(Required=false)]
            public List<GetModelConcurrencyLimitResponseBodyDataConsumerGroups> ConsumerGroups { get; set; }
            public class GetModelConcurrencyLimitResponseBodyDataConsumerGroups : TeaModel {
                /// <summary>
                /// <para>The maximum number of concurrent requests for each member of the group using this model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("concurrency")]
                [Validation(Required=false)]
                public long? Concurrency { get; set; }

                /// <summary>
                /// <para>The ID of the consumer group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>csg-example01</para>
                /// </summary>
                [NameInMap("consumerGroupId")]
                [Validation(Required=false)]
                public string ConsumerGroupId { get; set; }

            }

            /// <summary>
            /// <para>The mapping from consumer IDs to model throttling rule IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;cs-example01&quot;:&quot;model-concurrency/gw-example01/msc-example01/consumer/cs-example01&quot;}</para>
            /// </summary>
            [NameInMap("consumerRuleIds")]
            [Validation(Required=false)]
            public Dictionary<string, string> ConsumerRuleIds { get; set; }

            /// <summary>
            /// <para>The list of configured consumer quotas for this model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;consumerId&quot;:&quot;cs-example01&quot;,&quot;concurrency&quot;:300}]</para>
            /// </summary>
            [NameInMap("consumers")]
            [Validation(Required=false)]
            public List<GetModelConcurrencyLimitResponseBodyDataConsumers> Consumers { get; set; }
            public class GetModelConcurrencyLimitResponseBodyDataConsumers : TeaModel {
                /// <summary>
                /// <para>The maximum number of concurrent requests for this consumer using this model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("concurrency")]
                [Validation(Required=false)]
                public long? Concurrency { get; set; }

                /// <summary>
                /// <para>The ID of the consumer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cs-example01</para>
                /// </summary>
                [NameInMap("consumerId")]
                [Validation(Required=false)]
                public string ConsumerId { get; set; }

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
            /// <para>The maximum number of concurrent requests shared by all consumers for this model within the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1800</para>
            /// </summary>
            [NameInMap("globalConcurrency")]
            [Validation(Required=false)]
            public long? GlobalConcurrency { get; set; }

            /// <summary>
            /// <para>The rule ID for the global quota of the model, which can be matched with the rule hits in the gateway throttling logs. This field is returned only when the global quota is configured.</para>
            /// 
            /// <b>Example:</b>
            /// <para>model-concurrency/gw-example01/msc-example01/global</para>
            /// </summary>
            [NameInMap("globalRuleId")]
            [Validation(Required=false)]
            public string GlobalRuleId { get; set; }

            /// <summary>
            /// <para>The actual model card ID (starting with mc- or msc-) or the logical model ID (starting with vm-).</para>
            /// 
            /// <b>Example:</b>
            /// <para>msc-example01</para>
            /// </summary>
            [NameInMap("modelId")]
            [Validation(Required=false)]
            public string ModelId { get; set; }

            /// <summary>
            /// <para>The saved version shared by the TPM, RPM, and concurrency configurations of the model. Pass this value as expectedRevision for subsequent modifications.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

        }

        /// <summary>
        /// <para>The cause of the error. This field can be omitted if the request is successful.</para>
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
