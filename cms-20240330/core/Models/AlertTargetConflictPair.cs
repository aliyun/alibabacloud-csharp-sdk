// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictPair : TeaModel {
        /// <summary>
        /// <para>SOURCE_SOURCE_DIFFERENCE：来源之间不同；SOURCE_TARGET_DIFFERENCE：来源与 OBS 不同；SAME_SOURCE_DIFFERENCE：同源候选不同。</para>
        /// </summary>
        [NameInMap("conflictKind")]
        [Validation(Required=false)]
        public string ConflictKind { get; set; }

        /// <summary>
        /// <para>检测时保存的差异字段名或路径；新检测保留动态键原文，不脱敏。</para>
        /// </summary>
        [NameInMap("differenceFields")]
        [Validation(Required=false)]
        public List<string> DifferenceFields { get; set; }

        /// <summary>
        /// <para>对应 Candidates 数组中的 CandidateRef。</para>
        /// </summary>
        [NameInMap("leftCandidateRef")]
        [Validation(Required=false)]
        public string LeftCandidateRef { get; set; }

        /// <summary>
        /// <para>保存的比较对不透明标识，可作为详情请求 Pair；仅在本结果版本和 ObjectKey 内有效。</para>
        /// </summary>
        [NameInMap("pair")]
        [Validation(Required=false)]
        public string Pair { get; set; }

        /// <summary>
        /// <para>对应 Candidates 数组中的 CandidateRef。</para>
        /// </summary>
        [NameInMap("rightCandidateRef")]
        [Validation(Required=false)]
        public string RightCandidateRef { get; set; }

    }

}
