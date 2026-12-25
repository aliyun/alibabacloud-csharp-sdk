// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ApproveOrderRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the approval node to be added. The node must be a custom approval node. This parameter is required when the ApprovalType parameter is set to ADD_APPROVAL_NODE.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ApprovalNodeId")]
        [Validation(Required=false)]
        public long? ApprovalNodeId { get; set; }

        /// <summary>
        /// <para>The position where the approval node is added. This parameter is required when the ApprovalType parameter is set to ADD_APPROVAL_NODE. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PRE_ADD_APPROVAL_NODE</b>: add the approval node before the current node</description></item>
        /// <item><description><b>POST_ADD_APPROVAL_NODE</b>: add the approval node after the current node</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>POST_ADD_APPROVAL_NODE</para>
        /// </summary>
        [NameInMap("ApprovalNodePos")]
        [Validation(Required=false)]
        public string ApprovalNodePos { get; set; }

        /// <summary>
        /// <para>The approval action. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>AGREE</b>: agree</description></item>
        /// <item><description><b>CANCEL</b>: cancel</description></item>
        /// <item><description><b>REJECT</b>: reject</description></item>
        /// <item><description><b>TRANSFER</b>: transfer</description></item>
        /// <item><description><b>ADD_APPROVAL_NODE</b>: add an approval node</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AGREE</para>
        /// </summary>
        [NameInMap("ApprovalType")]
        [Validation(Required=false)]
        public string ApprovalType { get; set; }

        /// <summary>
        /// <para>The comment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>The ID of the user to whom the ticket is transferred. This parameter is required when the ApprovalType parameter is set to TRANSFER.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12***</para>
        /// </summary>
        [NameInMap("NewApprover")]
        [Validation(Required=false)]
        public long? NewApprover { get; set; }

        /// <summary>
        /// <remarks>
        /// <para>Specify this parameter or the NewApprover parameter when the ApprovalType parameter is set to TRANSFER.</para>
        /// </remarks>
        /// <para>The list of IDs of the users to whom the ticket is transferred. Separate multiple user IDs with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>154***,155***,156***</para>
        /// </summary>
        [NameInMap("NewApproverList")]
        [Validation(Required=false)]
        public string NewApproverList { get; set; }

        /// <summary>
        /// <para>The ID of the user who transfers the ticket. Default value: the ID of the current user. If the current user is an administrator or a database administrator (DBA), you can specify the ID of another relevant user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>23***</para>
        /// </summary>
        [NameInMap("OldApprover")]
        [Validation(Required=false)]
        public long? OldApprover { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account UID of the user who actually calls the API operation. &lt;props=&quot;china&quot;&gt;For more information, see <a href="https://help.aliyun.com/document_detail/2835451.html">Specify the API caller</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21400447956867****</para>
        /// </summary>
        [NameInMap("RealLoginUserUid")]
        [Validation(Required=false)]
        public string RealLoginUserUid { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can call the <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

        /// <summary>
        /// <para>The workflow instance ID. You can call the <a href="https://help.aliyun.com/document_detail/144642.html">GetOrderBaseInfo</a> operation to obtain the value of this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("WorkflowInstanceId")]
        [Validation(Required=false)]
        public long? WorkflowInstanceId { get; set; }

    }

}
