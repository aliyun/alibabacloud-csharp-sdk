// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictCurrentResult : TeaModel {
        /// <summary>
        /// <para>当前成功结果按目标身份去重的冲突数；零不等于没有质量提示。</para>
        /// </summary>
        [NameInMap("conflictCount")]
        [Validation(Required=false)]
        public long? ConflictCount { get; set; }

        /// <summary>
        /// <para>四类对象分别统计的去重冲突数，不叠加比较对和冲突标签。</para>
        /// </summary>
        [NameInMap("countsByType")]
        [Validation(Required=false)]
        public AlertTargetConflictCountsByType CountsByType { get; set; }

        /// <summary>
        /// <para>CURRENT_UNIFIED_DB_AT_DETECTION：检测执行时读取的统一库，不是历史 dry-run 或每次查询的当前配置。</para>
        /// </summary>
        [NameInMap("dataBasis")]
        [Validation(Required=false)]
        public string DataBasis { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；本结果原子发布的时间。</para>
        /// </summary>
        [NameInMap("publishedAt")]
        [Validation(Required=false)]
        public string PublishedAt { get; set; }

        /// <summary>
        /// <para>独立于内容冲突的配置质量提示总数，可通过 CONFIG_QUALITY 列表分页读取。</para>
        /// </summary>
        [NameInMap("qualityIssueCount")]
        [Validation(Required=false)]
        public long? QualityIssueCount { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；本轮读取区间的结束，不承诺整户单瞬间快照。</para>
        /// </summary>
        [NameInMap("readCompletedAt")]
        [Validation(Required=false)]
        public string ReadCompletedAt { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；本轮读取区间的开始。</para>
        /// </summary>
        [NameInMap("readStartedAt")]
        [Validation(Required=false)]
        public string ReadStartedAt { get; set; }

        /// <summary>
        /// <para>最新成功发布的不透明版本，只能匹配当前结果，不能用于历史浏览。</para>
        /// </summary>
        [NameInMap("resultVersion")]
        [Validation(Required=false)]
        public string ResultVersion { get; set; }

        /// <summary>
        /// <para>生成本次成功结果的固定比较规则版本。</para>
        /// </summary>
        [NameInMap("ruleVersion")]
        [Validation(Required=false)]
        public string RuleVersion { get; set; }

        /// <summary>
        /// <para>本期固定范围为 CMS/ARMS 对照 OBS；sourceSystems、objectTypes 是字符串数组，两个范围标记为布尔值，不包含排班。</para>
        /// </summary>
        [NameInMap("scope")]
        [Validation(Required=false)]
        public AlertTargetConflictScope Scope { get; set; }

    }

}
