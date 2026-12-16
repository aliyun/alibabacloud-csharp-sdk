// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Quickbi_public20220101.Models
{
    public class UpdateWorkspaceUsersRoleRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the preset workspace role. This operation will overwrite existing roles. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>25: Storage management administrator</description></item>
        /// <item><description>26: Workspace developer</description></item>
        /// <item><description>27: Storage analysis analyst</description></item>
        /// <item><description>30: Workspace viewer</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("RoleId")]
        [Validation(Required=false)]
        public long? RoleId { get; set; }

        /// <summary>
        /// <para>The user IDs. These are Quick BI user IDs, not Alibaba Cloud UIDs.</para>
        /// <list type="bullet">
        /// <item><description>You can specify multiple user IDs. Separate multiple user IDs with commas (,).</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>136516262323****,124498444445****</para>
        /// </summary>
        [NameInMap("UserIds")]
        [Validation(Required=false)]
        public string UserIds { get; set; }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>95296e95-ca89-4c7d-8af9-dedf0ad0****</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
