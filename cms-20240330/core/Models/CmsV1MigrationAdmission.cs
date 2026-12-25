// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CmsV1MigrationAdmission : TeaModel {
        /// <summary>
        /// <para>对当前目标主账号实时判断的新迁移资格；不替代 RAM、账号归属与 Workspace 校验。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("newMigrationAllowed")]
        [Validation(Required=false)]
        public bool? NewMigrationAllowed { get; set; }

        /// <summary>
        /// <para>规范化策略的摘要，不包含 UID 名单，也不是授权凭据。</para>
        /// 
        /// <b>Example:</b>
        /// <para>03ac8b5b92cb9c2675119d64c31d2520c069647aa9b88979df1bb115472c02b4</para>
        /// </summary>
        [NameInMap("policyRevision")]
        [Validation(Required=false)]
        public string PolicyRevision { get; set; }

        /// <summary>
        /// <para>CMSV1_MIGRATION_NOT_ADMITTED 表示未放行；CMSV1_MIGRATION_POLICY_UNAVAILABLE 表示策略不可用。历史仍可查询。</para>
        /// 
        /// <b>Example:</b>
        /// <para>CMSV1_MIGRATION_NOT_ADMITTED</para>
        /// </summary>
        [NameInMap("reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

    }

}
