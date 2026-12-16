// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateModelRequestRateLimitRequest : TeaModel {
        /// <summary>
        /// <para>The list of per-member quotas for consumer groups. Members in the same group are counted independently. Omitting this parameter or passing an empty array clears all RPM group rules for the model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;consumerGroupId&quot;:&quot;csg-example01&quot;,&quot;rpm&quot;:300}]</para>
        /// </summary>
        [NameInMap("consumerGroups")]
        [Validation(Required=false)]
        public List<UpdateModelRequestRateLimitRequestConsumerGroups> ConsumerGroups { get; set; }
        public class UpdateModelRequestRateLimitRequestConsumerGroups : TeaModel {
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
        /// <para>The complete list of consumer quotas. Pass an empty array to clear the consumer quotas for the model.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;consumerId&quot;:&quot;cs-example01&quot;,&quot;rpm&quot;:300}]</para>
        /// </summary>
        [NameInMap("consumers")]
        [Validation(Required=false)]
        public List<UpdateModelRequestRateLimitRequestConsumers> Consumers { get; set; }
        public class UpdateModelRequestRateLimitRequestConsumers : TeaModel {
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
        /// <para>The revision returned by the last query. Set this parameter to 0 for the initial configuration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("expectedRevision")]
        [Validation(Required=false)]
        public long? ExpectedRevision { get; set; }

        /// <summary>
        /// <para>The global requests per minute (RPM) limit for the model within the instance. Omitting this parameter disables the global quota.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1800</para>
        /// </summary>
        [NameInMap("globalRpm")]
        [Validation(Required=false)]
        public long? GlobalRpm { get; set; }

    }

}
