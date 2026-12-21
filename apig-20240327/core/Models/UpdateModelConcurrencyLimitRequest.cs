// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateModelConcurrencyLimitRequest : TeaModel {
        /// <summary>
        /// <para>The list of per-member limits for consumer groups. Members of the same group are counted independently. If this parameter is omitted or an empty array is passed, all concurrency rules for the model are cleared.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;consumerGroupId&quot;:&quot;csg-example01&quot;,&quot;concurrency&quot;:300}]</para>
        /// </summary>
        [NameInMap("consumerGroups")]
        [Validation(Required=false)]
        public List<UpdateModelConcurrencyLimitRequestConsumerGroups> ConsumerGroups { get; set; }
        public class UpdateModelConcurrencyLimitRequestConsumerGroups : TeaModel {
            /// <summary>
            /// <para>The maximum number of concurrent requests for each member of the group using the model. This parameter is required when submitting rules for the group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>300</para>
            /// </summary>
            [NameInMap("concurrency")]
            [Validation(Required=false)]
            public long? Concurrency { get; set; }

            /// <summary>
            /// <para>The consumer group ID. This parameter is required when submitting rules for the group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>csg-example01</para>
            /// </summary>
            [NameInMap("consumerGroupId")]
            [Validation(Required=false)]
            public string ConsumerGroupId { get; set; }

        }

        /// <summary>
        /// <para>The complete list of consumer limits. Pass an empty array to clear the consumer limits for the model.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;consumerId&quot;:&quot;cs-example01&quot;,&quot;concurrency&quot;:300}]</para>
        /// </summary>
        [NameInMap("consumers")]
        [Validation(Required=false)]
        public List<UpdateModelConcurrencyLimitRequestConsumers> Consumers { get; set; }
        public class UpdateModelConcurrencyLimitRequestConsumers : TeaModel {
            /// <summary>
            /// <para>The maximum number of concurrent requests for the consumer using the model.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>300</para>
            /// </summary>
            [NameInMap("concurrency")]
            [Validation(Required=false)]
            public long? Concurrency { get; set; }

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

        }

        /// <summary>
        /// <para>The revision returned by the last query. Set this parameter to 0 for the first configuration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("expectedRevision")]
        [Validation(Required=false)]
        public long? ExpectedRevision { get; set; }

        /// <summary>
        /// <para>The maximum total number of concurrent requests for the model within the instance. If this parameter is omitted, the global limit is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1800</para>
        /// </summary>
        [NameInMap("globalConcurrency")]
        [Validation(Required=false)]
        public long? GlobalConcurrency { get; set; }

    }

}
