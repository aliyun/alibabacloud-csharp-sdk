// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListWorkspaceCrossAccountAcrConfigsRequest : TeaModel {
        /// <summary>
        /// <para>Performs a case-insensitive substring match by instance name, instance ID, or role ARN. Leading and trailing spaces are trimmed. An empty string queries all records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acr-pull</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The maximum number of results returned per page. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token returned from the previous page. Omit this parameter for the first page. The same query conditions are used for the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-cursor</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
