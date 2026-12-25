// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAiAgentRegistrationsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of registration records to return per page. If you omit this parameter or specify a non-positive number, the default value 20 is used. If you specify a value greater than 100, the value 100 is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Omit this parameter for the first query. For subsequent queries, pass the non-empty nextToken value returned in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c3lzOjIw</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The workspace identifier in the query context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-0000000000000000-cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
