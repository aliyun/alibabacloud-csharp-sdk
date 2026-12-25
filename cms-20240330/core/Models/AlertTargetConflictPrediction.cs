// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictPrediction : TeaModel {
        /// <summary>
        /// <para>CREATE_OBS、UPDATE_OBS、KEEP_OBS 或 REQUIRES_REVIEW；仅在预判可用时返回。</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>例如 TARGET_ABSENT、CONTENT_EQUAL、SOURCE_NEWER、TYPE_IMMUTABLE、SAME_SOURCE_TIME_AMBIGUOUS；是安全规则码。</para>
        /// </summary>
        [NameInMap("reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>选定候选的安全引用，未能选定时为空。</para>
        /// </summary>
        [NameInMap("selectedCandidateRef")]
        [Validation(Required=false)]
        public string SelectedCandidateRef { get; set; }

        /// <summary>
        /// <para>仅算法确实可选定完整来源时返回，优先级 CMS 高于 ARMS；未决时不以低优先来源兜底。</para>
        /// </summary>
        [NameInMap("selectedSource")]
        [Validation(Required=false)]
        public string SelectedSource { get; set; }

        /// <summary>
        /// <para>AVAILABLE：可预判；UNAVAILABLE：同源内容或时间等未决，不任选候选；NOT_ENABLED：能力未启用。</para>
        /// </summary>
        [NameInMap("state")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
