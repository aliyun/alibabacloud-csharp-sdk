// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OpenAgent20260801.Models
{
    public class ListAuthorizedJobSchedulesRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries to return on a single page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor, which can be up to 2,048 characters in length. Do not specify this parameter for the first query. For subsequent queries, keep the filter conditions unchanged and pass the non-null nextToken value returned in the response of the previous page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJ2IjoyLCJpZCI6MTIzNDV9</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
