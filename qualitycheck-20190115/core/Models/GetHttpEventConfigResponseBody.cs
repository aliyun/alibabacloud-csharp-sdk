// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Qualitycheck20190115.Models
{
    public class GetHttpEventConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code. A value of 200 indicates success, and other values indicate failure. You can use this code to determine the cause of the failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The HTTP callback event configuration.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetHttpEventConfigResponseBodyData Data { get; set; }
        public class GetHttpEventConfigResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The callback URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://123213.com">http://123213.com</a></para>
            /// </summary>
            [NameInMap("CallbackUrl")]
            [Validation(Required=false)]
            public string CallbackUrl { get; set; }

            /// <summary>
            /// <para>The collection of event subscription switches. Each field in the collection is a Boolean value. A value of true indicates that the corresponding event is subscribed to, and a value of false indicates that the event is not subscribed to.</para>
            /// 
            /// <b>Example:</b>
            /// <para>&quot;eventConfig&quot;: { &quot;taskCompleteEvent&quot;:true}</para>
            /// </summary>
            [NameInMap("EventConfig")]
            [Validation(Required=false)]
            public GetHttpEventConfigResponseBodyDataEventConfig EventConfig { get; set; }
            public class GetHttpEventConfigResponseBodyDataEventConfig : TeaModel {
                /// <summary>
                /// <para>The appeal event.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("ComplaintHandledEvent")]
                [Validation(Required=false)]
                public bool? ComplaintHandledEvent { get; set; }

                /// <summary>
                /// <para>The file review event.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("FileReviewedEvent")]
                [Validation(Required=false)]
                public bool? FileReviewedEvent { get; set; }

                /// <summary>
                /// <para>The real-time quality inspection completion event.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("SyncTaskCompleteEvent")]
                [Validation(Required=false)]
                public bool? SyncTaskCompleteEvent { get; set; }

                /// <summary>
                /// <para>The offline quality inspection completion event.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("TaskCompleteEvent")]
                [Validation(Required=false)]
                public bool? TaskCompleteEvent { get; set; }

            }

            /// <summary>
            /// <para>The callback request method.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GET</para>
            /// </summary>
            [NameInMap("HttpMethod")]
            [Validation(Required=false)]
            public string HttpMethod { get; set; }

            /// <summary>
            /// <para>Specifies whether HTTP callback push is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SwitchFlag")]
            [Validation(Required=false)]
            public bool? SwitchFlag { get; set; }

        }

        /// <summary>
        /// <para>The error details returned when the request fails, or &quot;successful&quot; when the request succeeds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>9987D326-83D9-4A42-B9A5-0B27F9B40539</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. A value of true indicates success, and a value of false or null indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
