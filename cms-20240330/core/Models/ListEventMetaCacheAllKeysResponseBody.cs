// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEventMetaCacheAllKeysResponseBody : TeaModel {
        /// <summary>
        /// <para>The lists of keys grouped by field type.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListEventMetaCacheAllKeysDataResult Data { get; set; }

        /// <summary>
        /// <para>The actual maximum number of cache keys applied to each type in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>This operation returns only the first batch of results for each type. The pagination token is empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>452faed9-ab3b-4340-8a92-bc7d9b98f17a</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
