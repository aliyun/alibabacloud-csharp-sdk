// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentHITLData20260810.Models
{
    public class ListApprovalsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of approvals to return per page. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Omit this parameter for the first query. For subsequent queries, pass the NextToken value returned from the previous page as is. If you change the region, account, caller principal, query view, or status filter, restart the query from the first page. The example is desensitized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>QVJDLnsiYmVmb3Jl****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The status filter for approvals. If you omit this parameter, approvals of all statuses are queried. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PENDING: The approval is pending.</description></item>
        /// <item><description>APPROVED: The approval has been approved.</description></item>
        /// <item><description>REJECTED: The approval has been rejected.</description></item>
        /// <item><description>RECALLED: The approval has been recalled.</description></item>
        /// <item><description>EXPIRED: The approval has expired.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PENDING</para>
        /// </summary>
        [NameInMap("StatusFilter")]
        [Validation(Required=false)]
        public string StatusFilter { get; set; }

        /// <summary>
        /// <para>The query view. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>MyApprovals: Queries approvals initiated by the current principal.</description></item>
        /// <item><description>MyAssignedApprovals: Queries approvals assigned to the current principal.</description></item>
        /// <item><description>AllApprovals: Queries all approvals of the current tenant. Requires appropriate permissions.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MyApprovals</para>
        /// </summary>
        [NameInMap("ViewType")]
        [Validation(Required=false)]
        public string ViewType { get; set; }

    }

}
