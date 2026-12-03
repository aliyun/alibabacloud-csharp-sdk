// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListConversationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The session list and pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListConversationsResponseBodyData Data { get; set; }
        public class ListConversationsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of sessions.</para>
            /// </summary>
            [NameInMap("conversations")]
            [Validation(Required=false)]
            public List<ListConversationsResponseBodyDataConversations> Conversations { get; set; }
            public class ListConversationsResponseBodyDataConversations : TeaModel {
                /// <summary>
                /// <para>The agent type to which the session belongs. Valid values: MaxAgent (MaxCompute intelligent assistant) and DataAgent (data analytics agent).</para>
                /// 
                /// <b>Example:</b>
                /// <para>DataAgent</para>
                /// </summary>
                [NameInMap("agentType")]
                [Validation(Required=false)]
                public string AgentType { get; set; }

                /// <summary>
                /// <para>The session ID. You can use this ID to query message history and artifacts, or to initiate a conversation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456789012****#cn-shanghai#1ee04bea-0488-46b6-b85b-827e3cd37e55</para>
                /// </summary>
                [NameInMap("conversationId")]
                [Validation(Required=false)]
                public string ConversationId { get; set; }

                /// <summary>
                /// <para>The time when the session was created. The time is displayed in UTC and follows the RFC 3339 format, such as 2026-08-27T08:53:38.000Z.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-27T08:53:38.000Z</para>
                /// </summary>
                [NameInMap("createdAt")]
                [Validation(Required=false)]
                public string CreatedAt { get; set; }

                /// <summary>
                /// <para>The preview text of the most recent message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The sales trend analysis for the last 30 days is complete</para>
                /// </summary>
                [NameInMap("lastMessagePreview")]
                [Validation(Required=false)]
                public string LastMessagePreview { get; set; }

                /// <summary>
                /// <para>The total number of messages in the session.</para>
                /// 
                /// <b>Example:</b>
                /// <para>6</para>
                /// </summary>
                [NameInMap("messageCount")]
                [Validation(Required=false)]
                public int? MessageCount { get; set; }

                /// <summary>
                /// <para>The session metadata.</para>
                /// </summary>
                [NameInMap("metadata")]
                [Validation(Required=false)]
                public ListConversationsResponseBodyDataConversationsMetadata Metadata { get; set; }
                public class ListConversationsResponseBodyDataConversationsMetadata : TeaModel {
                    /// <summary>
                    /// <para>The name of the MaxCompute project associated with the session.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>odps_project</para>
                    /// </summary>
                    [NameInMap("projectName")]
                    [Validation(Required=false)]
                    public string ProjectName { get; set; }

                }

                /// <summary>
                /// <para>The session status. Valid values: active (active) and archived (archived).</para>
                /// 
                /// <b>Example:</b>
                /// <para>active</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The session title.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sales trend analysis for the last 30 days</para>
                /// </summary>
                [NameInMap("title")]
                [Validation(Required=false)]
                public string Title { get; set; }

                /// <summary>
                /// <para>The time when the session was last updated. The time is displayed in UTC and follows the RFC 3339 format, such as 2026-08-27T08:53:38.000Z.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-27T08:53:38.000Z</para>
                /// </summary>
                [NameInMap("updatedAt")]
                [Validation(Required=false)]
                public string UpdatedAt { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of entries returned in the current request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("maxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>The pagination token for the next page. An empty string indicates that no more data is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJvZmZzZXQiOjIwfQ==</para>
            /// </summary>
            [NameInMap("nextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

        }

        /// <summary>
        /// <para>The error code. This field is not returned if the call is successful. If the call fails, a specific error code is returned to help identify the cause of the error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This field is not returned if the call is successful. If the call fails, a human-readable error description is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The business status code. This field is not returned if the call is successful. If the call fails, the corresponding HTTP error code is returned, such as 400, 403, 404, or 500.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID, which uniquely identifies the request. You can use this ID for troubleshooting and log correlation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A3F5B7C9-1D2E-4F6A-8B9C-0D1E2F3A4B5C</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
