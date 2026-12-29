// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListLoopieThreadsRequest : TeaModel {
        /// <summary>
        /// <para>Filters sessions by the name of the AgentSpace to which the sessions belong.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-space</para>
        /// </summary>
        [NameInMap("agentspace")]
        [Validation(Required=false)]
        public string Agentspace { get; set; }

        /// <summary>
        /// <para>A reserved parameter. Omit this parameter when querying global assistant sessions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("includeMission")]
        [Validation(Required=false)]
        public bool? IncludeMission { get; set; }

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
        /// <para>The pagination token. Omit this parameter in the first query. For subsequent queries, pass the nextToken value from the previous response and keep the filter conditions unchanged.</para>
        /// 
        /// <b>Example:</b>
        /// <para>token-example-001</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>A reserved parameter. Omit this parameter when querying global assistant sessions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>obj-abc123</para>
        /// </summary>
        [NameInMap("objectId")]
        [Validation(Required=false)]
        public string ObjectId { get; set; }

        /// <summary>
        /// <para>A reserved parameter. Omit this parameter when querying global assistant sessions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>resource</para>
        /// </summary>
        [NameInMap("objectType")]
        [Validation(Required=false)]
        public string ObjectType { get; set; }

        /// <summary>
        /// <para>Filters sessions by status, such as active or archived. Sessions with completed conversations may have the archived status. Omit this parameter to query all historical sessions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>active</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Filters sessions by session ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>thread-abc123</para>
        /// </summary>
        [NameInMap("threadId")]
        [Validation(Required=false)]
        public string ThreadId { get; set; }

    }

}
