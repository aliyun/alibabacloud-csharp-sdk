// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomPermission : TeaModel {
        /// <summary>
        /// <para>调用方所属账号内的 RAM 用户或 RAM 角色 ARN，格式为 acs:ram::<accountId>:user/<userName> 或 acs:ram::<accountId>:role/<roleName>。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:user/analyst</para>
        /// </summary>
        [NameInMap("principal")]
        [Validation(Required=false)]
        public string Principal { get; set; }

        /// <summary>
        /// <para>授予该主体的空间级权限，取值：BROWSE_CLEAN_ROOM（只读查看空间、资产、分析与运行记录）、EXECUTE_CLEAN_ROOM_TASK（可发起运行并隐含查看权限）、NONE（撤销权限，仅在设置权限时使用）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>EXECUTE_CLEAN_ROOM_TASK</para>
        /// </summary>
        [NameInMap("privilege")]
        [Validation(Required=false)]
        public string Privilege { get; set; }

    }

}
