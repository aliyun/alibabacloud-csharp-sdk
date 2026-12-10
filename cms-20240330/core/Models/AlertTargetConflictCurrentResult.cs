// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictCurrentResult : TeaModel {
        /// <summary>
        /// <para>The number of deduplicated conflicts by target identity in the current successful result. A value of zero does not indicate the absence of quality prompts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("conflictCount")]
        [Validation(Required=false)]
        public long? ConflictCount { get; set; }

        /// <summary>
        /// <para>The number of deduplicated conflicts calculated separately for the four object types, without aggregating comparison pairs and conflict tags.</para>
        /// </summary>
        [NameInMap("countsByType")]
        [Validation(Required=false)]
        public AlertTargetConflictCountsByType CountsByType { get; set; }

        /// <summary>
        /// <para>The data basis. CURRENT_UNIFIED_DB_AT_DETECTION indicates the unified database read during detection execution, rather than a historical dry run or the current configuration for each query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CURRENT_UNIFIED_DB_AT_DETECTION</para>
        /// </summary>
        [NameInMap("dataBasis")]
        [Validation(Required=false)]
        public string DataBasis { get; set; }

        /// <summary>
        /// <para>The time when this result was atomically published in ISO 8601 format, including the time zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:02:10+08:00</para>
        /// </summary>
        [NameInMap("publishedAt")]
        [Validation(Required=false)]
        public string PublishedAt { get; set; }

        /// <summary>
        /// <para>The total number of configuration quality prompts independent of content conflicts. You can retrieve these prompts by paginating through the CONFIG_QUALITY list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("qualityIssueCount")]
        [Validation(Required=false)]
        public long? QualityIssueCount { get; set; }

        /// <summary>
        /// <para>The end time of the read interval for the current round in ISO 8601 format, including the time zone. A single instantaneous snapshot for the entire account is not guaranteed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:02:07+08:00</para>
        /// </summary>
        [NameInMap("readCompletedAt")]
        [Validation(Required=false)]
        public string ReadCompletedAt { get; set; }

        /// <summary>
        /// <para>The start time of the read interval for the current round in ISO 8601 format, including the time zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:00:02+08:00</para>
        /// </summary>
        [NameInMap("readStartedAt")]
        [Validation(Required=false)]
        public string ReadStartedAt { get; set; }

        /// <summary>
        /// <para>The opaque version of the latest successfully published result. It can only match the current result and cannot be used for historical browsing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-d2</para>
        /// </summary>
        [NameInMap("resultVersion")]
        [Validation(Required=false)]
        public string ResultVersion { get; set; }

        /// <summary>
        /// <para>The fixed comparison rule version that generated this successful result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>compare-rule-2026-11-01</para>
        /// </summary>
        [NameInMap("ruleVersion")]
        [Validation(Required=false)]
        public string RuleVersion { get; set; }

        /// <summary>
        /// <para>The detection scope. The fixed scope for the current phase is CMS/ARMS compared against OBS. sourceSystems and objectTypes are string arrays, and the two scope markers are Boolean values, excluding scheduling.</para>
        /// </summary>
        [NameInMap("scope")]
        [Validation(Required=false)]
        public AlertTargetConflictScope Scope { get; set; }

    }

}
