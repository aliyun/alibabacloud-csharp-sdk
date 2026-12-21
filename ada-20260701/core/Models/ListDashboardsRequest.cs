// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListDashboardsRequest : TeaModel {
        /// <summary>
        /// <para>Filters dashboards by substring match on the display title. If no title is set, the URL name is used. The keyword can be up to 128 characters in length.</para>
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
        /// <para>Filters dashboards by exact URL name. The name can be up to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>revenue-dashboard</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The NextToken returned from the previous page. This opaque pagination token is used to retrieve the next page of data. Do not specify this parameter for the first query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJrIjoiZGFzaGJvYXJkcyJ9.0123456789abcdef012345</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The field by which to sort the results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>UPDATED_AT: Sort by last modified time. This is the default value.</description></item>
        /// <item><description>CREATED_AT: Sort by creation time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>UPDATED_AT</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>DESC: Descending order. This is the default value.</description></item>
        /// <item><description>ASC: Ascending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DESC</para>
        /// </summary>
        [NameInMap("SortOrder")]
        [Validation(Required=false)]
        public string SortOrder { get; set; }

    }

}
