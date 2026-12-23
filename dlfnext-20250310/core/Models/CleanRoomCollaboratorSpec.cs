// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomCollaboratorSpec : TeaModel {
        /// <summary>
        /// <para>被邀请方在 Clean Room 中的唯一别名，匹配 [a-z][a-z0-9_]{0,63}，不能与创建者或其他参与方重复，创建后不可修改。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_b</para>
        /// </summary>
        [NameInMap("alias")]
        [Validation(Required=false)]
        public string Alias { get; set; }

        /// <summary>
        /// <para>被邀请协作方的阿里云主账号 ID，须为正整数，不能与创建者或其他被邀请方重复。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9876543210987654</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public long? TenantId { get; set; }

    }

}
