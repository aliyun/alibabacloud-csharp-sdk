// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsConsumerAccumulateResponseBody : TeaModel {
        /// <summary>
        /// <para>The message consumption backlog of the specified consumer.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public OnsConsumerAccumulateResponseBodyData Data { get; set; }
        public class OnsConsumerAccumulateResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The total transactions per second (TPS) of messages received by the consumer instance group under the group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("ConsumeTps")]
            [Validation(Required=false)]
            public float? ConsumeTps { get; set; }

            /// <summary>
            /// <para>The maximum delay time for message consumption under the group ID. The value is the maximum delay time among all topics to which the group ID subscribes.</para>
            /// <para>Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000</para>
            /// </summary>
            [NameInMap("DelayTime")]
            [Validation(Required=false)]
            public long? DelayTime { get; set; }

            [NameInMap("DetailInTopicList")]
            [Validation(Required=false)]
            public OnsConsumerAccumulateResponseBodyDataDetailInTopicList DetailInTopicList { get; set; }
            public class OnsConsumerAccumulateResponseBodyDataDetailInTopicList : TeaModel {
                [NameInMap("DetailInTopicDo")]
                [Validation(Required=false)]
                public List<OnsConsumerAccumulateResponseBodyDataDetailInTopicListDetailInTopicDo> DetailInTopicDo { get; set; }
                public class OnsConsumerAccumulateResponseBodyDataDetailInTopicListDetailInTopicDo : TeaModel {
                    [NameInMap("DelayTime")]
                    [Validation(Required=false)]
                    public long? DelayTime { get; set; }

                    [NameInMap("LastTimestamp")]
                    [Validation(Required=false)]
                    public long? LastTimestamp { get; set; }

                    [NameInMap("Topic")]
                    [Validation(Required=false)]
                    public string Topic { get; set; }

                    [NameInMap("TotalDiff")]
                    [Validation(Required=false)]
                    public long? TotalDiff { get; set; }

                }

            }

            /// <summary>
            /// <para>The production time of the most recently consumed message in the consumer instance group under the group ID.</para>
            /// <para>Unit: UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1566231000000</para>
            /// </summary>
            [NameInMap("LastTimestamp")]
            [Validation(Required=false)]
            public long? LastTimestamp { get; set; }

            /// <summary>
            /// <para>Indicates whether a consumer instance is online under the group ID. If at least one consumer instance is online, the group ID is considered online. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>true</b>: The group ID is online.</para>
            /// </description></item>
            /// <item><description><para><b>false</b>: The group ID is offline.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Online")]
            [Validation(Required=false)]
            public bool? Online { get; set; }

            /// <summary>
            /// <para>The total number of backlogged messages for all topics to which the group ID subscribes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalDiff")]
            [Validation(Required=false)]
            public long? TotalDiff { get; set; }

        }

        /// <summary>
        /// <para>The common parameter. Each request has a unique ID that can be used for troubleshooting and locating issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CE817BFF-B389-43CD-9419-95011AC9****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
