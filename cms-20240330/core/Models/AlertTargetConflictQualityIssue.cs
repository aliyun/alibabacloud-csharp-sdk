// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictQualityIssue : TeaModel {
        /// <summary>
        /// <para>The security candidate reference where the configuration quality issue occurs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-obs-1</para>
        /// </summary>
        [NameInMap("candidateRef")]
        [Validation(Required=false)]
        public string CandidateRef { get; set; }

        /// <summary>
        /// <para>The secure opaque reference to the associated field, which can be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>name</para>
        /// </summary>
        [NameInMap("fieldRef")]
        [Validation(Required=false)]
        public string FieldRef { get; set; }

        /// <summary>
        /// <para>The business identifier saved and returned as-is by the new detection without masking.</para>
        /// 
        /// <b>Example:</b>
        /// <para>obs-contact-2002</para>
        /// </summary>
        [NameInMap("identifier")]
        [Validation(Required=false)]
        public string Identifier { get; set; }

        /// <summary>
        /// <para>The security configuration quality rule code, which does not include the original configuration or parsing exceptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MISSING_NAME</para>
        /// </summary>
        [NameInMap("issueCode")]
        [Validation(Required=false)]
        public string IssueCode { get; set; }

        /// <summary>
        /// <para>The opaque quality prompt key bound to the current version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qi-0001</para>
        /// </summary>
        [NameInMap("issueKey")]
        [Validation(Required=false)]
        public string IssueKey { get; set; }

        /// <summary>
        /// <para>The general security description, which does not include URLs, dynamic sensitive keys, credentials, or original configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The candidate is missing a name, which may affect O&amp;M identification if retained</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The object name saved and returned as-is by the new detection without masking and displayed in plain text.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oncall-backup</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The opaque key associated with the target identity, which does not prove that this object simultaneously has content conflicts.</para>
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
        /// <para>The complete observation time when this prompt is generated, in ISO 8601 format including the time zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:00:02+08:00</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>The security origin type that distinguishes independent objects from contact derivatives.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OBS_CONTACT</para>
        /// </summary>
        [NameInMap("originKind")]
        [Validation(Required=false)]
        public string OriginKind { get; set; }

        /// <summary>
        /// <para>The CMS or ARMS source read in the current round or its derivatives, which does not drive OBS-only quality scans.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OBS</para>
        /// </summary>
        [NameInMap("source")]
        [Validation(Required=false)]
        public string Source { get; set; }

    }

}
