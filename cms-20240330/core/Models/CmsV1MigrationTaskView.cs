// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CmsV1MigrationTaskView : TeaModel {
        /// <summary>
        /// <para>迁移批次 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>00112233-4455-4677-8899-aabbccddeeff</para>
        /// </summary>
        [NameInMap("batchId")]
        [Validation(Required=false)]
        public string BatchId { get; set; }

        /// <summary>
        /// <para>仅为已有冻结任务提供恢复提示，不代表授权；每次恢复仍重新核验原绑定。SUCCESS 不重试。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("canRecover")]
        [Validation(Required=false)]
        public bool? CanRecover { get; set; }

        /// <summary>
        /// <para>任务失败说明。</para>
        /// 
        /// <b>Example:</b>
        /// <para>UNSUPPORTED_RESOURCE: source members cannot be translated without loss</para>
        /// </summary>
        [NameInMap("errorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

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
        /// <para>源 1.0 分组是否已持久只读。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("sourceReadOnly")]
        [Validation(Required=false)]
        public bool? SourceReadOnly { get; set; }

        /// <summary>
        /// <para>迁移任务状态，PENDING / RUNNING / SUCCESS / SKIPPED / FAILED。</para>
        /// 
        /// <b>Example:</b>
        /// <para>FAILED</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>接管阶段，PENDING / SOURCE_LOCKED / TARGET_CREATED / READ_ONLY / NEEDS_REVIEW。</para>
        /// 
        /// <b>Example:</b>
        /// <para>SOURCE_LOCKED</para>
        /// </summary>
        [NameInMap("takeoverStage")]
        [Validation(Required=false)]
        public string TakeoverStage { get; set; }

        /// <summary>
        /// <para>目标观测分组名称。</para>
        /// 
        /// <b>Example:</b>
        /// <para>order-service</para>
        /// </summary>
        [NameInMap("targetGroupName")]
        [Validation(Required=false)]
        public string TargetGroupName { get; set; }

        /// <summary>
        /// <para>迁移任务 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("taskId")]
        [Validation(Required=false)]
        public long? TaskId { get; set; }

    }

}
