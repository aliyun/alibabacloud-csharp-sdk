// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAiAgentRegistrationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of enabled AI agent registration records returned on the current page.</para>
        /// </summary>
        [NameInMap("agentList")]
        [Validation(Required=false)]
        public List<ListAiAgentRegistrationsResponseBodyAgentList> AgentList { get; set; }
        public class ListAiAgentRegistrationsResponseBodyAgentList : TeaModel {
            /// <summary>
            /// <para>The main feature description of the AI agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Automatically performs root cause analysis on alerts, generates analysis reports, and sends notifications</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The English feature description of the AI agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Automatically performs root cause analysis on alerts, generates reports, and notifies.</para>
            /// </summary>
            [NameInMap("descriptionEn")]
            [Validation(Required=false)]
            public string DescriptionEn { get; set; }

            /// <summary>
            /// <para>The primary display name of the AI agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Intelligent Root Cause Analysis Agent</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The English display name of the AI agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RCA Agent</para>
            /// </summary>
            [NameInMap("nameEn")]
            [Validation(Required=false)]
            public string NameEn { get; set; }

            /// <summary>
            /// <para>The maximum rate for delivering events to the AI agent, in events per minute.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5000</para>
            /// </summary>
            [NameInMap("rateLimitPerMin")]
            [Validation(Required=false)]
            public int? RateLimitPerMin { get; set; }

            /// <summary>
            /// <para>The source of the AI agent registration record. <c>SYSTEM</c> indicates a system-level registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SYSTEM</para>
            /// </summary>
            [NameInMap("source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The registration status of the AI agent. <c>ACTIVE</c> indicates that the AI agent is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACTIVE</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The unique identifier of the AI agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>agent-rca-001</para>
            /// </summary>
            [NameInMap("uuid")]
            [Validation(Required=false)]
            public string Uuid { get; set; }

        }

        /// <summary>
        /// <para>The actual maximum number of records returned per page used by the server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token used to query the next page. If a non-empty value is returned, pass it as is to the <c>nextToken</c> parameter in the next request. An empty string indicates that no more pages are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c3lzOjIw</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>12A3B456-78CD-490E-90A1-00000000B002</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of registration records that meet the query conditions, returned in the first query. Subsequent pages return <c>-1</c>. You can use the total count returned on the first page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
