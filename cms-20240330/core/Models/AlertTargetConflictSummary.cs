// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictSummary : TeaModel {
        /// <summary>
        /// <para>The complete candidate array saved during detection. Business identifiers and names from new detections are returned as-is without masking. Multiple items from the same source are allowed, and source-to-single-value mapping overrides are not used.</para>
        /// </summary>
        [NameInMap("candidates")]
        [Validation(Required=false)]
        public List<AlertTargetConflictCandidate> Candidates { get; set; }

        /// <summary>
        /// <para>The non-mutually exclusive tags, including inter-source, source-to-target, and same-source candidate differences.</para>
        /// </summary>
        [NameInMap("conflictKinds")]
        [Validation(Required=false)]
        public List<string> ConflictKinds { get; set; }

        /// <summary>
        /// <para>The CMS, ARMS, and OBS source tags involved in the conflict.</para>
        /// </summary>
        [NameInMap("conflictSources")]
        [Validation(Required=false)]
        public List<string> ConflictSources { get; set; }

        /// <summary>
        /// <para>The difference field names or paths saved during detection. The original text of dynamic keys from new detections is retained without masking.</para>
        /// </summary>
        [NameInMap("differenceFields")]
        [Validation(Required=false)]
        public List<string> DifferenceFields { get; set; }

        /// <summary>
        /// <para>The stable and opaque target identity key, which is not a raw identifier, content hash, or authorization credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-example-contact-key</para>
        /// </summary>
        [NameInMap("objectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>The object type, such as CONTACT, CONTACT_GROUP, ALERT_ROBOT, or WEBHOOK. Schedules are not included.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CONTACT</para>
        /// </summary>
        [NameInMap("objectType")]
        [Validation(Required=false)]
        public string ObjectType { get; set; }

        /// <summary>
        /// <para>The observation time in ISO 8601 format with time zone, indicating the last complete evaluation time for this identity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:00:02+08:00</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>The prediction saved along with the detection. When disabled, the state is NOT_ENABLED.</para>
        /// </summary>
        [NameInMap("prediction")]
        [Validation(Required=false)]
        public AlertTargetConflictPrediction Prediction { get; set; }

    }

}
