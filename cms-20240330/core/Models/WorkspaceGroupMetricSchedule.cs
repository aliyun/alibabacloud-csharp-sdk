// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class WorkspaceGroupMetricSchedule : TeaModel {
        /// <summary>
        /// <para>当前轮次的认领次数。</para>
        /// </summary>
        [NameInMap("attempts")]
        [Validation(Required=false)]
        public int? Attempts { get; set; }

        /// <summary>
        /// <para>最近一次指标配置或成员完成通知版本。</para>
        /// </summary>
        [NameInMap("desiredVersion")]
        [Validation(Required=false)]
        public long? DesiredVersion { get; set; }

        /// <summary>
        /// <para>安全的错误分类，不含原始异常。</para>
        /// </summary>
        [NameInMap("errorType")]
        [Validation(Required=false)]
        public string ErrorType { get; set; }

        /// <summary>
        /// <para>UTC ISO 8601 时间；不代表目标发送成功。</para>
        /// </summary>
        [NameInMap("lastRoundFinishedAt")]
        [Validation(Required=false)]
        public string LastRoundFinishedAt { get; set; }

        /// <summary>
        /// <para>UTC ISO 8601 时间；为空表示未安排周期执行。</para>
        /// </summary>
        [NameInMap("nextDueAt")]
        [Validation(Required=false)]
        public string NextDueAt { get; set; }

        /// <summary>
        /// <para>已保存的处理计数，不是精确进度百分比。</para>
        /// </summary>
        [NameInMap("processedCount")]
        [Validation(Required=false)]
        public long? ProcessedCount { get; set; }

        /// <summary>
        /// <para>当前调度轮次消费的通知版本。</para>
        /// </summary>
        [NameInMap("roundVersion")]
        [Validation(Required=false)]
        public long? RoundVersion { get; set; }

        /// <summary>
        /// <para>UTC ISO 8601 时间。</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public string UpdatedAt { get; set; }

    }

}
