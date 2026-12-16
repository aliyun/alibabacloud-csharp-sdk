// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateModelTokenRateLimitRequest : TeaModel {
        /// <summary>
        /// <para>The list of per-member limits for API consumer groups. Members of the same group are counted independently. If omitted, the original configuration is retained. Pass an empty array to clear all group rules for this model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;consumerGroupId&quot;:&quot;csg-example01&quot;,&quot;tpm&quot;:300}]</para>
        /// </summary>
        [NameInMap("consumerGroups")]
        [Validation(Required=false)]
        public List<UpdateModelTokenRateLimitRequestConsumerGroups> ConsumerGroups { get; set; }
        public class UpdateModelTokenRateLimitRequestConsumerGroups : TeaModel {
            /// <summary>
            /// <para>The ID of the API consumer group. This parameter is required when submitting rules for this group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>csg-example01</para>
            /// </summary>
            [NameInMap("consumerGroupId")]
            [Validation(Required=false)]
            public string ConsumerGroupId { get; set; }

            /// <summary>
            /// <para>The tokens per minute (TPM) limit for each member of the group using this model. This parameter is required when submitting rules for this group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>300</para>
            /// </summary>
            [NameInMap("tpm")]
            [Validation(Required=false)]
            public long? Tpm { get; set; }

        }

        /// <summary>
        /// <para>The complete list of API consumer limits. Pass an empty array to clear the API consumer limits for this model.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;consumerId&quot;:&quot;cs-example01&quot;,&quot;tpm&quot;:300}]</para>
        /// </summary>
        [NameInMap("consumers")]
        [Validation(Required=false)]
        public List<UpdateModelTokenRateLimitRequestConsumers> Consumers { get; set; }
        public class UpdateModelTokenRateLimitRequestConsumers : TeaModel {
            /// <summary>
            /// <para>The ID of the API consumer.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cs-example01</para>
            /// </summary>
            [NameInMap("consumerId")]
            [Validation(Required=false)]
            public string ConsumerId { get; set; }

            /// <summary>
            /// <para>The tokens per minute (TPM) limit for the API consumer using this model.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>300</para>
            /// </summary>
            [NameInMap("tpm")]
            [Validation(Required=false)]
            public long? Tpm { get; set; }

        }

        /// <summary>
        /// <para>The revision returned from the last query. Set this parameter to 0 for the first configuration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("expectedRevision")]
        [Validation(Required=false)]
        public long? ExpectedRevision { get; set; }

        /// <summary>
        /// <para>The total tokens per minute (TPM) limit for the model within the instance. If omitted, the global limit is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1800</para>
        /// </summary>
        [NameInMap("globalTpm")]
        [Validation(Required=false)]
        public long? GlobalTpm { get; set; }

    }

}
