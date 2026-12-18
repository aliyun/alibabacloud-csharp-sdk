// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class GetConsumerResponseBody : TeaModel {
        /// <summary>
        /// <para>The response code. Ok is returned if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data, which contains the details of the consumer.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetConsumerResponseBodyData Data { get; set; }
        public class GetConsumerResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The AK/SK identity authentication configurations.</para>
            /// </summary>
            [NameInMap("akSkIdentityConfigs")]
            [Validation(Required=false)]
            public List<AkSkIdentityConfig> AkSkIdentityConfigs { get; set; }

            /// <summary>
            /// <para>The API key identity authentication configuration.</para>
            /// </summary>
            [NameInMap("apiKeyIdentityConfig")]
            [Validation(Required=false)]
            public ApiKeyIdentityConfig ApiKeyIdentityConfig { get; set; }

            /// <summary>
            /// <para>The list of consumer groups to which the consumer belongs.</para>
            /// </summary>
            [NameInMap("consumerGroups")]
            [Validation(Required=false)]
            public List<GetConsumerResponseBodyDataConsumerGroups> ConsumerGroups { get; set; }
            public class GetConsumerResponseBodyDataConsumerGroups : TeaModel {
                /// <summary>
                /// <para>The ID of the consumer group to which the consumer belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>csg-8c13d2b4f8a1</para>
                /// </summary>
                [NameInMap("consumerGroupId")]
                [Validation(Required=false)]
                public string ConsumerGroupId { get; set; }

                /// <summary>
                /// <para>The description of the consumer group to which the consumer belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Used for grouping production API callers</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The time when the consumer joined the consumer group, in UNIX milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1715769600000</para>
                /// </summary>
                [NameInMap("joinTimestamp")]
                [Validation(Required=false)]
                public long? JoinTimestamp { get; set; }

                /// <summary>
                /// <para>The name of the consumer group to which the consumer belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>api-consumer-group</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The unique ID of the consumer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cs-cvgbtk6m1hkji5sb8dr0</para>
            /// </summary>
            [NameInMap("consumerId")]
            [Validation(Required=false)]
            public string ConsumerId { get; set; }

            /// <summary>
            /// <para>The creation timestamp of the consumer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1719386834548</para>
            /// </summary>
            [NameInMap("createTimestamp")]
            [Validation(Required=false)]
            public long? CreateTimestamp { get; set; }

            /// <summary>
            /// <para>The publish status of the API in the current environment.</para>
            /// 
            /// <b>Example:</b>
            /// <para>&quot;&quot;</para>
            /// </summary>
            [NameInMap("deployStatus")]
            [Validation(Required=false)]
            public string DeployStatus { get; set; }

            /// <summary>
            /// <para>The description of the consumer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Dedicated test consumer</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Indicates whether the consumer is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>The expiration time of the consumer, in UTC UNIX seconds. A null value indicates permanent validity and does not change the enable/disable semantics of the enable parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1893456000</para>
            /// </summary>
            [NameInMap("expireAt")]
            [Validation(Required=false)]
            public long? ExpireAt { get; set; }

            /// <summary>
            /// <para>The validity status calculated based on the current time. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Permanent: Permanently valid.</description></item>
            /// <item><description>InEffect: More than seven days remaining.</description></item>
            /// <item><description>AboutToExpire: More than zero and no more than seven days remaining.</description></item>
            /// <item><description>Expired: The expiration time has been reached.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>InEffect</para>
            /// </summary>
            [NameInMap("expireStatus")]
            [Validation(Required=false)]
            public string ExpireStatus { get; set; }

            /// <summary>
            /// <para>The saved extension information of the consumer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>partner-a</para>
            /// </summary>
            [NameInMap("extInfo")]
            [Validation(Required=false)]
            public string ExtInfo { get; set; }

            /// <summary>
            /// <para>The JWT identity authentication configuration.</para>
            /// </summary>
            [NameInMap("jwtIdentityConfig")]
            [Validation(Required=false)]
            public JwtIdentityConfig JwtIdentityConfig { get; set; }

            /// <summary>
            /// <para>The name of the consumer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>consumer-1</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The last update timestamp of the consumer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1719386834548</para>
            /// </summary>
            [NameInMap("updateTimestamp")]
            [Validation(Required=false)]
            public long? UpdateTimestamp { get; set; }

        }

        /// <summary>
        /// <para>The response message, which describes the request processing result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID, which is generated by the system to trace the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>880C61B3-7B90-5570-A3F7-D6D92C0E2D36</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
