// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLJobItem : TeaModel {
        /// <summary>
        /// <para>算法</para>
        /// 
        /// <b>Example:</b>
        /// <para>grpo</para>
        /// </summary>
        [NameInMap("Algorithm")]
        [Validation(Required=false)]
        public string Algorithm { get; set; }

        /// <summary>
        /// <para>显示名</para>
        /// 
        /// <b>Example:</b>
        /// <para>swebench-lite-grpo-qwen27b</para>
        /// </summary>
        [NameInMap("DisplayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>创建时间（UTC RFC 3339）</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-08T07:00:00Z</para>
        /// </summary>
        [NameInMap("GmtCreateTime")]
        [Validation(Required=false)]
        public string GmtCreateTime { get; set; }

        /// <summary>
        /// <para>结束时间（UTC RFC 3339）。与 DLC GetJob 一致：优先使用作业结束时间，缺失时使用停止时间；两者均缺失时不返回。排序使用同一取值规则。</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-08T09:30:00Z</para>
        /// </summary>
        [NameInMap("GmtFinishTime")]
        [Validation(Required=false)]
        public string GmtFinishTime { get; set; }

        /// <summary>
        /// <para>开始运行时间（UTC RFC 3339）</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-08T07:05:00Z</para>
        /// </summary>
        [NameInMap("GmtRunningTime")]
        [Validation(Required=false)]
        public string GmtRunningTime { get; set; }

        /// <summary>
        /// <para>RLJob ID（必填，恒返回）</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlc5yfk7eyg95lac</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>作业类型：Train</para>
        /// 
        /// <b>Example:</b>
        /// <para>Train</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>作业关联的模型名称与容器内路径。</para>
        /// </summary>
        [NameInMap("Models")]
        [Validation(Required=false)]
        public List<RLJobModelConfig> Models { get; set; }

        /// <summary>
        /// <para>原因码；独立字段，不得从 ReasonMessage 文本解析</para>
        /// 
        /// <b>Example:</b>
        /// <para>JobStoppedByUser</para>
        /// </summary>
        [NameInMap("ReasonCode")]
        [Validation(Required=false)]
        public string ReasonCode { get; set; }

        /// <summary>
        /// <para>原因描述</para>
        /// 
        /// <b>Example:</b>
        /// <para>Job is stopped by user.</para>
        /// </summary>
        [NameInMap("ReasonMessage")]
        [Validation(Required=false)]
        public string ReasonMessage { get; set; }

        /// <summary>
        /// <para>当前作业记录中持久化的作业级资源组/配额 ID，与 DLC GetJob 和 GetRLJob 一致，不是原始请求值。即使执行快照不可读，也从作业记录返回。</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlc-quota</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        /// <summary>
        /// <para>采用已支持的 DLC JobSettings 字段子集。列表仅返回 Settings.Tags 中的当前作业标签；完整配置请使用 GetRLJob。</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Tags&quot;:{&quot;rls.scene&quot;:&quot;code-rl&quot;}}</para>
        /// </summary>
        [NameInMap("Settings")]
        [Validation(Required=false)]
        public RLJobSettings Settings { get; set; }

        /// <summary>
        /// <para>作业状态；与 DLC ValidJobStatus 同词表：Creating / Queuing / Running / Stopping / Succeeded / Failed / Stopped</para>
        /// 
        /// <b>Example:</b>
        /// <para>Running</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>子状态，例如 Evaluating / WritingResults / EarlyStopped / Validating / Deleting / Archived</para>
        /// 
        /// <b>Example:</b>
        /// <para>Evaluating</para>
        /// </summary>
        [NameInMap("SubStatus")]
        [Validation(Required=false)]
        public string SubStatus { get; set; }

        /// <summary>
        /// <para>作业生效的训练与采样执行模式，ColocateSync 或 DisaggregateAsync。</para>
        /// 
        /// <b>Example:</b>
        /// <para>ColocateSync</para>
        /// </summary>
        [NameInMap("TrainerMode")]
        [Validation(Required=false)]
        public string TrainerMode { get; set; }

        /// <summary>
        /// <para>提交作业的用户 ID，与 DLC 的 UserId 含义一致。</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>工作空间 ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>ws-20210126170216-mtl37ge7gkvdz</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
