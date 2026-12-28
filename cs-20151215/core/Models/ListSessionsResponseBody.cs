// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.CS20151215.Models
{
    public class ListSessionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of sessions to return per page for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("max_results")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. An empty value indicates that no more pages are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpZCI6MTAwfQ==</para>
        /// </summary>
        [NameInMap("next_token")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The list of sessions on the current page. An empty array is returned if no matching sessions are found.</para>
        /// </summary>
        [NameInMap("sessions")]
        [Validation(Required=false)]
        public List<ListSessionsResponseBodySessions> Sessions { get; set; }
        public class ListSessionsResponseBodySessions : TeaModel {
            /// <summary>
            /// <para>The session summary. The content varies based on the session source and may be empty if no summary is generated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;title&quot;:&quot;Query cluster status&quot;}</para>
            /// </summary>
            [NameInMap("abstract")]
            [Validation(Required=false)]
            public Dictionary<string, object> Abstract { get; set; }

            /// <summary>
            /// <para>The ID of the cluster associated with the session. This field may not be returned if the session is not associated with a cluster or if the cluster information cannot be obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("cluster_id")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The session context. The specific content varies based on the session scenario.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;cluster_id&quot;:&quot;c0123456789abcdef0123456789abcdef&quot;}</para>
            /// </summary>
            [NameInMap("context")]
            [Validation(Required=false)]
            public Dictionary<string, object> Context { get; set; }

            /// <summary>
            /// <para>The time when the session was created. The time follows the RFC 3339 standard and is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-22T08:00:00Z</para>
            /// </summary>
            [NameInMap("create_time")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The session mode. agent indicates the agent mode, and chat indicates the conversation mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>agent</para>
            /// </summary>
            [NameInMap("mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The session ID, which is used to identify a session.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3ab93bc4c0f842f18f12db2ea11cbfa7</para>
            /// </summary>
            [NameInMap("session_id")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>The source of the session. For example, user indicates that the session is initiated by a user, and aiops-guard indicates that the session is initiated by AIOps Guard.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user</para>
            /// </summary>
            [NameInMap("source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The session title.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Query cluster status</para>
            /// </summary>
            [NameInMap("title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>The time when the session was last updated. The time follows the RFC 3339 standard and is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-22T08:01:00Z</para>
            /// </summary>
            [NameInMap("update_time")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The total number of sessions that match the filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>32</para>
        /// </summary>
        [NameInMap("total_count")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
