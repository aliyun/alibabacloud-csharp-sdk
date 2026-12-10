// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictPair : TeaModel {
        /// <summary>
        /// <para>The conflict category. SOURCE_SOURCE_DIFFERENCE indicates differences between sources. SOURCE_TARGET_DIFFERENCE indicates differences between the source and OBS. SAME_SOURCE_DIFFERENCE indicates differences between candidates from the same source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SOURCE_SOURCE_DIFFERENCE</para>
        /// </summary>
        [NameInMap("conflictKind")]
        [Validation(Required=false)]
        public string ConflictKind { get; set; }

        /// <summary>
        /// <para>The names or paths of the difference fields saved during detection. New detections retain the original text of dynamic keys without masking.</para>
        /// </summary>
        [NameInMap("differenceFields")]
        [Validation(Required=false)]
        public List<string> DifferenceFields { get; set; }

        /// <summary>
        /// <para>The CandidateRef in the Candidates array.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-cms-1</para>
        /// </summary>
        [NameInMap("leftCandidateRef")]
        [Validation(Required=false)]
        public string LeftCandidateRef { get; set; }

        /// <summary>
        /// <para>The opaque identifier of the saved comparison pair, which can be used as the Pair parameter in detail requests. It is valid only within the current result version and ObjectKey.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pair-0001</para>
        /// </summary>
        [NameInMap("pair")]
        [Validation(Required=false)]
        public string Pair { get; set; }

        /// <summary>
        /// <para>The CandidateRef in the Candidates array.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-obs-1</para>
        /// </summary>
        [NameInMap("rightCandidateRef")]
        [Validation(Required=false)]
        public string RightCandidateRef { get; set; }

    }

}
