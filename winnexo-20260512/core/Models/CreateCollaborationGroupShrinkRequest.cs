// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class CreateCollaborationGroupShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The technical names of the digital employees to bind. Submit 1 to 10 items.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sales_assistant&quot;]</para>
        /// </summary>
        [NameInMap("agentNames")]
        [Validation(Required=false)]
        public string AgentNamesShrink { get; set; }

        /// <summary>
        /// <para>The platform application token issued by the console. When using the application proxy identity, specify the proxied user through opsUserId or opsUserCode based on the application configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wn_app_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("appToken")]
        [Validation(Required=false)]
        public string AppToken { get; set; }

        /// <summary>
        /// <para>The workspace goal. If omitted, no goal is set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Follow up on key opportunities weekly</para>
        /// </summary>
        [NameInMap("goal")]
        [Validation(Required=false)]
        public string Goal { get; set; }

        /// <summary>
        /// <para>The platform user IDs of additional human members.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;10101&quot;,&quot;10102&quot;]</para>
        /// </summary>
        [NameInMap("memberUserIds")]
        [Validation(Required=false)]
        public string MemberUserIdsShrink { get; set; }

        /// <summary>
        /// <para>The workspace name. The length must be 1 to 128 characters after leading and trailing whitespaces are removed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sales collaboration workspace</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The user code of the proxied user within the tenant. Use this parameter only when the application is configured to proxy by external user code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The WinNexo platform user ID of the proxied user. Use this parameter only when the application is configured to proxy by platform user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The ID of the target tenant. The caller must have access permissions for the target tenant. If omitted, a valid tenant is resolved based on existing identity rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
