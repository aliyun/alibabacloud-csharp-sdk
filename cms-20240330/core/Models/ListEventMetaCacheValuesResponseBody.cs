// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEventMetaCacheValuesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;rule-abc-123&quot;,&quot;rule-xyz-456&quot;]</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<string> Data { get; set; }

        /// <summary>
        /// <para>The maximum number of entries returned for the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token used to query the next page. An empty value indicates that the query is complete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJ0eXBlIjoiZ3JvdXBieSIsImN1cnNvciI6InJ1bGUteHl6LTQ1NiJ9</para>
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
