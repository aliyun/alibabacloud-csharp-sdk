// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListSubscriptionAndNotifyStrategiesRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries to return per page. If you do not specify this parameter or specify a value less than or equal to 0, the default value 20 is used. If you specify a value greater than 100, the value 100 is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The search keyword for the subscription and notification policy name. Fuzzy matching is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Core</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The pagination token. This parameter is optional when you query the first page. To query the next page, pass the <c>nextToken</c> value returned in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJwIjoyLCJzIjoyMH0</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The field used to sort the results. <c>createTime</c> sorts the results by creation time, and <c>updateTime</c> sorts the results by update time. If this parameter is not specified, the results are sorted by creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>updateTime</para>
        /// </summary>
        [NameInMap("orderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The sort order. <c>asc</c> indicates ascending order, and <c>desc</c> indicates descending order. If this parameter is not specified, the results are sorted in descending order.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asc</para>
        /// </summary>
        [NameInMap("orderDesc")]
        [Validation(Required=false)]
        public string OrderDesc { get; set; }

        /// <summary>
        /// <para>The identifier of the workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>workspace-test-001</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
