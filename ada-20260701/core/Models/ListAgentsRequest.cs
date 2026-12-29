// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListAgentsRequest : TeaModel {
        /// <summary>
        /// <para>Filters the results by the exact creator ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-user</para>
        /// </summary>
        [NameInMap("CreatorId")]
        [Validation(Required=false)]
        public string CreatorId { get; set; }

        /// <summary>
        /// <para>The number of entries per page for cursor-based pagination. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The next page token returned in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJwYWdlIjoyfQ.example</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number for page number-based pagination. Minimum value: 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page for page number-based pagination. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The search keyword used to match the name, display name, or description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Code review</para>
        /// </summary>
        [NameInMap("Q")]
        [Validation(Required=false)]
        public string Q { get; set; }

        /// <summary>
        /// <para>Filters the results by runtime tag.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen</para>
        /// </summary>
        [NameInMap("RequiredRuntime")]
        [Validation(Required=false)]
        public string RequiredRuntime { get; set; }

        /// <summary>
        /// <para>The query scope. Valid values: <c>SYSTEM</c> and <c>CUSTOM</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CUSTOM</para>
        /// </summary>
        [NameInMap("Scope")]
        [Validation(Required=false)]
        public string Scope { get; set; }

        /// <summary>
        /// <para>Optional. Specifies a single tag for exact match. Leading and trailing spaces are removed, and the match is case-sensitive, such as flink. A blank value causes a parameter error. This condition intersects with other existing filter conditions such as Q, CreatorId, Visibility, Scope, and RequiredRuntime. If this parameter is not specified, agents are not filtered by tag.</para>
        /// 
        /// <b>Example:</b>
        /// <para>flink</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public string Tag { get; set; }

        /// <summary>
        /// <para>Filters the results by visibility scope. Valid values: <c>user</c> and <c>tenant</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("Visibility")]
        [Validation(Required=false)]
        public string Visibility { get; set; }

    }

}
