// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListLoopieThreadsResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of records to return per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. If this value is not empty, use it as the nextToken parameter in the next request. If this value is not returned or is empty, stop pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>token-example-002</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7B6B5D4C-3F28-4AE2-9BCF-98B4A7A3C211</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>A reserved field. Ignore this field. To read the ID of each session in the list, use the threadId field in the threads array.</para>
        /// 
        /// <b>Example:</b>
        /// <para>thread-abc123</para>
        /// </summary>
        [NameInMap("threadId")]
        [Validation(Required=false)]
        public string ThreadId { get; set; }

        /// <summary>
        /// <para>The list of sessions on the current page. The list may be empty after filtering. Even so, check the nextToken value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;threadId&quot;:&quot;thread-abc123&quot;,&quot;title&quot;:&quot;Query dataset&quot;,&quot;status&quot;:&quot;active&quot;,&quot;createTime&quot;:&quot;2026-12-01T08:00:00Z&quot;,&quot;updateTime&quot;:&quot;2026-12-01T08:05:00Z&quot;,&quot;version&quot;:1796112300000000000,&quot;variables&quot;:{&quot;project&quot;:&quot;demo-project&quot;,&quot;workspace&quot;:&quot;demo-workspace&quot;},&quot;attributes&quot;:{&quot;agentspace&quot;:&quot;demo-space&quot;,&quot;entry_type&quot;:&quot;global_assistant&quot;,&quot;business_region&quot;:&quot;cn-beijing&quot;}}]</para>
        /// </summary>
        [NameInMap("threads")]
        [Validation(Required=false)]
        public List<ListLoopieThreadsResponseBodyThreads> Threads { get; set; }
        public class ListLoopieThreadsResponseBodyThreads : TeaModel {
            /// <summary>
            /// <para>The session attributes. For global assistant sessions, the entry_type attribute is global_assistant. The agentspace and business_region attributes indicate the business workspace and region, respectively.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;agentspace&quot;:&quot;demo-space&quot;,&quot;entry_type&quot;:&quot;global_assistant&quot;,&quot;business_region&quot;:&quot;cn-beijing&quot;}</para>
            /// </summary>
            [NameInMap("attributes")]
            [Validation(Required=false)]
            public Dictionary<string, string> Attributes { get; set; }

            /// <summary>
            /// <para>The time when the session was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T08:00:00Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The session status, such as active or archived. Sessions with completed conversations may have the archived status. This field may be empty if the status is not set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>active</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The session ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>thread-abc123</para>
            /// </summary>
            [NameInMap("threadId")]
            [Validation(Required=false)]
            public string ThreadId { get; set; }

            /// <summary>
            /// <para>The session title.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Query dataset</para>
            /// </summary>
            [NameInMap("title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>The time when the session was last updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T08:05:00Z</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The information about the project and workspace associated with the session.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;project&quot;:&quot;demo-project&quot;,&quot;workspace&quot;:&quot;demo-workspace&quot;}</para>
            /// </summary>
            [NameInMap("variables")]
            [Validation(Required=false)]
            public ListLoopieThreadsResponseBodyThreadsVariables Variables { get; set; }
            public class ListLoopieThreadsResponseBodyThreadsVariables : TeaModel {
                /// <summary>
                /// <para>The project name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo-project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The workspace name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo-workspace</para>
                /// </summary>
                [NameInMap("workspace")]
                [Validation(Required=false)]
                public string Workspace { get; set; }

            }

            /// <summary>
            /// <para>The session version number. The server generates this value when creating or updating a session. The value may be a 19-digit integer. Read this value as a 64-bit signed integer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1796112300000000000</para>
            /// </summary>
            [NameInMap("version")]
            [Validation(Required=false)]
            public long? Version { get; set; }

        }

        /// <summary>
        /// <para>This field is not returned in the current version. Determine whether to continue pagination based on the nextToken value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
