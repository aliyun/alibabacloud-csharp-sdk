// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class CreateAnnouncementShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The platform application token issued by the console. If specified, the operation is performed as the user identified by opsUserId or opsUserCode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wn_app_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("appToken")]
        [Validation(Required=false)]
        public string AppToken { get; set; }

        /// <summary>
        /// <para>The returned content.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The system will be maintained tonight</para>
        /// </summary>
        [NameInMap("content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The display page. Valid values: ALL, FRONTEND, and BACKEND.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ALL</para>
        /// </summary>
        [NameInMap("displayPage")]
        [Validation(Required=false)]
        public string DisplayPage { get; set; }

        /// <summary>
        /// <para>The display type and group label.</para>
        /// 
        /// <b>Example:</b>
        /// <para>LIST</para>
        /// </summary>
        [NameInMap("displayType")]
        [Validation(Required=false)]
        public string DisplayType { get; set; }

        /// <summary>
        /// <para>The custom effective end time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-08-21T14:00:00+08:00</para>
        /// </summary>
        [NameInMap("effectiveEnd")]
        [Validation(Required=false)]
        public string EffectiveEnd { get; set; }

        /// <summary>
        /// <para>The effective start time in ISO 8601 format with a time zone. If not specified, the announcement takes effect immediately.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-08-20T14:00:00+08:00</para>
        /// </summary>
        [NameInMap("effectiveStart")]
        [Validation(Required=false)]
        public string EffectiveStart { get; set; }

        /// <summary>
        /// <para>The identifier of the proxy user, which corresponds to the identifier configured in the application credentials (winnexo_uid, source_uid, or user attribute code). Specify either this parameter or opsUserId. If both are specified, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The identifier of the proxy user, which corresponds to the identifier configured in the application credentials (winnexo_uid, source_uid, or user attribute code). Specify either this parameter or opsUserCode. If both are specified, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The priority. Valid values:</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GENERAL</para>
        /// </summary>
        [NameInMap("priority")]
        [Validation(Required=false)]
        public string Priority { get; set; }

        /// <summary>
        /// <para>Specifies whether to publish the announcement immediately after creation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("publishNow")]
        [Validation(Required=false)]
        public bool? PublishNow { get; set; }

        /// <summary>
        /// <para>The list of system role codes. This parameter is used when targetRoleMode is set to SPECIFIED.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;SYSTEM_ADMIN&quot;]</para>
        /// </summary>
        [NameInMap("targetRoleCodes")]
        [Validation(Required=false)]
        public string TargetRoleCodesShrink { get; set; }

        /// <summary>
        /// <para>The target role scope. Valid values: ALL and SPECIFIED.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ALL</para>
        /// </summary>
        [NameInMap("targetRoleMode")]
        [Validation(Required=false)]
        public string TargetRoleMode { get; set; }

        /// <summary>
        /// <para>The list of target tenant IDs. This parameter is used when targetTenantMode is set to SPECIFIED.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[10000]</para>
        /// </summary>
        [NameInMap("targetTenantIds")]
        [Validation(Required=false)]
        public string TargetTenantIdsShrink { get; set; }

        /// <summary>
        /// <para>The target tenant scope. Valid values: ALL and SPECIFIED.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ALL</para>
        /// </summary>
        [NameInMap("targetTenantMode")]
        [Validation(Required=false)]
        public string TargetTenantMode { get; set; }

        /// <summary>
        /// <para>The ID of the tenant where the announcement takes effect.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

        /// <summary>
        /// <para>The title of the reserved meeting.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>System maintenance notice</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
