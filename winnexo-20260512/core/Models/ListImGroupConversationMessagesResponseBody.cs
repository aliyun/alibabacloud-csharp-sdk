// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class ListImGroupConversationMessagesResponseBody : TeaModel {
        /// <summary>
        /// <para>The business error code returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ERR.Robject.Chat.ConversationNotFound</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The ID of the Winnexo conversation queried in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("conversationId")]
        [Validation(Required=false)]
        public string ConversationId { get; set; }

        /// <summary>
        /// <para>Returned during pagination. A value of true indicates that an older page exists. You can continue to paginate even if the message array on the current page is empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("hasMore")]
        [Validation(Required=false)]
        public bool? HasMore { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Conversation not found</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The visible message history. If no pagination parameters are passed, the complete visible history is returned. If pagination is used, the current page is returned, with entries sorted in chronological order. Even if the visible messages on the current page are empty, older data may still exist. Refer to the hasMore field to determine whether more data exists.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("messages")]
        [Validation(Required=false)]
        public List<ListImGroupConversationMessagesResponseBodyMessages> Messages { get; set; }
        public class ListImGroupConversationMessagesResponseBodyMessages : TeaModel {
            /// <summary>
            /// <para>The original in-site message body. For assistant messages, this may be a JSON string containing the data querying procedure, tool invocation, and final answer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sales query completed</para>
            /// </summary>
            [NameInMap("content")]
            [Validation(Required=false)]
            public string Content { get; set; }

            /// <summary>
            /// <para>Specifies whether the model conversation context was cleared after this message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("contextCleared")]
            [Validation(Required=false)]
            public bool? ContextCleared { get; set; }

            /// <summary>
            /// <para>The segment marker for intelligent troubleshooting conversations. A value of carried_context indicates the historical context carried over from the original conversation, and diagnosis indicates the messages generated during this troubleshooting session.</para>
            /// 
            /// <b>Example:</b>
            /// <para>diagnosis</para>
            /// </summary>
            [NameInMap("diagnosisSegment")]
            [Validation(Required=false)]
            public string DiagnosisSegment { get; set; }

            /// <summary>
            /// <para>The direct source of the inherited history for the current conversation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;type&quot;:&quot;conversation&quot;,&quot;id&quot;:&quot;00000000-0000-4000-8000-000000000002&quot;,&quot;title&quot;:&quot;Daily Sales Analysis&quot;,&quot;available&quot;:true}</para>
            /// </summary>
            [NameInMap("forkSource")]
            [Validation(Required=false)]
            public ListImGroupConversationMessagesResponseBodyMessagesForkSource ForkSource { get; set; }
            public class ListImGroupConversationMessagesResponseBodyMessagesForkSource : TeaModel {
                /// <summary>
                /// <para>Specifies whether the source object still exists and is accessible to the current caller.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("available")]
                [Validation(Required=false)]
                public bool? Available { get; set; }

                /// <summary>
                /// <para>The ID of the inheritance source object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>00000000-0000-4000-8000-000000000002</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The title of the inheritance source object. Empty if not recorded.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily Sales Analysis</para>
                /// </summary>
                [NameInMap("title")]
                [Validation(Required=false)]
                public string Title { get; set; }

                /// <summary>
                /// <para>The type of the inheritance source, which can be a conversation, task execution, or skill output.</para>
                /// 
                /// <b>Example:</b>
                /// <para>conversation</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether the message is a historical message copied when continuing a shared conversation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("fromShare")]
            [Validation(Required=false)]
            public bool? FromShare { get; set; }

            /// <summary>
            /// <para>The message ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>msg_sales_reply_01</para>
            /// </summary>
            [NameInMap("id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>Specifies whether this message is the last message in the inherited history.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("isForkBoundary")]
            [Validation(Required=false)]
            public bool? IsForkBoundary { get; set; }

            /// <summary>
            /// <para>The extended information of the message. The segments and context_items fields of user messages can carry references and annotations for history display.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;segments&quot;:[],&quot;context_items&quot;:[]}</para>
            /// </summary>
            [NameInMap("metadata")]
            [Validation(Required=false)]
            public Dictionary<string, object> Metadata { get; set; }

            /// <summary>
            /// <para>The message object type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>chat.completion</para>
            /// </summary>
            [NameInMap("object")]
            [Validation(Required=false)]
            public string Object { get; set; }

            /// <summary>
            /// <para>The role of the message in the conversation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>assistant</para>
            /// </summary>
            [NameInMap("role")]
            [Validation(Required=false)]
            public string Role { get; set; }

            /// <summary>
            /// <para>The usage summary for the corresponding assistant turn.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;status&quot;:&quot;ready&quot;,&quot;totalCreditCost&quot;:&quot;1.20&quot;,&quot;usedModels&quot;:[&quot;standard&quot;]}</para>
            /// </summary>
            [NameInMap("roundUsage")]
            [Validation(Required=false)]
            public ListImGroupConversationMessagesResponseBodyMessagesRoundUsage RoundUsage { get; set; }
            public class ListImGroupConversationMessagesResponseBodyMessagesRoundUsage : TeaModel {
                /// <summary>
                /// <para>The usage statistics status. A value of pending indicates that statistics are being calculated, ready indicates that statistics are ready, and unavailable indicates that statistics are unavailable.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ready</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The number of credits consumed in this turn, returned as a decimal string.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.20</para>
                /// </summary>
                [NameInMap("totalCreditCost")]
                [Validation(Required=false)]
                public string TotalCreditCost { get; set; }

                /// <summary>
                /// <para>The list of model identifiers used in this turn.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;standard&quot;]</para>
                /// </summary>
                [NameInMap("usedModels")]
                [Validation(Required=false)]
                public List<string> UsedModels { get; set; }

            }

            /// <summary>
            /// <para>The avatar URL of the message sender. Empty if no avatar is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/avatars/sales-assistant.png">https://example.com/avatars/sales-assistant.png</a></para>
            /// </summary>
            [NameInMap("senderAvatar")]
            [Validation(Required=false)]
            public string SenderAvatar { get; set; }

            /// <summary>
            /// <para>The identifier of the message sender.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales-assistant</para>
            /// </summary>
            [NameInMap("senderId")]
            [Validation(Required=false)]
            public string SenderId { get; set; }

            /// <summary>
            /// <para>The display name of the message sender.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sales Assistant</para>
            /// </summary>
            [NameInMap("senderName")]
            [Validation(Required=false)]
            public string SenderName { get; set; }

            /// <summary>
            /// <para>The sender type. A value of user indicates a user, assistant indicates an assistant, system indicates the system, and unknown indicates an unknown sender.</para>
            /// 
            /// <b>Example:</b>
            /// <para>assistant</para>
            /// </summary>
            [NameInMap("senderType")]
            [Validation(Required=false)]
            public string SenderType { get; set; }

            /// <summary>
            /// <para>The display name of the user who shared the conversation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sales Analyst</para>
            /// </summary>
            [NameInMap("shareUserName")]
            [Validation(Required=false)]
            public string ShareUserName { get; set; }

            /// <summary>
            /// <para>The processing status of the message. A value of completed indicates that the message has been processed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>completed</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The trace ID of the message processing pipeline. Empty if not recorded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exampleTraceId</para>
            /// </summary>
            [NameInMap("traceId")]
            [Validation(Required=false)]
            public string TraceId { get; set; }

            /// <summary>
            /// <para>The update time of the message. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795670400</para>
            /// </summary>
            [NameInMap("updateAt")]
            [Validation(Required=false)]
            public long? UpdateAt { get; set; }

            /// <summary>
            /// <para>The feedback type of the current user on the message. A value of LIKE indicates a thumbs-up, DISLIKE indicates a thumbs-down, and CANCEL indicates canceled feedback.</para>
            /// 
            /// <b>Example:</b>
            /// <para>LIKE</para>
            /// </summary>
            [NameInMap("userFeedback")]
            [Validation(Required=false)]
            public string UserFeedback { get; set; }

        }

        /// <summary>
        /// <para>Returned during pagination. Pass this value as the cursor in the next query to read the older page of the same conversation. This field is empty on the last page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJ2IjoxLCJzZXEiOjEwMH0</para>
        /// </summary>
        [NameInMap("nextCursor")]
        [Validation(Required=false)]
        public string NextCursor { get; set; }

        /// <summary>
        /// <para>The ID of the API request. Used to troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>59D96E2A-9E21-4DF2-839D-20E57B1B4F77</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
