// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEventMetaCacheKeysResponseBody : TeaModel {
        /// <summary>
        /// <para>The key list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;_cms_rule_id&quot;,&quot;_cms_rule_name&quot;]</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<string> Data { get; set; }

        /// <summary>
        /// <para>The maximum number of results returned per page by the server for the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor used to query the next page. If a value is returned, pass this value as is in the nextToken parameter of the next request. If the cursor is empty, the pagination for the current query ends.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJ0eXBlIjoiZ3JvdXBieSIsImN1cnNvciI6Il9jbXNfcnVsZV9uYW1lIn0</para>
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
