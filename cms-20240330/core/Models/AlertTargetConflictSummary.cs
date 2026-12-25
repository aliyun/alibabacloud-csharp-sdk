// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictSummary : TeaModel {
        /// <summary>
        /// <para>检测时保存的完整候选数组；新检测的业务标识与名称原样返回，不脱敏；同一来源允许多项，不用来源到单值的映射覆盖。</para>
        /// </summary>
        [NameInMap("candidates")]
        [Validation(Required=false)]
        public List<AlertTargetConflictCandidate> Candidates { get; set; }

        /// <summary>
        /// <para>非互斥标签：来源间、来源与目标、同源候选差异。</para>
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
        /// <para>稳定不透明目标身份键；不是裸标识、内容 hash 或授权凭据。</para>
        /// </summary>
        [NameInMap("objectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>CONTACT、CONTACT_GROUP、ALERT_ROBOT 或 WEBHOOK；不包含排班。</para>
        /// </summary>
        [NameInMap("objectType")]
        [Validation(Required=false)]
        public string ObjectType { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；本身份最后完整评估的观察时间。</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>与检测一并保存的预判；未启用时 State 为 NOT_ENABLED。</para>
        /// </summary>
        [NameInMap("prediction")]
        [Validation(Required=false)]
        public AlertTargetConflictPrediction Prediction { get; set; }

    }

}
