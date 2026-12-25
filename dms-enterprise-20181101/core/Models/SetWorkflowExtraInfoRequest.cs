// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class SetWorkflowExtraInfoRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to display the Add Approver button in the DMS ticket approval area when a third-party approval flow is used to approve tickets. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b> (default): The Add Approver button is displayed in the DMS console.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The Add Approver button is not displayed in the DMS ticket approval area.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RenderAddApprovalNode")]
        [Validation(Required=false)]
        public bool? RenderAddApprovalNode { get; set; }

        /// <summary>
        /// <para>Specifies whether to display the Approve button in the DMS ticket approval area when a third-party approval flow is used to approve tickets. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b> (default): The Approve button is displayed in the DMS console.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The Approve button is not displayed in the DMS ticket approval area.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RenderAgree")]
        [Validation(Required=false)]
        public bool? RenderAgree { get; set; }

        /// <summary>
        /// <para>Specifies whether to display the Cancel button in the DMS ticket approval area when a third-party approval flow is used to approve tickets. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b> (default): The Cancel button is displayed in the DMS ticket approval area.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The Cancel button is not displayed in the DMS ticket approval area.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RenderCancel")]
        [Validation(Required=false)]
        public bool? RenderCancel { get; set; }

        /// <summary>
        /// <para>Specifies whether to display the Reject button in the DMS ticket approval area when a third-party approval flow is used to approve tickets. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b> (default): The Reject button is displayed in the DMS console.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The Reject button is not displayed in the DMS ticket approval area.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RenderReject")]
        [Validation(Required=false)]
        public bool? RenderReject { get; set; }

        /// <summary>
        /// <para>Specifies whether to display the Transfer button in the DMS ticket approval area when a third-party approval flow is used to approve tickets. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b> (default): The Transfer button is displayed in the DMS console.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The Transfer button is not displayed in the DMS ticket approval area.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RenderTransfer")]
        [Validation(Required=false)]
        public bool? RenderTransfer { get; set; }

        /// <summary>
        /// <para>The comment on the third-party approval flow.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("ThirdpartyWorkflowComment")]
        [Validation(Required=false)]
        public string ThirdpartyWorkflowComment { get; set; }

        /// <summary>
        /// <para>The URL of the third-party approval flow.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://xxx">https://xxx</a></para>
        /// </summary>
        [NameInMap("ThirdpartyWorkflowUrl")]
        [Validation(Required=false)]
        public string ThirdpartyWorkflowUrl { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can obtain the tenant ID by moving the pointer over the profile picture in the upper-right corner of the DMS console. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

        /// <summary>
        /// <para>The ID of the approval flow. You can call the <a href="https://help.aliyun.com/document_detail/144642.html">GetOrderBaseInfo</a> operation to obtain the value of this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>184****</para>
        /// </summary>
        [NameInMap("WorkflowInstanceId")]
        [Validation(Required=false)]
        public long? WorkflowInstanceId { get; set; }

    }

}
