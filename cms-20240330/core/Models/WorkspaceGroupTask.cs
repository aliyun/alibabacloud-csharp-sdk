// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class WorkspaceGroupTask : TeaModel {
        /// <summary>
        /// <para>已经认领执行的次数。</para>
        /// </summary>
        [NameInMap("attempts")]
        [Validation(Required=false)]
        public int? Attempts { get; set; }

        /// <summary>
        /// <para>UTC ISO 8601 时间。</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public string CreatedAt { get; set; }

        /// <summary>
        /// <para>安全的错误分类，不包含凭证或原始云端错误。</para>
        /// </summary>
        [NameInMap("errorType")]
        [Validation(Required=false)]
        public string ErrorType { get; set; }

        /// <summary>
        /// <para>PENDING、COMPILING、PUBLISHING、WAITING_ACTIVATION、SCANNING、VERIFYING、MEMBERSHIP_SUCCEEDED 或 SUPERSEDED；排队不表示已打标。</para>
        /// </summary>
        [NameInMap("phase")]
        [Validation(Required=false)]
        public string Phase { get; set; }

        /// <summary>
        /// <para>已保存检查点对应的处理数量；不是精确百分比。</para>
        /// </summary>
        [NameInMap("processedCount")]
        [Validation(Required=false)]
        public long? ProcessedCount { get; set; }

        /// <summary>
        /// <para>UTC ISO 8601 时间；为空表示没有安排延迟重试。</para>
        /// </summary>
        [NameInMap("retryAt")]
        [Validation(Required=false)]
        public string RetryAt { get; set; }

        /// <summary>
        /// <para>本任务被新版本替代后的任务 UUID。</para>
        /// </summary>
        [NameInMap("supersededBy")]
        [Validation(Required=false)]
        public string SupersededBy { get; set; }

        /// <summary>
        /// <para>本任务期望执行的规则版本。</para>
        /// </summary>
        [NameInMap("targetVersion")]
        [Validation(Required=false)]
        public long? TargetVersion { get; set; }

        /// <summary>
        /// <para>持久化任务 UUID。</para>
        /// </summary>
        [NameInMap("taskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>UTC ISO 8601 时间。</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public string UpdatedAt { get; set; }

    }

}
