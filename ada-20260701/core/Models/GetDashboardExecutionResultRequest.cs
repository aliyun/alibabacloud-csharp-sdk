// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class GetDashboardExecutionResultRequest : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the associated dashboard.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("DashboardId")]
        [Validation(Required=false)]
        public string DashboardId { get; set; }

        /// <summary>
        /// <para>The query execution ID. This can be obtained from the <c>PinnedExecutionId</c> returned by <c>GetDashboard</c> when <c>IncludeContent=true</c>, or the <c>ExecutionId</c> returned by <c>ExecuteDashboardQueries</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dqe_exampleOpaqueExecutionToken01</para>
        /// </summary>
        [NameInMap("ExecutionId")]
        [Validation(Required=false)]
        public string ExecutionId { get; set; }

        /// <summary>
        /// <para>The maximum number of result rows to return per page. Valid values: 1 to 500. Default value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The <c>NextToken</c> (opaque pagination token) returned from the previous page. Do not specify this parameter for the first page query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJrIjoicmVzdWx0In0.0123456789abcdef012345</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
