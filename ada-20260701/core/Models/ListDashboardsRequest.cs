// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListDashboardsRequest : TeaModel {
        /// <summary>
        /// <para>Filters dashboards by substring match on the display title (or URL name if no title is set). The length cannot exceed 128 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Revenue</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The maximum number of dashboards to return per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>Filters dashboards by exact match on the URL name. The length cannot exceed 128 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>revenue-dashboard</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The <c>NextToken</c> (opaque pagination token) returned from the previous page, used to retrieve the next page of data. Do not pass this parameter when querying the first page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJrIjoiZGFzaGJvYXJkcyJ9.0123456789abcdef012345</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The field to sort by. Valid values: <c>UPDATED_AT</c> (sorts by last modified time, default) and <c>CREATED_AT</c> (sorts by creation time).</para>
        /// 
        /// <b>Example:</b>
        /// <para>UPDATED_AT</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values: <c>DESC</c> (descending, default) and <c>ASC</c> (ascending).</para>
        /// 
        /// <b>Example:</b>
        /// <para>DESC</para>
        /// </summary>
        [NameInMap("SortOrder")]
        [Validation(Required=false)]
        public string SortOrder { get; set; }

    }

}
