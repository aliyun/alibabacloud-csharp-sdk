// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictPolicyPreview : TeaModel {
        /// <summary>
        /// <para>The expected action. Valid values: CREATE_OBS, UPDATE_OBS, KEEP_OBS, and REQUIRES_REVIEW. The value is null when the action cannot be determined. An approved branch with an unmodifiable type is KEEP_OBS, accompanied by a TYPE_IMMUTABLE_KEEP_OBS warning.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UPDATE_OBS</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The desired policy candidate references. This is an array of actual strings that completely retains the equivalent candidate references of the desired configuration, bound to the same object in the current version. The value can be null when it cannot be determined. It is not stringified or replaced with actual retained references.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("desiredCandidateRefs")]
        [Validation(Required=false)]
        public List<string> DesiredCandidateRefs { get; set; }

        /// <summary>
        /// <para>The desired configuration source that can be determined, such as CMS, ARMS, or OBS. This is used to distinguish from the actual result where content equivalence prevents writing or type constraints retain OBS. The value is null when it is not determined.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OBS</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("desiredSource")]
        [Validation(Required=false)]
        public string DesiredSource { get; set; }

        /// <summary>
        /// <para>The fallback policy. The value is KEEP_LATEST when the fallback is used. The value is null when no fallback is used. Default values are not added to mask pending states.</para>
        /// 
        /// <b>Example:</b>
        /// <para>KEEP_LATEST</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("fallbackPolicy")]
        [Validation(Required=false)]
        public string FallbackPolicy { get; set; }

        /// <summary>
        /// <para>Specifies whether the fallback for a missing preferred source is used. This is a Boolean value. The value is true only when the complete input confirms that the preferred source is missing. If the preferred source exists but is contradictory, fails to parse, or is unwritable, it is not treated as a missing fallback.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("fallbackUsed")]
        [Validation(Required=false)]
        public bool? FallbackUsed { get; set; }

        /// <summary>
        /// <para>The opaque target identity key in the current result, which is associated with the object from the original List or Get operation. It is not a bare identifier, physical row ID, or authorization credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-example-contact-key</para>
        /// </summary>
        [NameInMap("objectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>The object type, such as CONTACT, CONTACT_GROUP, ALERT_ROBOT, or WEBHOOK. Schedules are not included. The same identifier with different types or custom types are treated as independent identities.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CONTACT</para>
        /// </summary>
        [NameInMap("objectType")]
        [Validation(Required=false)]
        public string ObjectType { get; set; }

        /// <summary>
        /// <para>The observation time in ISO 8601 format, including the time zone. This is the last complete evaluation time for this identity. Switching policies does not update this time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:00:02+08:00</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>The preferred policy source, which corresponds to CMS, ARMS, or OBS. The value is null when KEEP_LATEST has no single preference or cannot be determined. The CMS source enumeration is not changed to CMS1.0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CMS</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("preferredSource")]
        [Validation(Required=false)]
        public string PreferredSource { get; set; }

        /// <summary>
        /// <para>The configuration quality warning. This is the security warning code, such as CONFIG_QUALITY or TYPE_IMMUTABLE_KEEP_OBS. The value is null when there is no warning. A determinable retention policy does not imply that quality issues are resolved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The OBS candidate lacks a name, which may affect O&amp;M identification after retention</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("qualityWarning")]
        [Validation(Required=false)]
        public string QualityWarning { get; set; }

        /// <summary>
        /// <para>The preview reason. This is the security decision code saved by the backend, such as PREFERRED_SOURCE_PRESENT, PREFERRED_SOURCE_ABSENT, CONTENT_EQUAL, DIRECT_ROBOT_PREFERRED, SAME_SOURCE_DIFFERENCE, SAME_SOURCE_TIME_AMBIGUOUS, or RESULT_REDETECTION_REQUIRED. The replication policy algorithm is not executed on the page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The Webhook URLs of the CMS and OBS candidates are inconsistent. CMS is retained according to the policy</para>
        /// </summary>
        [NameInMap("reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>The expected retained candidate references. This is an array of actual strings that retains all equivalent origins. The references must belong to the same object candidate set in the current result. The value can be null when it cannot be determined. An empty array does not indicate successful deletion and is not converted to a JSON string.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("retainedCandidateRefs")]
        [Validation(Required=false)]
        public List<string> RetainedCandidateRefs { get; set; }

        /// <summary>
        /// <para>The expected actual retained configuration source, such as CMS, ARMS, or OBS. KEEP_OBS points to the OBS that is actually kept without being written. This indicates the configuration source rather than the physical authoritative table. The value is null when it cannot be determined.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CMS</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("retainedSource")]
        [Validation(Required=false)]
        public string RetainedSource { get; set; }

        /// <summary>
        /// <para>The preview state. Valid values: AVAILABLE: The decision can be accurately expressed. UNAVAILABLE: The basis is missing or the candidate is pending, and the first one is not arbitrarily selected. NOT_ENABLED: The capability is not enabled. AVAILABLE does not imply that the entire account is migrated or that VERIFY has passed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AVAILABLE</para>
        /// </summary>
        [NameInMap("state")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
