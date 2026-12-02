// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListWorkspaceCrossAccountAcrConfigAgentsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of records to return per page. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The cursor returned from the previous page. Omit this parameter for the first page and use the same query conditions for subsequent pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-cursor</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
