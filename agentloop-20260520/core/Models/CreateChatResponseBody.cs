// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class CreateChatResponseBody : TeaModel {
        /// <summary>
        /// <para>The messages contained in the current event. It may contain only partial text, so you must continue to read subsequent events.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;role&quot;:&quot;assistant&quot;,&quot;version&quot;:&quot;v0.1.0&quot;,&quot;contents&quot;:[{&quot;type&quot;:&quot;text&quot;,&quot;value&quot;:&quot;There is one dataset in the current workspace.&quot;}]}]</para>
        /// </summary>
        [NameInMap("messages")]
        [Validation(Required=false)]
        public List<CreateChatResponseBodyMessages> Messages { get; set; }
        public class CreateChatResponseBodyMessages : TeaModel {
            /// <summary>
            /// <para>The list of agents involved in the processing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("agents")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Agents { get; set; }

            /// <summary>
            /// <para>The list of generated artifacts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("artifacts")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Artifacts { get; set; }

            /// <summary>
            /// <para>The ID of the current call.</para>
            /// 
            /// <b>Example:</b>
            /// <para>call-abc123</para>
            /// </summary>
            [NameInMap("callId")]
            [Validation(Required=false)]
            public string CallId { get; set; }

            /// <summary>
            /// <para>The list of message contents. Read the value field in the fragment where type is text to obtain the text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;type&quot;:&quot;text&quot;,&quot;value&quot;:&quot;There is one dataset in the current workspace.&quot;}]</para>
            /// </summary>
            [NameInMap("contents")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Contents { get; set; }

            /// <summary>
            /// <para>The supplementary description of the message, which may not be returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Query completed</para>
            /// </summary>
            [NameInMap("detail")]
            [Validation(Required=false)]
            public string Detail { get; set; }

            /// <summary>
            /// <para>The list of events carried in the message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;type&quot;:&quot;task_finished&quot;,&quot;payload&quot;:{&quot;success&quot;:true}}]</para>
            /// </summary>
            [NameInMap("events")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Events { get; set; }

            /// <summary>
            /// <para>The ID of the parent call.</para>
            /// 
            /// <b>Example:</b>
            /// <para>call-parent-01</para>
            /// </summary>
            [NameInMap("parentCallId")]
            [Validation(Required=false)]
            public string ParentCallId { get; set; }

            /// <summary>
            /// <para>The role of the message sender.</para>
            /// 
            /// <b>Example:</b>
            /// <para>assistant</para>
            /// </summary>
            [NameInMap("role")]
            [Validation(Required=false)]
            public string Role { get; set; }

            /// <summary>
            /// <para>The legacy message sequence number, which may not be returned. Process messages in the order they arrive.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("seq")]
            [Validation(Required=false)]
            public int? Seq { get; set; }

            /// <summary>
            /// <para>The message timestamp, represented as a string in nanoseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1796112000000000000</para>
            /// </summary>
            [NameInMap("timestamp")]
            [Validation(Required=false)]
            public string Timestamp { get; set; }

            /// <summary>
            /// <para>The list of tools involved in the current message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("tools")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Tools { get; set; }

            /// <summary>
            /// <para>The message type, which may not be returned. Determine the content type based on the type field in contents.</para>
            /// 
            /// <b>Example:</b>
            /// <para>message</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The protocol version of the message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v0.1.0</para>
            /// </summary>
            [NameInMap("version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        /// <summary>
        /// <para>The ID of the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7B6B5D4C-3F28-4AE2-9BCF-98B4A7A3C211</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The trace ID of the conversation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d743f48b9a9e4e339a3782d02194b4ac</para>
        /// </summary>
        [NameInMap("traceId")]
        [Validation(Required=false)]
        public string TraceId { get; set; }

    }

}
