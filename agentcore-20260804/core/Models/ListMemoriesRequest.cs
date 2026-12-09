// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListMemoriesRequest : TeaModel {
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
        /// <para>The maximum number of records to return per page. Default value: 50. Valid values: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next page. Omit this parameter for the first query. To query the next page, use the value returned in the previous response and keep other filtering conditions unchanged.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjEwfQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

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
        /// <para>The memory source used for filtering. Valid values: session_extraction, content_extraction, and direct.</para>
        /// 
        /// <b>Example:</b>
        /// <para>session_extraction</para>
        /// </summary>
        [NameInMap("source")]
        [Validation(Required=false)]
        public string Source { get; set; }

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
        /// <para>The memory types used for filtering, passed as a JSON array string. Valid values: semantic, skill, user_profile, and session_summary. If this parameter is omitted or set to [], no filtering by type is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;semantic&quot;]</para>
        /// </summary>
        [NameInMap("types")]
        [Validation(Required=false)]
        public string Types { get; set; }

        /// <summary>
        /// <para>The start time for filtering by update time, in RFC 3339 format with a time zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-23T10:00:00Z</para>
        /// </summary>
        [NameInMap("updatedAtFrom")]
        [Validation(Required=false)]
        public string UpdatedAtFrom { get; set; }

        /// <summary>
        /// <para>The end time for filtering by update time, in RFC 3339 format with a time zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-24T10:00:00Z</para>
        /// </summary>
        [NameInMap("updatedAtTo")]
        [Validation(Required=false)]
        public string UpdatedAtTo { get; set; }

        /// <summary>
        /// <para>The business user ID defined by the caller. It cannot be empty when provided and can contain up to 128 UTF-8 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-001</para>
        /// </summary>
        [NameInMap("userId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>Specifies whether the memory is valid. A value of false indicates that the memory is revoked and is excluded from valid memory retrieval.</para>
        /// </summary>
        [NameInMap("valid")]
        [Validation(Required=false)]
        public bool? Valid { get; set; }

    }

}
