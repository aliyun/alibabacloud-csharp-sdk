// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictDetail : TeaModel {
        /// <summary>
        /// <para>The candidates saved during detection. Business identifiers and names from new detections are returned as-is without masking, preserving multi-values and origins from the same source.</para>
        /// </summary>
        [NameInMap("candidates")]
        [Validation(Required=false)]
        public List<AlertTargetConflictCandidate> Candidates { get; set; }

        /// <summary>
        /// <para>The non-mutually exclusive labels for differences between sources, between source and target, and among candidates from the same source.</para>
        /// </summary>
        [NameInMap("conflictKinds")]
        [Validation(Required=false)]
        public List<string> ConflictKinds { get; set; }

        /// <summary>
        /// <para>The source labels for CMS, ARMS, and OBS involved in the conflict.</para>
        /// </summary>
        [NameInMap("conflictSources")]
        [Validation(Required=false)]
        public List<string> ConflictSources { get; set; }

        /// <summary>
        /// <para>The difference field names or paths saved during detection. The original text of dynamic keys in new detections is preserved without masking.</para>
        /// </summary>
        [NameInMap("differenceFields")]
        [Validation(Required=false)]
        public List<string> DifferenceFields { get; set; }

        /// <summary>
        /// <para>The field rows for this details page. Field values and paths in new detections are not masked, preserving original values and types. The page size and cursor are located at the top level of the response as MaxResults and NextToken. TotalCount is the total number of field rows for the selected comparison pair and view.</para>
        /// </summary>
        [NameInMap("fieldRows")]
        [Validation(Required=false)]
        public List<AlertTargetConflictFieldRow> FieldRows { get; set; }

        /// <summary>
        /// <para>The stable and opaque target identity key in the current successful result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-example-contact-key</para>
        /// </summary>
        [NameInMap("objectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>The object type. Valid values: CONTACT, CONTACT_GROUP, ALERT_ROBOT, and WEBHOOK.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CONTACT</para>
        /// </summary>
        [NameInMap("objectType")]
        [Validation(Required=false)]
        public string ObjectType { get; set; }

        /// <summary>
        /// <para>The last complete observation time for this identity in ISO 8601 format with time zone. This is not the current configuration time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:00:02+08:00</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>The saved comparison pairs selected by Pair or left and right CandidateRef. References from other objects or versions cannot be selected.</para>
        /// </summary>
        [NameInMap("pairs")]
        [Validation(Required=false)]
        public List<AlertTargetConflictPair> Pairs { get; set; }

        /// <summary>
        /// <para>The prediction saved during the detection phase. It is not recalculated during details queries.</para>
        /// </summary>
        [NameInMap("prediction")]
        [Validation(Required=false)]
        public AlertTargetConflictPrediction Prediction { get; set; }

        /// <summary>
        /// <para>The field view. Valid values: DIFFERENCES for difference fields only, and COMPARED_FIELDS for all compared whitelist fields. Business values in these fields are not masked in new detections. The RAW view is not added or supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DIFFERENCES</para>
        /// </summary>
        [NameInMap("view")]
        [Validation(Required=false)]
        public string View { get; set; }

    }

}
