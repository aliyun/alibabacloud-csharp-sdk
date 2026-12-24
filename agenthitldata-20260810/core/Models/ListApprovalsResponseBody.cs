// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentHITLData20260810.Models
{
    public class ListApprovalsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of approval summaries on the current page.</para>
        /// </summary>
        [NameInMap("Approvals")]
        [Validation(Required=false)]
        public List<ListApprovalsResponseBodyApprovals> Approvals { get; set; }
        public class ListApprovalsResponseBodyApprovals : TeaModel {
            /// <summary>
            /// <para>The execution scenario of the agent.</para>
            /// <list type="bullet">
            /// <item><description>Chat</description></item>
            /// <item><description>ScheduledTask</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Chat</para>
            /// </summary>
            [NameInMap("AgentScene")]
            [Validation(Required=false)]
            public string AgentScene { get; set; }

            /// <summary>
            /// <para>The approval ID. Use this ID to query approval details or process the approval.</para>
            /// 
            /// <b>Example:</b>
            /// <para>APR-cn-hangzhou-00000000-0000-4000-8000-000000000001</para>
            /// </summary>
            [NameInMap("ApprovalReqId")]
            [Validation(Required=false)]
            public string ApprovalReqId { get; set; }

            /// <summary>
            /// <para>The name of the client agent that initiated the operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-client-agent</para>
            /// </summary>
            [NameInMap("ClientAgentName")]
            [Validation(Required=false)]
            public string ClientAgentName { get; set; }

            /// <summary>
            /// <para>The creation time of the approval. Approvals created in a region use UTC time. The Z in the example indicates UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-09T11:45:00Z</para>
            /// </summary>
            [NameInMap("CreatedAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The expiration time of the approval. Approvals created in a region use UTC time. The Z in the example indicates UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-09T12:00:00Z</para>
            /// </summary>
            [NameInMap("ExpiredAt")]
            [Validation(Required=false)]
            public string ExpiredAt { get; set; }

            /// <summary>
            /// <para>The ID of the Alibaba Cloud region to which the approval belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The identifier of the principal that initiated the approval. This identifier is used together with RequesterPrincipalType to identify the initiator.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20000000****</para>
            /// </summary>
            [NameInMap("RequesterPrincipalId")]
            [Validation(Required=false)]
            public string RequesterPrincipalId { get; set; }

            /// <summary>
            /// <para>The type of the principal that initiated the approval. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>sub: A RAM user.</description></item>
            /// <item><description>customer: An Alibaba Cloud account.</description></item>
            /// <item><description>AssumedRoleUser: A session principal that assumes a RAM role.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>sub</para>
            /// </summary>
            [NameInMap("RequesterPrincipalType")]
            [Validation(Required=false)]
            public string RequesterPrincipalType { get; set; }

            /// <summary>
            /// <para>The risk summary of the operation plan, which outlines the actions in the plan and the actions that require approval.</para>
            /// 
            /// <b>Example:</b>
            /// <para>A total of 1 action is included, all of which require approval: 1 ECS API call</para>
            /// </summary>
            [NameInMap("RiskSummary")]
            [Validation(Required=false)]
            public string RiskSummary { get; set; }

            /// <summary>
            /// <para>The name of the server agent involved in the operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-server-agent</para>
            /// </summary>
            [NameInMap("ServerAgentName")]
            [Validation(Required=false)]
            public string ServerAgentName { get; set; }

            /// <summary>
            /// <para>The current status of the approval. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>PENDING: The approval is pending.</description></item>
            /// <item><description>APPROVED: The approval has been approved.</description></item>
            /// <item><description>REJECTED: The approval has been rejected.</description></item>
            /// <item><description>RECALLED: The approval has been recalled.</description></item>
            /// <item><description>EXPIRED: The approval has expired.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>APPROVED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The title of the approval, which summarizes the operation plan submitted for approval.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Clean up ECS instances in the test environment</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether there is a next page. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: There is a next page. You can use the returned NextToken to continue the query.</description></item>
        /// <item><description>false: The last page is reached.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("IsTruncated")]
        [Validation(Required=false)]
        public bool? IsTruncated { get; set; }

        /// <summary>
        /// <para>The maximum number of approvals returned per page in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. If IsTruncated is true, pass this value as is in the next ListApprovals request. The last page does not have a pagination token. The example is desensitized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>QVJDLnsiYmVmb3Jl****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the API request, which is used to correlate requests and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000002</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
