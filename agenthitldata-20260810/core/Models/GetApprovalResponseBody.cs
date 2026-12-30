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
        /// <para>The execution scenario of the agent. Valid values:</para>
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
        /// <para>The ID of the approval request. You can use this ID to query the details of the approval request or process the approval request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>APR-cn-hangzhou-00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("ApprovalReqId")]
        [Validation(Required=false)]
        public string ApprovalReqId { get; set; }

        /// <summary>
        /// <para>The time when the approval request was actually processed. This field may have a value when the request is approved, rejected, or recalled. Approval requests created in a region use UTC time. The Z in the example indicates UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-09T11:50:00Z</para>
        /// </summary>
        [NameInMap("ApprovedAt")]
        [Validation(Required=false)]
        public string ApprovedAt { get; set; }

        /// <summary>
        /// <para>The ID of the principal that actually approved, rejected, or recalled the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20000001****</para>
        /// </summary>
        [NameInMap("ApproverPrincipalId")]
        [Validation(Required=false)]
        public string ApproverPrincipalId { get; set; }

        /// <summary>
        /// <para>The name of the RAM user who actually processed the approval request. This field is returned only when the username can be queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-approver</para>
        /// </summary>
        [NameInMap("ApproverPrincipalName")]
        [Validation(Required=false)]
        public string ApproverPrincipalName { get; set; }

        /// <summary>
        /// <para>The type of the principal that actually processed the approval request. This type is used together with ApproverPrincipalId to identify the actual processor.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sub</para>
        /// </summary>
        [NameInMap("ApproverPrincipalType")]
        [Validation(Required=false)]
        public string ApproverPrincipalType { get; set; }

        /// <summary>
        /// <para>The information about the assigned approvers configured for the approval request.</para>
        /// </summary>
        [NameInMap("AssignedApproverInfo")]
        [Validation(Required=false)]
        public GetApprovalResponseBodyAssignedApproverInfo AssignedApproverInfo { get; set; }
        public class GetApprovalResponseBodyAssignedApproverInfo : TeaModel {
            /// <summary>
            /// <para>The list of assigned approvers. Each item describes a principal assigned to process the request.</para>
            /// </summary>
            [NameInMap("Approvers")]
            [Validation(Required=false)]
            public List<GetApprovalResponseBodyAssignedApproverInfoApprovers> Approvers { get; set; }
            public class GetApprovalResponseBodyAssignedApproverInfoApprovers : TeaModel {
                /// <summary>
                /// <para>The ID of the assigned approver.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20000001****</para>
                /// </summary>
                [NameInMap("ApproverPrincipalId")]
                [Validation(Required=false)]
                public string ApproverPrincipalId { get; set; }

                /// <summary>
                /// <para>The name of the RAM user who is the assigned approver. This field is returned only when the username can be queried.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo-approver</para>
                /// </summary>
                [NameInMap("ApproverPrincipalName")]
                [Validation(Required=false)]
                public string ApproverPrincipalName { get; set; }

                /// <summary>
                /// <para>The type of the assigned approver.</para>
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
        /// <para>The time when the approval request was created. Approval requests created in a region use UTC time. The Z in the example indicates UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-09T11:45:00Z</para>
        /// </summary>
        [NameInMap("CreatedAt")]
        [Validation(Required=false)]
        public string CreatedAt { get; set; }

        /// <summary>
        /// <para>The description of the action plan provided by the initiator when submitting the approval request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Clean up temporary ECS instances after testing is complete</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The expiration time of the approval request. Approval requests created in a region use UTC time. The Z in the example indicates UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-09T12:00:00Z</para>
        /// </summary>
        [NameInMap("ExpiredAt")]
        [Validation(Required=false)]
        public string ExpiredAt { get; set; }

        /// <summary>
        /// <para>The information about the post-approval execution policy, including the supported execution modes, the default execution mode, and the selected execution mode after approval. This field is returned only when a post-approval execution policy is configured during the creation of the approval request.</para>
        /// </summary>
        [NameInMap("PostApprovalExecution")]
        [Validation(Required=false)]
        public GetApprovalResponseBodyPostApprovalExecution PostApprovalExecution { get; set; }
        public class GetApprovalResponseBodyPostApprovalExecution : TeaModel {
            /// <summary>
            /// <para>The default post-approval execution mode for the approval request. This default value is used when you call ProcessApproval to approve the request without specifying an execution mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>RequireConfirm: Secondary confirmation is required before execution after the request is approved.</description></item>
            /// <item><description>AutoExecute: The request is automatically executed after approval without secondary confirmation.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RequireConfirm</para>
            /// </summary>
            [NameInMap("DefaultMode")]
            [Validation(Required=false)]
            public string DefaultMode { get; set; }

            /// <summary>
            /// <para>The actual post-approval execution mode selected when the request is approved. This field is returned only when the status of the approval request is APPROVED and the execution mode is recorded. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>RequireConfirm: Secondary confirmation is required before execution after the request is approved.</description></item>
            /// <item><description>AutoExecute: The request is automatically executed after approval without secondary confirmation.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AutoExecute</para>
            /// </summary>
            [NameInMap("SelectedMode")]
            [Validation(Required=false)]
            public string SelectedMode { get; set; }

            /// <summary>
            /// <para>The list of post-approval execution modes supported by the approval request.</para>
            /// </summary>
            [NameInMap("SupportedModes")]
            [Validation(Required=false)]
            public List<string> SupportedModes { get; set; }

        }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud region to which the approval request belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the request. You can use the ID to correlate requests and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000002</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the principal that initiated the approval request. This ID is used together with RequesterPrincipalType to identify the initiator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20000000****</para>
        /// </summary>
        [NameInMap("RequesterPrincipalId")]
        [Validation(Required=false)]
        public string RequesterPrincipalId { get; set; }

        /// <summary>
        /// <para>The name of the RAM user who initiated the approval request. This field is returned only when the username can be queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-requester</para>
        /// </summary>
        [NameInMap("RequesterPrincipalName")]
        [Validation(Required=false)]
        public string RequesterPrincipalName { get; set; }

        /// <summary>
        /// <para>The type of the principal that initiated the approval request. Valid values:</para>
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
        /// <para>The current status of the approval request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PENDING: The request is pending.</description></item>
        /// <item><description>APPROVED: The request is approved.</description></item>
        /// <item><description>REJECTED: The request is rejected.</description></item>
        /// <item><description>RECALLED: The request is recalled.</description></item>
        /// <item><description>EXPIRED: The request has expired.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>APPROVED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The title of the approval request, which summarizes the action plan submitted for approval.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Clean up ECS instances in the test environment</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
