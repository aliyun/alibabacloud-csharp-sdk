// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentHITLData20260810.Models
{
    public class ProcessApprovalRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the approval ticket. The value can be up to 128 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>APR-cn-hangzhou-00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("ApprovalReqId")]
        [Validation(Required=false)]
        public string ApprovalReqId { get; set; }

        /// <summary>
        /// <para>The action to perform on the approval ticket. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Approve: Approves the ticket. Only designated approvers can approve the ticket.</description></item>
        /// <item><description>Reject: Rejects the ticket. Only designated approvers can reject the ticket.</description></item>
        /// <item><description>Recall: Recalls the ticket. Only the initiator can recall the ticket.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Approve</para>
        /// </summary>
        [NameInMap("Decision")]
        [Validation(Required=false)]
        public string Decision { get; set; }

        /// <summary>
        /// <para>The execution mode after the approval ticket is approved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AutoExecute</para>
        /// </summary>
        [NameInMap("PostApprovalExecutionMode")]
        [Validation(Required=false)]
        public string PostApprovalExecutionMode { get; set; }

    }

}
