// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictCandidate : TeaModel {
        /// <summary>
        /// <para>The opaque reference that binds the current result version and ObjectKey. It is not a long-term business ID or authorization credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBA</para>
        /// </summary>
        [NameInMap("candidateRef")]
        [Validation(Required=false)]
        public string CandidateRef { get; set; }

        /// <summary>
        /// <para>The replica modification time in ISO 8601 format, including the time zone. It is interpreted based on the actual database time zone and precision, is not the DTS catch-up time, and can be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T09:00:02Z</para>
        /// </summary>
        [NameInMap("gmtModified")]
        [Validation(Required=false)]
        public string GmtModified { get; set; }

        /// <summary>
        /// <para>The original identifier variant of this candidate saved and returned as-is by the new detection. It is not masked and is not used to replace the opaque ObjectKey.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cms-contact-1001</para>
        /// </summary>
        [NameInMap("identifier")]
        [Validation(Required=false)]
        public string Identifier { get; set; }

        /// <summary>
        /// <para>The candidate name saved and returned as-is by the new detection. It is not masked, is displayed as plain text, and does not execute any embedded HTML.</para>
        /// 
        /// <b>Example:</b>
        /// <para>On-call contact</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The observation time in ISO 8601 format, including the time zone. It indicates the time when this candidate was last fully observed during the current detection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T09:00:02Z</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>The origin type, such as DIRECT_WEBHOOK or CONTACT_CALLBACK. It distinguishes independent objects from contact-derived artifacts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DIRECT_CONTACT</para>
        /// </summary>
        [NameInMap("originKind")]
        [Validation(Required=false)]
        public string OriginKind { get; set; }

        /// <summary>
        /// <para>The origin summary. Equivalent candidates can retain multiple origins. The business identifiers and names of the origins from the new detection are saved and returned as-is without data masking, and physical row IDs are not returned.</para>
        /// </summary>
        [NameInMap("origins")]
        [Validation(Required=false)]
        public List<AlertTargetConflictOrigin> Origins { get; set; }

        /// <summary>
        /// <para>The source of the candidate, such as CMS, ARMS, or OBS. This is result metadata, not a customer input parameter for selecting the detection scope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CMS</para>
        /// </summary>
        [NameInMap("source")]
        [Validation(Required=false)]
        public string Source { get; set; }

    }

}
