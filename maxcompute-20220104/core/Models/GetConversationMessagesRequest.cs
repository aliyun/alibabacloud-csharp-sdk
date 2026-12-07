// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetConversationMessagesRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of messages to return in this request. Valid values: 1 to 200. Default value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Leave this parameter empty for the first query. For subsequent queries, pass the nextToken value returned in the previous response. An empty nextToken value in the response indicates that no more data is available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjUwfQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to refresh the latest status of analysis runs in the conversation before reading the history. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Refreshes the status.</description></item>
        /// <item><description>false: Does not refresh the status.
        /// Default value: false. The refresh results are returned in the runRefresh field.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("refreshRuns")]
        [Validation(Required=false)]
        public bool? RefreshRuns { get; set; }

    }

}
