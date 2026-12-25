// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CmsV1MigrationCandidate : TeaModel {
        /// <summary>
        /// <para>源应用分组名称。</para>
        /// 
        /// <b>Example:</b>
        /// <para>order-service</para>
        /// </summary>
        [NameInMap("groupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

        /// <summary>
        /// <para>来源分组当前迁移或接管状态。NOT_MIGRATED 表示未迁移，PROCESSING 表示处理中，MIGRATED 表示已完成迁移。历史任务缺少源只读证明时，可通过 rejectionReason 返回 NEEDS_REVIEW。</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROCESSING</para>
        /// </summary>
        [NameInMap("migrationStatus")]
        [Validation(Required=false)]
        public string MigrationStatus { get; set; }

        /// <summary>
        /// <para>目标观测分组 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>og-0123456789abcdef</para>
        /// </summary>
        [NameInMap("observeGroupId")]
        [Validation(Required=false)]
        public string ObserveGroupId { get; set; }

        /// <summary>
        /// <para>源云监控 1.0 应用分组 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>247675311</para>
        /// </summary>
        [NameInMap("originGroupId")]
        [Validation(Required=false)]
        public string OriginGroupId { get; set; }

        /// <summary>
        /// <para>不可选择的原因。</para>
        /// 
        /// <b>Example:</b>
        /// <para>NEEDS_REVIEW</para>
        /// </summary>
        [NameInMap("rejectionReason")]
        [Validation(Required=false)]
        public string RejectionReason { get; set; }

        /// <summary>
        /// <para>是否允许选择迁移。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("selectable")]
        [Validation(Required=false)]
        public bool? Selectable { get; set; }

        /// <summary>
        /// <para>源 1.0 分组是否已持久只读。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("sourceReadOnly")]
        [Validation(Required=false)]
        public bool? SourceReadOnly { get; set; }

        /// <summary>
        /// <para>来源应用分组类型。custom 为自定义分组，tag 为标签分组，regMgr 为资源组分组。</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("sourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>目标观测分组名称。</para>
        /// 
        /// <b>Example:</b>
        /// <para>order-service</para>
        /// </summary>
        [NameInMap("targetGroupName")]
        [Validation(Required=false)]
        public string TargetGroupName { get; set; }

    }

}
