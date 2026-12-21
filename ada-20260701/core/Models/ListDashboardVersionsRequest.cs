// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListDashboardVersionsRequest : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the target dashboard.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("DashboardId")]
        [Validation(Required=false)]
        public string DashboardId { get; set; }

        /// <summary>
        /// <para>The maximum number of versions to return per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The <c>NextToken</c> (opaque pagination token) returned from the previous page, used to retrieve earlier versions. Do not pass this parameter when querying the first page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJrIjoidmVyc2lvbnMifQ.0123456789abcdef012345</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
