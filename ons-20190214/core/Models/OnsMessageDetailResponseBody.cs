// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsMessageDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The query result.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public OnsMessageDetailResponseBodyData Data { get; set; }
        public class OnsMessageDetailResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The message body, which is a Base64-encoded string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aGVsbG8=</para>
            /// </summary>
            [NameInMap("Body")]
            [Validation(Required=false)]
            public string Body { get; set; }

            /// <summary>
            /// <para>The cyclic redundancy check (CRC) value of the message body.</para>
            /// 
            /// <b>Example:</b>
            /// <para>907060870</para>
            /// </summary>
            [NameInMap("BodyCRC")]
            [Validation(Required=false)]
            public int? BodyCRC { get; set; }

            /// <summary>
            /// <para>The content of the message body.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hello</para>
            /// </summary>
            [NameInMap("BodyStr")]
            [Validation(Required=false)]
            public string BodyStr { get; set; }

            /// <summary>
            /// <para>The client instance that generated the message.</para>
            /// 
            /// <b>Example:</b>
            /// <para><c>42.120.**.**</c>:64646</para>
            /// </summary>
            [NameInMap("BornHost")]
            [Validation(Required=false)]
            public string BornHost { get; set; }

            /// <summary>
            /// <para>The UNIX timestamp when the message was generated. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1570761026630</para>
            /// </summary>
            [NameInMap("BornTimestamp")]
            [Validation(Required=false)]
            public long? BornTimestamp { get; set; }

            /// <summary>
            /// <para>The ID of the ApsaraMQ for RocketMQ instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MQ_INST_184681981******_BXig0x6A</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The message ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1E0578FE110F18B4AAC235C05F2*****</para>
            /// </summary>
            [NameInMap("MsgId")]
            [Validation(Required=false)]
            public string MsgId { get; set; }

            /// <summary>
            /// <para>The list of message attributes.</para>
            /// </summary>
            [NameInMap("PropertyList")]
            [Validation(Required=false)]
            public List<OnsMessageDetailResponseBodyDataPropertyList> PropertyList { get; set; }
            public class OnsMessageDetailResponseBodyDataPropertyList : TeaModel {
                /// <summary>
                /// <para>The message attribute. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>TRACE_ON</b>: Indicates whether a message trace exists.</para>
                /// </description></item>
                /// <item><description><para><b>MSG_REGION</b>: The region ID of the instance that contains the message topic.</para>
                /// </description></item>
                /// <item><description><para><b>__MESSAGE_DECODED_TIME</b>: The time when the message was decoded.</para>
                /// </description></item>
                /// <item><description><para><b>__BORNHOST</b>: The IP address of the producer client.</para>
                /// </description></item>
                /// <item><description><para><b>UNIQ_KEY</b>: The unique identifier of the message. This is the message ID.</para>
                /// </description></item>
                /// </list>
                /// <para>For more information, see <a href="https://help.aliyun.com/document_detail/29533.html">Terms</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The value of the message attribute.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MSG_REGION</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The number of times the message consumption is retried.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ReconsumeTimes")]
            [Validation(Required=false)]
            public int? ReconsumeTimes { get; set; }

            /// <summary>
            /// <para>The server instance where the message is stored.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11.220.<em><b>.</b></em>:10911</para>
            /// </summary>
            [NameInMap("StoreHost")]
            [Validation(Required=false)]
            public string StoreHost { get; set; }

            /// <summary>
            /// <para>The size of the message. Unit: KB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("StoreSize")]
            [Validation(Required=false)]
            public int? StoreSize { get; set; }

            /// <summary>
            /// <para>The UNIX timestamp when the message was stored on the server-side. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1570761026708</para>
            /// </summary>
            [NameInMap("StoreTimestamp")]
            [Validation(Required=false)]
            public long? StoreTimestamp { get; set; }

            /// <summary>
            /// <para>The topic to which the message belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-mq_topic</para>
            /// </summary>
            [NameInMap("Topic")]
            [Validation(Required=false)]
            public string Topic { get; set; }

        }

        /// <summary>
        /// <para>A common parameter. The ID of the request. Each request has a unique ID. Use this ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EAE5BE23-37A1-4354-94D6-E44AE17E****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
