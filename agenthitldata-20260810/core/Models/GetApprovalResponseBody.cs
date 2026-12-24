// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentHITLData20260810.Models
{
    public class GetApprovalResponseBody : TeaModel {
        /// <summary>
        /// <para>The action plan submitted for approval, which lists the actions to be executed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Actions requiring approval (1 item)</para>
        /// <para>ECS API calls (1 item)</para>
        /// <list type="bullet">
        /// <item><description>Call DeleteInstance 1 time (version: 2014-05-26)</description></item>
        /// </list>
        /// </summary>
        [NameInMap("ActionPlan")]
        [Validation(Required=false)]
        public string ActionPlan { get; set; }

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
        /// <para>The ID of the approval ticket. You can use this ID to query the details of the approval ticket or process the approval ticket.</para>
        /// 
        /// <b>Example:</b>
        /// <para>APR-cn-hangzhou-00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("ApprovalReqId")]
        [Validation(Required=false)]
        public string ApprovalReqId { get; set; }

        /// <summary>
        /// <para>The time when the approval ticket was actually processed. This field may have a value when the ticket is approved, rejected, or recalled. Approval tickets created in a region use UTC time. The Z in the example indicates UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-09T11:50:00Z</para>
        /// </summary>
        [NameInMap("ApprovedAt")]
        [Validation(Required=false)]
        public string ApprovedAt { get; set; }

        /// <summary>
        /// <para>The identifier of the principal that actually performed the approve, reject, or recall operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20000001****</para>
        /// </summary>
        [NameInMap("ApproverPrincipalId")]
        [Validation(Required=false)]
        public string ApproverPrincipalId { get; set; }

        /// <summary>
        /// <para>The RAM username of the user who actually processed the approval ticket. This field is returned only when the username can be queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-approver</para>
        /// </summary>
        [NameInMap("ApproverPrincipalName")]
        [Validation(Required=false)]
        public string ApproverPrincipalName { get; set; }

        /// <summary>
        /// <para>The type of the principal that actually processed the approval ticket. This type and ApproverPrincipalId together identify the actual processor.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sub</para>
        /// </summary>
        [NameInMap("ApproverPrincipalType")]
        [Validation(Required=false)]
        public string ApproverPrincipalType { get; set; }

        /// <summary>
        /// <para>The information about the assigned approvers configured for the approval ticket.</para>
        /// </summary>
        [NameInMap("AssignedApproverInfo")]
        [Validation(Required=false)]
        public GetApprovalResponseBodyAssignedApproverInfo AssignedApproverInfo { get; set; }
        public class GetApprovalResponseBodyAssignedApproverInfo : TeaModel {
            /// <summary>
            /// <para>The list of assigned approvers. Each item describes a principal assigned to process the approval ticket.</para>
            /// </summary>
            [NameInMap("Approvers")]
            [Validation(Required=false)]
            public List<GetApprovalResponseBodyAssignedApproverInfoApprovers> Approvers { get; set; }
            public class GetApprovalResponseBodyAssignedApproverInfoApprovers : TeaModel {
                /// <summary>
                /// <para>The principal identifier of the assigned approver.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20000001****</para>
                /// </summary>
                [NameInMap("ApproverPrincipalId")]
                [Validation(Required=false)]
                public string ApproverPrincipalId { get; set; }

                /// <summary>
                /// <para>The RAM username of the assigned approver. This field is returned only when the username can be queried.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo-approver</para>
                /// </summary>
                [NameInMap("ApproverPrincipalName")]
                [Validation(Required=false)]
                public string ApproverPrincipalName { get; set; }

                /// <summary>
                /// <para>The principal type of the assigned approver.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sub</para>
                /// </summary>
                [NameInMap("ApproverPrincipalType")]
                [Validation(Required=false)]
                public string ApproverPrincipalType { get; set; }

            }

        }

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
        /// <para>The creation time of the approval ticket. Approval tickets created in a region use UTC time. The Z in the example indicates UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-09T11:45:00Z</para>
        /// </summary>
        [NameInMap("CreatedAt")]
        [Validation(Required=false)]
        public string CreatedAt { get; set; }

        /// <summary>
        /// <para>The description of the action plan provided by the initiator when submitting the approval ticket.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Clean up temporary ECS instances after testing is complete</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The expiration time of the approval ticket. Approval tickets created in a region use UTC time. The Z in the example indicates UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-09T12:00:00Z</para>
        /// </summary>
        [NameInMap("ExpiredAt")]
        [Validation(Required=false)]
        public string ExpiredAt { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud region to which the approval ticket belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the request. You can use the ID to associate requests and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000002</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The identifier of the principal that initiated the approval ticket. This ID and RequesterPrincipalType together identify the initiator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20000000****</para>
        /// </summary>
        [NameInMap("RequesterPrincipalId")]
        [Validation(Required=false)]
        public string RequesterPrincipalId { get; set; }

        /// <summary>
        /// <para>The RAM username of the user who initiated the approval. This field is returned only when the username can be queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-requester</para>
        /// </summary>
        [NameInMap("RequesterPrincipalName")]
        [Validation(Required=false)]
        public string RequesterPrincipalName { get; set; }

        /// <summary>
        /// <para>The type of the principal that initiated the approval ticket. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>sub: RAM user.</description></item>
        /// <item><description>customer: Alibaba Cloud account.</description></item>
        /// <item><description>AssumedRoleUser: session principal that assumes a RAM role.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>sub</para>
        /// </summary>
        [NameInMap("RequesterPrincipalType")]
        [Validation(Required=false)]
        public string RequesterPrincipalType { get; set; }

        /// <summary>
        /// <para>The risk summary of the action plan, which summarizes the actions in the plan and the actions that require approval.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A total of 1 action, all of which require approval: 1 ECS API call</para>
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
        /// <para>The current status of the approval ticket. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PENDING: Pending.</description></item>
        /// <item><description>APPROVED: Approved.</description></item>
        /// <item><description>REJECTED: Rejected.</description></item>
        /// <item><description>RECALLED: Recalled.</description></item>
        /// <item><description>EXPIRED: Expired.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>APPROVED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The title of the approval ticket, which summarizes the action plan submitted for approval.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Clean up ECS instances in the test environment</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
