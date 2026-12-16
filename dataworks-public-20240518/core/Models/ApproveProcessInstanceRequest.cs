// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ApproveProcessInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The approval action. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Agree: Approves the request.</para>
        /// </description></item>
        /// <item><description><para>Deny: Rejects the request.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Agree</para>
        /// </summary>
        [NameInMap("ApprovalAction")]
        [Validation(Required=false)]
        public string ApprovalAction { get; set; }

        /// <summary>
        /// <para>The approval comment.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Approve authorization</para>
        /// </summary>
        [NameInMap("ApprovalComment")]
        [Validation(Required=false)]
        public string ApprovalComment { get; set; }

        /// <summary>
        /// <para>The idempotency token. A UUID is recommended.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1AFAE64E-D1BE-432B-A9*****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The new expiration time of the authorization. The value is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1782541464000</para>
        /// </summary>
        [NameInMap("NewExpiration")]
        [Validation(Required=false)]
        public long? NewExpiration { get; set; }

        /// <summary>
        /// <para>The process instance ID. Approval tickets from both the new and legacy Security Center are supported.</para>
        /// <para>Call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListPendingApprovals">ListPendingApprovals</a> operation with the same caller identity and filter the results by the <c>DefSchema</c> and <c>ResourceType</c> of the application ticket, such as <c>DefSchema=MaxCompute</c> and <c>ResourceType=[&quot;table&quot;]</c>. Obtain the value from <c>Data.Data[].ProcessInstanceId</c> of the target record. When you call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListMyRelatedApprovals">ListMyRelatedApprovals</a> operation, you can also specify <c>Statuses=[&quot;WaitApproval&quot;]</c> to filter pending approval records. The return path for the process instance ID is the same.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>332066440109224007</para>
        /// </summary>
        [NameInMap("ProcessInstanceId")]
        [Validation(Required=false)]
        public string ProcessInstanceId { get; set; }

    }

}
