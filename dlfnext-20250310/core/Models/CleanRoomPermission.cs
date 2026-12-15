// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomPermission : TeaModel {
        /// <summary>
        /// <para>The ARN of the RAM user or RAM role in the caller&quot;s account. The format is acs:ram::<accountId>:user/<userName> or acs:ram::<accountId>:role/<roleName>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:user/analyst</para>
        /// </summary>
        [NameInMap("principal")]
        [Validation(Required=false)]
        public string Principal { get; set; }

        /// <summary>
        /// <para>The workspace-level permissions granted to the principal. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>BROWSE_CLEAN_ROOM: Grants read-only access to view the workspace, assets, analysis, and execution records.</description></item>
        /// <item><description>EXECUTE_CLEAN_ROOM_TASK: Grants permission to initiate executions, which implicitly includes view permissions.</description></item>
        /// <item><description>NONE: Revokes permissions. This value is used only when setting permissions.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>EXECUTE_CLEAN_ROOM_TASK</para>
        /// </summary>
        [NameInMap("privilege")]
        [Validation(Required=false)]
        public string Privilege { get; set; }

    }

}
