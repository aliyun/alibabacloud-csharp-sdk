// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetThreadDataResponseBody : TeaModel {
        /// <summary>
        /// <para>The thread data returned in the current response. The data is paginated and sorted in chronological order of the conversation turns.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<GetThreadDataResponseBodyData> Data { get; set; }
        public class GetThreadDataResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of messages generated in the current turn, including user inputs, agent replies, tool invocations, and status events.</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<GetThreadDataResponseBodyDataMessages> Messages { get; set; }
            public class GetThreadDataResponseBodyDataMessages : TeaModel {
                /// <summary>
                /// <para>The list of sub-agent calls initiated in the current message. This field may appear only when role is assistant.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[
                ///     {
                ///       &quot;name&quot;: &quot;search_data&quot;,
                ///       &quot;arguments&quot;: { &quot;query&quot;: &quot;The URL with the highest number of requests in the last hour&quot; },
                ///       &quot;status&quot;: &quot;success&quot;
                ///     }
                ///   ]</para>
                /// </summary>
                [NameInMap("agents")]
                [Validation(Required=false)]
                public List<Dictionary<string, object>> Agents { get; set; }

                /// <summary>
                /// <para>The list of artifacts (files) produced by the current message. This field may appear only when role is assistant.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{
                ///     &quot;name&quot;: &quot;report.md&quot;,
                ///     &quot;path&quot;: &quot;/artifacts/thread-tiirv9-irwdoal8t4rm/report.md&quot;
                /// }]</para>
                /// </summary>
                [NameInMap("artifacts")]
                [Validation(Required=false)]
                public List<Dictionary<string, object>> Artifacts { get; set; }

                /// <summary>
                /// <para>The call ID of the current execution. Messages that use this value as parentCallId are its child messages. This field can be used to reconstruct the execution hierarchy of the agent.</para>
                /// 
                /// <b>Example:</b>
                /// <para>call_0fdabe9ba7c645a7a6cbf34f</para>
                /// </summary>
                [NameInMap("callId")]
                [Validation(Required=false)]
                public string CallId { get; set; }

                /// <summary>
                /// <para>The list of contents in the current message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{
                ///     &quot;type&quot;: &quot;text&quot;,
                ///     &quot;value&quot;: &quot;The URL with the highest number of requests in the last 1 hour is /api/v1/users, with a total of 12,580 requests.&quot;,
                ///     &quot;append&quot;: true,
                ///     &quot;lastChunk&quot;: true
                ///   }]</para>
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
                /// <para>The list of events carried in the current message, which indicates changes in the session status. Common type values: thinking (the agent is thinking), interactive (additional input or confirmation is required from you), task_finished (the current node is completed, and the payload contains success status and statistics information), stream_done (the current streaming output is completed), error (an execute error occurred), and thread_title_updated (the session title is updated).</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{
                ///     &quot;type&quot;: &quot;thinking&quot;,
                ///     &quot;payload&quot;: {
                ///         &quot;message&quot;: &quot;Analyzing the user&quot;s query intent...&quot;
                ///     }
                /// }]</para>
                /// </summary>
                [NameInMap("events")]
                [Validation(Required=false)]
                public List<Dictionary<string, object>> Events { get; set; }

                /// <summary>
                /// <para>The ID of the parent call, which is used to reconstruct the execution hierarchy. An empty string indicates the root node of the current thread.</para>
                /// 
                /// <b>Example:</b>
                /// <para>thread-tiirv9-irwdoal8t4rm</para>
                /// </summary>
                [NameInMap("parentCallId")]
                [Validation(Required=false)]
                public string ParentCallId { get; set; }

                /// <summary>
                /// <para>The sender of the message. Valid values: assistant (a reply or action from the agent), tool (the result of a tool execution), user (user input), and system (a system message).</para>
                /// 
                /// <b>Example:</b>
                /// <para>assistant</para>
                /// </summary>
                [NameInMap("role")]
                [Validation(Required=false)]
                public string Role { get; set; }

                /// <summary>
                /// <para>The sequence number of the message. This number increments within the same thread and can be used to sort messages at the same level. We recommend that you also refer to timestamp and do not rely solely on this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("seq")]
                [Validation(Required=false)]
                public long? Seq { get; set; }

                /// <summary>
                /// <para>The time when the message was generated. The value is a UNIX timestamp in string format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1765289000</para>
                /// </summary>
                [NameInMap("timestamp")]
                [Validation(Required=false)]
                public string Timestamp { get; set; }

                /// <summary>
                /// <para>The list of tool invocations initiated by the agent in the current message. This field may appear only when role is assistant.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{
                ///     &quot;name&quot;: &quot;get_current_time&quot;,
                ///     &quot;arguments&quot;: {},
                ///     &quot;status&quot;: &quot;success&quot;,
                ///     &quot;state&quot;: &quot;success&quot;,
                ///     &quot;contents&quot;: [{
                ///         &quot;type&quot;: &quot;text&quot;,
                ///         &quot;value&quot;: &quot;2026-11-13 17:38:01 (Asia/Shanghai)&quot;
                ///     }]
                /// }]</para>
                /// </summary>
                [NameInMap("tools")]
                [Validation(Required=false)]
                public List<Dictionary<string, object>> Tools { get; set; }

                /// <summary>
                /// <para>The message type. Regular reply messages may not have this field. This field appears when the entire message is used to express a status. For example, done indicates that the thread is ended, and error indicates an error message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>done</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The version number of the message structure. Current value: v0.1.0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>v0.1.0</para>
                /// </summary>
                [NameInMap("version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

            /// <summary>
            /// <para>The request ID that generated the current conversation turn. This ID can be used to associate the turn with the CreateChat call that initiated it.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5B0A6B60BB6EE39764D458B5</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>The Tracing Analysis ID of the current conversation turn. This ID is used to locate the invoke during troubleshooting.</para>
            /// 
            /// <b>Example:</b>
            /// <para>88b50db22437400fa9c16c5399722310</para>
            /// </summary>
            [NameInMap("traceId")]
            [Validation(Required=false)]
            public string TraceId { get; set; }

        }

        /// <summary>
        /// <para>The actual number of items per page that takes effect for the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The cursor for the next page. If this field is not returned, it indicates that the last page is reached. Pass this value as nextToken in the request to retrieve the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e81493d42a7d212810e0ac****</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the current request. This ID is used to locate the call during troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5B0A6B60BB6EE39764D458B5</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The session ID of the current query. The value is the same as the threadId passed in the request path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>thread-tiirv9-irwdoal8t4rm</para>
        /// </summary>
        [NameInMap("threadId")]
        [Validation(Required=false)]
        public string ThreadId { get; set; }

    }

}
