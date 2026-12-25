// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class WorkspaceGroupTaskRetry : TeaModel {
        /// <summary>
        /// <para>true 表示已提前退避时间或已经到期；仍由 worker 正常认领执行。</para>
        /// </summary>
        [NameInMap("accepted")]
        [Validation(Required=false)]
        public bool? Accepted { get; set; }

        /// <summary>
        /// <para>数据库记录的 UTC ISO 8601 最早可重试时间。</para>
        /// </summary>
        [NameInMap("retryAt")]
        [Validation(Required=false)]
        public string RetryAt { get; set; }

        /// <summary>
        /// <para>被安排重试的当前任务 UUID。</para>
        /// </summary>
        [NameInMap("taskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
