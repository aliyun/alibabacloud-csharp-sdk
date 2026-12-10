// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictPrediction : TeaModel {
        /// <summary>
        /// <para>The predicted action. Valid values: CREATE_OBS, UPDATE_OBS, KEEP_OBS, and REQUIRES_REVIEW. This parameter is returned only when the prediction is available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UPDATE_OBS</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The predicted reason, such as TARGET_ABSENT, CONTENT_EQUAL, SOURCE_NEWER, TYPE_IMMUTABLE, or SAME_SOURCE_TIME_AMBIGUOUS. This is a security rule code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The preferred source CMS for the policy has available candidates</para>
        /// </summary>
        [NameInMap("reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>The security reference of the selected candidate. This parameter is empty when no candidate is selected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-cms-1</para>
        /// </summary>
        [NameInMap("selectedCandidateRef")]
        [Validation(Required=false)]
        public string SelectedCandidateRef { get; set; }

        /// <summary>
        /// <para>The selected source. This parameter is returned only when the algorithm can definitively select a complete source. The priority of CMS is higher than that of ARMS. A lower-priority source is not used as a fallback when the selection is unresolved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CMS</para>
        /// </summary>
        [NameInMap("selectedSource")]
        [Validation(Required=false)]
        public string SelectedSource { get; set; }

        /// <summary>
        /// <para>The prediction state. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>AVAILABLE: Predictable.</description></item>
        /// <item><description>UNAVAILABLE: Unresolved due to identical source content or sequence order, and no candidate is selected.</description></item>
        /// <item><description>NOT_ENABLED: The capability is not enabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>AVAILABLE</para>
        /// </summary>
        [NameInMap("state")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
