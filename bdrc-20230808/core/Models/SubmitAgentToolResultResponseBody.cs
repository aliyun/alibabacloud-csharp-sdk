// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class SubmitAgentToolResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public SubmitAgentToolResultResponseBodyData Data { get; set; }
        public class SubmitAgentToolResultResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of message content blocks.</para>
            /// </summary>
            [NameInMap("Content")]
            [Validation(Required=false)]
            public List<SubmitAgentToolResultResponseBodyDataContent> Content { get; set; }
            public class SubmitAgentToolResultResponseBodyDataContent : TeaModel {
                /// <summary>
                /// <para>The text content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Select Option 1: Use the basic edition of Cloud Backup for ECS file backup</para>
                /// </summary>
                [NameInMap("Text")]
                [Validation(Required=false)]
                public string Text { get; set; }

                /// <summary>
                /// <para>The content block type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>text</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The event ID of the associated custom tool calling invoke.</para>
            /// 
            /// <b>Example:</b>
            /// <para>evt_00***2gh8</para>
            /// </summary>
            [NameInMap("CustomToolUseId")]
            [Validation(Required=false)]
            public string CustomToolUseId { get; set; }

            /// <summary>
            /// <para>The event ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>evt_00***2gh8</para>
            /// </summary>
            [NameInMap("EventId")]
            [Validation(Required=false)]
            public string EventId { get; set; }

            /// <summary>
            /// <para>Indicates whether an execution error occurred.</para>
            /// </summary>
            [NameInMap("IsError")]
            [Validation(Required=false)]
            public bool? IsError { get; set; }

            /// <summary>
            /// <para>The event ID of the associated model_request_start event.</para>
            /// 
            /// <b>Example:</b>
            /// <para>evt_01***d914</para>
            /// </summary>
            [NameInMap("ModelRequestStartId")]
            [Validation(Required=false)]
            public string ModelRequestStartId { get; set; }

            /// <summary>
            /// <para>The time when the event processing was completed, in epoch seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1764835200</para>
            /// </summary>
            [NameInMap("ProcessedTime")]
            [Validation(Required=false)]
            public long? ProcessedTime { get; set; }

            /// <summary>
            /// <para>The session ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sess_00***i62s</para>
            /// </summary>
            [NameInMap("SessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>The event type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user.custom_tool_result</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The unique ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>700683DE-***-7DF9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
