// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class WorkspaceGroupMetricTarget : TeaModel {
        /// <summary>
        /// <para>当前批次实际发送尝试次数。</para>
        /// </summary>
        [NameInMap("attempts")]
        [Validation(Required=false)]
        public int? Attempts { get; set; }

        /// <summary>
        /// <para>本目标计划对应的通知版本，可能尚未追上最新版本。</para>
        /// </summary>
        [NameInMap("configurationVersion")]
        [Validation(Required=false)]
        public long? ConfigurationVersion { get; set; }

        /// <summary>
        /// <para>安全的错误分类，不返回原始异常或凭证。</para>
        /// </summary>
        [NameInMap("errorType")]
        [Validation(Required=false)]
        public string ErrorType { get; set; }

        /// <summary>
        /// <para>授权后的 Prometheus 实例 ID。</para>
        /// </summary>
        [NameInMap("instanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>完整计划所有批次确认后记录的采样时间，不保证查询已可见。</para>
        /// </summary>
        [NameInMap("lastSuccessfulSampleAt")]
        [Validation(Required=false)]
        public string LastSuccessfulSampleAt { get; set; }

        /// <summary>
        /// <para>UTC ISO 8601 时间；不是重试发送时间。</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>READY、REPLACING、SENDING、UNKNOWN、BLOCKED、IDLE、RETIRED 或 UNRECOGNIZED；IDLE 不表示最新规则已全部输出。</para>
        /// </summary>
        [NameInMap("phase")]
        [Validation(Required=false)]
        public string Phase { get; set; }

        /// <summary>
        /// <para>授权后的 Prometheus 目标地域。</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>是否为已移除目标执行清理。</para>
        /// </summary>
        [NameInMap("retiring")]
        [Validation(Required=false)]
        public bool? Retiring { get; set; }

        /// <summary>
        /// <para>UTC ISO 8601 时间。</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public string UpdatedAt { get; set; }

    }

}
