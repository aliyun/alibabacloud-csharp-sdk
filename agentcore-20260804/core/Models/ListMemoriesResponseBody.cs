// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListMemoriesResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The records on the current page.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListMemoriesResponseBodyItems> Items { get; set; }
        public class ListMemoriesResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The main content of the memory.</para>
            /// </summary>
            [NameInMap("content")]
            [Validation(Required=false)]
            public ListMemoriesResponseBodyItemsContent Content { get; set; }
            public class ListMemoriesResponseBodyItemsContent : TeaModel {
                /// <summary>
                /// <para>The text content of the memory.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The user likes hiking</para>
                /// </summary>
                [NameInMap("text")]
                [Validation(Required=false)]
                public string Text { get; set; }

            }

            /// <summary>
            /// <para>The creation time in RFC 3339 format with time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-23T10:00:00Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The unique identifier of the memory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mem-2f5f9c5a8d0e4c3b</para>
            /// </summary>
            [NameInMap("memoryId")]
            [Validation(Required=false)]
            public string MemoryId { get; set; }

            /// <summary>
            /// <para>The string key-value tags set by the caller. A maximum of 16 tags are supported. A key can contain up to 64 Unicode characters, and a value can contain up to 1,024 Unicode characters. Empty strings are allowed. Nested objects or arrays are not supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;topic&quot;:&quot;hiking&quot;}</para>
            /// </summary>
            [NameInMap("metadata")]
            [Validation(Required=false)]
            public Dictionary<string, string> Metadata { get; set; }

            /// <summary>
            /// <para>The business scope associated with the content. Each dimension is defined by the caller.</para>
            /// </summary>
            [NameInMap("scope")]
            [Validation(Required=false)]
            public ListMemoriesResponseBodyItemsScope Scope { get; set; }
            public class ListMemoriesResponseBodyItemsScope : TeaModel {
                /// <summary>
                /// <para>The agent ID defined by the caller. It cannot be empty when provided and can contain up to 128 UTF-8 bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>agent-001</para>
                /// </summary>
                [NameInMap("agentId")]
                [Validation(Required=false)]
                public string AgentId { get; set; }

                /// <summary>
                /// <para>The session ID defined by the caller. It cannot be empty when provided and can contain up to 128 UTF-8 bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>session-001</para>
                /// </summary>
                [NameInMap("sessionId")]
                [Validation(Required=false)]
                public string SessionId { get; set; }

                /// <summary>
                /// <para>The business team ID defined by the caller. It cannot be empty when provided and can contain up to 128 UTF-8 bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>team-001</para>
                /// </summary>
                [NameInMap("teamId")]
                [Validation(Required=false)]
                public string TeamId { get; set; }

                /// <summary>
                /// <para>The business user ID defined by the caller. It cannot be empty when provided and can contain up to 128 UTF-8 bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user-001</para>
                /// </summary>
                [NameInMap("userId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

            }

            /// <summary>
            /// <para>The source of the memory. Valid values: session_extraction (extracted from session events), content_extraction (extracted from text or messages), and direct (written directly).</para>
            /// 
            /// <b>Example:</b>
            /// <para>session_extraction</para>
            /// </summary>
            [NameInMap("source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The content type of the memory. Valid values: semantic (semantics), skill (skill), user_profile (user preference), and session_summary (session summary).</para>
            /// 
            /// <b>Example:</b>
            /// <para>semantic</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The last update time in RFC 3339 format with time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-23T10:05:00Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

            /// <summary>
            /// <para>Specifies whether the memory is valid. A value of false indicates that the memory is revoked and is excluded from valid memory retrieval.</para>
            /// </summary>
            [NameInMap("valid")]
            [Validation(Required=false)]
            public bool? Valid { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of records to return per page. Default value: 50. Valid values: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The description of the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. If this token is not returned, no more results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjEwfQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. Provide this value when troubleshooting issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A00000-0000-0000-0000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of records that meet the filter conditions. This field may be empty if statistics are not provided.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
