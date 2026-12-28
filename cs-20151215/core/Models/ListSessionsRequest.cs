// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.CS20151215.Models
{
    public class ListSessionsRequest : TeaModel {
        /// <summary>
        /// <para>The filter conditions. Pass a serialized JSON array as a string. Multiple conditions take effect simultaneously. For each item, use key to specify the field (such as source or cluster_id) and operator to specify the operator. For Equal and NotEqual, values is a single-element string array. For In and NotIn, provide at least one value. For Exists and DoesNotExist, do not pass values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;key&quot;:&quot;source&quot;,&quot;operator&quot;:&quot;Equal&quot;,&quot;values&quot;:[&quot;user&quot;]}]</para>
        /// </summary>
        [NameInMap("filters")]
        [Validation(Required=false)]
        public string Filters { get; set; }

        /// <summary>
        /// <para>The maximum number of sessions to return per page. Default value: 20. Valid values: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("max_results")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Omit this parameter for the first query. To query the next page, keep the filter conditions unchanged and pass the next_token returned from the previous request as is.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpZCI6MTAwfQ==</para>
        /// </summary>
        [NameInMap("next_token")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
