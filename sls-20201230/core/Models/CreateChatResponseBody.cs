// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateChatResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of messages pushed in the current event. Typically, it contains only one newly added message.</para>
        /// </summary>
        [NameInMap("messages")]
        [Validation(Required=false)]
        public List<CreateChatResponseBodyMessages> Messages { get; set; }
        public class CreateChatResponseBodyMessages : TeaModel {
            /// <summary>
            /// <para>The list of sub-agent calls initiated in the current message. This field may appear only when the role is assistant.</para>
            /// </summary>
            [NameInMap("agents")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Agents { get; set; }

            /// <summary>
            /// <para>The list of artifacts (files) produced by the current message. This field may appear only when the role is assistant.</para>
            /// </summary>
            [NameInMap("artifacts")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Artifacts { get; set; }

            /// <summary>
            /// <para>The call ID of the current execution. A message with this value as the parentCallId is its subordinate message, which can be used to restore the execution hierarchy of the agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>call_0fdabe9ba7c645a7a6cbf34f</para>
            /// </summary>
            [NameInMap("callId")]
            [Validation(Required=false)]
            public string CallId { get; set; }

            /// <summary>
            /// <para>The list of contents of the current message.</para>
            /// </summary>
            [NameInMap("contents")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Contents { get; set; }

            /// <summary>
            /// <para>The supplementary description of the current message, such as the description of the action currently being executed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Analyzing query conditions</para>
            /// </summary>
            [NameInMap("detail")]
            [Validation(Required=false)]
            public string Detail { get; set; }

            /// <summary>
            /// <para>The list of events carried in the current message, which are used to express changes in the session state. Common types include: thinking (thinking in progress), interactive (requires you to supplement input or confirm), task_finished (the current node is completed, and the payload contains success and statistics information), stream_done (the current streaming output is completed), error (an execute fault occurs), and thread_title_updated (the session title is updated).</para>
            /// </summary>
            [NameInMap("events")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Events { get; set; }

            /// <summary>
            /// <para>The ID of the parent call, which is used to restore the execution hierarchy. An empty string indicates the root node of the current session.</para>
            /// 
            /// <b>Example:</b>
            /// <para>thread-t709p8-s24hgl7ug8jw</para>
            /// </summary>
            [NameInMap("parentCallId")]
            [Validation(Required=false)]
            public string ParentCallId { get; set; }

            /// <summary>
            /// <para>The producer of the message. Valid values: assistant (the reply or action of the agent), tool (the tool execution result), user (the user input), and system (the system message).</para>
            /// 
            /// <b>Example:</b>
            /// <para>assistant</para>
            /// </summary>
            [NameInMap("role")]
            [Validation(Required=false)]
            public string Role { get; set; }

            /// <summary>
            /// <para>The message sequence number, which increments within the same session and can be used to sort messages at the same level. We recommend that you also refer to the timestamp instead of strictly relying on this value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("seq")]
            [Validation(Required=false)]
            public long? Seq { get; set; }

            /// <summary>
            /// <para>The message generation time, which is a UNIX timestamp in string format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1765289000</para>
            /// </summary>
            [NameInMap("timestamp")]
            [Validation(Required=false)]
            public string Timestamp { get; set; }

            /// <summary>
            /// <para>The list of tool calling invokes initiated by the agent in the current message. This field may appear only when the role is assistant.</para>
            /// </summary>
            [NameInMap("tools")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Tools { get; set; }

            /// <summary>
            /// <para>The message type. This field may be absent for regular reply messages. It appears when the entire message is used to express a state, such as done indicating the end of the session and error indicating an error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>done</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The message structure version number. The current version is v0.1.0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v0.1.0</para>
            /// </summary>
            [NameInMap("version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        /// <summary>
        /// <para>The Tracing Analysis ID of the current session, which is used to locate the current invoke during troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>88b50db22437400fa9c16c5399722310</para>
        /// </summary>
        [NameInMap("traceId")]
        [Validation(Required=false)]
        public string TraceId { get; set; }

    }

}
