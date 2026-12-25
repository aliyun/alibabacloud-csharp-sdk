// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictDetection : TeaModel {
        /// <summary>
        /// <para>ISO 8601 格式，包含时区；检测成功或失败的结束时间，运行中为空。</para>
        /// </summary>
        [NameInMap("completedAt")]
        [Validation(Required=false)]
        public string CompletedAt { get; set; }

        /// <summary>
        /// <para>最近一次检测的不透明标识，不是查询任意历史任务的凭据。</para>
        /// </summary>
        [NameInMap("detectionId")]
        [Validation(Required=false)]
        public string DetectionId { get; set; }

        /// <summary>
        /// <para>允许同一身份被重复评估，不等于最终去重对象数。</para>
        /// </summary>
        [NameInMap("evaluatedCount")]
        [Validation(Required=false)]
        public long? EvaluatedCount { get; set; }

        /// <summary>
        /// <para>失败时返回安全码和通用说明；不包含 SQL、原始配置、凭证或解析 cause，其他状态可为空。</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("failure")]
        [Validation(Required=false)]
        public AlertTargetConflictFailure Failure { get; set; }

        /// <summary>
        /// <para>READ_AND_COMPARE：读取与比较；FINALIZE：冻结结果并汇总；PUBLISH：原子发布。排队时可为空。</para>
        /// </summary>
        [NameInMap("phase")]
        [Validation(Required=false)]
        public string Phase { get; set; }

        /// <summary>
        /// <para>进度计数，不是独立对象总量，不用于计算精确百分比。</para>
        /// </summary>
        [NameInMap("processedRows")]
        [Validation(Required=false)]
        public long? ProcessedRows { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；表示持久接纳时间，不表示已开始读取。</para>
        /// </summary>
        [NameInMap("queuedAt")]
        [Validation(Required=false)]
        public string QueuedAt { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；读取未完成时为空。</para>
        /// </summary>
        [NameInMap("readCompletedAt")]
        [Validation(Required=false)]
        public string ReadCompletedAt { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；不是整户一致性快照时间。</para>
        /// </summary>
        [NameInMap("readStartedAt")]
        [Validation(Required=false)]
        public string ReadStartedAt { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；尚未开始时为空。</para>
        /// </summary>
        [NameInMap("startedAt")]
        [Validation(Required=false)]
        public string StartedAt { get; set; }

        /// <summary>
        /// <para>QUEUED：已持久接纳；RUNNING：检测中；SUCCESS：完整检测并发布成功，不表示无冲突；FAILED：检测失败，上次成功结果保持不变。</para>
        /// </summary>
        [NameInMap("state")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
