// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class PutIncidentCommandResponseBody : TeaModel {
        /// <summary>
        /// <para>The business return value of the command. The specific content varies depending on the command. When the <c>CLAIM</c> command is executed successfully, the value is a JSON string that contains the updated event information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;{&quot;incidentUuid&quot;:&quot;incident-0123456789abcdefghijklmno3-1j8abcde0&quot;,&quot;state&quot;:&quot;acknowledged&quot;}&quot;</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public object Data { get; set; }

        /// <summary>
        /// <para>The results returned on the current page for a list query command. When the <c>LIST_INCIDENTS</c> command is executed, this field contains the event records on the current page that match the query conditions.</para>
        /// </summary>
        [NameInMap("dataList")]
        [Validation(Required=false)]
        public List<object> DataList { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per page during paging in the current paged query. When the <c>LIST_INCIDENTS</c> command is executed, the default value is 20 if no positive integer is specified, and the maximum value is 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The cursor used to continue paging in a paged query. For example, when the <c>LIST_INCIDENTS</c> command is executed, you can pass the cursor returned in the response to the <c>commandContent.nextToken</c> field of the same query to request subsequent results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ZXhhbXBsZS1wYWdlLWN1cnNvcg==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-42d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of records that match the conditional criteria during paging in a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>42</para>
        /// </summary>
        [NameInMap("totalLong")]
        [Validation(Required=false)]
        public long? TotalLong { get; set; }

    }

}
