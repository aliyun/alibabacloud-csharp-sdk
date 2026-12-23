// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomRun : TeaModel {
        /// <summary>
        /// <para>本次运行所执行的分析名称。</para>
        /// 
        /// <b>Example:</b>
        /// <para>daily_overlap_stats</para>
        /// </summary>
        [NameInMap("analysisName")]
        [Validation(Required=false)]
        public string AnalysisName { get; set; }

        /// <summary>
        /// <para>启动运行时冻结的各引用资产版本与 Paimon Snapshot ID，仅 GetCleanRoomRun 返回。</para>
        /// </summary>
        [NameInMap("assets")]
        [Validation(Required=false)]
        public List<CleanRoomRunAsset> Assets { get; set; }

        /// <summary>
        /// <para>本次运行所属 Clean Room 的 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cr-123e4567-e89b-12d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("cleanRoomId")]
        [Validation(Required=false)]
        public string CleanRoomId { get; set; }

        /// <summary>
        /// <para>本次运行冻结的分析代码 64 位小写十六进制 SHA-256 校验值。</para>
        /// 
        /// <b>Example:</b>
        /// <para>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</para>
        /// </summary>
        [NameInMap("contentSha256")]
        [Validation(Required=false)]
        public string ContentSha256 { get; set; }

        /// <summary>
        /// <para>运行记录提交时间，Unix 毫秒时间戳。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689600000</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>运行失败时的脱敏错误摘要（最长 2048 个字符），运行未失败时为空。</para>
        /// 
        /// <b>Example:</b>
        /// <para>Output table overlap_summary exceeded maxRows limit 10000.</para>
        /// </summary>
        [NameInMap("errorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>运行进入终态（SUCCEEDED 或 FAILED）的时间，Unix 毫秒时间戳，未结束时为空。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689720000</para>
        /// </summary>
        [NameInMap("finishedAt")]
        [Validation(Required=false)]
        public long? FinishedAt { get; set; }

        /// <summary>
        /// <para>本次运行产生的输出表状态与交付信息，仅 GetCleanRoomRun 返回。</para>
        /// </summary>
        [NameInMap("outputs")]
        [Validation(Required=false)]
        public List<CleanRoomRunOutput> Outputs { get; set; }

        /// <summary>
        /// <para>本次运行解析生效的参数键值映射（包含显式传入值及补齐的默认值）。</para>
        /// </summary>
        [NameInMap("parameters")]
        [Validation(Required=false)]
        public Dictionary<string, string> Parameters { get; set; }

        /// <summary>
        /// <para>本次运行所执行的已批准分析版本号。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("revision")]
        [Validation(Required=false)]
        public int? Revision { get; set; }

        /// <summary>
        /// <para>运行唯一标识，由服务端生成，格式为 crr- 加 UUID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>crr-123e4567-e89b-12d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("runId")]
        [Validation(Required=false)]
        public string RunId { get; set; }

        /// <summary>
        /// <para>发起本次运行的参与方别名。</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_a</para>
        /// </summary>
        [NameInMap("runnerAlias")]
        [Validation(Required=false)]
        public string RunnerAlias { get; set; }

        /// <summary>
        /// <para>本次运行使用的计算运行时类型，当前取值：MANAGED_SANDBOX。</para>
        /// 
        /// <b>Example:</b>
        /// <para>MANAGED_SANDBOX</para>
        /// </summary>
        [NameInMap("runtimeType")]
        [Validation(Required=false)]
        public string RuntimeType { get; set; }

        /// <summary>
        /// <para>运行时开始执行作业的时间，Unix 毫秒时间戳，尚未开始时为空。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689615000</para>
        /// </summary>
        [NameInMap("startedAt")]
        [Validation(Required=false)]
        public long? StartedAt { get; set; }

        /// <summary>
        /// <para>当前执行状态，取值：PENDING（待调度）、DISPATCHING（派发中）、RUNNING（运行中）、SUCCEEDED（成功）、FAILED（失败）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCEEDED</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
