// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictDetail : TeaModel {
        /// <summary>
        /// <para>所有检测时保存的候选；新检测的业务标识与名称原样返回，不脱敏，保留同源多值与原点。</para>
        /// </summary>
        [NameInMap("candidates")]
        [Validation(Required=false)]
        public List<AlertTargetConflictCandidate> Candidates { get; set; }

        /// <summary>
        /// <para>来源间、来源与目标、同源候选差异的非互斥标签。</para>
        /// </summary>
        [NameInMap("conflictKinds")]
        [Validation(Required=false)]
        public List<string> ConflictKinds { get; set; }

        /// <summary>
        /// <para>参与冲突的 CMS、ARMS、OBS 来源标签。</para>
        /// </summary>
        [NameInMap("conflictSources")]
        [Validation(Required=false)]
        public List<string> ConflictSources { get; set; }

        /// <summary>
        /// <para>检测时保存的差异字段名或路径；新检测保留动态键原文，不脱敏。</para>
        /// </summary>
        [NameInMap("differenceFields")]
        [Validation(Required=false)]
        public List<string> DifferenceFields { get; set; }

        /// <summary>
        /// <para>本次详情页的字段行；新检测的字段值与路径不脱敏，保留原值及类型；页大小及游标在响应顶层 MaxResults、NextToken，TotalCount 是所选比较对和视图的字段行总数。</para>
        /// </summary>
        [NameInMap("fieldRows")]
        [Validation(Required=false)]
        public List<AlertTargetConflictFieldRow> FieldRows { get; set; }

        /// <summary>
        /// <para>当前成功结果中的稳定不透明目标身份键。</para>
        /// </summary>
        [NameInMap("objectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>CONTACT、CONTACT_GROUP、ALERT_ROBOT 或 WEBHOOK。</para>
        /// </summary>
        [NameInMap("objectType")]
        [Validation(Required=false)]
        public string ObjectType { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；本身份最后完整观察时间，不是当前配置时间。</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>通过 Pair 或左右 CandidateRef 选择已保存比较对，不能选择其他对象或版本中的引用。</para>
        /// </summary>
        [NameInMap("pairs")]
        [Validation(Required=false)]
        public List<AlertTargetConflictPair> Pairs { get; set; }

        /// <summary>
        /// <para>检测阶段保存的预判，不在详情查询时重新计算。</para>
        /// </summary>
        [NameInMap("prediction")]
        [Validation(Required=false)]
        public AlertTargetConflictPrediction Prediction { get; set; }

        /// <summary>
        /// <para>DIFFERENCES 仅差异字段；COMPARED_FIELDS 全部比较白名单字段；新检测不屏蔽这些字段中的业务值，不新增或支持 RAW 视图。</para>
        /// </summary>
        [NameInMap("view")]
        [Validation(Required=false)]
        public string View { get; set; }

    }

}
