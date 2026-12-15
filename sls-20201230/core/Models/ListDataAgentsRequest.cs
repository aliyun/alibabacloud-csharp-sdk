// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ListDataAgentsRequest : TeaModel {
        /// <summary>
        /// <para>The search keyword for fuzzy filtering. Performs case-insensitive substring matching against the name, display name, or description. The maximum length is 256 characters, not bytes. If not specified, no filtering is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The maximum number of results to return in a single call. Valid values: 1 to 100. If the value exceeds the valid range, the server truncates it to the boundary value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Pass the nextToken returned in the previous response as is. Do not specify this parameter for the first page. This value is an opaque string and its format is an implementation detail. Do not parse or construct it.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MjAyNi0wOC0xNFQxMDowMDowM1oAbXktYWdlbnQ</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
