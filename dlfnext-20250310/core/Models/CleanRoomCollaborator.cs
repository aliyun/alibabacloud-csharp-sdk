// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomCollaborator : TeaModel {
        /// <summary>
        /// <para>参与方在 Clean Room 中的唯一别名，同时作为分析 SQL 中引用资产的数据库前缀（&lt;参与方别名&gt;.&lt;资产别名&gt;）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_a</para>
        /// </summary>
        [NameInMap("alias")]
        [Validation(Required=false)]
        public string Alias { get; set; }

        /// <summary>
        /// <para>参与方记录创建时间，Unix 毫秒时间戳。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689600000</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>邀请或添加该参与方的调用方主体 ARN。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:root</para>
        /// </summary>
        [NameInMap("createdBy")]
        [Validation(Required=false)]
        public string CreatedBy { get; set; }

        /// <summary>
        /// <para>参与方角色，取值：CREATOR（创建者）、COLLABORATOR（协作方）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>COLLABORATOR</para>
        /// </summary>
        [NameInMap("role")]
        [Validation(Required=false)]
        public string Role { get; set; }

        /// <summary>
        /// <para>参与方当前加入状态，取值：INVITED（已邀请待加入）、JOINED（已加入）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>JOINED</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>参与方所属阿里云主账号 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public long? TenantId { get; set; }

        /// <summary>
        /// <para>参与方状态最近一次更新时间，Unix 毫秒时间戳。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735693200000</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

        /// <summary>
        /// <para>最近一次更新该参与方记录的调用方主体 ARN。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::9876543210987654:root</para>
        /// </summary>
        [NameInMap("updatedBy")]
        [Validation(Required=false)]
        public string UpdatedBy { get; set; }

    }

}
