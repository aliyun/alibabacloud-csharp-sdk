// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class UpdateTaskFlowNotificationRequest : TeaModel {
        /// <summary>
        /// <para>The task flow ID, which is the unique identifier of the task flow. You can obtain this parameter by calling the <a href="https://help.aliyun.com/document_detail/424565.html">ListTaskFlow</a> or <a href="https://help.aliyun.com/document_detail/426672.html">ListLhTaskFlowAndScenario</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15***</para>
        /// </summary>
        [NameInMap("DagId")]
        [Validation(Required=false)]
        public long? DagId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable notifications when the task flow fails. This feature is disabled by default. Manually enable it.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DagNotificationFail")]
        [Validation(Required=false)]
        public bool? DagNotificationFail { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the global SLA notification switch for the task flow. This feature is disabled by default. Manually enable it.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DagNotificationSla")]
        [Validation(Required=false)]
        public bool? DagNotificationSla { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable notifications when the task flow succeeds. This feature is disabled by default. Manually enable it.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DagNotificationSuccess")]
        [Validation(Required=false)]
        public bool? DagNotificationSuccess { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can view the tenant ID by hovering over the profile picture in the upper-right corner of the console. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
