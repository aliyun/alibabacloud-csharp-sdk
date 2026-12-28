// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.CS20151215.Models
{
    public class DescribeSessionMessagesRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of messages to return per page. Valid values: 1 to 100. Specify this parameter for the first paging query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("max_results")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The next_token returned from the previous page. Omit this parameter for the first query. If only the token is provided without specifying max_results, a maximum of 100 messages are returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpZCI6MTAwfQ==</para>
        /// </summary>
        [NameInMap("next_token")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
